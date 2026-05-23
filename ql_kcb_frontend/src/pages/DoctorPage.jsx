import { useState } from 'react';
import { FiActivity, FiCheckCircle } from 'react-icons/fi';
import api from '../services/api';

const DoctorPage = () => {
  const [formData, setFormData] = useState({
    maPhieuKham: '',
    trieuChung: '',
    ketLuan: '',
    danhSachBenh: [{ maICD: 'J00', tenBenh: 'Viêm mũi họng cấp' }],
    danhSachThuoc: [
      {
        maThuoc: 'T001',
        soLuongSang: 1,
        soLuongTrua: 0,
        soLuongChieu: 1,
        soLuongToi: 0,
        cachDung: 'Uống sau ăn'
      }
    ]
  });

  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState(null);

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setLoading(true);
    setResult(null);

    try {
      const response = await api.post('/BacSiApi/luu-kham', {
        ...formData,
        maPhieuKham: parseInt(formData.maPhieuKham)
      });
      setResult({ success: true, message: response.data.message });
    } catch (err) {
      setResult({ 
        success: false, 
        message: err.response?.data?.message || 'Có lỗi xảy ra khi lưu kết quả.'
      });
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="glass-panel animate-fade-in" style={{ padding: '30px' }}>
      <h2 style={{ marginBottom: '24px', color: 'var(--success-color)', display: 'flex', alignItems: 'center', gap: '10px' }}>
        <FiActivity /> Khám Bệnh & Kê Đơn
      </h2>
      
      <form onSubmit={handleSubmit} style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '20px' }}>
        <div className="form-group" style={{ gridColumn: '1 / -1' }}>
          <label>Mã Phiếu Khám (Lấy từ Lễ Tân)</label>
          <input type="number" name="maPhieuKham" className="form-control" value={formData.maPhieuKham} onChange={handleChange} required placeholder="Ví dụ: 1" />
        </div>

        <div className="form-group">
          <label>Triệu chứng lâm sàng</label>
          <textarea name="trieuChung" className="form-control" value={formData.trieuChung} onChange={handleChange} rows="3" required placeholder="Ho, sốt, sổ mũi..." />
        </div>

        <div className="form-group">
          <label>Kết luận (Chẩn đoán)</label>
          <textarea name="ketLuan" className="form-control" value={formData.ketLuan} onChange={handleChange} rows="3" required placeholder="Viêm họng cấp" />
        </div>

        <div style={{ gridColumn: '1 / -1', padding: '15px', background: 'rgba(255,255,255,0.05)', borderRadius: '8px' }}>
          <h4>Đơn thuốc mẫu (Hardcoded để test)</h4>
          <p style={{ color: 'var(--text-muted)', fontSize: '0.9rem', marginTop: '5px' }}>
            Thuốc: T001 (Panadol), Sáng 1, Chiều 1. Uống sau ăn.
          </p>
        </div>

        <div style={{ gridColumn: '1 / -1', marginTop: '10px' }}>
          <button type="submit" className="btn" disabled={loading} style={{ padding: '12px 30px' }}>
            {loading ? 'Đang lưu...' : 'Lưu Kết Quả & Chuyển Thu Ngân'}
          </button>
        </div>
      </form>

      {result && result.success && (
        <div className="animate-fade-in" style={{ marginTop: '20px', padding: '15px', background: 'rgba(16, 185, 129, 0.1)', border: '1px solid #10b981', borderRadius: '8px', color: '#34d399', display: 'flex', alignItems: 'center', gap: '10px' }}>
          <FiCheckCircle /> {result.message}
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

export default DoctorPage;
