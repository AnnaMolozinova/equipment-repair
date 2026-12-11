<script setup>
import { ref, onMounted, computed } from 'vue'
import { user } from '../authStore.js'

const props = defineProps({
  items: { type: Array, required: true }
})

const emit = defineEmits(['refresh'])
const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

const users = ref([])
const selectedEngineer = ref({})

// Фильтруем инженеров (учитываем и Role, и role)
const engineers = computed(() => {
  return users.value.filter(u => (u.role || u.Role) === 'Engineer')
})

// Статистика: сколько задач в работе и сколько закрыто
const stats = computed(() => {
  const res = {}
  engineers.value.forEach(e => {
    const id = e.id || e.Id
    const name = e.fullName || e.FullName
    res[id] = { inProgress: 0, closed: 0, total: 0, name: name }
  })
  
  props.items.forEach(t => {
    const assigneeId = t.assigneeUserId || t.AssigneeUserId
    if (assigneeId && res[assigneeId]) {
      res[assigneeId].total++
      // Проверяем статус по коду (StatusCode) или по названию
      const status = t.statusCode || t.StatusCode || t.status
      if (status === 'InProgress') res[assigneeId].inProgress++
      if (status === 'Closed') res[assigneeId].closed++
    }
  })
  return res
})

// Нагрузка для выпадающего списка
const workload = computed(() => {
  const counts = {}
  props.items.forEach(ticket => {
    const assigneeId = ticket.assigneeUserId || ticket.AssigneeUserId
    const status = ticket.statusCode || ticket.StatusCode || ticket.status
    if (status === 'InProgress' && assigneeId) {
      counts[assigneeId] = (counts[assigneeId] || 0) + 1
    }
  })
  return counts
})

// Получение ФИО по ID (учитываем регистр)
function getAssigneeName(id) {
  if (!id) return '—'
  const u = users.value.find(u => (u.id || u.Id) === id)
  return u ? (u.fullName || u.FullName) : `ID: ${id}`
}

onMounted(async () => {
  try {
    const resp = await fetch(`${baseUrl}/api/auth/users`, {
      headers: { 'Authorization': `Bearer ${user.value?.token}` }
    })
    if (resp.ok) users.value = await resp.json()
  } catch (e) {
    console.error("Не удалось загрузить пользователей", e)
  }
})

// Смена статуса
async function changeStatus(id, newStatus) {
  if (!user.value?.token) return alert('Вы не авторизованы')
  try {
    const response = await fetch(`${baseUrl}/api/tickets/${id}/status`, {
      method: 'PATCH',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${user.value.token}`
      },
      body: JSON.stringify({ status: newStatus })
    })
    if (!response.ok) {
      if (response.status === 403) alert('Вы не можете менять чужую заявку')
      else if (response.status === 409) alert('Нельзя взять в работу без исполнителя')
      else alert('Ошибка при смене статуса')
      return
    }
    emit('refresh')
  } catch (err) {
    alert('Нет связи с сервером')
  }
}

// Назначение
async function assignUser(id) {
  const assigneeId = selectedEngineer.value[id]
  if (!assigneeId) return alert('Выберите инженера из списка')

  try {
    const response = await fetch(`${baseUrl}/api/tickets/${id}/assignee`, {
      method: 'PATCH',
      headers: {
        'Content-Type': 'application/json',
        'Authorization': `Bearer ${user.value.token}`
      },
      body: JSON.stringify({ assigneeUserId: parseInt(assigneeId) })
    })
    if (!response.ok) return alert('Ошибка при назначении')
    emit('refresh')
  } catch (err) {
    alert('Нет связи с сервером')
  }
}
</script>

<template>
  <div>
    <!-- Основная таблица -->
    <table>
      <thead>
        <tr>
          <th>Номер</th>
          <th>Тема</th>
          <th>Оборудование</th>
          <th>Статус</th>
          <th>Исполнитель</th>
          <th>Действия</th>
        </tr>
      </thead>
      <tbody>
        <tr v-for="item in items" :key="item.id">
          <td>{{ item.number }}</td>
          <td>{{ item.title }}</td>
          <!-- Выводим название оборудования, если есть, иначе ID -->
          <td>{{ item.equipmentName || item.EquipmentName || item.equipmentId }}</td>
          <!-- Выводим русское название статуса -->
          <td>{{ item.statusName || item.StatusName || item.status }}</td>
          <td>{{ getAssigneeName(item.assigneeUserId || item.AssigneeUserId) }}</td>
          <td>
            <!-- Для Диспетчера -->
            <div v-if="user?.role === 'Dispatcher' && !item.assigneeUserId" class="assign-controls">
              <select v-model="selectedEngineer[item.id]" class="form-select">
                <option disabled value="">Выберите инженера</option>
                <option v-for="eng in engineers" :key="eng.id || eng.Id" :value="eng.id || eng.Id">
                  {{ eng.fullName || eng.FullName }} (в работе: {{ workload[eng.id || eng.Id] || 0 }})
                </option>
              </select>
              <button @click="assignUser(item.id)" class="btn">Назначить</button>
            </div>

            <!-- Для Инженера -->
            <template v-if="user?.role === 'Engineer' && (item.assigneeUserId || item.AssigneeUserId) === user.id">
              <button v-if="(item.statusCode || item.StatusCode) === 'New'" @click="changeStatus(item.id, 'InProgress')" class="btn">В работу</button>
              <button v-if="(item.statusCode || item.StatusCode) === 'InProgress'" @click="changeStatus(item.id, 'Closed')" class="btn">Закрыть</button>
            </template>
          </td>
        </tr>
      </tbody>
    </table>

    <!-- СВОДНАЯ ТАБЛИЦА СТАТИСТИКИ (ВНИЗУ) -->
    <div class="stats-section" v-if="engineers.length > 0">
      <h3>Статистика по инженерам</h3>
      <table class="stats-table">
        <thead>
          <tr>
            <th>Инженер</th>
            <th>В работе</th>
            <th>Закрыто</th>
            <th>Всего</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="(data, id) in stats" :key="id">
            <td>{{ data.name }}</td>
            <td class="center">{{ data.inProgress }}</td>
            <td class="center">{{ data.closed }}</td>
            <td class="center">{{ data.total }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<style scoped>
table { width: 100%; border-collapse: collapse; margin-top: 10px; }
th, td { border: 1px solid #ddd; padding: 8px; text-align: left; }
th { background-color: #f4f4f4; }
.btn { padding: 5px 10px; cursor: pointer; background-color: #42b983; color: white; border: none; border-radius: 4px; }
.form-select { padding: 4px; border-radius: 4px; border: 1px solid #ccc; }
.assign-controls { display: flex; gap: 5px; }

.stats-section {
  margin-top: 30px;
  background: #f9f9f9;
  padding: 15px;
  border-radius: 8px;
  border: 1px solid #ddd;
}
.stats-section h3 {
  margin-top: 0;
  font-size: 1.1em;
}
.stats-table {
  width: 50%;
  margin-top: 10px;
  background: white;
}
.stats-table th {
  background-color: #e9ecef;
}
.center {
  text-align: center;
  font-weight: bold;
}
</style>