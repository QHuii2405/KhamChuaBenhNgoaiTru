import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { FiLock, FiUser } from 'react-icons/fi';
import api from '../services/api';

const LoginPage = () => {
  const [username, setUsername] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);
  const navigate = useNavigate();

  const handleLogin = async (event) => {
    event.preventDefault();
    setError('');
    setLoading(true);

    try {
      const response = await api.post('/Auth/login', {
        username: username.trim(),
        password: password.trim()
      });
      const data = response.data;

      if (!data?.token) {
        setError('Phản hồi đăng nhập không có token.');
        return;
      }

      localStorage.setItem('jwt_token', data.token);
      localStorage.setItem('username', data.username || username);
      localStorage.setItem('displayName', data.displayName || data.username || username);
      localStorage.setItem('role', data.role || 'Staff');
      localStorage.setItem('maNV', data.maNV || '');
      localStorage.setItem('maBN', data.maBN || '');
      localStorage.setItem('maChucVu', data.maChucVu || '');
      localStorage.setItem('maPhong', data.maPhong || '');
      localStorage.setItem('maKhoa', data.maKhoa || '');

      if (data.role === 'Patient') {
        navigate('/');
      } else {
        navigate(data.defaultPath || (data.role === 'Admin' ? '/admin/dashboard' : '/reception'));
      }
    } catch (err) {
      const status = err.response?.status;
      const message = err.response?.data?.message || err.message || 'Không rõ lỗi';
      setError(status ? `Đăng nhập thất bại (${status}): ${message}` : `Không gọi được API đăng nhập: ${message}`);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="login-container" style={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '100vh' }}>
      <div className="glass-panel animate-fade-in" style={{ width: '100%', maxWidth: '400px', padding: '40px' }}>
        <div style={{ textAlign: 'center', marginBottom: '30px' }}>
          <h2 className="nav-brand" style={{ fontSize: '2rem', marginBottom: '10px' }}>MedCare</h2>
          <p style={{ color: 'var(--text-muted)' }}>Đăng nhập hệ thống quản lý</p>
        </div>

        {error && (
          <div style={{ background: 'rgba(239, 68, 68, 0.2)', border: '1px solid #ef4444', color: '#fca5a5', padding: '10px', borderRadius: '8px', marginBottom: '20px', fontSize: '0.9rem' }}>
            {error}
          </div>
        )}

        <form onSubmit={handleLogin}>
          <div className="form-group">
            <label>Tên đăng nhập</label>
            <div style={{ position: 'relative' }}>
              <FiUser style={{ position: 'absolute', top: '14px', left: '16px', color: 'var(--text-muted)' }} />
              <input
                type="text"
                className="form-control"
                style={{ paddingLeft: '44px' }}
                placeholder="Nhập tài khoản, số điện thoại hoặc email"
                value={username}
                onChange={(event) => setUsername(event.target.value)}
                required
              />
            </div>
          </div>

          <div className="form-group" style={{ marginBottom: '30px' }}>
            <label>Mật khẩu</label>
            <div style={{ position: 'relative' }}>
              <FiLock style={{ position: 'absolute', top: '14px', left: '16px', color: 'var(--text-muted)' }} />
              <input
                type="password"
                className="form-control"
                style={{ paddingLeft: '44px' }}
                placeholder="Nhập mật khẩu"
                value={password}
                onChange={(event) => setPassword(event.target.value)}
                required
              />
            </div>
          </div>

          <button type="submit" className="btn btn-custom" style={{ width: '100%', fontSize: '1.1rem', color: 'white' }} disabled={loading}>
            {loading ? 'Đang xử lý...' : 'Đăng nhập'}
          </button>
        </form>
      </div>
    </div>
  );
};

export default LoginPage;
