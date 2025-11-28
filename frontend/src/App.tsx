import React, { useEffect } from 'react'
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import Login from './pages/Login'
import Register from './pages/Register'
import Dashboard from './pages/Dashboard'
import ProtectedRoute from './components/ProtectedRoute'
import authService from './api/authService'

export default function App() {
  useEffect(() => {
    // Validate token on app load
    const validateToken = async () => {
      const isValid = await authService.validateToken()
      if (!isValid) {
        localStorage.removeItem('accessToken')
        localStorage.removeItem('tokenExpiresAt')
      }
    }

    validateToken()
  }, [])

  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Login />} />
        <Route path="/register" element={<Register />} />
        <Route
          path="/dashboard"
          element={
            <ProtectedRoute>
              <Dashboard />
            </ProtectedRoute>
          }
        />
        <Route path="*" element={<Navigate to="/" replace />} />
      </Routes>
    </BrowserRouter>
  )
}
