import axios from 'axios'
import { endRequest, startRequest } from './loading'
import router from './router'

export const api = axios.create({ baseURL: '/api' })

// Считаем активные запросы для общего индикатора загрузки
api.interceptors.request.use((config) => {
  startRequest()
  return config
})

// На эти запросы 401 — обычный ответ, а не «сессия закончилась»
const NO_REDIRECT = ['/auth/login', '/auth/register', '/auth/me', '/auth/logout']

api.interceptors.response.use(
  (response) => {
    endRequest()
    return response
  },
  (error) => {
    endRequest()
    const url = error.config?.url ?? ''
    if (error.response?.status === 401 && !NO_REDIRECT.includes(url)) {
      router.push({ path: '/login', query: { reason: 'session' } })
    }
    return Promise.reject(error)
  },
)

export function errorMessage(e: unknown): string {
  if (axios.isAxiosError(e)) {
    const message = (e.response?.data as { message?: string } | undefined)?.message
    if (message) return message
    if (!e.response) return 'Сервер недоступен'
  }
  return 'Что-то пошло не так'
}
