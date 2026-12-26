import { computed, ref } from 'vue'

const pending = ref(0)

export const isLoading = computed(() => pending.value > 0)

export function startRequest() {
  pending.value++
}

export function endRequest() {
  pending.value = Math.max(0, pending.value - 1)
}
