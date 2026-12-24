import { useEffect, useState } from 'react'
import { Link, useNavigate } from 'react-router-dom'
import { getPatients } from '../api.js'
import { isLoggedIn } from '../auth.js'

function PatientCard({ patient }) {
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
          <PatientCard key={patient.id} patient={patient} />
        ))}
      </ul>
    </main>
  )
}

export default PatientsPage
