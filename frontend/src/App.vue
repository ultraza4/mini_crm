<script setup lang="ts">
import { RouterLink, RouterView } from 'vue-router'
import { ref } from 'vue'
import { useRouter } from 'vue-router'

const router = useRouter()
const currentEmployeeName = ref(localStorage.getItem('crm_user_name'))

const logout = () => {
  localStorage.removeItem('crm_user_id')
  localStorage.removeItem('crm_user_name')
  currentEmployeeName.value = null
  router.push('/login')
}

window.addEventListener('storage', () => {
  currentEmployeeName.value = localStorage.getItem('crm_user_name')
})
</script>

<template>
  <nav class="navbar navbar-expand-lg navbar-dark bg-dark mb-4">
    <div class="container-fluid">
      <a class="navbar-brand" href="#">Mini CRM</a>
      <button class="navbar-toggler" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav">
        <span class="navbar-toggler-icon"></span>
      </button>
      <div class="collapse navbar-collapse" id="navbarNav">
        <ul class="navbar-nav me-auto">
          <li class="nav-item">
            <RouterLink class="nav-link" to="/employees" active-class="active">Сотрудники</RouterLink>
          </li>
          <li class="nav-item">
            <RouterLink class="nav-link" to="/report" active-class="active">Отчет</RouterLink>
          </li>
        </ul>
        <div class="d-flex text-white align-items-center" v-if="currentEmployeeName">
          <span class="me-3">Привет, {{ currentEmployeeName }}</span>
          <button class="btn btn-outline-light btn-sm" @click="logout">Выйти</button>
        </div>
      </div>
    </div>
  </nav>

  <div class="container">
    <RouterView />
  </div>
</template>

<style>
body {
  background-color: #f8f9fa;
  font-family: 'Inter', sans-serif;
}
.navbar {
  box-shadow: 0 4px 6px rgba(0,0,0,0.1);
}
</style>
