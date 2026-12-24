<script setup lang="ts">
defineProps<{ title: string }>()
</script>

<template>
  <main class="flex min-h-screen items-center justify-center px-4">
    <div class="w-full max-w-sm rounded-lg border border-gray-200 p-6">
      <h1 class="mb-6 text-xl font-semibold text-gray-900">{{ title }}</h1>
      <slot />
    </div>
  </main>
</template>
