<script setup lang="ts">
import { LogOut } from 'lucide-vue-next'
import { useRouter } from 'vue-router'
import { currentUser, logout } from '../auth'
import BaseButton from './BaseButton.vue'

const router = useRouter()

async function onLogout() {
  await logout()
  await router.push('/login')
}
</script>

<template>
  <header class="flex items-center justify-between gap-4 border-b border-gray-200 px-4 py-3 sm:px-6">
    <span class="font-semibold text-gray-900">Users</span>
    <div class="flex min-w-0 items-center gap-3">
      <span class="truncate text-sm text-gray-700">{{ currentUser?.name }}</span>
      <BaseButton variant="secondary" @click="onLogout">
        <LogOut class="size-4" />
        Logout
      </BaseButton>
    </div>
  </header>
</template>
