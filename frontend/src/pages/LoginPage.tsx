import { useEffect, useState, type FormEvent } from 'react'
import { useNavigate } from 'react-router-dom'
import { api, ApiError } from '../api'

export default function LoginPage() {
  const navigate = useNavigate()
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [submitting, setSubmitting] = useState(false)
  const [error, setError] = useState('')

  useEffect(() => {
    api
      .me()
      .then(() => navigate('/trade', { replace: true }))
      .catch(() => {})
  }, [navigate])

  async function handleSubmit(e: FormEvent) {
    e.preventDefault()
    setSubmitting(true)
    setError('')
    try {
      await api.login(username, password)
      navigate('/trade', { replace: true })
    } catch (err) {
      setError(err instanceof ApiError && err.status === 401 ? '帳號或密碼錯誤' : '登入失敗，請稍後再試')
      setSubmitting(false)
    }
  }

  return (
    <main className="page narrow">
      <h1>2027 投資趨勢論壇購票</h1>
      <form className="card" onSubmit={handleSubmit}>
        <h2>登入</h2>
        {error && <p className="error">{error}</p>}
        <label>
          帳號
          <input value={username} onChange={e => setUsername(e.target.value)} autoComplete="username" required />
        </label>
        <label>
          密碼
          <input
            type="password"
            value={password}
            onChange={e => setPassword(e.target.value)}
            autoComplete="current-password"
            required
          />
        </label>
        <button type="submit" disabled={submitting}>
          {submitting ? '登入中…' : '登入'}
        </button>
      </form>
    </main>
  )
}
