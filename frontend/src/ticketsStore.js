import { ref } from 'vue'

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export const items = ref([])

export async function fetchTickets() {
  try {
    const response = await fetch(`${baseUrl}/api/tickets`)
    if (!response.ok) throw new Error('Ошибка загрузки')
    const data = await response.json()
    items.value = data
    return data
  } catch (error) {
    console.error('Ошибка при загрузке заявок:', error)
    throw error
  }
}

export async function createTicket(body) {
  const response = await fetch(`${baseUrl}/api/tickets`, {
    method: 'POST',
    headers: { 
      'Content-Type': 'application/json',
      // Если в вашем проекте уже используется токен для создания, его нужно добавить сюда.
      // Пока попробуем без него, но если вернется 401, мы добавим.
    },
    body: JSON.stringify(body)
  })
  
  if (!response.ok) {
    throw new Error('Ошибка при создании заявки')
  }
  return await response.json()
}