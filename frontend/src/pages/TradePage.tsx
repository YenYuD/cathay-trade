import { useCallback, useEffect, useReducer, useRef } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, ApiError } from '../api'
import { useAuth } from '../auth/AuthContext'
import ConfirmStep from './trade/ConfirmStep'
import ResultStep from './trade/ResultStep'
import SelectStep from './trade/SelectStep'
import { initialTradeState, tradeReducer } from './trade/tradeReducer'

const BACK_TO_SELECT_STATUSES = [404, 409, 410]

export default function TradePage() {
  const user = useAuth()
  const navigate = useNavigate()
  const [state, dispatch] = useReducer(tradeReducer, initialTradeState)
  const submittingRef = useRef(false)
  const { view } = state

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
        const result = await api.validate(state.productId, Number(state.quantity))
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
      {view.step === 'select' && (
        <SelectStep
          products={state.products}
          productId={state.productId}
          quantity={state.quantity}
          errors={state.errors}
          notice={state.notice}
          submitting={state.submitting}
          onProductChange={productId => dispatch({ type: 'productSelected', productId })}
          onQuantityChange={quantity => dispatch({ type: 'quantityChanged', quantity })}
          onSubmit={handleValidate}
        />
      )}
      {view.step === 'confirm' && (
        <ConfirmStep
          validation={view.validation}
          notice={state.notice}
          submitting={state.submitting}
          onBack={() => dispatch({ type: 'back' })}
          onConfirm={() => handleConfirm(view.validation.checkoutId!)}
        />
      )}
      {view.step === 'result' && <ResultStep order={view.order} onAgain={handleAgain} />}
    </main>
  )
}
