import React, { useEffect, useMemo, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { 
  FiCalendar, FiCreditCard, FiFileText, FiLogOut, FiPlus, 
  FiUser, FiHome, FiX, FiCheck, FiArrowLeft, FiClock, FiActivity
} from 'react-icons/fi';
import { QRCodeSVG } from 'qrcode.react';
import api from '../services/api';

const authKeys = ['jwt_token', 'username', 'displayName', 'role', 'maNV', 'maBN', 'maChucVu', 'maPhong', 'maKhoa'];

import Dashboard from './patient/Dashboard';
import Profile from './patient/Profile';
import Booking from './patient/Booking';
import Appointments from './patient/Appointments';
import MedicalHistory from './patient/MedicalHistory';
import Prescriptions from './patient/Prescriptions';
import Invoices from './patient/Invoices';

const PatientPage = () => {
  const navigate = useNavigate();
  const displayName = localStorage.getItem('displayName') || 'Bệnh nhân';
  const currentMaBN = localStorage.getItem('maBN') || 'BN001';
  
  // 'home', 'profile', 'booking', 'appointments', 'history', 'prescriptions', 'invoices'
  const [activeView, setActiveView] = useState('home'); 
  
  const [loading, setLoading] = useState(true);
  const [message, setMessage] = useState('');
  
  const [dashboard, setDashboard] = useState(null);
  const [profile, setProfile] = useState(null);
  const [services, setServices] = useState([]);
  const [slots, setSlots] = useState([]);
  const [appointments, setAppointments] = useState([]);
  const [history, setHistory] = useState([]);
  const [prescriptions, setPrescriptions] = useState([]);
  const [invoices, setInvoices] = useState([]);
  
  // Modals
  const [selectedPrescription, setSelectedPrescription] = useState(null);
  const [selectedInvoice, setSelectedInvoice] = useState(null);
  const [qrCodeData, setQrCodeData] = useState(null);

  const [booking, setBooking] = useState({
    ngayKham: new Date().toISOString().slice(0, 10),
    maKhungGio: '',
    maDV: '',
    lyDo: ''
  });

  const selectedService = useMemo(
    () => services.find((item) => item.maDV === booking.maDV || item.MaDV === booking.maDV),
    [booking.maDV, services]
  );

  useEffect(() => {
    loadAll();
  }, []);

  useEffect(() => {
    loadSlots(booking.ngayKham);
  }, [booking.ngayKham]);

  const loadAll = async () => {
    setLoading(true);
    setMessage('');
    try {
      const [dashRes, profileRes, servicesRes, appointmentsRes, historyRes, prescriptionsRes, invoicesRes] = await Promise.all([
        api.get('/BenhNhanPortalApi/dashboard'),
        api.get('/BenhNhanPortalApi/profile'),
        api.get('/BenhNhanPortalApi/dich-vu'),
        api.get('/BenhNhanPortalApi/lich-kham'),
        api.get('/BenhNhanPortalApi/lich-su-kham'),
        api.get('/BenhNhanPortalApi/don-thuoc'),
        api.get('/BenhNhanPortalApi/hoa-don')
      ]);

      setDashboard(dashRes.data);
      setProfile(profileRes.data);
      setServices(servicesRes.data || []);
      setAppointments(appointmentsRes.data || []);
      setHistory(historyRes.data || []);
      setPrescriptions(prescriptionsRes.data || []);
      setInvoices(invoicesRes.data || []);

      const firstService = servicesRes.data?.[0];
      if (firstService) {
        setBooking((prev) => ({ ...prev, maDV: firstService.maDV || firstService.MaDV }));
      }
    } catch (err) {
      setMessage(err.response?.data?.message || 'Không tải được dữ liệu cổng bệnh nhân.');
    } finally {
      setLoading(false);
    }
  };

  const loadSlots = async (date) => {
    if (!date) return;
    try {
      const response = await api.get(`/BenhNhanPortalApi/khung-gio?ngayKham=${date}`);
      const data = response.data || [];
      setSlots(data);
      setBooking((prev) => ({
        ...prev,
        maKhungGio: data.some((slot) => String(slot.maKhungGio ?? slot.MaKhungGio) === String(prev.maKhungGio))
          ? prev.maKhungGio
          : String(data.find((slot) => !(slot.isFull ?? slot.IsFull))?.maKhungGio ?? data[0]?.maKhungGio ?? '')
      }));
    } catch {
      setSlots([]);
    }
  };

  const handleLogout = () => {
    authKeys.forEach((key) => localStorage.removeItem(key));
    navigate('/login');
  };

  const submitBooking = async (event) => {
    event.preventDefault();
    setMessage('');
    try {
      const payload = {
        ngayKham: booking.ngayKham,
        maKhungGio: Number(booking.maKhungGio),
        maDV: booking.maDV,
        lyDo: booking.lyDo
      };
      const response = await api.post('/BenhNhanPortalApi/dat-lich', payload);
      setMessage(response.data?.message || 'Đặt lịch thành công.');
      await loadAll();
      setActiveView('appointments');
      
      if (response.data?.maHD) {
        payWithPayOS(response.data.maHD);
      }
    } catch (err) {
      setMessage(err.response?.data?.message || 'Không đặt được lịch khám.');
    }
  };

  const cancelAppointment = async (maPhieuDK) => {
    setMessage('');
    try {
      const response = await api.post(`/BenhNhanPortalApi/huy-lich/${maPhieuDK}`);
      setMessage(response.data?.message || 'Đã hủy lịch khám.');
      await loadAll();
    } catch (err) {
      setMessage(err.response?.data?.message || 'Không hủy được lịch khám.');
    }
  };

  const updateProfile = async (e) => {
    e.preventDefault();
    setMessage('');
    try {
      await api.put('/BenhNhanPortalApi/profile', profile);
      setMessage('Cập nhật hồ sơ thành công!');
      await loadAll();
    } catch (err) {
      setMessage(err.response?.data?.message || 'Lỗi cập nhật hồ sơ.');
    }
  };

  const viewPrescription = async (id) => {
    try {
      const res = await api.get(`/BenhNhanPortalApi/don-thuoc/${id}`);
      setSelectedPrescription({ id, details: res.data });
    } catch {
      setMessage('Không tải được chi tiết đơn thuốc');
    }
  };

  const viewInvoice = async (id) => {
    try {
      const res = await api.get(`/BenhNhanPortalApi/hoa-don/${id}`);
      setSelectedInvoice({ id, data: res.data });
    } catch {
      setMessage('Không tải được chi tiết hóa đơn');
    }
  };

  const payWithPayOS = async (maHD) => {
    setMessage('');
    try {
      const response = await api.post('/ThanhToanOnlineApi/payos-qr', { maHD });
      if (response.data?.paymentUrl) {
        setQrCodeData({ qrString: response.data.paymentUrl, maHD });
      } else {
        setMessage(response.data?.message || 'Không tạo được QR Code thanh toán.');
      }
    } catch (err) {
      setMessage(err.response?.data?.message || 'Chưa cấu hình hoặc lỗi tạo mã QR PayOS.');
    }
  };

  const payWithVnpay = async (maHD) => {
    setMessage('');
    try {
      const response = await api.post('/ThanhToanOnlineApi/vnpay-url', {
        maHD,
        returnUrl: 'https://localhost:7080/api/ThanhToanOnlineApi/vnpay-return'
      });
      if (response.data?.paymentUrl) {
        window.location.href = response.data.paymentUrl;
      } else {
        setMessage(response.data?.message || 'Không tạo được URL thanh toán.');
      }
    } catch (err) {
      setMessage(err.response?.data?.message || 'Chưa cấu hình hoặc không tạo được thanh toán VNPAY.');
    }
  };

  const mockPay = async (maHD) => {
    setMessage('');
    try {
      const response = await api.post(`/ThanhToanOnlineApi/mock-success/${maHD}`);
      setMessage(response.data?.message || 'Thanh toán thành công.');
      setQrCodeData(null);
      await loadAll();
    } catch (err) {
      setMessage(err.response?.data?.message || 'Không xác nhận được thanh toán.');
    }
  };

  const renderHome = () => {
    const today = new Date().toLocaleDateString('vi-VN', { weekday: 'long', year: 'numeric', month: '2-digit', day: '2-digit' });
    const shortName = displayName.charAt(0).toUpperCase();

    return (
      <div className="portal-home animate-fade-in">
        {/* Hero Banner */}
        <div style={{ background: 'linear-gradient(135deg, #1e40af, #3b82f6)', borderRadius: '16px', padding: '30px', color: 'white', marginBottom: '24px', display: 'flex', justifyContent: 'space-between', alignItems: 'center', flexWrap: 'wrap', gap: '20px' }}>
          <div>
            <h2 style={{ fontSize: '1.8rem', fontWeight: 'bold', margin: '0 0 8px 0' }}>Xin chào, {displayName}!</h2>
            <div style={{ display: 'flex', alignItems: 'center', gap: '8px', opacity: 0.9 }}>
              <FiCalendar /> Hôm nay {today}
            </div>
          </div>
          <button onClick={() => setActiveView('booking')} className="btn" style={{ background: '#f59e0b', color: '#fff', fontWeight: 'bold', padding: '10px 24px', borderRadius: '50px', display: 'flex', alignItems: 'center', gap: '8px' }}>
            <FiPlus /> Đặt lịch khám
          </button>
        </div>

        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(300px, 1fr))', gap: '24px', marginBottom: '24px' }}>
          {/* Profile Card */}
          <div className="glass-panel" style={{ padding: '24px' }}>
            <div style={{ display: 'flex', alignItems: 'center', gap: '16px', marginBottom: '24px' }}>
              <div style={{ width: '60px', height: '60px', borderRadius: '50%', background: 'linear-gradient(135deg,#0d6efd,#198754)', color: 'white', display: 'flex', alignItems: 'center', justifyContent: 'center', fontSize: '1.5rem', fontWeight: 'bold' }}>
                {shortName}
              </div>
              <div style={{ flex: 1 }}>
                <div style={{ fontSize: '1.2rem', fontWeight: 'bold', color: 'var(--text-main)' }}>{displayName}</div>
                <div style={{ color: 'var(--text-muted)' }}>{currentMaBN}</div>
              </div>
              <button onClick={() => setActiveView('profile')} className="btn" style={{ padding: '6px 12px', fontSize: '0.9rem', borderRadius: '50px', border: '1px solid #3b82f6', color: '#3b82f6', background: 'transparent' }}>
                Cập nhật
              </button>
            </div>
            
            {profile && (
              <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '16px' }}>
                <div>
                  <div style={{ fontSize: '0.85rem', color: 'var(--text-muted)' }}>Ngày sinh</div>
                  <div style={{ fontWeight: '500', color: 'var(--text-main)' }}>{formatDate(profile.ngaySinh)}</div>
                </div>
                <div>
                  <div style={{ fontSize: '0.85rem', color: 'var(--text-muted)' }}>Giới tính</div>
                  <div style={{ fontWeight: '500', color: 'var(--text-main)' }}>{profile.gioiTinh || '—'}</div>
                </div>
                <div>
                  <div style={{ fontSize: '0.85rem', color: 'var(--text-muted)' }}>Điện thoại</div>
                  <div style={{ fontWeight: '500', color: 'var(--text-main)' }}>{profile.sdt || '—'}</div>
                </div>
                <div>
                  <div style={{ fontSize: '0.85rem', color: 'var(--text-muted)' }}>Email</div>
                  <div style={{ fontWeight: '500', color: 'var(--text-main)', fontSize: '0.9rem', wordBreak: 'break-all' }}>{profile.email || '—'}</div>
                </div>
              </div>
            )}
            
            {profile?.bhyt && (
              <div style={{ background: 'rgba(16, 185, 129, 0.1)', border: '1px solid #10b981', color: '#059669', padding: '12px', borderRadius: '10px', marginTop: '20px', display: 'flex', alignItems: 'center', gap: '8px' }}>
                <FiCheck /> <strong>BHYT:</strong> {profile.soTheBHYT} <span style={{ opacity: 0.7 }}>| Hạn: {formatDate(profile.hanSuDungBHYT)}</span>
              </div>
            )}
          </div>
          
          {/* Stat summary card */}
          <div className="glass-panel" style={{ padding: '24px', display: 'flex', flexDirection: 'column', alignItems: 'center', justifyContent: 'center', textAlign: 'center' }}>
            <div style={{ width: '80px', height: '80px', borderRadius: '50%', background: 'linear-gradient(135deg,#0d6efd,#198754)', color: 'white', display: 'flex', alignItems: 'center', justifyContent: 'center', fontSize: '2rem', fontWeight: 'bold', marginBottom: '16px' }}>
              {shortName}
            </div>
            <div style={{ fontSize: '1.2rem', fontWeight: 'bold', color: 'var(--text-main)' }}>{currentMaBN}</div>
            <div style={{ color: 'var(--text-muted)', marginBottom: '20px' }}>Mã bệnh nhân</div>
            <div style={{ background: 'rgba(59, 130, 246, 0.1)', color: '#3b82f6', padding: '8px 16px', borderRadius: '50px', fontWeight: 'bold', display: 'flex', alignItems: 'center', gap: '8px' }}>
              <FiCheck /> {dashboard?.tongLichKham || 0} lịch đã đặt
            </div>
          </div>
        </div>

        {/* 4 Small Stat Cards */}
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))', gap: '16px', marginBottom: '24px' }}>
          <StatCard icon={<FiClock color="#1e40af" />} bg="#dbeafe" value={dashboard?.lichChoXuLy || 0} label="Lịch chờ xử lý" textColor="#1e40af" />
          <StatCard icon={<FiCheck color="#065f46" />} bg="#d1fae5" value={dashboard?.hoaDonChuaThanhToan || 0} label="Hóa đơn nợ" textColor="#065f46" />
          <StatCard icon={<FiActivity color="#92400e" />} bg="#fef3c7" value={formatMoney(dashboard?.tongTienNo || 0)} label="Tổng tiền nợ" textColor="#92400e" />
          <StatCard icon={<FiFileText color="#991b1b" />} bg="#fee2e2" value={prescriptions.length || 0} label="Đơn thuốc đã kê" textColor="#991b1b" />
        </div>

        {/* 6 Quick Action Cards */}
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(280px, 1fr))', gap: '16px' }}>
          <ActionCard icon={<FiPlus />} bg="#dbeafe" color="#1e40af" title="Đặt lịch khám" desc="Đăng ký khám online" onClick={() => setActiveView('booking')} />
          <ActionCard icon={<FiCalendar />} bg="#d1fae5" color="#065f46" title="Lịch khám của tôi" desc="Xem & quản lý lịch hẹn" onClick={() => setActiveView('appointments')} />
          <ActionCard icon={<FiActivity />} bg="#fef3c7" color="#92400e" title="Trạng thái khám" desc="Theo dõi tiến trình" onClick={() => setActiveView('appointments')} />
          <ActionCard icon={<FiClock />} bg="#ede9fe" color="#5b21b6" title="Lịch sử khám bệnh" desc="Xem lại các lần đã khám" onClick={() => setActiveView('history')} />
          <ActionCard icon={<FiFileText />} bg="#fee2e2" color="#991b1b" title="Đơn thuốc" desc={`${prescriptions.length} đơn đã kê`} onClick={() => setActiveView('prescriptions')} />
          <ActionCard icon={<FiCreditCard />} bg="#f0fdf4" color="#15803d" title="Hóa đơn" desc={`${invoices.length} hóa đơn`} onClick={() => setActiveView('invoices')} />
        </div>
      </div>
    );
  };

  const viewContent = () => {
    switch (activeView) {
      case 'home':
        return <Dashboard onNavigate={setActiveView} />;
      case 'profile':
        return <Profile />;
      case 'booking':
        return <Booking />;
      case 'appointments':
        return <Appointments />;
      case 'history':
        return <MedicalHistory />;
      case 'prescriptions':
        return <Prescriptions />;
      case 'invoices':
        return <Invoices />;
      default:
        return <Dashboard onNavigate={setActiveView} />;
    }
  };

  return (
    <div style={{ minHeight: '100vh', padding: '32px 16px', background: 'var(--bg-gradient)' }}>
      <div style={{ maxWidth: '1120px', margin: '0 auto' }}>
        
        {/* Header removed as it is now provided by ClientLayout */}
        {activeView !== 'home' && (
          <div style={{ marginBottom: '20px' }}>
            <button onClick={() => setActiveView('home')} className="btn btn-custom" style={{ background: 'rgba(59, 130, 246, 0.1)', color: '#3b82f6', padding: '8px 16px', display: 'flex', alignItems: 'center', gap: '8px', fontSize: '1rem', borderRadius: '50px' }}>
              <FiArrowLeft /> Quay lại Menu Bệnh Nhân
            </button>
          </div>
        )}


        {message && <div className="glass-panel" style={{ padding: '14px 18px', marginBottom: '20px', color: '#bfdbfe', background: 'rgba(59, 130, 246, 0.15)', borderLeft: '4px solid #3b82f6' }}>{message}</div>}

        <div className="view-container">
          {viewContent()}
        </div>
      </div>
    </div>
  );
};

// --- Reusable UI Components ---

const StatCard = ({ icon, bg, value, label, textColor }) => (
  <div className="glass-panel" style={{ padding: '24px 20px', display: 'flex', flexDirection: 'column', alignItems: 'center', textAlign: 'center', transition: 'transform 0.2s', cursor: 'default' }} onMouseOver={e => e.currentTarget.style.transform = 'translateY(-5px)'} onMouseOut={e => e.currentTarget.style.transform = 'none'}>
    <div style={{ width: '56px', height: '56px', borderRadius: '16px', background: bg, display: 'flex', alignItems: 'center', justifyContent: 'center', fontSize: '1.8rem', marginBottom: '16px' }}>
      {icon}
    </div>
    <div style={{ fontSize: '2.2rem', fontWeight: '900', color: textColor, lineHeight: 1 }}>{value}</div>
    <div style={{ fontSize: '0.95rem', fontWeight: '600', color: 'var(--text-muted)', marginTop: '12px' }}>{label}</div>
  </div>
);

const ActionCard = ({ icon, bg, color, title, desc, onClick }) => (
  <div onClick={onClick} className="glass-panel" style={{ padding: '24px', display: 'flex', alignItems: 'center', gap: '20px', cursor: 'pointer', transition: 'all 0.2s', border: '1px solid transparent' }} onMouseOver={e => { e.currentTarget.style.transform = 'translateY(-3px)'; e.currentTarget.style.borderColor = 'rgba(255,255,255,0.2)' }} onMouseOut={e => { e.currentTarget.style.transform = 'none'; e.currentTarget.style.borderColor = 'transparent' }}>
    <div style={{ width: '64px', height: '64px', borderRadius: '16px', background: bg, color: color, display: 'flex', alignItems: 'center', justifyContent: 'center', fontSize: '2rem', flexShrink: 0 }}>
      {icon}
    </div>
    <div style={{ flex: 1 }}>
      <div style={{ fontSize: '1.2rem', fontWeight: 'bold', color: 'var(--text-main)', marginBottom: '4px' }}>{title}</div>
      <div style={{ color: 'var(--text-muted)', fontSize: '0.9rem' }}>{desc}</div>
    </div>
    <div style={{ color: 'var(--text-muted)', fontSize: '1.5rem', opacity: 0.5 }}>
      &rsaquo;
    </div>
  </div>
);

const Modal = ({ title, onClose, children }) => (
  <div style={{
    position: 'fixed', top: 0, left: 0, right: 0, bottom: 0,
    background: 'rgba(0,0,0,0.7)', backdropFilter: 'blur(5px)', display: 'flex', justifyContent: 'center', alignItems: 'center', zIndex: 9999, padding: '20px'
  }}>
    <div className="glass-panel animate-fade-in" style={{ padding: '0', width: '100%', maxWidth: '650px', maxHeight: '90vh', display: 'flex', flexDirection: 'column', overflow: 'hidden', borderRadius: '16px' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', padding: '20px 24px', borderBottom: '1px solid rgba(255,255,255,0.1)', background: 'rgba(255,255,255,0.05)' }}>
        <h2 style={{ margin: 0, fontSize: '1.3rem', color: 'var(--text-main)', fontWeight: 'bold' }}>{title}</h2>
        <button onClick={onClose} style={{ background: 'rgba(255,255,255,0.1)', border: 'none', color: 'var(--text-main)', width: '36px', height: '36px', borderRadius: '50%', display: 'flex', alignItems: 'center', justifyContent: 'center', cursor: 'pointer', transition: 'background 0.2s' }} onMouseOver={e=>e.currentTarget.style.background='rgba(255,255,255,0.2)'} onMouseOut={e=>e.currentTarget.style.background='rgba(255,255,255,0.1)'}><FiX /></button>
      </div>
      <div style={{ padding: '24px', overflowY: 'auto' }}>
        {children}
      </div>
    </div>
  </div>
);

const Panel = ({ title, icon, children }) => (
  <section className="glass-panel" style={{ padding: '30px' }}>
    <h2 style={{ display: 'flex', alignItems: 'center', gap: '12px', marginTop: 0, marginBottom: '24px', fontSize: '1.4rem', borderBottom: '1px solid rgba(255,255,255,0.1)', paddingBottom: '16px' }}>
      <span style={{ color: '#3b82f6' }}>{icon}</span> {title}
    </h2>
    {children}
  </section>
);

const Field = ({ label, children }) => (
  <label style={{ display: 'flex', flexDirection: 'column', gap: '8px', color: 'var(--text-muted)', fontSize: '0.95rem' }}>
    {label}
    {children}
  </label>
);

const DataList = ({ items, empty, children }) => (
  <div className="glass-panel" style={{ padding: '0', overflow: 'hidden' }}>
    {items.length === 0 ? (
      <div style={{ padding: '40px', textAlign: 'center', color: 'var(--text-muted)' }}>{empty}</div>
    ) : (
      <div style={{ display: 'flex', flexDirection: 'column' }}>
        {items.map(children)}
      </div>
    )}
  </div>
);

const Row = ({ children }) => (
  <div style={{ display: 'flex', justifyContent: 'space-between', gap: '16px', padding: '20px 24px', borderBottom: '1px solid rgba(255,255,255,0.08)', transition: 'background 0.2s' }} onMouseOver={e=>e.currentTarget.style.background='rgba(255,255,255,0.02)'} onMouseOut={e=>e.currentTarget.style.background='transparent'}>
    {children}
  </div>
);

const Badge = ({ children }) => {
  const text = children || '';
  let bg = 'rgba(67, 97, 238, 0.15)';
  let color = '#bfdbfe';
  
  if (text.toLowerCase().includes('đã') || text.toLowerCase().includes('success')) {
    bg = 'rgba(16, 185, 129, 0.15)';
    color = '#6ee7b7';
  } else if (text.toLowerCase().includes('chờ') || text.toLowerCase().includes('pending')) {
    bg = 'rgba(245, 158, 11, 0.15)';
    color = '#fcd34d';
  } else if (text.toLowerCase().includes('hủy') || text.toLowerCase().includes('cancel')) {
    bg = 'rgba(239, 68, 68, 0.15)';
    color = '#fca5a5';
  }

  return (
    <span style={{ display: 'inline-block', padding: '6px 12px', borderRadius: '50px', background: bg, color: color, fontSize: '0.85rem', fontWeight: 'bold', whiteSpace: 'nowrap' }}>
      {text}
    </span>
  );
};

const formatDate = (value) => {
  if (!value) return '—';
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? '—' : date.toLocaleDateString('vi-VN');
};

const formatMoney = (value) => new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(value || 0);

export default PatientPage;
