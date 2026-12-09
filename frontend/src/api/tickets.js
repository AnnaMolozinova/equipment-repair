import { user } from '../authStore.js'

const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export async function getTickets() {
  const headers = { 'Content-Type': 'application/json' }
  
  // Если пользователь вошел, добавляем токен
  if (user.value && user.value.token) {
    headers['Authorization'] = `Bearer ${user.value.token}`
  }

  const response = await fetch(`${baseUrl}/api/tickets`, { headers })
  if (!response.ok) throw new Error('Ошибка загрузки списка')
  return await response.json()
}

export async function createTicket(body) {
  const headers = { 'Content-Type': 'application/json' }
  
  // Если пользователь вошел, добавляем токен
  if (user.value && user.value.token) {
    headers['Authorization'] = `Bearer ${user.value.token}`
  }

  const response = await fetch(`${baseUrl}/api/tickets`, {
    method: 'POST',
    headers: headers,
    body: JSON.stringify(body)
  })
  
  if (!response.ok) {
    const error = new Error('Ошибка при создании')
    error.status = response.status
    throw error
  }
  return await response.json()
}