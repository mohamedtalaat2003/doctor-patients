import { useEffect, useState } from 'react'
import { Link, useNavigate, useParams } from 'react-router-dom'
import { getPatients, updatePatient } from '../api.js'
import { isLoggedIn } from '../auth.js'
import PatientForm from './PatientForm.jsx'

function EditPatientPage() {
  const { id } = useParams()
  const navigate = useNavigate()
  const [patient, setPatient] = useState(null)
  const [error, setError] = useState('')

  useEffect(() => {
    if (!isLoggedIn()) {
      navigate('/login', { replace: true })
      return
    }

    let isActive = true

    getPatients().then((result) => {
      if (!isActive) return

      if (!isLoggedIn()) {
        navigate('/login', { replace: true })
        return
      }

      if (!result.succeeded) {
        setError(result.errors[0])
        return
      }

      const found = result.body.find((item) => String(item.id) === id)
      if (found) setPatient(found)
      else setError('Patient not found')
    })

    return () => {
      isActive = false
    }
  }, [id, navigate])

  if (patient) {
    return <PatientForm title="Edit patient" patient={patient} onSave={(formData) => updatePatient(patient.id, formData)} />
  }

  return (
    <main className="page page-form">
      <h1>Edit patient</h1>
      {error ? (
        <p className="error" role="alert">
          {error}
        </p>
      ) : (
        <p>Loading...</p>
      )}
      <p>
        <Link to="/patients">Back to your patients</Link>
      </p>
    </main>
  )
}

export default EditPatientPage
