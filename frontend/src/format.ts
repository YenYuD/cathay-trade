export const formatMoney = (value: number) => `NT$ ${value.toLocaleString('zh-TW')}`

export const formatTime = (iso: string) => new Date(iso).toLocaleString('zh-TW', { hour12: false })
