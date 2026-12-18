import { formatMoney, formatTime } from '../../format'
import type { Order } from '../../types'

interface Props {
  order: Order
  onAgain: () => void
}

export default function ResultStep({ order, onAgain }: Props) {
  return (
    <section className="card">
      <h2>訂單已成立</h2>
      <dl>
        <dt>訂單編號</dt>
        <dd>{order.orderId}</dd>
        <dt>票種</dt>
        <dd>{order.productName}</dd>
        <dt>數量</dt>
        <dd>{order.quantity}</dd>
        <dt>總金額</dt>
        <dd>{formatMoney(order.total)}</dd>
        <dt>成立時間</dt>
        <dd>{formatTime(order.createdAt)}</dd>
      </dl>
      <div className="actions">
        <button type="button" onClick={onAgain}>
          再買一筆
        </button>
      </div>
    </section>
  )
}
