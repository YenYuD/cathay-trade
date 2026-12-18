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
    <main className="login">
      <section className="login-intro">
        <h1>2027 投資趨勢論壇</h1>
        <p className="login-lead">一個下午，四位講者談明年的利率走向、科技產業與資產配置。</p>
        <dl className="login-facts">
          <div>
            <dt>日期</dt>
            <dd>2027 年 3 月 20 日（六）13:30–17:30</dd>
          </div>
          <div>
            <dt>地點</dt>
            <dd>台北市信義區</dd>
          </div>
          <div>
            <dt>名額</dt>
            <dd>VIP 票僅 5 席，含會後講者交流</dd>
          </div>
        </dl>
      </section>
      <form className="panel login-form" onSubmit={handleSubmit}>
        <h2>登入購票</h2>
        {error && (
          <p className="alert alert-error" role="alert">
            {error}
          </p>
        )}
        <label className="field">
          <span>帳號</span>
          <input value={username} onChange={e => setUsername(e.target.value)} autoComplete="username" required />
        </label>
        <label className="field">
          <span>密碼</span>
          <input
            type="password"
            value={password}
            onChange={e => setPassword(e.target.value)}
            autoComplete="current-password"
            required
          />
        </label>
        <button type="submit" className="button" disabled={submitting}>
          {submitting ? '登入中…' : '登入'}
        </button>
        <p className="login-hint">
          測試帳號 <code>demo</code>，密碼 <code>Demo@1234</code>
        </p>
      </form>
    </main>
  )
}
