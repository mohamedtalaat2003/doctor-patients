import { clearTokens, getRefreshToken, getToken, saveTokens } from './auth.js'

const API_URL = import.meta.env.VITE_API_URL

function getErrors(body) {
  if (Array.isArray(body?.errors)) return body.errors
  if (body?.errors) return Object.values(body.errors).flat()
  return [body?.message ?? 'Something went wrong. Please try again.']
}

async function request(path, options) {
  try {
    const response = await fetch(`${API_URL}${path}`, options)
    const body = await response.json().catch(() => null)

    if (!response.ok) return { succeeded: false, status: response.status, errors: getErrors(body) }

    return { succeeded: true, status: response.status, errors: [], body }
  } catch {
    return { succeeded: false, status: 0, errors: ['Cannot reach the server. Please try again.'] }
  }
}

function post(path, data) {
  return request(path, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(data),
  })
}

let refreshing = null

async function refreshTokens() {
  const result = await post('/api/auth/refresh-token', { refreshToken: getRefreshToken() })

  if (result.succeeded) saveTokens(result.body)
  else if (result.status === 401) clearTokens()

  return result
}

// A refresh token works only once, so requests that fail together share one refresh
function refreshOnce() {
  refreshing ??= refreshTokens().finally(() => {
    refreshing = null
  })

  return refreshing
}

async function authorizedRequest(path, options = {}) {
  const send = () => request(path, { ...options, headers: { ...options.headers, Authorization: `Bearer ${getToken()}` } })

  const result = await send()
  if (result.status !== 401) return result

  const refreshed = await refreshOnce()
  return refreshed.succeeded ? send() : refreshed
}

export function registerDoctor(doctor) {
  return post('/api/auth/register', doctor)
}

export function loginDoctor(credentials) {
  return post('/api/auth/login', credentials)
}

export async function logoutDoctor() {
  await post('/api/auth/logout', { refreshToken: getRefreshToken() })
  clearTokens()
}

export function getPatients() {
  return authorizedRequest('/api/patient')
}

export function addPatient(patient) {
  return authorizedRequest('/api/patient', { method: 'POST', body: patient })
}

export function updatePatient(id, patient) {
  return authorizedRequest(`/api/patient/${id}`, { method: 'PUT', body: patient })
}

export function deletePatient(id) {
  return authorizedRequest(`/api/patient/${id}`, { method: 'DELETE' })
}
