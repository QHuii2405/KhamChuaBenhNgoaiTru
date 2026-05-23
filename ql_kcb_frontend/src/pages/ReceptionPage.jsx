import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { FiLogOut, FiCheckCircle, FiClock, FiUser, FiMonitor, FiActivity, FiDollarSign } from 'react-icons/fi';
import api from '../services/api';

const ReceptionPage = () => {
  const navigate = useNavigate();
  const username = localStorage.getItem('username') || 'Lễ Tân';

  const [danhSachCho, setDanhSachCho] = useState([]);
  const [dichVuList, setDichVuList] = useState([]);
  const [loading, setLoading] = useState(true);

  const [selectedPatient, setSelectedPatient] = useState(null);
  const [phongKhamList, setPhongKhamList] = useState([]);
  const [selectedDV, setSelectedDV] = useState('');
  const [selectedPhong, setSelectedPhong] = useState('');

  useEffect(() => {
    loadData();
    // Refresh every 10 seconds
    const interval = setInterval(loadData, 10000);
    return () => clearInterval(interval);
  }, []);

  const loadData = async () => {
    try {
      const [dsRes, dvRes] = await Promise.all([
        api.get('/TiepTanApi/danh-sach-cho'),
        api.get('/TiepTanApi/dich-vu')
      ]);
      setDanhSachCho(dsRes.data);
      setDichVuList(dvRes.data);
    } catch (err) {
      console.error(err);
    }
    setLoading(false);
  };

  const handleLogout = () => {
    localStorage.removeItem('jwt_token');
    localStorage.removeItem('username');
    localStorage.removeItem('role');
    navigate('/login');
  };

  const openModal = (patient) => {
    setSelectedPatient(patient);
    setSelectedDV('');
    setPhongKhamList([]);
    setSelectedPhong('');
  };

  const handleDichVuChange = async (e) => {
    const maDV = e.target.value;
    setSelectedDV(maDV);
    if (!maDV) {
      setPhongKhamList([]);
      return;
    }
    
    try {
      const res = await api.get(`/TiepTanApi/phong-kham-vang/${maDV}`);
      setPhongKhamList(res.data);
      if (res.data.length > 0) {
        setSelectedPhong(res.data[0].maPhong);
      } else {
        setSelectedPhong('');
      }
    } catch (err) {
      console.error(err);
    }
  };

  const handleXacNhan = async () => {
    if (!selectedDV || !selectedPhong) {
      alert("Vui lòng chọn Dịch vụ và Phòng khám");
      return;
    }

    try {
      const payload = {
        maPhieuDK: selectedPatient.maPhieuDK,
        maDV: selectedDV,
        maPhong: parseInt(selectedPhong),
        lyDo: "Khám bệnh"
      };

      const res = await api.post('/TiepTanApi/xac-nhan', payload);
      
      if (res.data.requirePayment) {
        alert(`BỆNH NHÂN CẦN ĐÓNG TIỀN: ${res.data.message}\nVui lòng hướng dẫn bệnh nhân qua quầy Thu Ngân.`);
      } else {
        alert(`ĐÃ CẤP SỐ THÀNH CÔNG!\nPhòng khám: ${res.data.tenPhong} (${res.data.tenKhoa})\nSTT: ${res.data.stt}`);
      }

      setSelectedPatient(null);
      loadData(); // Refresh list
    } catch (err) {
      alert(err.response?.data?.message || 'Có lỗi xảy ra');
    }
  };

  return (
    <div style={{ maxWidth: '1400px', margin: '0 auto', padding: '0 20px', paddingBottom: '50px' }}>
      <nav className="navbar glass-panel animate-fade-in" style={{ marginTop: '20px', marginBottom: '20px' }}>
        <div className="nav-brand" style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
          <FiMonitor /> Bàn Tiếp Tân / Lễ Tân
        </div>
        <div style={{ display: 'flex', alignItems: 'center', gap: '20px' }}>
          <span>Xin chào, <strong>{username}</strong></span>
          <button onClick={handleLogout} className="btn" style={{ padding: '8px 16px', background: 'rgba(239, 68, 68, 0.8)' }}>
            <FiLogOut style={{ marginRight: '8px' }} /> Đăng xuất
          </button>
        </div>
      </nav>

      <div className="glass-panel animate-fade-in" style={{ padding: '20px' }}>
        <h2 style={{ display: 'flex', alignItems: 'center', gap: '10px', color: 'var(--text-main)', marginBottom: '20px' }}>
          <FiClock /> Danh sách chờ tiếp nhận (Từ Kiosk & Đặt Lịch)
        </h2>

        {loading ? <p>Đang tải dữ liệu...</p> : (
          <table style={{ width: '100%', borderCollapse: 'collapse' }}>
            <thead>
              <tr style={{ background: 'rgba(255,255,255,0.05)', textAlign: 'left' }}>
                <th style={{ padding: '12px' }}>Thời Gian ĐK</th>
                <th style={{ padding: '12px' }}>Hình Thức</th>
                <th style={{ padding: '12px' }}>Mã BN</th>
                <th style={{ padding: '12px' }}>Họ Tên</th>
                <th style={{ padding: '12px' }}>SĐT</th>
                <th style={{ padding: '12px' }}>Đối Tượng</th>
                <th style={{ padding: '12px', textAlign: 'right' }}>Thao Tác</th>
              </tr>
            </thead>
            <tbody>
              {danhSachCho.length === 0 ? (
                <tr><td colSpan="7" style={{ textAlign: 'center', padding: '30px' }}>Chưa có bệnh nhân nào đang chờ.</td></tr>
              ) : danhSachCho.map(p => (
                <tr key={p.maPhieuDK} style={{ borderBottom: '1px solid var(--glass-border)' }}>
                  <td style={{ padding: '12px' }}>{new Date(p.ngayDangKy).toLocaleTimeString()}</td>
                  <td style={{ padding: '12px' }}>
                    {p.hinhThucDangKy === 'Online' 
                      ? <span style={{ color: '#60a5fa', background: 'rgba(59,130,246,0.1)', padding: '4px 8px', borderRadius: '4px' }}>Online</span> 
                      : <span style={{ color: '#f59e0b', background: 'rgba(245,158,11,0.1)', padding: '4px 8px', borderRadius: '4px' }}>Kiosk</span>}
                  </td>
                  <td style={{ padding: '12px', fontWeight: 'bold' }}>{p.maBN}</td>
                  <td style={{ padding: '12px' }}>{p.hoTen}</td>
                  <td style={{ padding: '12px' }}>{p.sdt || 'N/A'}</td>
                  <td style={{ padding: '12px' }}>
                    {p.coBHYT 
                      ? <span style={{ color: '#10b981' }}>BHYT ({p.mucHuongBHYT}%)</span> 
                      : <span style={{ color: '#94a3b8' }}>Dịch Vụ</span>}
                  </td>
                  <td style={{ padding: '12px', textAlign: 'right' }}>
                    <button className="btn btn-sm" onClick={() => openModal(p)} style={{ background: '#3b82f6' }}>
                      Tiếp Nhận
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      {/* Modal Xử lý */}
      {selectedPatient && (
        <div style={{
          position: 'fixed', top: 0, left: 0, right: 0, bottom: 0,
          background: 'rgba(0,0,0,0.6)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000
        }}>
          <div className="glass-panel" style={{ width: '600px', padding: '30px', background: 'var(--bg-color)' }}>
            <h2 style={{ marginBottom: '20px', borderBottom: '1px solid var(--glass-border)', paddingBottom: '10px' }}>
              Xác nhận dịch vụ khám
            </h2>
            
            <div style={{ marginBottom: '20px', padding: '15px', background: 'rgba(255,255,255,0.05)', borderRadius: '8px' }}>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '10px' }}>
                <div><strong>Mã BN:</strong> {selectedPatient.maBN}</div>
                <div><strong>Họ Tên:</strong> <span style={{ color: '#f59e0b', fontSize: '1.1rem' }}>{selectedPatient.hoTen}</span></div>
                <div><strong>Đối tượng:</strong> {selectedPatient.coBHYT ? `BHYT (${selectedPatient.mucHuongBHYT}%)` : 'Khám Dịch Vụ'}</div>
                <div><strong>Hình thức:</strong> {selectedPatient.hinhThucDangKy}</div>
              </div>
            </div>

            <div className="form-group" style={{ marginBottom: '15px' }}>
              <label>Chọn dịch vụ khám <span style={{ color: 'red' }}>*</span></label>
              <select className="form-control" value={selectedDV} onChange={handleDichVuChange}>
                <option value="">-- Chọn dịch vụ --</option>
                {dichVuList.map(dv => (
                  <option key={dv.maDV} value={dv.maDV}>
                    {dv.tenDV} - Giá: {dv.giaDichVu.toLocaleString()} VNĐ {dv.coBHYT ? '(Có BHYT)' : ''}
                  </option>
                ))}
              </select>
            </div>

            <div className="form-group" style={{ marginBottom: '20px' }}>
              <label>Phân bổ phòng khám tự động (Vắng nhất)</label>
              <select 
                className="form-control" 
                value={selectedPhong} 
                onChange={(e) => setSelectedPhong(e.target.value)}
                disabled={!selectedDV || phongKhamList.length === 0}
              >
                {phongKhamList.length === 0 && <option value="">Chưa có phòng trống</option>}
                {phongKhamList.map(p => (
                  <option key={p.maPhong} value={p.maPhong}>
                    {p.tenPhong} - (Đang đợi: {p.soNguoiCho} người)
                  </option>
                ))}
              </select>
            </div>

            <div style={{ display: 'flex', justifyContent: 'flex-end', gap: '15px', marginTop: '30px' }}>
              <button className="btn btn-outline" onClick={() => setSelectedPatient(null)}>Hủy bỏ</button>
              <button 
                className="btn" 
                style={{ background: '#10b981' }} 
                onClick={handleXacNhan}
                disabled={!selectedDV || !selectedPhong}
              >
                Xác nhận & Cấp số
              </button>
            </div>
          </div>
        </div>
      )}

    </div>
  );
};

export default ReceptionPage;
