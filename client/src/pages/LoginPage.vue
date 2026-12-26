<script setup lang="ts">
import { computed, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { api, errorMessage } from '../api'
import AuthCard from '../components/AuthCard.vue'
import BaseButton from '../components/BaseButton.vue'
import BaseInput from '../components/BaseInput.vue'

const route = useRoute()
const router = useRouter()

const email = ref('')
const password = ref('')
const error = ref('')
const loading = ref(false)

const notice = computed(() => {
  if (route.query.registered) return 'Регистрация прошла успешно. Проверьте почту, чтобы подтвердить e-mail.'
  if (route.query.confirmed) return 'E-mail подтверждён. Можно войти.'
  if (route.query.confirmError) return 'Ссылка подтверждения недействительна.'
  if (route.query.reason === 'session') return 'Сессия завершена. Войдите снова.'
  return ''
})

async function submit() {
  error.value = ''
  loading.value = true
  try {
    await api.post('/auth/login', { email: email.value, password: password.value })
    await router.push('/users')
  } catch (e) {
    error.value = errorMessage(e)
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <AuthCard title="Вход">
    <p v-if="notice && !error" class="mb-4 rounded-md bg-green-50 px-3 py-2 text-sm text-green-800">
      {{ notice }}
    </p>
    <p v-if="error" class="mb-4 rounded-md bg-red-50 px-3 py-2 text-sm text-red-800">{{ error }}</p>

    <form class="space-y-4" @submit.prevent="submit">
      <BaseInput v-model="email" label="E-mail" type="email" autocomplete="email" required />
      <BaseInput v-model="password" label="Пароль" type="password" autocomplete="current-password" required />
      <BaseButton type="submit" class="w-full" :disabled="loading">Войти</BaseButton>
    </form>

    <p class="mt-4 text-sm text-gray-600">
      Нет аккаунта?
      <RouterLink to="/register" class="text-blue-600 hover:underline focus:underline focus:outline-none">
        Зарегистрироваться
      </RouterLink>
    </p>
  </AuthCard>
</template>
