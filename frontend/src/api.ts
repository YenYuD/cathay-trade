import type { Order, Product, User, ValidateOrderResponse } from './types'

export class ApiError extends Error {
  status: number
  code?: string

  constructor(status: number, message: string, code?: string) {
    super(message)
    this.status = status
    this.code = code
  }
}

export async function request<T>(path: string, init?: RequestInit): Promise<T> {
  const res = await fetch(path, {
    ...init,
    credentials: 'same-origin',
    headers: { 'Content-Type': 'application/json', ...init?.headers },
  })

  if (!res.ok) {
    const problem = await res.json().catch(() => null)
    throw new ApiError(res.status, problem?.title ?? `請求失敗（${res.status}）`, problem?.code)
  }

  if (res.status === 204) {
    return undefined as T
  }
  return res.json() as Promise<T>
}

function post<T>(path: string, body?: unknown) {
  return request<T>(path, { method: 'POST', body: body === undefined ? undefined : JSON.stringify(body) })
}

export const api = {
  login: (username: string, password: string) => post<User>('/api/auth/login', { username, password }),
  logout: () => post<void>('/api/auth/logout'),
  me: () => request<User>('/api/auth/me'),
  products: () => request<Product[]>('/api/products'),
  validate: (productId: string, quantity: number) =>
    post<ValidateOrderResponse>('/api/orders/validate', { productId, quantity }),
  placeOrder: (checkoutId: string) => post<Order>('/api/orders', { checkoutId }),
}
