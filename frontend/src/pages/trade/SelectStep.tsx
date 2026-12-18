import type { FormEvent } from 'react'
import { formatMoney, ticketName } from '../../format'
import type { Product } from '../../types'

const LOW_STOCK = 10

interface Props {
  products: Product[]
  productId: string
  quantity: string
  errors: string[]
  notice: string
  submitting: boolean
  onProductChange: (id: string) => void
  onQuantityChange: (value: string) => void
  onSubmit: () => void
}

function stockLabel(stock: number) {
  if (stock === 0) {
    return '已售完'
  }
  return stock <= LOW_STOCK ? `僅剩 ${stock} 張` : `剩餘 ${stock} 張`
}

export default function SelectStep(props: Props) {
  const { products, productId, quantity, errors, notice, submitting } = props
  const selected = products.find(p => p.id === productId)
  const count = Number(quantity)
  const subtotal = selected && Number.isInteger(count) && count > 0 ? selected.price * count : null

  function handleSubmit(e: FormEvent) {
    e.preventDefault()
    props.onSubmit()
  }

  return (
    <form className="panel" onSubmit={handleSubmit} noValidate>
      <h2 className="visually-hidden">選擇票種</h2>
      {notice && (
        <p className="alert alert-warning" role="status">
          {notice}
        </p>
      )}
      {errors.length > 0 && (
        <ul className="alert alert-error" role="alert">
          {errors.map(error => (
            <li key={error}>{error}</li>
          ))}
        </ul>
      )}
      <fieldset className="tickets">
        <legend className="visually-hidden">票種</legend>
        {products.map(p => (
          <label key={p.id} className="ticket">
            <input
              type="radio"
              name="product"
              value={p.id}
              checked={productId === p.id}
              disabled={p.stock === 0}
              onChange={() => props.onProductChange(p.id)}
            />
            <span className="ticket-body">
              <span className="ticket-name">{ticketName(p.name)}</span>
              <span className="ticket-rule">每筆最多 {p.maxPerOrder} 張</span>
            </span>
            <span className="ticket-stub">
              <span className="ticket-price">{formatMoney(p.price)}</span>
              <span className={p.stock > 0 && p.stock <= LOW_STOCK ? 'ticket-stock is-low' : 'ticket-stock'}>
                {stockLabel(p.stock)}
              </span>
            </span>
          </label>
        ))}
      </fieldset>
      <div className="order-bar">
        <label className="field field-quantity">
          <span>數量</span>
          <input
            type="number"
            name="quantity"
            inputMode="numeric"
            min={1}
            max={selected?.maxPerOrder}
            value={quantity}
            onChange={e => props.onQuantityChange(e.target.value)}
          />
        </label>
        <p className="order-subtotal">
          小計 <strong>{subtotal === null ? '—' : formatMoney(subtotal)}</strong>
        </p>
        <button type="submit" className="button" disabled={!productId || submitting}>
          {submitting ? '檢核中…' : '檢核訂單'}
        </button>
      </div>
    </form>
  )
}
