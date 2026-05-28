import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { FiLogOut, FiClock, FiMonitor, FiUser, FiCalendar, FiSearch, FiCheckCircle } from 'react-icons/fi';
import api from '../services/api';

const ReceptionPage = () => {
  const navigate = useNavigate();
  const username = localStorage.getItem('username') || 'Lễ Tân';

  const [activeTab, setActiveTab] = useState('offline'); // 'offline', 'online', 'history'
  const [tuNgay, setTuNgay] = useState(new Date().toISOString().split('T')[0]);
  const [denNgay, setDenNgay] = useState(new Date().toISOString().split('T')[0]);

  const [danhSachOffline, setDanhSachOffline] = useState([]);
  const [danhSachOnline, setDanhSachOnline] = useState([]);
  const [lichSu, setLichSu] = useState([]);
  
  const [dichVuList, setDichVuList] = useState([]);
  const [loading, setLoading] = useState(true);

  const [selectedPatient, setSelectedPatient] = useState(null);
  const [phongKhamList, setPhongKhamList] = useState([]);
  const [selectedDV, setSelectedDV] = useState('');
  const [selectedPhong, setSelectedPhong] = useState('');
  const [lyDoKham, setLyDoKham] = useState('');

  useEffect(() => {
    loadData();
    const interval = setInterval(loadData, 10000);
    return () => clearInterval(interval);
  }, [tuNgay, denNgay]);

  const loadData = async () => {
    try {
      const [dsRes, lsRes, dvRes] = await Promise.all([
        api.get(`/TiepTanApi/danh-sach-cho?tuNgay=${tuNgay}&denNgay=${denNgay}`),
        api.get(`/TiepTanApi/lich-su?tuNgay=${tuNgay}&denNgay=${denNgay}`),
        api.get('/TiepTanApi/dich-vu')
      ]);
      
      const allDs = dsRes.data || [];
      setDanhSachOffline(allDs.filter(x => x.hinhThucDangKy === 'Offline'));
      setDanhSachOnline(allDs.filter(x => x.hinhThucDangKy === 'Online'));
      setLichSu(lsRes.data || []);
      setDichVuList(dvRes.data || []);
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
    setLyDoKham('');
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
        lyDo: lyDoKham
      };

      const res = await api.post('/TiepTanApi/xac-nhan', payload);
      
      if (res.data.requirePayment) {
        alert(`BỆNH NHÂN CẦN ĐÓNG TIỀN:\nVui lòng hướng dẫn bệnh nhân qua quầy Thu Ngân thanh toán trước khi lấy số.`);
      } else {
        alert(`ĐÃ TIẾP NHẬN & CẤP SỐ THÀNH CÔNG!\nPhòng khám: ${res.data.tenPhong} (${res.data.tenKhoa})\nSTT: ${res.data.stt}`);
      }

      setSelectedPatient(null);
      loadData(); // Refresh list
    } catch (err) {
      alert(err.response?.data?.message || 'Có lỗi xảy ra');
    }
  };

  return (
    <div style={{ maxWidth: '1400px', margin: '0 auto', padding: '0 20px', paddingBottom: '50px' }}>
      <nav className="navbar glass-panel animate-fade-in" style={{ marginTop: '20px', marginBottom: '20px', display: 'flex', justifyContent: 'space-between', padding: '15px 20px' }}>
        <div className="nav-brand" style={{ display: 'flex', alignItems: 'center', gap: '10px', fontSize: '1.2rem', fontWeight: 'bold' }}>
          <FiMonitor size={24} color="#3b82f6" /> BÀN TIẾP TÂN / LỄ TÂN
        </div>
        <div style={{ display: 'flex', alignItems: 'center', gap: '20px' }}>
          <div style={{ display: 'flex', alignItems: 'center', gap: '10px', background: 'rgba(255,255,255,0.1)', padding: '5px 15px', borderRadius: '20px' }}>
            <span style={{ color: 'var(--text-muted)' }}>Từ:</span>
            <input type="date" value={tuNgay} onChange={e => setTuNgay(e.target.value)} style={{ background: 'transparent', border: 'none', color: 'var(--text-main)', outline: 'none' }} />
            <span style={{ color: 'var(--text-muted)', marginLeft: '10px' }}>Đến:</span>
            <input type="date" value={denNgay} onChange={e => setDenNgay(e.target.value)} style={{ background: 'transparent', border: 'none', color: 'var(--text-main)', outline: 'none' }} />
          </div>
          <span>Xin chào, <strong>{username}</strong></span>
          <button onClick={handleLogout} className="btn" style={{ padding: '8px 16px', background: 'rgba(239, 68, 68, 0.8)' }}>
            <FiLogOut style={{ marginRight: '8px' }} /> Đăng xuất
          </button>
        </div>
      </nav>

      <div className="glass-panel animate-fade-in" style={{ padding: '0' }}>
        <div style={{ display: 'flex', borderBottom: '1px solid var(--glass-border)' }}>
          <button 
            onClick={() => setActiveTab('offline')} 
            style={{ flex: 1, padding: '15px', background: activeTab === 'offline' ? 'rgba(59,130,246,0.1)' : 'transparent', border: 'none', color: activeTab === 'offline' ? '#3b82f6' : 'var(--text-main)', fontWeight: activeTab === 'offline' ? 'bold' : 'normal', cursor: 'pointer', transition: '0.3s' }}
          >
            <FiUser style={{ marginRight: '8px' }} /> Bệnh nhân Kiosk (Offline)
            <span style={{ marginLeft: '10px', background: '#3b82f6', color: 'white', padding: '2px 8px', borderRadius: '12px', fontSize: '0.8rem' }}>{danhSachOffline.length}</span>
          </button>
          <button 
            onClick={() => setActiveTab('online')} 
            style={{ flex: 1, padding: '15px', background: activeTab === 'online' ? 'rgba(16,185,129,0.1)' : 'transparent', border: 'none', color: activeTab === 'online' ? '#10b981' : 'var(--text-main)', fontWeight: activeTab === 'online' ? 'bold' : 'normal', cursor: 'pointer', transition: '0.3s' }}
          >
            <FiCalendar style={{ marginRight: '8px' }} /> Bệnh nhân Đặt lịch (Online)
            <span style={{ marginLeft: '10px', background: '#10b981', color: 'white', padding: '2px 8px', borderRadius: '12px', fontSize: '0.8rem' }}>{danhSachOnline.length}</span>
          </button>
          <button 
            onClick={() => setActiveTab('history')} 
            style={{ flex: 1, padding: '15px', background: activeTab === 'history' ? 'rgba(139,92,246,0.1)' : 'transparent', border: 'none', color: activeTab === 'history' ? '#8b5cf6' : 'var(--text-main)', fontWeight: activeTab === 'history' ? 'bold' : 'normal', cursor: 'pointer', transition: '0.3s' }}
          >
            <FiClock style={{ marginRight: '8px' }} /> Lịch sử Tiếp nhận
          </button>
        </div>

        <div style={{ padding: '20px' }}>
          {loading ? <div style={{ textAlign: 'center', padding: '40px' }}><div className="loading-spinner"></div><p>Đang tải dữ liệu...</p></div> : (
            <table style={{ width: '100%', borderCollapse: 'collapse' }}>
              <thead>
                <tr style={{ background: 'rgba(255,255,255,0.05)', textAlign: 'left' }}>
                  <th style={{ padding: '12px' }}>Thời Gian</th>
                  <th style={{ padding: '12px' }}>Mã BN</th>
                  <th style={{ padding: '12px' }}>Họ Tên</th>
                  <th style={{ padding: '12px' }}>SĐT</th>
                  {activeTab !== 'history' && <th style={{ padding: '12px' }}>Ngày Sinh</th>}
                  <th style={{ padding: '12px' }}>Đối Tượng</th>
                  {activeTab === 'history' && <th style={{ padding: '12px' }}>Trạng Thái</th>}
                  {activeTab !== 'history' && <th style={{ padding: '12px', textAlign: 'right' }}>Thao Tác</th>}
                </tr>
              </thead>
              <tbody>
                {activeTab === 'offline' && danhSachOffline.length === 0 && (
                  <tr><td colSpan="7" style={{ textAlign: 'center', padding: '30px', color: 'var(--text-muted)' }}>Không có bệnh nhân Kiosk nào đang chờ.</td></tr>
                )}
                {activeTab === 'online' && danhSachOnline.length === 0 && (
                  <tr><td colSpan="7" style={{ textAlign: 'center', padding: '30px', color: 'var(--text-muted)' }}>Không có bệnh nhân đặt lịch nào đang chờ.</td></tr>
                )}
                {activeTab === 'history' && lichSu.length === 0 && (
                  <tr><td colSpan="7" style={{ textAlign: 'center', padding: '30px', color: 'var(--text-muted)' }}>Chưa có lịch sử tiếp nhận.</td></tr>
                )}

                {(activeTab === 'offline' ? danhSachOffline : activeTab === 'online' ? danhSachOnline : lichSu).map(p => (
                  <tr key={p.maPhieuDK} style={{ borderBottom: '1px solid var(--glass-border)' }}>
                    <td style={{ padding: '12px' }}>{new Date(p.ngayDangKy).toLocaleTimeString()}</td>
                    <td style={{ padding: '12px', fontWeight: 'bold' }}>{p.maBN}</td>
                    <td style={{ padding: '12px', color: activeTab === 'online' ? '#10b981' : 'var(--text-main)' }}>{p.hoTen}</td>
                    <td style={{ padding: '12px' }}>{p.sdt || 'N/A'}</td>
                    
                    {activeTab !== 'history' && (
                      <td style={{ padding: '12px' }}>{p.ngaySinh ? new Date(p.ngaySinh).toLocaleDateString() : 'N/A'}</td>
                    )}

                    <td style={{ padding: '12px' }}>
                      {p.coBHYT 
                        ? <span style={{ color: '#10b981', background: 'rgba(16,185,129,0.1)', padding: '4px 8px', borderRadius: '4px' }}>BHYT {p.mucHuongBHYT ? `(${p.mucHuongBHYT}%)` : ''}</span> 
                        : <span style={{ color: '#94a3b8', background: 'rgba(148,163,184,0.1)', padding: '4px 8px', borderRadius: '4px' }}>Dịch Vụ</span>}
                    </td>

                    {activeTab === 'history' && (
                      <td style={{ padding: '12px' }}>
                        <span style={{ 
                          color: p.trangThai.includes('Chờ thanh toán') ? '#f59e0b' : p.trangThai.includes('Chờ khám') ? '#3b82f6' : '#10b981',
                          fontWeight: 'bold'
                        }}>
                          {p.trangThai}
                        </span>
                        {p.tenPhong && <div style={{ fontSize: '0.85rem', color: 'var(--text-muted)', marginTop: '4px' }}>{p.tenPhong} {p.stt ? `- STT: ${p.stt}` : ''}</div>}
                      </td>
                    )}

                    {activeTab !== 'history' && (
                      <td style={{ padding: '12px', textAlign: 'right' }}>
                        <button className="btn btn-sm" onClick={() => openModal(p)} style={{ background: activeTab === 'online' ? '#10b981' : '#3b82f6' }}>
                          <FiCheckCircle style={{ marginRight: '5px' }} /> Tiếp Nhận
                        </button>
                      </td>
                    )}
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </div>

      {/* Modal Xử lý */}
      {selectedPatient && (
        <div style={{
          position: 'fixed', top: 0, left: 0, right: 0, bottom: 0,
          background: 'rgba(0,0,0,0.6)', display: 'flex', alignItems: 'center', justifyContent: 'center', zIndex: 1000,
          backdropFilter: 'blur(5px)'
        }}>
          <div className="glass-panel" style={{ width: '700px', padding: '30px', background: 'var(--bg-color)', border: '1px solid var(--glass-border)' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '20px', borderBottom: '1px solid var(--glass-border)', paddingBottom: '15px' }}>
              <h2 style={{ margin: 0, color: 'var(--text-main)' }}>
                Xác nhận dịch vụ khám
              </h2>
              <span style={{ background: selectedPatient.coBHYT ? 'rgba(16,185,129,0.2)' : 'rgba(148,163,184,0.2)', color: selectedPatient.coBHYT ? '#10b981' : '#94a3b8', padding: '5px 15px', borderRadius: '20px', fontWeight: 'bold' }}>
                {selectedPatient.coBHYT ? 'BỆNH NHÂN CÓ BHYT' : 'KHÁM DỊCH VỤ (KHÔNG BHYT)'}
              </span>
            </div>
            
            <div style={{ marginBottom: '25px', padding: '20px', background: 'rgba(255,255,255,0.03)', borderRadius: '8px', border: '1px solid rgba(255,255,255,0.05)' }}>
              <h4 style={{ margin: '0 0 15px 0', color: 'var(--text-muted)', fontSize: '0.9rem', textTransform: 'uppercase' }}>Thông tin hồ sơ cần đối chiếu</h4>
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '15px' }}>
                <div><span style={{ color: 'var(--text-muted)' }}>Mã BN:</span> <strong style={{ fontSize: '1.1rem' }}>{selectedPatient.maBN}</strong></div>
                <div><span style={{ color: 'var(--text-muted)' }}>Họ Tên:</span> <strong style={{ color: '#3b82f6', fontSize: '1.2rem' }}>{selectedPatient.hoTen}</strong></div>
                
                <div><span style={{ color: 'var(--text-muted)' }}>Ngày Sinh:</span> <strong>{selectedPatient.ngaySinh ? new Date(selectedPatient.ngaySinh).toLocaleDateString() : 'N/A'}</strong></div>
                <div><span style={{ color: 'var(--text-muted)' }}>Giới Tính:</span> <strong>{selectedPatient.gioiTinh || 'N/A'}</strong></div>
                
                <div><span style={{ color: 'var(--text-muted)' }}>SĐT:</span> <strong>{selectedPatient.sdt || 'N/A'}</strong></div>
                <div><span style={{ color: 'var(--text-muted)' }}>CCCD:</span> <strong>{selectedPatient.cccd || 'N/A'}</strong></div>
                
                {selectedPatient.coBHYT && (
                  <div style={{ gridColumn: '1 / -1', background: 'rgba(16,185,129,0.1)', padding: '10px', borderRadius: '5px', marginTop: '5px' }}>
                    <span style={{ color: 'var(--text-muted)' }}>Số thẻ BHYT:</span> <strong style={{ color: '#10b981' }}>{selectedPatient.soTheBHYT || 'N/A'}</strong> 
                    <span style={{ margin: '0 10px', color: 'var(--text-muted)' }}>|</span> 
                    <span style={{ color: 'var(--text-muted)' }}>Mức hưởng:</span> <strong style={{ color: '#10b981' }}>{selectedPatient.mucHuongBHYT}%</strong>
                  </div>
                )}
              </div>
            </div>

            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '20px', marginBottom: '20px' }}>
              <div className="form-group">
                <label>Chỉ định Dịch vụ khám <span style={{ color: '#ef4444' }}>*</span></label>
                <select className="form-control" value={selectedDV} onChange={handleDichVuChange} style={{ background: 'var(--input-bg)', color: 'var(--text-main)', border: '1px solid var(--glass-border)' }}>
                  <option value="">-- Chọn dịch vụ --</option>
                  {dichVuList.map(dv => (
                    <option key={dv.maDV} value={dv.maDV}>
                      {dv.tenDV} ({dv.giaDichVu.toLocaleString()} VNĐ)
                    </option>
                  ))}
                </select>
              </div>

              <div className="form-group">
                <label>Phòng khám tự động <span style={{ color: '#ef4444' }}>*</span></label>
                <select 
                  className="form-control" 
                  value={selectedPhong} 
                  onChange={(e) => setSelectedPhong(e.target.value)}
                  disabled={!selectedDV || phongKhamList.length === 0}
                  style={{ background: 'var(--input-bg)', color: 'var(--text-main)', border: '1px solid var(--glass-border)' }}
                >
                  {phongKhamList.length === 0 && <option value="">-- Chọn dịch vụ trước --</option>}
                  {phongKhamList.map(p => (
                    <option key={p.maPhong} value={p.maPhong}>
                      {p.tenPhong} - (Đang đợi: {p.soNguoiCho} người)
                    </option>
                  ))}
                </select>
              </div>
            </div>

            <div className="form-group" style={{ marginBottom: '30px' }}>
              <label>Lý do khám (Tùy chọn)</label>
              <textarea 
                className="form-control" 
                rows="2" 
                placeholder="Ghi nhận triệu chứng ban đầu..."
                value={lyDoKham}
                onChange={e => setLyDoKham(e.target.value)}
                style={{ background: 'var(--input-bg)', color: 'var(--text-main)', border: '1px solid var(--glass-border)', resize: 'none' }}
              ></textarea>
            </div>

            <div style={{ display: 'flex', justifyContent: 'flex-end', gap: '15px' }}>
              <button className="btn btn-outline" onClick={() => setSelectedPatient(null)} style={{ border: '1px solid var(--glass-border)', color: 'var(--text-main)' }}>Đóng cửa sổ</button>
              <button 
                className="btn" 
                style={{ background: '#10b981', opacity: (!selectedDV || !selectedPhong) ? 0.5 : 1, transition: '0.3s' }} 
                onClick={handleXacNhan}
                disabled={!selectedDV || !selectedPhong}
              >
                <FiCheckCircle style={{ marginRight: '8px' }} /> XÁC NHẬN CHUYỂN
              </button>
            </div>
          </div>
        </div>
      )}

    </div>
  );
};

export default ReceptionPage;
