import { useCallback, useEffect, useRef, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, ApiError } from '../api'
import { useAuth } from '../auth/AuthContext'
import type { Order, Product, ValidateOrderResponse } from '../types'
import ConfirmStep from './trade/ConfirmStep'
import ResultStep from './trade/ResultStep'
import SelectStep from './trade/SelectStep'

type Step = 'select' | 'confirm' | 'result'

export default function TradePage() {
  const user = useAuth()
  const navigate = useNavigate()
  const [step, setStep] = useState<Step>('select')
  const [products, setProducts] = useState<Product[]>([])
  const [productId, setProductId] = useState('')
  const [quantity, setQuantity] = useState('1')
  const [errors, setErrors] = useState<string[]>([])
  const [validation, setValidation] = useState<ValidateOrderResponse | null>(null)
  const [order, setOrder] = useState<Order | null>(null)
  const [notice, setNotice] = useState('')
  const [submitting, setSubmitting] = useState(false)
  const submittingRef = useRef(false)

  const handleError = useCallback(
    (err: unknown) => {
      if (err instanceof ApiError && err.status === 401) {
        navigate('/login', { replace: true })
        return
      }
      setNotice(err instanceof ApiError ? err.message : '連線失敗，請稍後再試')
    },
    [navigate],
  )

  const loadProducts = useCallback(
    () =>
      api
        .products()
        .then(list => {
          setProducts(list)
          setProductId(current => (list.some(p => p.id === current && p.stock > 0) ? current : ''))
        })
        .catch(handleError),
    [handleError],
  )

  useEffect(() => {
    api
      .products()
      .then(setProducts)
      .catch(handleError)
  }, [handleError])

  async function run(action: () => Promise<void>) {
    if (submittingRef.current) {
      return
    }
    submittingRef.current = true
    setSubmitting(true)
    try {
      await action()
    } finally {
      submittingRef.current = false
      setSubmitting(false)
    }
  }

  function handleValidate() {
    return run(async () => {
      setNotice('')
      setErrors([])
      try {
        const result = await api.validate(productId, Number(quantity))
        if (result.valid) {
          setValidation(result)
          setStep('confirm')
        } else {
          setErrors(result.errors)
        }
      } catch (err) {
        handleError(err)
      }
    })
  }

  function handleConfirm() {
    return run(async () => {
      setNotice('')
      try {
        const placed = await api.placeOrder(validation!.checkoutId!)
        setOrder(placed)
        setStep('result')
      } catch (err) {
        if (err instanceof ApiError && err.status === 429) {
          setNotice('請求過於頻繁，請稍後再試')
          return
        }
        handleError(err)
        if (err instanceof ApiError && [404, 409, 410].includes(err.status)) {
          setStep('select')
          await loadProducts()
        }
      }
    })
  }

  function handleAgain() {
    setOrder(null)
    setValidation(null)
    setNotice('')
    setStep('select')
    loadProducts()
  }

  async function handleLogout() {
    await api.logout().catch(() => {})
    navigate('/login', { replace: true })
  }

  return (
    <main className="page">
      <header className="topbar">
        <h1>2027 投資趨勢論壇購票</h1>
        <div>
          <span>{user.displayName}</span>
          <button type="button" className="secondary" onClick={handleLogout}>
            登出
          </button>
        </div>
      </header>
      {step === 'select' && (
        <SelectStep
          products={products}
          productId={productId}
          quantity={quantity}
          errors={errors}
          notice={notice}
          submitting={submitting}
          onProductChange={setProductId}
          onQuantityChange={setQuantity}
          onSubmit={handleValidate}
        />
      )}
      {step === 'confirm' && validation && (
        <ConfirmStep
          validation={validation}
          notice={notice}
          submitting={submitting}
          onBack={() => setStep('select')}
          onConfirm={handleConfirm}
        />
      )}
      {step === 'result' && order && <ResultStep order={order} onAgain={handleAgain} />}
    </main>
  )
}
