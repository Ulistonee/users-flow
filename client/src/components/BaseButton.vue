<script setup lang="ts">
withDefaults(
  defineProps<{
    variant?: 'primary' | 'secondary' | 'danger'
    type?: 'button' | 'submit'
    icon?: boolean
  }>(),
  { variant: 'primary', type: 'button', icon: false },
)

const variants = {
  primary: 'border border-blue-600 bg-blue-600 text-white hover:bg-blue-700',
  secondary: 'border border-gray-300 bg-white text-gray-800 hover:bg-gray-100',
  danger: 'border border-gray-300 bg-white text-red-600 hover:bg-red-50',
}
</script>

<template>
  <button
    :type="type"
    :class="[variants[variant], icon ? 'p-2' : 'px-4 py-2']"
    class="inline-flex items-center justify-center gap-2 rounded-md text-sm font-medium focus:outline-none focus-visible:ring-2 focus-visible:ring-blue-600 focus-visible:ring-offset-2 disabled:cursor-not-allowed disabled:opacity-50"
  >
    <slot />
  </button>
</template>
