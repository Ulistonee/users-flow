<script setup lang="ts">
import BaseButton from './BaseButton.vue'

defineProps<{
  label: string
  variant?: 'secondary' | 'danger'
  disabled?: boolean
}>()
defineEmits<{ click: [] }>()
</script>

<template>
  <span v-tooltip="label" class="inline-flex" :class="{ 'cursor-not-allowed': disabled }">
    <BaseButton
      :variant="variant ?? 'secondary'"
      icon
      :aria-label="label"
      :disabled="disabled"
      class="disabled:pointer-events-none"
      @click="$emit('click')"
    >
      <slot />
    </BaseButton>
  </span>
</template>
