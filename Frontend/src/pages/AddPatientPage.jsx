import { addPatient } from '../api.js'
import PatientForm from './PatientForm.jsx'

function AddPatientPage() {
  return <PatientForm title="Add a patient" onSave={addPatient} />
}

export default AddPatientPage
