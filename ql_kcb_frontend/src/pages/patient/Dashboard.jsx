import React, { useState, useEffect } from 'react';
import { FiCalendar, FiClock, FiFileText, FiDollarSign, FiPlus, FiUser, FiActivity, FiCreditCard } from 'react-icons/fi';
import api from '../../services/api';

const Dashboard = ({ onNavigate }) => {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);

  useEffect(() => {
    const fetchDashboard = async () => {
      try {
        const response = await api.get('/BenhNhanPortalApi/dashboard');
        setData(response.data);
      } catch (err) {
        setError('Không thể tải dữ liệu tổng quan.');
        console.error(err);
      } finally {
        setLoading(false);
      }
    };
    fetchDashboard();
  }, []);

  if (loading) return <div className="p-4 text-center">Đang tải dữ liệu...</div>;
  if (error) return <div className="p-4 text-danger">{error}</div>;
  if (!data) return null;

  return (
    <div className="p-4">
      <h3 className="fw-bold mb-4">Tổng quan tài khoản</h3>
      
      <div className="row g-4 mb-5">
        <div className="col-md-3">
          <div className="card border-0 shadow-sm rounded-4 h-100" style={{ background: 'linear-gradient(135deg, #4cc9f0, #4361ee)' }}>
            <div className="card-body text-white">
              <div className="d-flex justify-content-between align-items-center mb-3">
                <h6 className="mb-0 fw-bold">Tổng lượt khám</h6>
                <div className="bg-white bg-opacity-25 p-2 rounded-circle"><FiFileText size={20} /></div>
              </div>
              <h2 className="display-5 fw-bold mb-0">{data.tongLichKham}</h2>
            </div>
          </div>
        </div>

        <div className="col-md-3">
          <div className="card border-0 shadow-sm rounded-4 h-100" style={{ background: 'linear-gradient(135deg, #f72585, #7209b7)' }}>
            <div className="card-body text-white">
              <div className="d-flex justify-content-between align-items-center mb-3">
                <h6 className="mb-0 fw-bold">Lịch chờ xử lý</h6>
                <div className="bg-white bg-opacity-25 p-2 rounded-circle"><FiClock size={20} /></div>
              </div>
              <h2 className="display-5 fw-bold mb-0">{data.lichChoXuLy}</h2>
            </div>
          </div>
        </div>

        <div className="col-md-3">
          <div className="card border-0 shadow-sm rounded-4 h-100" style={{ background: 'linear-gradient(135deg, #f8961e, #f3722c)' }}>
            <div className="card-body text-white">
              <div className="d-flex justify-content-between align-items-center mb-3">
                <h6 className="mb-0 fw-bold">Hóa đơn nợ</h6>
                <div className="bg-white bg-opacity-25 p-2 rounded-circle"><FiFileText size={20} /></div>
              </div>
              <h2 className="display-5 fw-bold mb-0">{data.hoaDonChuaThanhToan}</h2>
            </div>
          </div>
        </div>

        <div className="col-md-3">
          <div className="card border-0 shadow-sm rounded-4 h-100" style={{ background: 'linear-gradient(135deg, #2a9d8f, #264653)' }}>
            <div className="card-body text-white">
              <div className="d-flex justify-content-between align-items-center mb-3">
                <h6 className="mb-0 fw-bold">Đã thanh toán</h6>
                <div className="bg-white bg-opacity-25 p-2 rounded-circle"><FiDollarSign size={20} /></div>
              </div>
              <h2 className="fs-3 fw-bold mb-0">{data.tongTienDaChi.toLocaleString('vi-VN')} đ</h2>
            </div>
          </div>
        </div>
      </div>

      <div className="card border-0 shadow-sm rounded-4">
        <div className="card-header bg-white border-0 pt-4 pb-0 px-4">
          <h5 className="fw-bold mb-0 d-flex align-items-center text-primary">
            <FiCalendar className="me-2" /> Lịch khám sắp tới
          </h5>
        </div>
        <div className="card-body p-4">
          {data.lichKhamSapToi && data.lichKhamSapToi.length > 0 ? (
            <div className="table-responsive">
              <table className="table table-hover align-middle">
                <thead className="table-light">
                  <tr>
                    <th>Mã phiếu</th>
                    <th>Ngày khám</th>
                    <th>Khung giờ</th>
                    <th>Chuyên khoa</th>
                    <th>Bác sĩ</th>
                    <th>Trạng thái</th>
                  </tr>
                </thead>
                <tbody>
                  {data.lichKhamSapToi.map((lich, idx) => (
                    <tr key={idx}>
                      <td className="fw-bold text-primary">#{lich.maPhieuDK}</td>
                      <td>{new Date(lich.ngayKham).toLocaleDateString('vi-VN')}</td>
                      <td>{lich.tenKhungGio || 'Chưa xếp'}</td>
                      <td>{lich.tenKhoa || '-'}</td>
                      <td>{lich.tenBacSi || 'Chưa xếp'}</td>
                      <td>
                        <span className={`badge ${lich.trangThai === 'Đã duyệt' ? 'bg-success' : 'bg-warning text-dark'}`}>
                          {lich.trangThai}
                        </span>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          ) : (
            <div className="text-center py-5 text-muted">
              <FiCalendar size={48} className="mb-3 opacity-50" />
              <p>Bạn không có lịch khám nào sắp tới.</p>
            </div>
          )}
        </div>
      </div>

      <h5 className="fw-bold mt-5 mb-4">Lối tắt chức năng</h5>
      <div className="row g-3">
        <div className="col-md-4">
          <div className="card border-0 shadow-sm rounded-4 h-100 p-3" style={{ cursor: 'pointer', transition: 'all 0.2s' }} onClick={() => onNavigate('booking')} onMouseOver={e => e.currentTarget.style.transform = 'translateY(-3px)'} onMouseOut={e => e.currentTarget.style.transform = 'none'}>
            <div className="d-flex align-items-center gap-3">
              <div className="bg-primary bg-opacity-10 text-primary p-3 rounded-circle"><FiPlus size={24}/></div>
              <div><h6 className="fw-bold mb-1">Đặt lịch khám</h6><small className="text-muted">Đăng ký khám online</small></div>
            </div>
          </div>
        </div>
        <div className="col-md-4">
          <div className="card border-0 shadow-sm rounded-4 h-100 p-3" style={{ cursor: 'pointer', transition: 'all 0.2s' }} onClick={() => onNavigate('appointments')} onMouseOver={e => e.currentTarget.style.transform = 'translateY(-3px)'} onMouseOut={e => e.currentTarget.style.transform = 'none'}>
            <div className="d-flex align-items-center gap-3">
              <div className="bg-success bg-opacity-10 text-success p-3 rounded-circle"><FiCalendar size={24}/></div>
              <div><h6 className="fw-bold mb-1">Lịch khám của tôi</h6><small className="text-muted">Xem & quản lý lịch hẹn</small></div>
            </div>
          </div>
        </div>
        <div className="col-md-4">
          <div className="card border-0 shadow-sm rounded-4 h-100 p-3" style={{ cursor: 'pointer', transition: 'all 0.2s' }} onClick={() => onNavigate('profile')} onMouseOver={e => e.currentTarget.style.transform = 'translateY(-3px)'} onMouseOut={e => e.currentTarget.style.transform = 'none'}>
            <div className="d-flex align-items-center gap-3">
              <div className="bg-info bg-opacity-10 text-info p-3 rounded-circle"><FiUser size={24}/></div>
              <div><h6 className="fw-bold mb-1">Hồ sơ cá nhân</h6><small className="text-muted">Cập nhật thông tin</small></div>
            </div>
          </div>
        </div>
        <div className="col-md-4">
          <div className="card border-0 shadow-sm rounded-4 h-100 p-3" style={{ cursor: 'pointer', transition: 'all 0.2s' }} onClick={() => onNavigate('history')} onMouseOver={e => e.currentTarget.style.transform = 'translateY(-3px)'} onMouseOut={e => e.currentTarget.style.transform = 'none'}>
            <div className="d-flex align-items-center gap-3">
              <div className="bg-warning bg-opacity-10 text-warning p-3 rounded-circle"><FiActivity size={24}/></div>
              <div><h6 className="fw-bold mb-1">Lịch sử khám bệnh</h6><small className="text-muted">Xem lại các lần khám</small></div>
            </div>
          </div>
        </div>
        <div className="col-md-4">
          <div className="card border-0 shadow-sm rounded-4 h-100 p-3" style={{ cursor: 'pointer', transition: 'all 0.2s' }} onClick={() => onNavigate('prescriptions')} onMouseOver={e => e.currentTarget.style.transform = 'translateY(-3px)'} onMouseOut={e => e.currentTarget.style.transform = 'none'}>
            <div className="d-flex align-items-center gap-3">
              <div className="bg-danger bg-opacity-10 text-danger p-3 rounded-circle"><FiFileText size={24}/></div>
              <div><h6 className="fw-bold mb-1">Đơn thuốc</h6><small className="text-muted">Xem đơn thuốc đã kê</small></div>
            </div>
          </div>
        </div>
        <div className="col-md-4">
          <div className="card border-0 shadow-sm rounded-4 h-100 p-3" style={{ cursor: 'pointer', transition: 'all 0.2s' }} onClick={() => onNavigate('invoices')} onMouseOver={e => e.currentTarget.style.transform = 'translateY(-3px)'} onMouseOut={e => e.currentTarget.style.transform = 'none'}>
            <div className="d-flex align-items-center gap-3">
              <div className="bg-secondary bg-opacity-10 text-secondary p-3 rounded-circle"><FiCreditCard size={24}/></div>
              <div><h6 className="fw-bold mb-1">Hóa đơn thanh toán</h6><small className="text-muted">Quản lý hóa đơn dịch vụ</small></div>
            </div>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Dashboard;
