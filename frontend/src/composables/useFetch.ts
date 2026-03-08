import { ref } from 'vue'

export function useFetch() {
  const loading = ref(false)

  const execute = async <T>(fn: () => Promise<T>): Promise<T> => {
    loading.value = true
    try {
      return await fn()
    } finally {
      loading.value = false
    }
  }

  return { loading, execute }
}
