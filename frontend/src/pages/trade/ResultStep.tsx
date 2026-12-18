import { formatMoney, formatTime, ticketName } from '../../format'
import type { Order } from '../../types'

interface Props {
  order: Order
  onAgain: () => void
}

export default function ResultStep({ order, onAgain }: Props) {
  return (
    <section className="panel result">
      <svg className="result-mark" viewBox="0 0 48 48" aria-hidden="true">
        <circle cx="24" cy="24" r="22" />
        <path d="M14 25l7 7 13-15" />
      </svg>
      <h2>訂單已成立</h2>
      <p className="result-id">
        訂單編號
        <strong>{order.orderId}</strong>
      </p>
      <dl className="summary">
        <div>
          <dt>票種</dt>
          <dd>{ticketName(order.productName)}</dd>
        </div>
        <div>
          <dt>數量</dt>
          <dd className="num">{order.quantity} 張</dd>
        </div>
        <div>
          <dt>成立時間</dt>
          <dd className="num">{formatTime(order.createdAt)}</dd>
        </div>
        <div className="summary-total">
          <dt>總金額</dt>
          <dd className="num">{formatMoney(order.total)}</dd>
        </div>
      </dl>
      <div className="actions">
        <button type="button" className="button" onClick={onAgain}>
          再買一筆
        </button>
      </div>
    </section>
  )
}
