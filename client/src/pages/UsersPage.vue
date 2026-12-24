<script setup lang="ts">
import { Lock, LockOpen, Trash2, UserX } from 'lucide-vue-next'
import { computed, onMounted, ref } from 'vue'
import { api, errorMessage } from '../api'
import AppHeader from '../components/AppHeader.vue'
import BaseButton from '../components/BaseButton.vue'
import { exactTime, timeAgo } from '../time'

type Status = 'Active' | 'Unverified' | 'Blocked'
type UserRow = { id: string; name: string; email: string; status: Status; lastLoginAt: string | null }

const users = ref<UserRow[]>([])
const selected = ref<string[]>([])
const busy = ref(false)
const message = ref('')
const error = ref('')

const allSelected = computed(() => users.value.length > 0 && selected.value.length === users.value.length)
const someSelected = computed(() => selected.value.length > 0 && !allSelected.value)
const nothingSelected = computed(() => selected.value.length === 0)

const statusClass: Record<Status, string> = {
  Active: 'bg-green-50 text-green-800',
  Unverified: 'bg-yellow-50 text-yellow-800',
  Blocked: 'bg-red-50 text-red-800',
}

async function load() {
  try {
    const { data } = await api.get<UserRow[]>('/users')
    users.value = data
    // убираем из выбора тех, кого больше нет
    selected.value = selected.value.filter((id) => data.some((u) => u.id === id))
  } catch (e) {
    error.value = errorMessage(e)
  }
}

function toggleAll() {
  selected.value = allSelected.value ? [] : users.value.map((u) => u.id)
}

async function run(action: 'block' | 'unblock' | 'delete' | 'delete-unverified') {
  busy.value = true
  message.value = ''
  error.value = ''
  try {
    const body = action === 'delete-unverified' ? {} : { ids: selected.value }
    const { data } = await api.post<{ message: string }>(`/users/${action}`, body)
    message.value = data.message
    selected.value = []
  } catch (e) {
    error.value = errorMessage(e)
  } finally {
    busy.value = false
  }
  // если заблокировал или удалил себя, здесь придёт 401 и interceptor уведёт на /login
  await load()
}

onMounted(load)
</script>

<template>
  <AppHeader />

  <main class="px-4 py-4 sm:px-6">
    <div class="mb-4 flex flex-wrap items-center gap-2">
      <BaseButton variant="secondary" :disabled="nothingSelected || busy" @click="run('block')">
        <Lock class="size-4" />
        Block
      </BaseButton>
      <BaseButton
        variant="secondary"
        icon
        title="Разблокировать"
        aria-label="Разблокировать"
        :disabled="nothingSelected || busy"
        @click="run('unblock')"
      >
        <LockOpen class="size-4" />
      </BaseButton>
      <BaseButton
        variant="danger"
        icon
        title="Удалить"
        aria-label="Удалить"
        :disabled="nothingSelected || busy"
        @click="run('delete')"
      >
        <Trash2 class="size-4" />
      </BaseButton>
      <BaseButton
        variant="danger"
        icon
        title="Удалить неподтверждённых"
        aria-label="Удалить неподтверждённых"
        :disabled="busy"
        @click="run('delete-unverified')"
      >
        <UserX class="size-4" />
      </BaseButton>
    </div>

    <p v-if="message" class="mb-4 rounded-md bg-green-50 px-3 py-2 text-sm text-green-800">{{ message }}</p>
    <p v-if="error" class="mb-4 rounded-md bg-red-50 px-3 py-2 text-sm text-red-800">{{ error }}</p>

    <div class="overflow-x-auto rounded-lg border border-gray-200">
      <table class="w-full text-left text-sm">
        <thead class="border-b border-gray-200 text-gray-600">
          <tr>
            <th class="w-10 px-4 py-3">
              <input
                type="checkbox"
                class="size-4 cursor-pointer"
                aria-label="Выбрать всех"
                :checked="allSelected"
                :indeterminate="someSelected"
                :disabled="users.length === 0"
                @change="toggleAll"
              />
            </th>
            <th class="px-4 py-3 font-medium">Имя</th>
            <th class="px-4 py-3 font-medium">E-mail</th>
            <th class="px-4 py-3 font-medium">Статус</th>
            <th class="px-4 py-3 font-medium">Последний вход</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="u in users" :key="u.id" class="border-b border-gray-100 last:border-0">
            <td class="px-4 py-3">
              <input
                v-model="selected"
                type="checkbox"
                class="size-4 cursor-pointer"
                :value="u.id"
                :aria-label="`Выбрать ${u.name}`"
              />
            </td>
            <td class="whitespace-nowrap px-4 py-3 text-gray-900">{{ u.name }}</td>
            <td class="whitespace-nowrap px-4 py-3 text-gray-700">{{ u.email }}</td>
            <td class="px-4 py-3">
              <span :class="statusClass[u.status]" class="rounded px-2 py-0.5 text-xs font-medium">
                {{ u.status }}
              </span>
            </td>
            <td class="whitespace-nowrap px-4 py-3 text-gray-700">
              <span v-if="u.lastLoginAt" :title="exactTime(u.lastLoginAt)">{{ timeAgo(u.lastLoginAt) }}</span>
              <span v-else class="text-gray-400">—</span>
            </td>
          </tr>
          <tr v-if="users.length === 0">
            <td colspan="5" class="px-4 py-6 text-gray-500">Пользователей нет</td>
          </tr>
        </tbody>
      </table>
    </div>
  </main>
</template>
