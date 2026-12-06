const baseUrl = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000'

export async function getTickets() {
  const response = await fetch(`${baseUrl}/api/tickets`)
  if (!response.ok) throw new Error('Ошибка загрузки списка')
  return await response.json()
}

export async function createTicket(body) {
  const response = await fetch(`${baseUrl}/api/tickets`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body)
  })
  
  if (!response.ok) {
    const error = new Error('Ошибка при создании')
    error.status = response.status
    throw error
  }
  return await response.json()
}