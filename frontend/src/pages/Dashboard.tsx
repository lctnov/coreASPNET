import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { Layout, Menu, Button, Card, Row, Col, Statistic, Spin, message } from 'antd'
import { LogoutOutlined, UserOutlined, DashboardOutlined } from '@ant-design/icons'
import authService from '../api/authService'

const { Header, Content, Sider } = Layout

// Định nghĩa kiểu User (bạn có thể tạo file riêng types/user.ts nếu muốn)
interface User {
  email: string
  name?: string
  role?: string
  // thêm các field khác nếu cần
}

export default function Dashboard() {
  const navigate = useNavigate()
  const [user, setUser] = useState<User | null>(null) // ← Sửa lỗi 1
  const [loading, setLoading] = useState(true)
  const [collapsed, setCollapsed] = useState(false)

  useEffect(() => {
    const checkAuth = async () => {
      setLoading(true)
      try {
        const isValid = await authService.validateToken()

        if (!isValid) {
          message.error('Phiên đăng nhập hết hạn, vui lòng đăng nhập lại')
          navigate('/')
          return
        }

        const userData = authService.getUser()
        if (userData) {
          setUser(userData as User) // ép kiểu an toàn
        } else {
          throw new Error('Không lấy được thông tin người dùng')
        }
      } catch (error) {
        console.error('Auth check error:', error)
        message.error('Phiên đăng nhập không hợp lệ')
        navigate('/')
      } finally {
        setLoading(false)
      }
    }

    checkAuth()

    // Kiểm tra token mỗi 5 phút
    const interval = setInterval(checkAuth, 5 * 60 * 1000)
    return () => clearInterval(interval)
  }, [navigate])

  const handleLogout = async () => {
    try {
      // const refreshToken = localStorage.getItem('refreshToken') // có thể null
      // if (refreshToken) {
      //   await authService.logout(refreshToken) // ← Sửa lỗi 3: chỉ gọi khi có token
      // }
      localStorage.removeItem('accessToken')
      // localStorage.removeItem('refreshToken')
      message.success('Đăng xuất thành công')
      navigate('/')
    } catch (error) {
      console.error('Logout error:', error)
      message.error('Lỗi khi đăng xuất')
      // Dù lỗi vẫn chuyển về login
      navigate('/')
    }
  }

  if (loading) {
    return (
      <div style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '100vh' }}>
        <Spin size="large" tip="Đang tải dữ liệu..." />
      </div>
    )
  }

  return (
    <Layout style={{ minHeight: '100vh' }}>
      <Header style={{ background: '#001529', display: 'flex', justifyContent: 'space-between', alignItems: 'center', padding: '0 24px' }}>
        <h1 style={{ color: 'white', margin: 0, fontSize: '20px' }}>Ứng dụng quản lý</h1>
        <div style={{ color: 'white', display: 'flex', alignItems: 'center', gap: '20px' }}>
          <span>
            <UserOutlined /> {user?.email || 'User'}
          </span>
          <Button type="primary" danger icon={<LogoutOutlined />} onClick={handleLogout}>
            Đăng xuất
          </Button>
        </div>
      </Header>

      <Layout>
        <Sider collapsible collapsed={collapsed} onCollapse={setCollapsed} theme="light">
          <Menu
            theme="light"
            mode="inline"
            defaultSelectedKeys={['dashboard']}
            items={[
              { key: 'dashboard', icon: <DashboardOutlined />, label: 'Trang chủ' },
              { key: 'users', icon: <UserOutlined />, label: 'Quản lý người dùng' },
            ]}
          />
        </Sider>

        <Content style={{ padding: '24px', background: '#f0f2f5' }}>
          <Card title="Thống kê hệ thống" style={{ marginBottom: 24 }}>
            <Row gutter={16}>
              <Col xs={24} sm={12} md={8} lg={6}>
                <Statistic title="Tổng người dùng" value={1128} prefix={<UserOutlined />} />
              </Col>
              <Col xs={24} sm={12} md={8} lg={6}>
                <Statistic title="Trạng thái" value="Hoạt động" valueStyle={{ color: '#3f8600' }} />
              </Col>
              <Col xs={24} sm={12} md={8} lg={6}>
                <Statistic title="Phiên bản" value="1.0.0" />
              </Col>
            </Row>
          </Card>

          <Card>
            <h2>Xin chào, {user?.name || user?.email || 'Quý khách'}!</h2>
            <p>Token sẽ tự động làm mới khi hết hạn (60 phút).</p>
            <p>Email đăng nhập: <strong>{user?.email}</strong></p>
            <p>Vai trò: <strong>{user?.role || 'Chưa xác định'}</strong></p>
          </Card>
        </Content>
      </Layout>
    </Layout>
  )
}