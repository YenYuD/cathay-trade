import type { FormEvent } from 'react'
import { formatMoney } from '../../format'
import type { Product } from '../../types'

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

export default function SelectStep(props: Props) {
  const { products, productId, quantity, errors, notice, submitting } = props
  const selected = products.find(p => p.id === productId)

  function handleSubmit(e: FormEvent) {
    e.preventDefault()
    props.onSubmit()
  }

  return (
    <form className="card" onSubmit={handleSubmit} noValidate>
      <h2>步驟 1：選擇票種</h2>
      {notice && <p className="notice">{notice}</p>}
      {errors.length > 0 && (
        <ul className="error">
          {errors.map(error => (
            <li key={error}>{error}</li>
          ))}
        </ul>
      )}
      <table>
        <thead>
          <tr>
            <th></th>
            <th>票種</th>
            <th>單價</th>
            <th>剩餘名額</th>
            <th>每筆上限</th>
          </tr>
        </thead>
        <tbody>
          {products.map(p => (
            <tr key={p.id} className={p.stock === 0 ? 'sold-out' : undefined}>
              <td>
                <input
                  type="radio"
                  name="product"
                  value={p.id}
                  checked={productId === p.id}
                  disabled={p.stock === 0}
                  onChange={() => props.onProductChange(p.id)}
                  aria-label={p.name}
                />
              </td>
              <td>{p.name}</td>
              <td>{formatMoney(p.price)}</td>
              <td>{p.stock === 0 ? '已售完' : p.stock}</td>
              <td>{p.maxPerOrder}</td>
            </tr>
          ))}
        </tbody>
      </table>
      <label>
        數量
        <input
          type="number"
          name="quantity"
          min={1}
          max={selected?.maxPerOrder}
          value={quantity}
          onChange={e => props.onQuantityChange(e.target.value)}
        />
      </label>
      <button type="submit" disabled={!productId || submitting}>
        {submitting ? '檢核中…' : '檢核訂單'}
      </button>
    </form>
  )
}
