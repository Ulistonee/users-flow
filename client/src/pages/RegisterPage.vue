<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { api, errorMessage } from '../api'
import AuthCard from '../components/AuthCard.vue'
import BaseButton from '../components/BaseButton.vue'
import BaseInput from '../components/BaseInput.vue'

const router = useRouter()

const name = ref('')
const email = ref('')
const password = ref('')
const error = ref('')
const loading = ref(false)

async function submit() {
  error.value = ''
  loading.value = true
  try {
    await api.post('/auth/register', { name: name.value, email: email.value, password: password.value })
    await router.push({ path: '/login', query: { registered: '1' } })
  } catch (e) {
    error.value = errorMessage(e)
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <AuthCard title="Регистрация">
    <p v-if="error" class="mb-4 rounded-md bg-red-50 px-3 py-2 text-sm text-red-800">{{ error }}</p>

    <form class="space-y-4" @submit.prevent="submit">
      <BaseInput v-model="name" label="Имя" autocomplete="name" required />
      <BaseInput v-model="email" label="E-mail" type="email" autocomplete="email" required />
      <BaseInput v-model="password" label="Пароль" type="password" autocomplete="new-password" required />
      <BaseButton type="submit" class="w-full" :disabled="loading">Зарегистрироваться</BaseButton>
    </form>

    <p class="mt-4 text-sm text-gray-600">
      Уже есть аккаунт?
      <RouterLink to="/login" class="text-blue-600 hover:underline focus:underline focus:outline-none">Войти</RouterLink>
    </p>
  </AuthCard>
</template>
