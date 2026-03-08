<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import api from '../api'
import { useFetch } from '../composables/useFetch'

const router = useRouter()
const employees = ref<any[]>([])
const searchQuery = ref('')
const selectedEmployeeId = ref<number | null>(null)

const showModal = ref(false)
const isEdit = ref(false)
const currentEmployee = ref({ id: 0, fullName: '', position: '', passwordHash: '' })

const { loading, execute } = useFetch()

const fetchEmployees = async () => {
  await execute(async () => {
    const res = await api.get('/employees', { params: { search: searchQuery.value } })
    employees.value = res.data
  })
}

onMounted(() => {
  fetchEmployees()
})

const selectRow = (id: number) => {
  if (selectedEmployeeId.value === id) selectedEmployeeId.value = null
  else selectedEmployeeId.value = id
}

const openAddModal = () => {
  isEdit.value = false
  currentEmployee.value = { id: 0, fullName: '', position: '', passwordHash: '' }
  showModal.value = true
}

const openEditModal = () => {
  if (!selectedEmployeeId.value) return
  const emp = employees.value.find(e => e.id === selectedEmployeeId.value)
  if (emp) {
    isEdit.value = true
    currentEmployee.value = { ...emp, passwordHash: '' }
    showModal.value = true
  }
}

const saveEmployee = async () => {
  await execute(async () => {
    if (isEdit.value) {
      await api.put(`/employees/${currentEmployee.value.id}`, currentEmployee.value)
    } else {
      await api.post('/employees', currentEmployee.value)
    }
    showModal.value = false
    await fetchEmployees()
  })
}

const deleteEmployee = async () => {
  if (!selectedEmployeeId.value) return
  if (confirm('Вы уверены, что хотите удалить сотрудника?')) {
    await execute(async () => {
      await api.delete(`/employees/${selectedEmployeeId.value}`)
      selectedEmployeeId.value = null
      await fetchEmployees()
    })
  }
}

const goToTasks = () => {
  if (selectedEmployeeId.value) {
    router.push(`/employees/${selectedEmployeeId.value}/tasks`)
  }
}

const goToReport = () => {
  router.push('/report')
}
</script>

<template>
  <div>
    <h2 class="mb-4">Сотрудники</h2>

    <div class="d-flex justify-content-between mb-3">
      <div class="d-flex gap-2">
        <button class="btn btn-success" @click="openAddModal" :disabled="loading">Добавить</button>
        <button class="btn btn-warning" :disabled="!selectedEmployeeId || loading" @click="openEditModal">Редактировать</button>
        <button class="btn btn-danger" :disabled="!selectedEmployeeId || loading" @click="deleteEmployee">
          <span v-if="loading" class="spinner-border spinner-border-sm me-1"></span>
          Удалить
        </button>
        <button class="btn btn-primary" :disabled="!selectedEmployeeId || loading" @click="goToTasks">Задачи</button>
      </div>
      <div class="d-flex gap-2">
         <input type="text" class="form-control" placeholder="Поиск по ФИО" v-model="searchQuery" @input="fetchEmployees" />
         <button class="btn btn-secondary text-nowrap" @click="goToReport">Отчет</button>
      </div>
    </div>

    <div class="table-responsive rounded shadow-sm bg-white">
      <table class="table table-hover mb-0">
        <thead class="table-light">
          <tr>
            <th>ID</th>
            <th>ФИО</th>
            <th>Должность</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="emp in employees" :key="emp.id"
              @click="selectRow(emp.id)"
              :class="{'table-active': selectedEmployeeId === emp.id}"
              style="cursor: pointer;">
            <td>{{ emp.id }}</td>
            <td>{{ emp.fullName }}</td>
            <td>{{ emp.position }}</td>
          </tr>
          <tr v-if="employees.length === 0">
            <td colspan="3" class="text-center text-muted py-4">Нет данных</td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Employee Modal -->
    <div v-if="showModal" class="modal d-block" style="background: rgba(0,0,0,0.5);" tabindex="-1">
      <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title">{{ isEdit ? 'Редактировать сотрудника' : 'Новый сотрудник' }}</h5>
            <button type="button" class="btn-close" @click="showModal = false"></button>
          </div>
          <div class="modal-body">
            <form @submit.prevent="saveEmployee">
              <div class="mb-3">
                <label>ФИО</label>
                <input type="text" class="form-control" v-model="currentEmployee.fullName" required>
              </div>
              <div class="mb-3">
                <label>Должность</label>
                <input type="text" class="form-control" v-model="currentEmployee.position" required>
              </div>
              <div class="mb-3">
                <label>Пароль {{ isEdit ? '(Оставьте пустым для сохранения текущего)' : '' }}</label>
                <input type="password" class="form-control" v-model="currentEmployee.passwordHash" :required="!isEdit">
              </div>
              <div class="d-flex justify-content-end gap-2">
                <button type="button" class="btn btn-secondary" @click="showModal = false" :disabled="loading">Отмена</button>
                <button type="submit" class="btn btn-primary" :disabled="loading">
                  <span v-if="loading" class="spinner-border spinner-border-sm me-2"></span>
                  Сохранить
                </button>
              </div>
            </form>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>
