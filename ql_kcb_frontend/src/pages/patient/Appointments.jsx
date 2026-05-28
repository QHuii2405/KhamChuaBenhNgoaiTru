import React, { useState, useEffect } from 'react';
import { FiCalendar, FiXCircle } from 'react-icons/fi';
import api from '../../services/api';

const Appointments = () => {
  const [appointments, setAppointments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [canceling, setCanceling] = useState(null);

  const fetchAppointments = async () => {
    setLoading(true);
    try {
      const res = await api.get('/BenhNhanPortalApi/lich-kham');
      setAppointments(res.data);
    } catch (err) {
      setError('Không thể tải danh sách lịch khám.');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchAppointments();
  }, []);

  const handleCancel = async (maPhieuDK) => {
    if (!window.confirm('Bạn có chắc chắn muốn hủy lịch khám này?')) return;
    
    setCanceling(maPhieuDK);
    try {
      const res = await api.post(`/BenhNhanPortalApi/huy-lich/${maPhieuDK}`);
      if (res.data.success) {
        alert('Hủy lịch thành công!');
        fetchAppointments();
      } else {
        alert(res.data.message || 'Không thể hủy lịch.');
      }
    } catch (err) {
      alert(err.response?.data?.message || 'Có lỗi xảy ra khi hủy lịch.');
    } finally {
      setCanceling(null);
    }
  };

  if (loading) return <div className="p-4 text-center">Đang tải lịch khám...</div>;
  if (error) return <div className="p-4 text-danger">{error}</div>;

  return (
    <div className="p-4">
      <h3 className="fw-bold mb-4">Lịch khám của bạn</h3>
      
      <div className="card border-0 shadow-sm rounded-4">
        <div className="card-body p-4">
          {appointments.length === 0 ? (
            <div className="text-center py-5 text-muted">
              <FiCalendar size={64} className="mb-3 opacity-50" />
              <h5 className="fw-bold text-dark">Chưa có lịch khám nào</h5>
              <p>Bạn hiện không có lịch hẹn khám bệnh nào.</p>
            </div>
          ) : (
            <div className="table-responsive">
              <table className="table table-hover align-middle">
                <thead className="table-light">
                  <tr>
                    <th>Mã Phiếu</th>
                    <th>Ngày khám</th>
                    <th>Khung giờ</th>
                    <th>Chuyên khoa</th>
                    <th>Bác sĩ</th>
                    <th>Hình thức</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {appointments.map(lich => (
                    <tr key={lich.maPhieuDK}>
                      <td className="fw-bold text-primary">#{lich.maPhieuDK}</td>
                      <td>{lich.ngayKham ? new Date(lich.ngayKham).toLocaleDateString('vi-VN') : '-'}</td>
                      <td>{lich.tenKhungGio || '-'}</td>
                      <td>{lich.tenKhoa || '-'}</td>
                      <td>{lich.tenBacSi || '-'}</td>
                      <td><span className="badge bg-info text-dark">{lich.hinhThucDangKy}</span></td>
                      <td>
                        <span className={`badge ${lich.trangThai === 'Đã duyệt' ? 'bg-success' : (lich.trangThai === 'Đã hủy' ? 'bg-danger' : 'bg-warning text-dark')}`}>
                          {lich.trangThai}
                        </span>
                      </td>
                      <td>
                        {lich.trangThai === 'Chờ duyệt' && (
                          <button 
                            className="btn btn-sm btn-outline-danger d-inline-flex align-items-center"
                            onClick={() => handleCancel(lich.maPhieuDK)}
                            disabled={canceling === lich.maPhieuDK}
                          >
                            {canceling === lich.maPhieuDK ? 'Đang hủy...' : <><FiXCircle className="me-1"/> Hủy lịch</>}
                          </button>
                        )}
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default Appointments;
