import { Link, useLocation } from 'react-router-dom'

function LoginPage() {
  const location = useLocation()

  return (
    <main className="page page-form">
      <h1>Log in</h1>
      {location.state?.registered && <p className="success">Your account is ready. You can log in now.</p>}
      <p>The login form comes in the next step.</p>
      <p>
        New here? <Link to="/register">Create your account</Link>
      </p>
    </main>
  )
}

export default LoginPage
