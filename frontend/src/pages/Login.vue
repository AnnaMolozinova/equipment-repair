<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../authStore.js'

const router = useRouter()
const auth = useAuthStore()

const login = ref('')
const password = ref('')
const error = ref('')
const isSubmitting = ref(false)

async function onSubmit() {
  if (isSubmitting.value) return
  error.value = ''
  isSubmitting.value = true
  try {
    await auth.login(login.value, password.value) // <-- вот здесь
    router.push('/') // <-- и вот здесь перекидывает на главную
  } catch (err) {
    error.value = err.status === 401 
      ? 'Неверный логин или пароль' 
      : 'Нет связи с сервером'
  } finally {
    isSubmitting.value = false
  }
}
</script>

<template>
  <main>
    <h2>Вход в систему</h2>
    <form @submit.prevent="onSubmit">
      <div class="form-group">
        <label for="login">Логин</label>
        <input id="login" v-model="login" type="text" :disabled="isSubmitting" />
      </div>
      
      <div class="form-group">
        <label for="password">Пароль</label>
        <input id="password" v-model="password" type="password" :disabled="isSubmitting" />
      </div>
      
      <button type="submit" :disabled="isSubmitting">Войти</button>
      
      <div v-if="error" class="error">{{ error }}</div>
    </form>
  </main>
</template>

<style scoped>
.form-group {
  margin-bottom: 15px;
  display: flex;
  flex-direction: column;
}
.form-group label {
  margin-bottom: 5px;
  font-weight: bold;
}
input {
  padding: 8px;
  border: 1px solid #ccc;
  border-radius: 4px;
}
button[type="submit"] {
  padding: 10px 20px;
  background-color: #42b983;
  color: white;
  border: none;
  border-radius: 4px;
  cursor: pointer;
}
button[type="submit"]:disabled {
  background-color: #a0d4b8;
  cursor: not-allowed;
}
.error {
  color: red;
  font-size: 0.9em;
  margin-top: 10px;
}
</style>