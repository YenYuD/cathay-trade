import { useCallback, useEffect, useReducer, useRef } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, ApiError } from '../api'
import { useAuth } from '../auth/AuthContext'
import ConfirmStep from './trade/ConfirmStep'
import ResultStep from './trade/ResultStep'
import SelectStep from './trade/SelectStep'
import StepIndicator from './trade/StepIndicator'
import { initialTradeState, tradeReducer } from './trade/tradeReducer'

const BACK_TO_SELECT_STATUSES = [404, 409, 410]
const STEP_INDEX = { select: 0, confirm: 1, result: 2 } as const

export default function TradePage() {
  const user = useAuth()
  const navigate = useNavigate()
  const [state, dispatch] = useReducer(tradeReducer, initialTradeState)
  const submittingRef = useRef(false)
  const { view, products, productId, quantity, errors, notice, submitting } = state

  const handleError = useCallback(
    (err: unknown) => {
      if (err instanceof ApiError && err.status === 401) {
        navigate('/login', { replace: true })
        return
      }
      dispatch({ type: 'failed', message: err instanceof ApiError ? err.message : '連線失敗，請稍後再試' })
    },
    [navigate],
  )

  const loadProducts = useCallback(
    () =>
      api
        .products()
        .then(products => dispatch({ type: 'productsLoaded', products }))
        .catch(handleError),
    [handleError],
  )

  useEffect(() => {
    loadProducts()
  }, [loadProducts])

  async function run(action: () => Promise<void>) {
    if (submittingRef.current) {
      return
    }
    submittingRef.current = true
    dispatch({ type: 'submitStarted' })
    try {
      await action()
    } finally {
      submittingRef.current = false
      dispatch({ type: 'submitFinished' })
    }
  }

  function handleValidate() {
    return run(async () => {
      try {
        const result = await api.validate(productId, Number(quantity))
        dispatch({ type: 'validated', result })
      } catch (err) {
        handleError(err)
      }
    })
  }

  function handleConfirm(checkoutId: string) {
    return run(async () => {
      try {
        const order = await api.placeOrder(checkoutId)
        dispatch({ type: 'placed', order })
      } catch (err) {
        if (err instanceof ApiError && err.status === 429) {
          dispatch({ type: 'failed', message: '請求過於頻繁，請稍後再試' })
          return
        }
        if (err instanceof ApiError && BACK_TO_SELECT_STATUSES.includes(err.status)) {
          dispatch({ type: 'failed', message: err.message, backToSelect: true })
          await loadProducts()
          return
        }
        handleError(err)
      }
    })
  }

  function handleAgain() {
    dispatch({ type: 'again' })
    loadProducts()
  }

  async function handleLogout() {
    await api.logout().catch(() => {})
    navigate('/login', { replace: true })
  }

  return (
    <>
      <header className="site-header">
        <div className="site-header-inner">
          <p className="site-title">2027 投資趨勢論壇</p>
          <div className="site-user">
            <span>{user.displayName}</span>
            <button type="button" className="button button-on-dark" onClick={handleLogout}>
              登出
            </button>
          </div>
        </div>
      </header>
      <main className="page">
        <StepIndicator current={STEP_INDEX[view.step]} />
        {view.step === 'select' && (
          <SelectStep
            products={products}
            productId={productId}
            quantity={quantity}
            errors={errors}
            notice={notice}
            submitting={submitting}
            onProductChange={id => dispatch({ type: 'productSelected', productId: id })}
            onQuantityChange={value => dispatch({ type: 'quantityChanged', quantity: value })}
            onSubmit={handleValidate}
          />
        )}
        {view.step === 'confirm' && (
          <ConfirmStep
            validation={view.validation}
            notice={notice}
            submitting={submitting}
            onBack={() => dispatch({ type: 'back' })}
            onConfirm={() => handleConfirm(view.validation.checkoutId!)}
          />
        )}
        {view.step === 'result' && <ResultStep order={view.order} onAgain={handleAgain} />}
      </main>
    </>
  )
}
