import { useState } from 'react'
import { Link, Navigate, useNavigate } from 'react-router-dom'
import { isLoggedIn } from '../auth.js'

function PatientForm({ title, patient, onSave }) {
  const navigate = useNavigate()
  const [errors, setErrors] = useState([])
  const [isSending, setIsSending] = useState(false)

  if (!isLoggedIn()) return <Navigate to="/login" replace />

  async function handleSubmit(event) {
    event.preventDefault()

    const formData = new FormData(event.target)
    if (formData.get('image').size === 0) formData.delete('image')

    setErrors([])
    setIsSending(true)
    const result = await onSave(formData)
    setIsSending(false)

    if (!isLoggedIn()) {
      navigate('/login', { replace: true })
      return
    }

    if (!result.succeeded) {
      setErrors(result.errors)
      return
    }

    navigate('/patients')
  }

  return (
    <main className="page page-form">
      <h1>{title}</h1>

      <form className="card" onSubmit={handleSubmit}>
        <div className="field">
          <label htmlFor="name">Name</label>
          <input id="name" name="name" dir="auto" maxLength={256} required defaultValue={patient?.name} />
        </div>

        <div className="field">
          <label htmlFor="phone">Phone</label>
          <input id="phone" name="phone" type="tel" maxLength={256} required defaultValue={patient?.phone} />
        </div>

        <div className="field">
          <label htmlFor="address">Address (optional)</label>
          <input id="address" name="address" dir="auto" maxLength={256} defaultValue={patient?.address} />
        </div>

        <div className="field">
          <label htmlFor="description">Description (optional)</label>
          <textarea id="description" name="description" dir="auto" rows={4} defaultValue={patient?.description} />
        </div>

        <div className="field">
          <label htmlFor="image">Photo (optional)</label>
          <input id="image" name="image" type="file" accept=".jpg,.jpeg,.png,.gif,.webp" />
          {patient?.imagesUrl && <span className="hint">Leave this empty to keep the current photo</span>}
        </div>

        {errors.length > 0 && (
          <div className="error" role="alert">
            {errors.map((error) => (
              <p key={error}>{error}</p>
            ))}
          </div>
        )}

        <button className="button" type="submit" disabled={isSending}>
          {isSending ? 'Saving...' : 'Save patient'}
        </button>

        <p>
          <Link to="/patients">Back to your patients</Link>
        </p>
      </form>
    </main>
  )
}

export default PatientForm
