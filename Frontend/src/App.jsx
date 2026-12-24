import { Navigate, Route, Routes, useLocation, useNavigate } from 'react-router-dom'
import { logoutDoctor } from './api.js'
import { isLoggedIn } from './auth.js'
import LoginPage from './pages/LoginPage.jsx'
import PatientsPage from './pages/PatientsPage.jsx'
import RegisterPage from './pages/RegisterPage.jsx'

function App() {
  const { pathname } = useLocation()
  const navigate = useNavigate()

  async function handleLogout() {
    await logoutDoctor()
    navigate('/login')
  }

  return (
    <>
      <header className="header">
        <span className="brand">Task</span>
        {pathname === '/patients' && isLoggedIn() && (
          <button className="button button-light" type="button" onClick={handleLogout}>
            Log out
          </button>
        )}
      </header>

      <Routes>
        <Route path="/register" element={<RegisterPage />} />
        <Route path="/login" element={<LoginPage />} />
        <Route path="/patients" element={<PatientsPage />} />
        <Route path="*" element={<Navigate to="/patients" replace />} />
      </Routes>
    </>
  )
}

export default App
