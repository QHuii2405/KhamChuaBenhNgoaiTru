import { useState } from 'react';
import { FiCreditCard, FiUserPlus, FiCheckCircle, FiRefreshCw } from 'react-icons/fi';
import api from '../services/api';

const emptyForm = {
  hoTen: '',
  cccd: '',
  sdt: '',
  ngaySinh: '1995-01-01',
  gioiTinh: 'Nam',
  diaChi: '',
  bhyt: false,
  soTheBHYT: '',
  hanSuDungBHYT: '',
  mucHuongBHYT: 80,
  tuyenKham: 'Đúng tuyến',
  loaiThe: 'CCCD'
};

const KioskPage = () => {
  const [form, setForm] = useState(emptyForm);
  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState(null);
  const [error, setError] = useState('');

  const updateField = (field, value) => {
    setForm((current) => ({
      ...current,
      [field]: value,
      ...(field === 'loaiThe' ? { bhyt: value === 'BHYT' } : {})
    }));
  };

  const submit = async (payload = form) => {
    setLoading(true);
    setError('');
    setResult(null);

    try {
      const res = await api.post('/KioskApi/xu-ly-quet-the', {
        ...payload,
        ngaySinh: payload.ngaySinh || null,
        hanSuDungBHYT: payload.hanSuDungBHYT || null,
        mucHuongBHYT: payload.loaiThe === 'BHYT' ? Number(payload.mucHuongBHYT || 0) : null
      });
      setResult(res.data);
    } catch (err) {
      setError(err.response?.data?.message || 'Không thể đăng ký khám từ kiosk.');
    } finally {
      setLoading(false);
    }
  };

  const createFakePatient = async () => {
    setLoading(true);
    setError('');
    setResult(null);

    try {
      const res = await api.post('/KioskApi/tao-benh-nhan-fake');
      setResult(res.data);
    } catch (err) {
      setError(err.response?.data?.message || 'Không thể tạo bệnh nhân test.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <main style={{ maxWidth: '1040px', margin: '0 auto', padding: '28px 20px 56px' }}>
      <section className="glass-panel animate-fade-in" style={{ padding: '24px', marginBottom: '20px' }}>
        <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: '16px', flexWrap: 'wrap' }}>
          <div>
            <h1 style={{ display: 'flex', alignItems: 'center', gap: '12px', marginBottom: '8px' }}>
              <FiCreditCard /> Kiosk đăng ký khám
            </h1>
            <p style={{ color: 'var(--text-muted)' }}>Quét CCCD/BHYT hoặc nhập nhanh thông tin để lấy số chờ tại quầy tiếp tân.</p>
          </div>
          <button className="btn" onClick={createFakePatient} disabled={loading} style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
            <FiRefreshCw /> Tạo bệnh nhân test
          </button>
        </div>
      </section>

      {result && (
        <section className="glass-panel animate-fade-in" style={{ padding: '24px', marginBottom: '20px', borderColor: 'rgba(16,185,129,0.5)' }}>
          <h2 style={{ color: '#10b981', display: 'flex', alignItems: 'center', gap: '10px', marginBottom: '12px' }}>
            <FiCheckCircle /> Đăng ký thành công
          </h2>
          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(180px, 1fr))', gap: '14px' }}>
            <Info label="Số thứ tự" value={result.stt} highlight />
            <Info label="Mã bệnh nhân" value={result.maBN} />
            <Info label="Họ tên" value={result.tenBN} />
            <Info label="Quầy tiếp nhận" value={result.tenPhong} />
          </div>
        </section>
      )}

      {error && (
        <div className="glass-panel" style={{ padding: '16px 20px', marginBottom: '20px', color: '#fecaca', borderColor: 'rgba(239,68,68,0.5)' }}>
          {error}
        </div>
      )}

      <section className="glass-panel animate-fade-in" style={{ padding: '24px' }}>
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(260px, 1fr))', gap: '18px' }}>
          <div className="form-group">
            <label>Loại thẻ</label>
            <select className="form-control" value={form.loaiThe} onChange={(e) => updateField('loaiThe', e.target.value)}>
              <option value="CCCD">CCCD</option>
              <option value="BHYT">BHYT</option>
            </select>
          </div>
          <div className="form-group">
            <label>Họ tên</label>
            <input className="form-control" value={form.hoTen} onChange={(e) => updateField('hoTen', e.target.value)} />
          </div>
          <div className="form-group">
            <label>CCCD</label>
            <input className="form-control" value={form.cccd} onChange={(e) => updateField('cccd', e.target.value)} />
          </div>
          <div className="form-group">
            <label>Số điện thoại</label>
            <input className="form-control" value={form.sdt} onChange={(e) => updateField('sdt', e.target.value)} />
          </div>
          <div className="form-group">
            <label>Ngày sinh</label>
            <input type="date" className="form-control" value={form.ngaySinh} onChange={(e) => updateField('ngaySinh', e.target.value)} />
          </div>
          <div className="form-group">
            <label>Giới tính</label>
            <select className="form-control" value={form.gioiTinh} onChange={(e) => updateField('gioiTinh', e.target.value)}>
              <option value="Nam">Nam</option>
              <option value="Nữ">Nữ</option>
              <option value="Khác">Khác</option>
            </select>
          </div>
          <div className="form-group">
            <label>Địa chỉ</label>
            <input className="form-control" value={form.diaChi} onChange={(e) => updateField('diaChi', e.target.value)} />
          </div>
          {form.loaiThe === 'BHYT' && (
            <>
              <div className="form-group">
                <label>Số thẻ BHYT</label>
                <input className="form-control" value={form.soTheBHYT} onChange={(e) => updateField('soTheBHYT', e.target.value)} />
              </div>
              <div className="form-group">
                <label>Hạn sử dụng BHYT</label>
                <input type="date" className="form-control" value={form.hanSuDungBHYT} onChange={(e) => updateField('hanSuDungBHYT', e.target.value)} />
              </div>
              <div className="form-group">
                <label>Mức hưởng BHYT (%)</label>
                <input type="number" className="form-control" value={form.mucHuongBHYT} onChange={(e) => updateField('mucHuongBHYT', e.target.value)} />
              </div>
              <div className="form-group">
                <label>Tuyến khám</label>
                <select className="form-control" value={form.tuyenKham} onChange={(e) => updateField('tuyenKham', e.target.value)}>
                  <option value="Đúng tuyến">Đúng tuyến</option>
                  <option value="Trái tuyến">Trái tuyến</option>
                </select>
              </div>
            </>
          )}
        </div>

        <div style={{ display: 'flex', justifyContent: 'flex-end', gap: '12px', marginTop: '10px' }}>
          <button className="btn" onClick={() => setForm(emptyForm)} style={{ background: 'rgba(100,116,139,0.8)' }}>
            Làm mới
          </button>
          <button className="btn" onClick={() => submit()} disabled={loading || !form.hoTen} style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
            <FiUserPlus /> {loading ? 'Đang xử lý...' : 'Lấy số khám'}
          </button>
        </div>
      </section>
    </main>
  );
};

const Info = ({ label, value, highlight = false }) => (
  <div style={{ padding: '14px', background: 'rgba(15,23,42,0.55)', borderRadius: '8px' }}>
    <div style={{ color: 'var(--text-muted)', fontSize: '0.85rem', marginBottom: '6px' }}>{label}</div>
    <div style={{ fontSize: highlight ? '2rem' : '1.1rem', fontWeight: 700 }}>{value || '-'}</div>
  </div>
);

export default KioskPage;
