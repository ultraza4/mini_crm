<script setup lang="ts">
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import api from '../api'
import { useFetch } from '../composables/useFetch'

const route = useRoute()
const router = useRouter()
const employeeId = route.params.id
const tasks = ref<any[]>([])
const selectedTaskId = ref<number | null>(null)
const selectedTaskDetails = ref<any>(null)

const showTaskModal = ref(false)
const showDetailsModal = ref(false)
const isEdit = ref(false)

const currentTask = ref({ id: 0, employeeId: Number(employeeId), title: '', description: '', dueDate: '', progressPercentage: 0 })
const newComment = ref('')

const { loading, execute } = useFetch()
const { loading: commentLoading, execute: executeComment } = useFetch()
const { loading: uploadLoading, execute: executeUpload } = useFetch()

const fetchTasks = async () => {
  await execute(async () => {
    const res = await api.get('/tasks', { params: { employeeId } })
    tasks.value = res.data
  })
}

onMounted(() => {
  fetchTasks()
})

const goBack = () => router.push('/employees')

const selectRow = (id: number) => {
  if (selectedTaskId.value === id) selectedTaskId.value = null
  else selectedTaskId.value = id
}

const openAddTask = () => {
  isEdit.value = false
  currentTask.value = { id: 0, employeeId: Number(employeeId), title: '', description: '', dueDate: '', progressPercentage: 0 }
  showTaskModal.value = true
}

const openEditTask = async () => {
  if (!selectedTaskId.value) return
  await execute(async () => {
    const res = await api.get(`/tasks/${selectedTaskId.value}`)
    const t = res.data
    isEdit.value = true
    currentTask.value = {
      ...t,
      dueDate: new Date(t.dueDate).toISOString().substring(0, 16)
    }
    showTaskModal.value = true
  })
}

const saveTask = async () => {
  await execute(async () => {
    const payload = { ...currentTask.value }
    if (isEdit.value) {
      await api.put(`/tasks/${payload.id}`, payload)
    } else {
      await api.post('/tasks', payload)
    }
    showTaskModal.value = false
    await fetchTasks()
  })
}

const deleteTask = async () => {
  if (!selectedTaskId.value) return
  if (confirm('Вы уверены, что хотите удалить задачу?')) {
    await execute(async () => {
      await api.delete(`/tasks/${selectedTaskId.value}`)
      selectedTaskId.value = null
      await fetchTasks()
    })
  }
}

const openDetailsModal = async (id: number) => {
  await execute(async () => {
    const res = await api.get(`/tasks/${id}`)
    selectedTaskDetails.value = res.data
    showDetailsModal.value = true
  })
}

const addComment = async () => {
  if (!newComment.value || !selectedTaskDetails.value) return
  await executeComment(async () => {
    await api.post(`/tasks/${selectedTaskDetails.value.id}/comments`, { text: newComment.value })
    newComment.value = ''
    const res = await api.get(`/tasks/${selectedTaskDetails.value.id}`)
    selectedTaskDetails.value = res.data
  })
}

const uploadFile = async (event: any) => {
  if (!selectedTaskDetails.value) return
  const file = event.target.files[0]
  if (!file) return

  const formData = new FormData()
  formData.append('file', file)

  await executeUpload(async () => {
    await api.post(`/tasks/${selectedTaskDetails.value.id}/files`, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    })
    const res = await api.get(`/tasks/${selectedTaskDetails.value.id}`)
    selectedTaskDetails.value = res.data
  })
}
</script>

<template>
  <div>
    <button class="btn btn-outline-secondary mb-3" @click="goBack">← Назад к списку сотрудников</button>
    <h3 class="mb-4">Задачи сотрудника</h3>

    <div class="d-flex gap-2 mb-3">
      <button class="btn btn-success" @click="openAddTask" :disabled="loading">Добавить</button>
      <button class="btn btn-warning" :disabled="!selectedTaskId || loading" @click="openEditTask">
        <span v-if="loading" class="spinner-border spinner-border-sm me-1"></span>
        Редактировать
      </button>
      <button class="btn btn-danger" :disabled="!selectedTaskId || loading" @click="deleteTask">Удалить</button>
      <button class="btn btn-info text-white" :disabled="!selectedTaskId || loading" @click="openDetailsModal(selectedTaskId!)">Файлы/Комментарии</button>
    </div>

    <div class="table-responsive rounded shadow-sm bg-white">
      <table class="table table-hover mb-0">
        <thead class="table-light">
          <tr>
            <th>ID</th>
            <th>Название</th>
            <th>Описание</th>
            <th>Создана</th>
            <th>Срок</th>
            <th>Статус (%)</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="t in tasks" :key="t.id"
              @click="selectRow(t.id)"
              :class="{'table-active': selectedTaskId === t.id}"
              style="cursor: pointer;">
            <td>{{ t.id }}</td>
            <td>{{ t.title }}</td>
            <td class="text-truncate" style="max-width: 200px;">{{ t.description }}</td>
            <td>{{ new Date(t.createDate).toLocaleDateString() }}</td>
            <td>{{ new Date(t.dueDate).toLocaleDateString() }}</td>
            <td>
              <div class="progress" style="height: 20px;">
                <div class="progress-bar" role="progressbar" :style="{width: t.progressPercentage + '%'}" :aria-valuenow="t.progressPercentage" aria-valuemin="0" aria-valuemax="100">{{ t.progressPercentage }}%</div>
              </div>
            </td>
          </tr>
          <tr v-if="tasks.length === 0">
            <td colspan="6" class="text-center text-muted py-4">Нет задач</td>
          </tr>
        </tbody>
      </table>
    </div>

    <!-- Task Edit/Add Modal -->
    <div v-if="showTaskModal" class="modal d-block" style="background: rgba(0,0,0,0.5);" tabindex="-1">
      <div class="modal-dialog modal-dialog-centered">
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title">{{ isEdit ? 'Редактировать задачу' : 'Новая задача' }}</h5>
            <button type="button" class="btn-close" @click="showTaskModal = false"></button>
          </div>
          <div class="modal-body">
            <form @submit.prevent="saveTask">
              <div class="mb-3">
                <label>Название</label>
                <input type="text" class="form-control" v-model="currentTask.title" required>
              </div>
              <div class="mb-3">
                <label>Описание</label>
                <textarea class="form-control" v-model="currentTask.description" rows="3" required></textarea>
              </div>
              <div class="mb-3">
                <label>Срок выполнения</label>
                <input type="datetime-local" class="form-control" v-model="currentTask.dueDate" required>
              </div>
              <div class="mb-4">
                <label>Процент выполнения (0-100)</label>
                <input type="number" class="form-control" v-model="currentTask.progressPercentage" min="0" max="100" required>
              </div>
              <div class="d-flex justify-content-end gap-2">
                <button type="button" class="btn btn-secondary" @click="showTaskModal = false" :disabled="loading">Отмена</button>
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

    <!-- Details/Comments/Files Modal -->
    <div v-if="showDetailsModal && selectedTaskDetails" class="modal d-block" style="background: rgba(0,0,0,0.5);" tabindex="-1">
      <div class="modal-dialog modal-lg modal-dialog-centered modal-dialog-scrollable">
        <div class="modal-content">
          <div class="modal-header bg-light">
            <h5 class="modal-title">Детали задачи #{{ selectedTaskDetails.id }} ({{ selectedTaskDetails.title }})</h5>
            <button type="button" class="btn-close" @click="showDetailsModal = false"></button>
          </div>
          <div class="modal-body">
            <h6>Описание</h6>
            <p>{{ selectedTaskDetails.description }}</p>

            <hr>

            <h6>Файлы ({{ selectedTaskDetails.attachments?.length || 0 }})</h6>
            <ul class="list-group mb-3">
              <li class="list-group-item d-flex justify-content-between align-items-center" v-for="file in selectedTaskDetails.attachments" :key="file.id">
                <a :href="'http://localhost:5230' + file.filePath" target="_blank" class="text-decoration-none">{{ file.fileName }}</a>
              </li>
            </ul>
            <div class="mb-4">
              <label class="form-label font-weight-bold">Прикрепить файл</label>
              <input type="file" class="form-control" @change="uploadFile" :disabled="uploadLoading">
              <div v-if="uploadLoading" class="mt-1 text-muted small">
                <span class="spinner-border spinner-border-sm me-1"></span>Загрузка...
              </div>
            </div>

            <hr>

            <h6>Комментарии ({{ selectedTaskDetails.comments?.length || 0 }})</h6>
            <div class="mb-3" style="max-height: 200px; overflow-y: auto;">
              <div class="card mb-2 shadow-sm border-0 bg-light" v-for="c in selectedTaskDetails.comments" :key="c.id">
                <div class="card-body p-2">
                   <p class="mb-1">{{ c.text }}</p>
                   <small class="text-muted">{{ new Date(c.createDate).toLocaleString() }}</small>
                </div>
              </div>
            </div>

            <div class="input-group">
              <input type="text" class="form-control" placeholder="Новый комментарий" v-model="newComment" @keyup.enter="addComment" :disabled="commentLoading">
              <button class="btn btn-primary" @click="addComment" :disabled="commentLoading">
                <span v-if="commentLoading" class="spinner-border spinner-border-sm me-1"></span>
                Отправить
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>

  </div>
</template>
