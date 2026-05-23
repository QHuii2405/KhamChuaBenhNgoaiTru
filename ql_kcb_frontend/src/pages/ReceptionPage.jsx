import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { FiLogOut, FiCheckCircle } from 'react-icons/fi';
import api from '../services/api';

const ReceptionPage = () => {
  const navigate = useNavigate();
  const username = localStorage.getItem('username');

  const [formData, setFormData] = useState({
    maBN: 'BN001',
    maPhong: 1,
    hinhThucDangKy: 'Trực tiếp',
    lyDoKham: 'Đau đầu, chóng mặt'
  });

  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState(null);

  const handleLogout = () => {
    localStorage.removeItem('jwt_token');
    localStorage.removeItem('username');
    navigate('/login');
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData({ ...formData, [name]: name === 'maPhong' ? parseInt(value) : value });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setResult(null);

    try {
      // Gọi API TiepTanApi (dựa trên Route("api/[controller]"))
      const response = await api.post('/TiepTanApi/dang-ky', formData);
      setResult({ success: true, data: response.data });
    } catch (err) {
      setResult({ 
        success: false, 
        message: err.response?.data?.message || 'Có lỗi xảy ra khi gọi API.'
      });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div style={{ maxWidth: '1200px', margin: '0 auto', padding: '0 20px' }}>
      <nav className="navbar glass-panel animate-fade-in" style={{ marginTop: '20px' }}>
        <div className="nav-brand">Tiếp Tân / Đăng Ký Khám</div>
        <div style={{ display: 'flex', alignItems: 'center', gap: '20px' }}>
          <span>Xin chào, <strong>{username}</strong></span>
          <button onClick={handleLogout} className="btn" style={{ padding: '8px 16px', background: 'rgba(239, 68, 68, 0.8)' }}>
            <FiLogOut style={{ marginRight: '8px' }} /> Đăng xuất
          </button>
        </div>
      </nav>

      <div className="glass-panel animate-fade-in" style={{ padding: '30px', animationDelay: '0.1s' }}>
        <h2 style={{ marginBottom: '24px', color: 'var(--success-color)' }}>Tạo Phiếu Khám Mới</h2>
        
        <form onSubmit={handleSubmit} style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '20px' }}>
          <div className="form-group">
            <label>Mã Bệnh Nhân (Test: BN001)</label>
            <input type="text" name="maBN" className="form-control" value={formData.maBN} onChange={handleChange} required />
          </div>
          
          <div className="form-group">
            <label>Phòng Khám</label>
            <select name="maPhong" className="form-control" value={formData.maPhong} onChange={handleChange}>
              <option value={1}>Phòng Khám Nội 1 (Mã: 1)</option>
              <option value={2}>Phòng Khám Ngoại 1 (Mã: 2)</option>
            </select>
          </div>

          <div className="form-group">
            <label>Hình thức đăng ký</label>
            <select name="hinhThucDangKy" className="form-control" value={formData.hinhThucDangKy} onChange={handleChange}>
              <option value="Trực tiếp">Trực tiếp tại quầy</option>
              <option value="Online">Đặt lịch Online</option>
            </select>
          </div>

          <div className="form-group">
            <label>Lý do khám bệnh</label>
            <input type="text" name="lyDoKham" className="form-control" value={formData.lyDoKham} onChange={handleChange} />
          </div>

          <div style={{ gridColumn: '1 / -1', marginTop: '10px' }}>
            <button type="submit" className="btn" disabled={loading} style={{ padding: '12px 30px' }}>
              {loading ? 'Đang xử lý...' : 'Tạo Phiếu Đăng Ký'}
            </button>
          </div>
        </form>

        {result && result.success && (
          <div className="animate-fade-in" style={{ marginTop: '30px', padding: '20px', background: 'rgba(16, 185, 129, 0.1)', border: '1px solid #10b981', borderRadius: '12px' }}>
            <h3 style={{ display: 'flex', alignItems: 'center', gap: '10px', color: '#34d399', marginBottom: '10px' }}>
              <FiCheckCircle size={24} /> {result.data.message}
            </h3>
            <p><strong>Mã Phiếu Khám:</strong> {result.data.maPhieuKham}</p>
            <p><strong>Số Thứ Tự:</strong> {result.data.soThuTu}</p>
          </div>
        )}

        {result && !result.success && (
          <div className="animate-fade-in" style={{ marginTop: '30px', padding: '20px', background: 'rgba(239, 68, 68, 0.1)', border: '1px solid #ef4444', borderRadius: '12px', color: '#fca5a5' }}>
            {result.message}
          </div>
        )}
      </div>
    </div>
  );
};

export default ReceptionPage;
