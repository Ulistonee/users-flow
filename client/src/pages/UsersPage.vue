<script setup lang="ts">
import { ArrowDown, ArrowUp, Lock, LockOpen, Trash2, UserX } from 'lucide-vue-next'
import { computed, onMounted, ref } from 'vue'
import { api, errorMessage } from '../api'
import AppHeader from '../components/AppHeader.vue'
import BaseButton from '../components/BaseButton.vue'
import IconButton from '../components/IconButton.vue'
import { exactTime, timeAgo } from '../time'

type Status = 'Active' | 'Unverified' | 'Blocked'
type UserRow = { id: string; name: string; email: string; status: Status; lastLoginAt: string | null }

const users = ref<UserRow[]>([])
const selected = ref<string[]>([])
const busy = ref(false)
const loaded = ref(false)
const message = ref('')
const error = ref('')

const allSelected = computed(() => users.value.length > 0 && selected.value.length === users.value.length)
const someSelected = computed(() => selected.value.length > 0 && !allSelected.value)
const nothingSelected = computed(() => selected.value.length === 0)

const sortDir = ref<'desc' | 'asc'>('desc')

const sortedUsers = computed(() => {
  const sign = sortDir.value === 'desc' ? -1 : 1
  return [...users.value].sort((a, b) => {
    if (!a.lastLoginAt) return b.lastLoginAt ? 1 : 0
    if (!b.lastLoginAt) return -1
    return sign * (Date.parse(a.lastLoginAt) - Date.parse(b.lastLoginAt))
  })
})

function toggleSort() {
  sortDir.value = sortDir.value === 'desc' ? 'asc' : 'desc'
}

const statusClass: Record<Status, string> = {
  Active: 'bg-green-50 text-green-800',
  Unverified: 'bg-yellow-50 text-yellow-800',
  Blocked: 'bg-red-50 text-red-800',
}

async function load() {
  try {
    const { data } = await api.get<UserRow[]>('/users')
    users.value = data
    selected.value = selected.value.filter((id) => data.some((u) => u.id === id))
  } catch (e) {
    error.value = errorMessage(e)
  } finally {
    loaded.value = true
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
      <IconButton label="Разблокировать" :disabled="nothingSelected || busy" @click="run('unblock')">
        <LockOpen class="size-4" />
      </IconButton>
      <IconButton label="Удалить" variant="danger" :disabled="nothingSelected || busy" @click="run('delete')">
        <Trash2 class="size-4" />
      </IconButton>
      <IconButton label="Удалить неподтверждённых" variant="danger" :disabled="busy" @click="run('delete-unverified')">
        <UserX class="size-4" />
      </IconButton>
    </div>

    <p v-if="message" class="mb-4 rounded-md bg-green-50 px-3 py-2 text-sm text-green-800">{{ message }}</p>
    <p v-if="error" class="mb-4 rounded-md bg-red-50 px-3 py-2 text-sm text-red-800">{{ error }}</p>

    <div class="overflow-x-auto rounded-lg border border-gray-200">
      <table class="w-full text-left text-sm">
        <thead class="border-b border-gray-200 text-gray-600">
          <tr>
            <th class="w-10 py-3 pr-2 pl-3 sm:px-4">
              <input
                type="checkbox"
                class="size-4 cursor-pointer accent-blue-600 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-blue-600"
                aria-label="Выбрать всех"
                :checked="allSelected"
                :indeterminate="someSelected"
                :disabled="users.length === 0"
                @change="toggleAll"
              />
            </th>
            <th class="px-2 py-3 font-medium sm:px-4">Имя</th>
            <th class="hidden px-4 py-3 font-medium sm:table-cell">E-mail</th>
            <th class="hidden px-4 py-3 font-medium sm:table-cell">Статус</th>
            <th class="py-3 pr-3 pl-2 font-medium sm:px-4" :aria-sort="sortDir === 'desc' ? 'descending' : 'ascending'">
              <button
                type="button"
                class="inline-flex items-center gap-1 rounded hover:text-gray-900 focus:outline-none focus-visible:ring-2 focus-visible:ring-blue-600"
                @click="toggleSort"
              >
                Последний вход
                <ArrowDown v-if="sortDir === 'desc'" class="size-4" />
                <ArrowUp v-else class="size-4" />
              </button>
            </th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="u in sortedUsers" :key="u.id" class="border-b border-gray-100 last:border-0">
            <td class="py-3 pr-2 pl-3 align-top sm:px-4 sm:align-middle">
              <input
                v-model="selected"
                type="checkbox"
                class="size-4 cursor-pointer accent-blue-600 focus-visible:outline-2 focus-visible:outline-offset-2 focus-visible:outline-blue-600"
                :value="u.id"
                :aria-label="`Выбрать ${u.name}`"
              />
            </td>
            <td class="px-2 py-3 text-gray-900 sm:whitespace-nowrap sm:px-4">
              {{ u.name }}
              <!-- На узком экране e-mail и статус показываем под именем -->
              <div class="mt-0.5 break-all text-xs text-gray-500 sm:hidden">{{ u.email }}</div>
              <span :class="statusClass[u.status]" class="mt-1 inline-block rounded px-2 py-0.5 text-xs font-medium sm:hidden">
                {{ u.status }}
              </span>
            </td>
            <td class="hidden whitespace-nowrap px-4 py-3 text-gray-700 sm:table-cell">{{ u.email }}</td>
            <td class="hidden px-4 py-3 sm:table-cell">
              <span :class="statusClass[u.status]" class="rounded px-2 py-0.5 text-xs font-medium">
                {{ u.status }}
              </span>
            </td>
            <td class="whitespace-nowrap py-3 pr-3 pl-2 align-top text-gray-700 sm:px-4 sm:align-middle">
              <span v-if="u.lastLoginAt" v-tooltip="exactTime(u.lastLoginAt)" class="cursor-default border-b border-dotted border-gray-400">{{ timeAgo(u.lastLoginAt) }}</span>
              <span v-else class="text-gray-400">—</span>
            </td>
          </tr>
          <tr v-if="users.length === 0">
            <td colspan="5" class="px-4 py-6 text-gray-500">{{ loaded ? 'Пользователей нет' : 'Загрузка…' }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  </main>
</template>
