import React, { useState } from 'react'
import { useNavigate, Link } from 'react-router-dom'
import { Form, Input, Button, Card, message, Spin } from 'antd'
import { UserOutlined, LockOutlined, MailOutlined } from '@ant-design/icons'
import authService from '../api/authService'
import '../styles/auth.css'

export default function Register() {
  const navigate = useNavigate()
  const [loading, setLoading] = useState(false)
  const [form] = Form.useForm()

  const handleRegister = async (values:any) => {
    setLoading(true)
    try {
      const response = await authService.register(
        values.email,
        values.password,
        values.passwordConfirm
      )

      if (response.success) {
        message.success('Đăng ký thành công!')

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
      message.error(error.message || 'Đăng ký thất bại')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="auth-container">
      <Card className="auth-card" title="Đăng Ký">
        <Spin spinning={loading}>
          <Form
            form={form}
            onFinish={handleRegister}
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
                prefix={<MailOutlined />}
                placeholder="Email"
                type="email"
              />
            </Form.Item>

            <Form.Item
              name="password"
              rules={[
                { required: true, message: 'Vui lòng nhập mật khẩu' },
                { min: 6, message: 'Mật khẩu phải ít nhất 6 ký tự' }
              ]}
            >
              <Input.Password
                prefix={<LockOutlined />}
                placeholder="Mật khẩu"
              />
            </Form.Item>

            <Form.Item
              name="passwordConfirm"
              dependencies={['password']}
              rules={[
                { required: true, message: 'Vui lòng xác nhận mật khẩu' },
                ({ getFieldValue }) => ({
                  validator(_, value) {
                    if (!value || getFieldValue('password') === value) {
                      return Promise.resolve()
                    }
                    return Promise.reject(new Error('Mật khẩu không khớp'))
                  }
                })
              ]}
            >
              <Input.Password
                prefix={<LockOutlined />}
                placeholder="Xác nhận mật khẩu"
              />
            </Form.Item>

            <Form.Item>
              <Button
                type="primary"
                htmlType="submit"
                block
                loading={loading}
              >
                Đăng Ký
              </Button>
            </Form.Item>

            <div className="auth-footer">
              <span>Đã có tài khoản?</span>
              <Link to="/">Đăng nhập</Link>
            </div>
          </Form>
        </Spin>
      </Card>
    </div>
  )
}