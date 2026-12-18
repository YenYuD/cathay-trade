import type { Order, Product, ValidateOrderResponse } from '../../types'

export type TradeView =
  | { step: 'select' }
  | { step: 'confirm'; validation: ValidateOrderResponse }
  | { step: 'result'; order: Order }

export interface TradeState {
  view: TradeView
  products: Product[]
  productId: string
  quantity: string
  errors: string[]
  notice: string
  submitting: boolean
}

export type TradeAction =
  | { type: 'productsLoaded'; products: Product[] }
  | { type: 'productSelected'; productId: string }
  | { type: 'quantityChanged'; quantity: string }
  | { type: 'submitStarted' }
  | { type: 'submitFinished' }
  | { type: 'validated'; result: ValidateOrderResponse }
  | { type: 'placed'; order: Order }
  | { type: 'failed'; message: string; backToSelect?: boolean }
  | { type: 'back' }
  | { type: 'again' }

export const initialTradeState: TradeState = {
  view: { step: 'select' },
  products: [],
  productId: '',
  quantity: '1',
  errors: [],
  notice: '',
  submitting: false,
}

export function tradeReducer(state: TradeState, action: TradeAction): TradeState {
  switch (action.type) {
    case 'productsLoaded': {
      const stillAvailable = action.products.some(p => p.id === state.productId && p.stock > 0)
      return { ...state, products: action.products, productId: stillAvailable ? state.productId : '' }
    }
    case 'productSelected':
      return { ...state, productId: action.productId }
    case 'quantityChanged':
      return { ...state, quantity: action.quantity }
    case 'submitStarted':
      return { ...state, submitting: true, notice: '', errors: [] }
    case 'submitFinished':
      return { ...state, submitting: false }
    case 'validated':
      return action.result.valid
        ? { ...state, view: { step: 'confirm', validation: action.result } }
        : { ...state, errors: action.result.errors }
    case 'placed':
      return { ...state, view: { step: 'result', order: action.order } }
    case 'failed':
      return { ...state, notice: action.message, view: action.backToSelect ? { step: 'select' } : state.view }
    case 'back':
      return { ...state, view: { step: 'select' } }
    case 'again':
      return { ...state, notice: '', view: { step: 'select' } }
  }
}
