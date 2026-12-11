<script setup>
import { ref, onMounted, computed } from 'vue'
import { getTickets } from '../api/tickets.js'
import { user } from '../authStore.js' // Импортируем пользователя
import TicketTable from '../components/TicketTable.vue'

const items = ref([])
const loading = ref(true)
const errorMsg = ref('')

// Фильтруем список: если инженер — только его заявки, иначе все
const filteredItems = computed(() => {
  if (user.value?.role === 'Engineer') {
    return items.value.filter(t => t.assigneeUserId === user.value.id)
  }
  return items.value
})

async function loadData() {
  loading.value = true
  errorMsg.value = ''
  try {
    const data = await getTickets()
    items.value = data
  } catch (err) {
    errorMsg.value = 'Не удалось загрузить список заявок'
    console.error(err)
  } finally {
    loading.value = false
  }
}

onMounted(() => {
  loadData()
})
</script>

<template>
  <main>
    <h2>Список заявок</h2>
    
    <div class="info-box">
      <strong>Справка по оборудованию:</strong> 
      1 — Станок фрезерный | 2 — Насос водяной | 3 — Вентиль запорный
    </div>

    <!-- Для инженера показываем подсказку -->
    <div v-if="user?.role === 'Engineer'" class="info-box" style="background-color: #fff3cd; color: #856404;">
      Вы видите только те заявки, которые назначены на вас.
    </div>

    <div v-if="loading" class="state-msg">Загрузка...</div>
    <div v-else-if="errorMsg" class="state-msg error">{{ errorMsg }}</div>
    <div v-else-if="filteredItems.length === 0" class="state-msg">Записей пока нет</div>
    <div v-else>
      <TicketTable :items="filteredItems" @refresh="loadData" />
    </div>
  </main>
</template>

<style scoped>
.info-box {
  background-color: #e3f2fd;
  color: #1565c0;
  padding: 10px 15px;
  border-radius: 6px;
  margin-bottom: 20px;
  font-size: 0.9em;
}
.state-msg {
  padding: 20px;
  background-color: #f0f0f0;
  border-radius: 4px;
  text-align: center;
  margin-top: 20px;
}
.error {
  background-color: #ffe6e6;
  color: #cc0000;
}
</style>