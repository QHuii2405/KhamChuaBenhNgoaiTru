import { useState } from 'react';
import { FiDollarSign, FiCheckCircle } from 'react-icons/fi';
import api from '../services/api';

const CashierPage = () => {
  const [maPhieuKham, setMaPhieuKham] = useState('');
  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState(null);

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setResult(null);

    try {
      const response = await api.post('/ThuNganApi/thanh-toan', {
        maPhieuKham: parseInt(maPhieuKham)
      });
      setResult({ success: true, message: response.data.message, maHoaDon: response.data.maHoaDon });
    } catch (err) {
      setResult({ 
        success: false, 
        message: err.response?.data?.message || 'Có lỗi xảy ra khi thanh toán.'
      });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="glass-panel animate-fade-in" style={{ padding: '30px' }}>
      <h2 style={{ marginBottom: '24px', color: 'var(--success-color)', display: 'flex', alignItems: 'center', gap: '10px' }}>
        <FiDollarSign /> Thanh Toán Hóa Đơn
      </h2>
      
      <form onSubmit={handleSubmit} style={{ display: 'grid', gridTemplateColumns: '1fr', gap: '20px', maxWidth: '500px' }}>
        <div className="form-group">
          <label>Mã Phiếu Khám (Đã được Bác sĩ khám xong)</label>
          <input 
            type="number" 
            className="form-control" 
            value={maPhieuKham} 
            onChange={(e) => setMaPhieuKham(e.target.value)} 
            required 
            placeholder="Nhập mã phiếu khám..." 
          />
        </div>

        <div>
          <button type="submit" className="btn" disabled={loading} style={{ padding: '12px 30px' }}>
            {loading ? 'Đang xử lý...' : 'Xác Nhận Thanh Toán'}
          </button>
        </div>
      </form>

      {result && result.success && (
        <div className="animate-fade-in" style={{ marginTop: '30px', padding: '20px', background: 'rgba(16, 185, 129, 0.1)', border: '1px solid #10b981', borderRadius: '12px', color: '#34d399' }}>
          <h3 style={{ display: 'flex', alignItems: 'center', gap: '10px', marginBottom: '10px' }}>
            <FiCheckCircle size={24} /> {result.message}
          </h3>
          <p>Hóa đơn số: <strong>{result.maHoaDon}</strong></p>
          <p style={{ marginTop: '10px', fontSize: '0.9rem', color: 'var(--text-main)' }}>Bệnh nhân có thể cầm hóa đơn này qua quầy phát thuốc.</p>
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

export default CashierPage;
