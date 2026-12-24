<script setup lang="ts">
import { useRouter } from 'vue-router'
import { currentUser, logout } from '../auth'
import BaseButton from '../components/BaseButton.vue'

const router = useRouter()

async function onLogout() {
  await logout()
  await router.push('/login')
}
</script>

<template>
  <main class="p-6">
    <p class="mb-4 text-gray-800">
      Вы вошли как <b>{{ currentUser?.name }}</b> ({{ currentUser?.email }})
    </p>
    <BaseButton variant="secondary" @click="onLogout">Logout</BaseButton>
    <!-- Таблица пользователей и тулбар — шаг 7 -->
  </main>
</template>
