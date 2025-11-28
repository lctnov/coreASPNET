import React, { useState } from 'react'
import { useNavigate, Link } from 'react-router-dom'
import { Form, Input, Button, Card, message, Spin } from 'antd'
import { UserOutlined, LockOutlined } from '@ant-design/icons'
import authService from '../api/authService'
import '../styles/auth.css'

export default function Login() {
  const navigate = useNavigate()
  const [loading, setLoading] = useState(false)
  const [form] = Form.useForm()

  const handleLogin = async (values:any) => {
    setLoading(true)
    try {
      const response = await authService.login(values.email, values.password)
      
      if (response.success) {
        message.success('Đăng nhập thành công!')
        
        // Store user info
        authService.setUser({
          id: 'user-id',
          email: values.email,
          firstName: '',
          lastName: ''
        })
        
        // Redirect to dashboard
        setTimeout(() => {
          navigate('/dashboard')
        }, 500)
      }
    } catch (error:any) {
      message.error(error.message || 'Đăng nhập thất bại')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="auth-container">
      <Card className="auth-card" title="Đăng Nhập">
        <Spin spinning={loading}>
          <Form
            form={form}
            onFinish={handleLogin}
            layout="vertical"
            size="large"
          >
            <Form.Item
              name="email"
              rules={[
                { required: true, message: 'Vui lòng nhập email' },
                { type: 'email', message: 'Email không hợp lệ' }
              ]}
            >
              <Input
                prefix={<UserOutlined />}
                placeholder="Email"
                type="email"
              />
            </Form.Item>

            <Form.Item
              name="password"
              rules={[{ required: true, message: 'Vui lòng nhập mật khẩu' }]}
            >
              <Input.Password
                prefix={<LockOutlined />}
                placeholder="Mật khẩu"
              />
            </Form.Item>

            <Form.Item>
              <Button
                type="primary"
                htmlType="submit"
                block
                loading={loading}
              >
                Đăng Nhập
              </Button>
            </Form.Item>

            <div className="auth-footer">
              <span>Chưa có tài khoản?</span>
              <Link to="/register">Đăng ký ngay</Link>
            </div>
          </Form>
        </Spin>
      </Card>
    </div>
  )
}