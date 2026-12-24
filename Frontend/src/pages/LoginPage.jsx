import { useState } from 'react'
import { Link, useLocation, useNavigate } from 'react-router-dom'
import { loginDoctor } from '../api.js'
import { saveTokens } from '../auth.js'

function LoginPage() {
  const location = useLocation()
  const navigate = useNavigate()
  const [form, setForm] = useState({ email: '', password: '' })
  const [errors, setErrors] = useState([])
  const [isSending, setIsSending] = useState(false)

  function handleChange(event) {
    setForm({ ...form, [event.target.name]: event.target.value })
  }

  async function handleSubmit(event) {
    event.preventDefault()

    setErrors([])
    setIsSending(true)
    const result = await loginDoctor(form)
    setIsSending(false)

    if (!result.succeeded) {
      setErrors(result.errors)
      return
    }

    saveTokens(result.body)
    navigate('/patients')
  }

  return (
    <main className="page page-form">
      <h1>Log in</h1>
      {location.state?.registered && <p className="success">Your account is ready. You can log in now.</p>}

      <form className="card" onSubmit={handleSubmit}>
        <div className="field">
          <label htmlFor="email">Email</label>
          <input id="email" name="email" type="email" autoComplete="email" required value={form.email} onChange={handleChange} />
        </div>

        <div className="field">
          <label htmlFor="password">Password</label>
          <input id="password" name="password" type="password" autoComplete="current-password" required value={form.password} onChange={handleChange} />
        </div>

        {errors.length > 0 && (
          <div className="error" role="alert">
            {errors.map((error) => (
              <p key={error}>{error}</p>
            ))}
          </div>
        )}

        <button className="button" type="submit" disabled={isSending}>
          {isSending ? 'Logging in...' : 'Log in'}
        </button>

        <p>
          New here? <Link to="/register">Create your account</Link>
        </p>
      </form>
    </main>
  )
}

export default LoginPage
