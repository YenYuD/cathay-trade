import { formatDeadline, formatMoney, ticketName } from '../../format'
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
    <section className="panel">
      <h2 className="visually-hidden">確認訂單</h2>
      {notice && (
        <p className="alert alert-warning" role="status">
          {notice}
        </p>
      )}
      <dl className="summary">
        <div>
          <dt>票種</dt>
          <dd>{ticketName(summary.productName)}</dd>
        </div>
        <div>
          <dt>單價</dt>
          <dd className="num">{formatMoney(summary.unitPrice)}</dd>
        </div>
        <div>
          <dt>數量</dt>
          <dd className="num">{summary.quantity} 張</dd>
        </div>
        <div className="summary-total">
          <dt>總金額</dt>
          <dd className="num">{formatMoney(summary.total)}</dd>
        </div>
      </dl>
      <p className="deadline">
        確認期限 {formatDeadline(validation.expiresAt!)}，逾時需重新檢核；名額在確認下單時才會保留。
      </p>
      <div className="actions">
        <button type="button" className="button button-quiet" onClick={onBack} disabled={submitting}>
          上一步
        </button>
        <button type="button" className="button" onClick={onConfirm} disabled={submitting}>
          {submitting ? '送出中…' : '確認下單'}
        </button>
      </div>
    </section>
  )
}
