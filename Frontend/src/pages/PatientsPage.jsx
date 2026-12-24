import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { deletePatient, getPatients } from '../api.js'
import { isLoggedIn } from '../auth.js'

function PatientCard({ patient, onDelete }) {
  const [isPhotoBroken, setIsPhotoBroken] = useState(false)
  const hasPhoto = patient.imagesUrl && !isPhotoBroken

  return (
    <li className="patient">
      {hasPhoto ? (
        <img className="photo" src={patient.imagesUrl} alt={patient.name} onError={() => setIsPhotoBroken(true)} />
      ) : (
        <div className="photo photo-empty">No photo</div>
      )}

      <div className="patient-details" dir="auto">
        <h2>{patient.name}</h2>
        <p>{patient.phone}</p>
        {patient.address && <p>{patient.address}</p>}
        {patient.description && <p>{patient.description}</p>}
      </div>

      <div className="patient-actions">
        <Link className="button button-light" to={`/patients/${patient.id}/edit`} aria-label={`Edit ${patient.name}`}>
          Edit
        </Link>
        <button className="button button-light button-danger" type="button" aria-label={`Delete ${patient.name}`} onClick={() => onDelete(patient)}>
          Delete
        </button>
      </div>
    </li>
  )
}

function PatientsPage() {
  const navigate = useNavigate()
  const [patients, setPatients] = useState([])
  const [errors, setErrors] = useState([])
  const [isLoading, setIsLoading] = useState(true)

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

      setErrors(result.errors)
      setPatients(result.succeeded ? result.body : [])
      setIsLoading(false)
    })

    return () => {
      isActive = false
    }
  }, [navigate])

  async function handleDelete(patient) {
    if (!window.confirm(`Are you sure you want to delete ${patient.name}?`)) return

    const result = await deletePatient(patient.id)

    if (!isLoggedIn()) {
      navigate('/login', { replace: true })
      return
    }

    setErrors(result.errors)
    if (result.succeeded) setPatients((current) => current.filter((item) => item.id !== patient.id))
  }

  return (
    <main className="page">
      <div className="page-title">
        <h1>Your patients</h1>
        <Link className="button" to="/patients/new">
          Add patient
        </Link>
      </div>

      {isLoading && <p>Loading...</p>}

      {errors.map((error) => (
        <p className="error" role="alert" key={error}>
          {error}
        </p>
      ))}

      {!isLoading && errors.length === 0 && patients.length === 0 && <p>You have no patients yet.</p>}

      <ul className="patients">
        {patients.map((patient) => (
          <PatientCard key={patient.id} patient={patient} onDelete={handleDelete} />
        ))}
      </ul>
    </main>
  )
}

export default PatientsPage
