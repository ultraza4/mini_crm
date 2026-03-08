<script setup lang="ts">
import { ref, onMounted } from 'vue'
import api from '../api'

const tasks = ref<any[]>([])

const fetchReport = async () => {
  try {
    const res = await api.get('/tasks/reports/overdue')
    tasks.value = res.data
  } catch(e) { console.error(e) }
}

onMounted(() => {
  fetchReport()
})

const printReport = () => {
  window.print()
}
</script>

<template>
  <div class="printable">
    <div class="d-flex justify-content-between align-items-center mb-4">
      <h3>Отчет: Просроченные задачи</h3>
      <button class="btn btn-outline-primary d-print-none" @click="printReport">
        🖨️ Печать
      </button>
    </div>

    <div class="table-responsive bg-white shadow-sm rounded">
      <table class="table table-bordered table-striped mb-0">
        <thead class="table-dark">
          <tr>
            <th>ID</th>
            <th>Сотрудник</th>
            <th>Название задачи</th>
            <th>Срок</th>
            <th>Выполнение (%)</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="t in tasks" :key="t.id">
            <td>{{ t.id }}</td>
            <td>{{ t.employee?.fullName || 'Неизвестно' }}</td>
            <td>{{ t.title }}</td>
            <td class="text-danger fw-bold">{{ new Date(t.dueDate).toLocaleDateString() }}</td>
            <td>{{ t.progressPercentage }}%</td>
          </tr>
          <tr v-if="tasks.length === 0">
            <td colspan="5" class="text-center text-muted py-4">Нет просроченных задач</td>
          </tr>
        </tbody>
      </table>
    </div>
  </div>
</template>

<style>
@media print {
  .printable {
    background: white;
    padding: 0;
  }
  .d-print-none {
    display: none !important;
  }
  .table {
    width: 100%;
    border-collapse: collapse;
  }
  .table th, .table td {
    border: 1px solid #ddd;
    padding: 8px;
  }
  .table-dark th {
    background-color: #333 !important;
    color: white !important;
  }
}
</style>
