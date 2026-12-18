export interface User {
  username: string
  displayName: string
}

export interface Product {
  id: string
  name: string
  price: number
  stock: number
  maxPerOrder: number
}

export interface OrderSummary {
  productId: string
  productName: string
  quantity: number
  unitPrice: number
  total: number
}

export interface ValidateOrderResponse {
  valid: boolean
  errors: string[]
  summary: OrderSummary | null
  checkoutId: string | null
  expiresAt: string | null
}

export interface Order {
  orderId: string
  productId: string
  productName: string
  quantity: number
  unitPrice: number
  total: number
  createdAt: string
}
