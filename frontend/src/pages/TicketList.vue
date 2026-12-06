<script setup>
import { ref, onMounted } from 'vue'
import { getTickets } from '../api/tickets.js'
import TicketTable from '../components/TicketTable.vue'

const items = ref([])
const loading = ref(true)
const errorMsg = ref('')

// Функция загрузки данных с сервера
async function loadData() {
  loading.value = true
  errorMsg.value = ''
  try {
    // Запрашиваем реальные данные из C#
    const data = await getTickets()
    items.value = data
  } catch (err) {
    errorMsg.value = 'Не удалось загрузить список заявок'
    console.error(err)
  } finally {
    loading.value = false
  }
}

// При открытии страницы сразу вызываем загрузку
onMounted(() => {
  loadData()
})
</script>

<template>
  <main>
    <h2>Список заявок</h2>

    <div v-if="loading" class="state-msg">Загрузка...</div>
    <div v-else-if="errorMsg" class="state-msg error">{{ errorMsg }}</div>
    <div v-else-if="items.length === 0" class="state-msg">Записей пока нет</div>
    <div v-else>
      <TicketTable :items="items" />
    </div>
  </main>
</template>

<style scoped>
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