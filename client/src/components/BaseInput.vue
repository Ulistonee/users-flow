<script setup lang="ts">
defineOptions({ inheritAttrs: false })
defineProps<{ label: string }>()
const model = defineModel<string>({ required: true })
</script>

<template>
  <label class="block">
    <span class="mb-1 block text-sm font-medium text-gray-700">{{ label }}</span>
    <input
      v-model="model"
      v-bind="$attrs"
      class="w-full rounded-md border border-gray-300 px-3 py-2 text-sm hover:border-gray-400 focus:border-blue-600 focus:outline-none focus:ring-2 focus:ring-blue-600/30 disabled:bg-gray-100"
    />
  </label>
</template>
