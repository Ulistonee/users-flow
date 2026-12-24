import { ref } from 'vue'
import { api } from './api'

export type CurrentUser = { id: string; name: string; email: string }

export const currentUser = ref<CurrentUser | null>(null)

export async function loadCurrentUser() {
  try {
    const { data } = await api.get<CurrentUser>('/auth/me')
    currentUser.value = data
  } catch {
    currentUser.value = null
  }
  return currentUser.value
}

export async function logout() {
  try {
    await api.post('/auth/logout')
  } catch {
    // уже не вошёл — ничего страшного
  }
  currentUser.value = null
}
