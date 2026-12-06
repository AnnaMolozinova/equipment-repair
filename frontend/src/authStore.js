import { ref } from 'vue'

export const user = ref(null)
const baseUrl = import.meta.env.VITE_API_BASE_URL

export function useAuthStore() {
  const login = async (loginValue, passwordValue) => {
    const response = await fetch(`${baseUrl}/api/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ login: loginValue, password: passwordValue })
    })

    if (!response.ok) {
      const error = new Error('Неверный логин или пароль')
      error.status = response.status
      throw error
    }

    const data = await response.json()
    user.value = { login: data.login, role: data.role, token: data.token }
    return true
  }

  const logout = () => {
    user.value = null
  }

  return { user, login, logout }
}