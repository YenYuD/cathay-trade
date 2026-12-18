export const formatMoney = (value: number) => `NT$ ${value.toLocaleString('zh-TW')}`

export const formatTime = (iso: string) => new Date(iso).toLocaleString('zh-TW', { hour12: false })

export const ticketName = (productName: string) => productName.split('｜').pop() ?? productName

export const formatDeadline = (iso: string) =>
  new Date(iso).toLocaleTimeString('zh-TW', { hour: '2-digit', minute: '2-digit', hour12: false })
