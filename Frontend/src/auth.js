export function saveTokens({ token, refreshToken }) {
  localStorage.setItem('token', token)
  localStorage.setItem('refreshToken', refreshToken)
}

export function clearTokens() {
  localStorage.removeItem('token')
  localStorage.removeItem('refreshToken')
}

export function getToken() {
  return localStorage.getItem('token')
}

export function getRefreshToken() {
  return localStorage.getItem('refreshToken')
}

export function isLoggedIn() {
  return getRefreshToken() !== null
}
