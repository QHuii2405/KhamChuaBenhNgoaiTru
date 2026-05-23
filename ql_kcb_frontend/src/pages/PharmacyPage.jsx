import { useState } from 'react';
import { FiPackage, FiCheckCircle } from 'react-icons/fi';
import api from '../services/api';

const PharmacyPage = () => {
  const [maDonThuoc, setMaDonThuoc] = useState('');
  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState(null);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setResult(null);

    try {
      const response = await api.post('/PhatThuocApi/xac-nhan', {
        maDonThuoc: parseInt(maDonThuoc),
        maNhanVien: 'NV001'
      });
      setResult({ success: true, message: response.data.message });
    } catch (err) {
      setResult({ 
        success: false, 
        message: err.response?.data?.message || 'Có lỗi xảy ra khi phát thuốc.'
      });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="glass-panel animate-fade-in" style={{ padding: '30px' }}>
      <h2 style={{ marginBottom: '24px', color: 'var(--success-color)', display: 'flex', alignItems: 'center', gap: '10px' }}>
        <FiPackage /> Quầy Phát Thuốc
      </h2>
      
      <form onSubmit={handleSubmit} style={{ display: 'grid', gridTemplateColumns: '1fr', gap: '20px', maxWidth: '500px' }}>
        <div className="form-group">
          <label>Mã Đơn Thuốc (Từ hóa đơn của bệnh nhân)</label>
          <input 
            type="number" 
            className="form-control" 
            value={maDonThuoc} 
            onChange={(e) => setMaDonThuoc(e.target.value)} 
            required 
            placeholder="Nhập mã đơn thuốc (VD: 1)..." 
          />
        </div>

        <div>
          <button type="submit" className="btn" disabled={loading} style={{ padding: '12px 30px' }}>
            {loading ? 'Đang xuất kho...' : 'Xác Nhận Phát Thuốc'}
          </button>
        </div>
      </form>

      {result && result.success && (
        <div className="animate-fade-in" style={{ marginTop: '30px', padding: '20px', background: 'rgba(16, 185, 129, 0.1)', border: '1px solid #10b981', borderRadius: '12px', color: '#34d399' }}>
          <h3 style={{ display: 'flex', alignItems: 'center', gap: '10px', marginBottom: '10px' }}>
            <FiCheckCircle size={24} /> {result.message}
          </h3>
          <p style={{ marginTop: '10px', fontSize: '0.9rem', color: 'var(--text-main)' }}>Hệ thống đã tự động tạo Phiếu Xuất và trừ Tồn Kho.</p>
        </div>
      )}

      {result && !result.success && (
        <div className="animate-fade-in" style={{ marginTop: '20px', padding: '15px', background: 'rgba(239, 68, 68, 0.1)', border: '1px solid #ef4444', borderRadius: '8px', color: '#fca5a5' }}>
          {result.message}
        </div>
      )}
    </div>
  );
};

export default PharmacyPage;
