<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import api from '../api'
import { useFetch } from '../composables/useFetch'

const fullName = ref('')
const password = ref('')
const errorMsg = ref('')
const router = useRouter()
const { loading, execute } = useFetch()

const login = async () => {
  try {
    await execute(async () => {
      const res = await api.post('/auth/login', { fullName: fullName.value, password: password.value })
      localStorage.setItem('crm_user_id', res.data.id)
      localStorage.setItem('crm_user_name', res.data.fullName)
      window.dispatchEvent(new Event('storage'))
      router.push('/employees')
    })
  } catch {
    errorMsg.value = 'Неверные учетные данные'
  }
}
</script>

<template>
  <div class="row justify-content-center mt-5">
    <div class="col-md-4">
      <div class="card shadow-sm">
        <div class="card-body p-4">
          <h3 class="text-center mb-4">Вход в систему</h3>
          <form @submit.prevent="login">
            <div class="mb-3">
              <label class="form-label">ФИО</label>
              <input type="text" class="form-control" v-model="fullName" required placeholder="Введите ФИО">
            </div>
            <div class="mb-4">
              <label class="form-label">Пароль</label>
              <input type="password" class="form-control" v-model="password" required placeholder="Введите пароль">
            </div>
            <div class="alert alert-danger p-2" v-if="errorMsg">{{ errorMsg }}</div>
            <button type="submit" class="btn btn-primary w-100" :disabled="loading">
              <span v-if="loading" class="spinner-border spinner-border-sm me-2"></span>
              Войти
            </button>
          </form>
        </div>
      </div>
    </div>
  </div>
</template>
