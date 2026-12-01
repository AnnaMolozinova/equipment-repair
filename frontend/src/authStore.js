import { ref } from 'vue'

export const user = ref(null)

export function useAuthStore() {
  const login = async (loginValue, passwordValue) => {
    // Проверка на admin/admin
    if (loginValue === 'admin' && passwordValue === 'admin') {
      user.value = { login: 'admin', role: 'Dispatcher' }
      return true
    } else {
      const error = new Error('Неверный логин или пароль')
      error.status = 401
      throw error
    }
  }

  const logout = () => {
    user.value = null
  }

  return { user, login, logout }
}