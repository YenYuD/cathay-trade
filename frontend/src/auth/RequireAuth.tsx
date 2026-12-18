import { useEffect, useState, type ReactNode } from 'react'
import { Navigate } from 'react-router-dom'
import { api } from '../api'
import type { User } from '../types'
import { AuthContext } from './AuthContext'

type State = { status: 'loading' } | { status: 'guest' } | { status: 'user'; user: User }

export default function RequireAuth({ children }: { children: ReactNode }) {
  const [state, setState] = useState<State>({ status: 'loading' })

  useEffect(() => {
    let active = true
    api
      .me()
      .then(user => active && setState({ status: 'user', user }))
      .catch(() => active && setState({ status: 'guest' }))
    return () => {
      active = false
    }
  }, [])

  if (state.status === 'loading') {
    return <p className="page loading">載入中…</p>
  }
  if (state.status === 'guest') {
    return <Navigate to="/login" replace />
  }
  return <AuthContext.Provider value={state.user}>{children}</AuthContext.Provider>
}
