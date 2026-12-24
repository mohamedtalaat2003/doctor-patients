import { useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { registerDoctor } from '../api.js'

function RegisterPage() {
  const navigate = useNavigate()
  const [form, setForm] = useState({ name: '', email: '', password: '', confirmPassword: '' })
  const [errors, setErrors] = useState([])
  const [isSending, setIsSending] = useState(false)

  function handleChange(event) {
    setForm({ ...form, [event.target.name]: event.target.value })
  }

  async function handleSubmit(event) {
    event.preventDefault()

    if (form.password !== form.confirmPassword) {
      setErrors(['Password and confirm password do not match.'])
      return
    }

    setErrors([])
    setIsSending(true)
    const result = await registerDoctor(form)
    setIsSending(false)

    if (!result.succeeded) {
      setErrors(result.errors)
      return
    }

    navigate('/login', { state: { registered: true } })
  }

  return (
    <main className="page page-form">
      <h1>Create your account</h1>

      <form className="card" onSubmit={handleSubmit}>
        <div className="field">
          <label htmlFor="name">Name</label>
          <input id="name" name="name" autoComplete="name" maxLength={256} required value={form.name} onChange={handleChange} />
        </div>

        <div className="field">
          <label htmlFor="email">Email</label>
          <input id="email" name="email" type="email" autoComplete="email" maxLength={256} required value={form.email} onChange={handleChange} />
        </div>

        <div className="field">
          <label htmlFor="password">Password</label>
          <input id="password" name="password" type="password" autoComplete="new-password" minLength={8} required value={form.password} onChange={handleChange} />
          <span className="hint">At least 8 characters</span>
        </div>

        <div className="field">
          <label htmlFor="confirmPassword">Confirm password</label>
          <input id="confirmPassword" name="confirmPassword" type="password" autoComplete="new-password" required value={form.confirmPassword} onChange={handleChange} />
        </div>

        {errors.length > 0 && (
          <div className="error" role="alert">
            {errors.map((error) => (
              <p key={error}>{error}</p>
            ))}
          </div>
        )}

        <button className="button" type="submit" disabled={isSending}>
          {isSending ? 'Creating...' : 'Create account'}
        </button>

        <p>
          Already have an account? <Link to="/login">Log in</Link>
        </p>
      </form>
    </main>
  )
}

export default RegisterPage
