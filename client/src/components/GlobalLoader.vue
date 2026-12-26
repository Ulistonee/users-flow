<script setup lang="ts">
import { onUnmounted, ref, watch } from 'vue'
import { isLoading } from '../loading'

const visible = ref(false)
let timer: ReturnType<typeof setTimeout> | undefined

watch(isLoading, (loading) => {
  clearTimeout(timer)
  if (loading) {
    timer = setTimeout(() => (visible.value = true), 200)
  } else {
    visible.value = false
  }
  document.documentElement.classList.toggle('cursor-progress', loading)
})

onUnmounted(() => clearTimeout(timer))
</script>

<template>
  <div v-if="visible" class="pointer-events-none fixed inset-x-0 top-0 z-50" role="status" aria-live="polite">
    <div class="h-1 bg-blue-600" />
    <div class="flex justify-center">
      <span class="mt-2 rounded-md border border-blue-200 bg-white px-3 py-1 text-sm text-blue-700 shadow-sm">
        Загрузка…
      </span>
    </div>
  </div>
</template>
