import axiosInstance from './axiosConfig'

export interface AuthResponse {
  success: boolean
  message: string
  accessToken: string
  expiresAt: string
}

export interface User {
  id: string
  email: string
  firstName: string
  lastName: string
}

class AuthService {
  // Register new user
  async register(email: string, password: string, passwordConfirm: string): Promise<AuthResponse> {
    try {
		console.log("Registering user with email:", email);
		
      const response = await axiosInstance.post('/auth/register', {
        email,
        password,
        passwordConfirm
      })
      console.log('Register response:', response.data);
	  
      if (response.data.accessToken) {
        localStorage.setItem('accessToken', response.data.accessToken)
        localStorage.setItem('tokenExpiresAt', response.data.expiresAt)
      }

      return response.data
    } catch (error: any) {
      throw new Error(error.response?.data?.message || 'Registration failed')
    }
  }

  // Login user
  async login(email: string, password: string): Promise<AuthResponse> {
    try {
      const response = await axiosInstance.post('/auth/login', {
        email,
        password
      })

      if (response.data.accessToken) {
        localStorage.setItem('accessToken', response.data.accessToken)
        localStorage.setItem('tokenExpiresAt', response.data.expiresAt)
        // Refresh token is stored in httpOnly cookie by backend
      }

      return response.data
    } catch (error: any) {
      throw new Error(error.response?.data?.message || 'Login failed')
    }
  }

  // Validate token
  async validateToken(): Promise<boolean> {
    try {
      const response = await axiosInstance.get('/auth/validate')
      return response.data.success
    } catch {
      return false
    }
  }

  // Logout user
  async logout(refreshToken?: string): Promise<void> {
    try {
      if (refreshToken) {
        await axiosInstance.post('/auth/logout', {
          token: refreshToken
        })
      }
    } catch (error) {
      console.error('Logout error:', error)
    } finally {
      localStorage.removeItem('accessToken')
      localStorage.removeItem('refreshToken')
      localStorage.removeItem('tokenExpiresAt')
      localStorage.removeItem('user')
    }
  }

  // Check if user is authenticated
  isAuthenticated(): boolean {
    const token = localStorage.getItem('accessToken')
    const expiresAt = localStorage.getItem('tokenExpiresAt')

    if (!token || !expiresAt) return false

    // Check if token is expired
    const now = new Date()
    const expireDate = new Date(expiresAt)

    return now < expireDate
  }

  // Get current user from localStorage
  getUser(): User | null {
    const userStr = localStorage.getItem('user')
    return userStr ? JSON.parse(userStr) : null
  }

  // Get access token
  getAccessToken(): string | null {
    return localStorage.getItem('accessToken')
  }

  // Store user info
  setUser(user: User): void {
    localStorage.setItem('user', JSON.stringify(user))
  }
}

export default new AuthService()
