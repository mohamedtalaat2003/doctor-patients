import { Navigate } from 'react-router-dom'
import { isLoggedIn } from '../auth.js'

function PatientsPage() {
  if (!isLoggedIn()) return <Navigate to="/login" replace />

  return (
    <main className="page">
      <h1>Your patients</h1>
      <p>You are logged in. The patients list comes in the next step.</p>
    </main>
  )
}

export default PatientsPage
