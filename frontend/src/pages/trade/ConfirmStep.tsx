import { formatMoney, formatTime } from '../../format'
import type { ValidateOrderResponse } from '../../types'

interface Props {
  validation: ValidateOrderResponse
  notice: string
  submitting: boolean
  onBack: () => void
  onConfirm: () => void
}

export default function ConfirmStep({ validation, notice, submitting, onBack, onConfirm }: Props) {
  const summary = validation.summary!

  return (
    <section className="card">
      <h2>步驟 2：確認訂單</h2>
      {notice && <p className="notice">{notice}</p>}
      <dl>
        <dt>票種</dt>
        <dd>{summary.productName}</dd>
        <dt>單價</dt>
        <dd>{formatMoney(summary.unitPrice)}</dd>
        <dt>數量</dt>
        <dd>{summary.quantity}</dd>
        <dt>總金額</dt>
        <dd>{formatMoney(summary.total)}</dd>
        <dt>確認期限</dt>
        <dd>{formatTime(validation.expiresAt!)}</dd>
      </dl>
      <div className="actions">
        <button type="button" className="secondary" onClick={onBack} disabled={submitting}>
          上一步
        </button>
        <button type="button" onClick={onConfirm} disabled={submitting}>
          {submitting ? '送出中…' : '確認下單'}
        </button>
      </div>
    </section>
  )
}
