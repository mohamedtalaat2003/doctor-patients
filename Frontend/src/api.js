const API_URL = import.meta.env.VITE_API_URL

function getErrors(body) {
  if (Array.isArray(body?.errors)) return body.errors
  if (body?.errors) return Object.values(body.errors).flat()
  return [body?.message ?? 'Something went wrong. Please try again.']
}

export async function registerDoctor(doctor) {
  try {
    const response = await fetch(`${API_URL}/api/auth/register`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(doctor),
    })

    if (response.ok) return { succeeded: true, errors: [] }

    const body = await response.json().catch(() => null)
    return { succeeded: false, errors: getErrors(body) }
  } catch {
    return { succeeded: false, errors: ['Cannot reach the server. Please try again.'] }
  }
}
