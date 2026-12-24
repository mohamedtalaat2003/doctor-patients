const API_URL = import.meta.env.VITE_API_URL

function getErrors(body) {
  if (Array.isArray(body?.errors)) return body.errors
  if (body?.errors) return Object.values(body.errors).flat()
  return [body?.message ?? 'Something went wrong. Please try again.']
}

async function post(path, data) {
  try {
    const response = await fetch(`${API_URL}${path}`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(data),
    })
    const body = await response.json().catch(() => null)

    if (!response.ok) return { succeeded: false, errors: getErrors(body) }

    return { succeeded: true, errors: [], body }
  } catch {
    return { succeeded: false, errors: ['Cannot reach the server. Please try again.'] }
  }
}

export function registerDoctor(doctor) {
  return post('/api/auth/register', doctor)
}

export function loginDoctor(credentials) {
  return post('/api/auth/login', credentials)
}
