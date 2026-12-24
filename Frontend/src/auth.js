export function saveTokens({ token, refreshToken }) {
  localStorage.setItem('token', token)
  localStorage.setItem('refreshToken', refreshToken)
}

export function isLoggedIn() {
  return localStorage.getItem('refreshToken') !== null
}
