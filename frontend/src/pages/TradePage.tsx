import { useNavigate } from 'react-router-dom'
import { api } from '../api'
import { useAuth } from '../auth/AuthContext'

export default function TradePage() {
  const user = useAuth()
  const navigate = useNavigate()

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
    </main>
  )
}
