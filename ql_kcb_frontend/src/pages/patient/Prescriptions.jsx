import React, { useState, useEffect } from 'react';
import { FiFileText, FiEye, FiArrowLeft } from 'react-icons/fi';
import api from '../../services/api';

const Prescriptions = () => {
  const [prescriptions, setPrescriptions] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  
  const [selectedPrescription, setSelectedPrescription] = useState(null);
  const [details, setDetails] = useState([]);
  const [loadingDetails, setLoadingDetails] = useState(false);

  useEffect(() => {
    const fetchPrescriptions = async () => {
      try {
        const res = await api.get('/BenhNhanPortalApi/don-thuoc');
        setPrescriptions(res.data);
      } catch (err) {
        setError('Không thể tải danh sách đơn thuốc.');
        console.error(err);
      } finally {
        setLoading(false);
      }
    };
    fetchPrescriptions();
  }, []);

  const handleViewDetails = async (donThuoc) => {
    setSelectedPrescription(donThuoc);
    setLoadingDetails(true);
    try {
      const res = await api.get(`/BenhNhanPortalApi/don-thuoc/${donThuoc.maDonThuoc}`);
      setDetails(res.data);
    } catch (err) {
      alert('Không thể tải chi tiết đơn thuốc.');
    } finally {
      setLoadingDetails(false);
    }
  };

  const handleBack = () => {
    setSelectedPrescription(null);
    setDetails([]);
  };

  if (loading) return <div className="p-4 text-center">Đang tải đơn thuốc...</div>;
  if (error) return <div className="p-4 text-danger">{error}</div>;

  if (selectedPrescription) {
    return (
      <div className="p-4">
        <button className="btn btn-light mb-4 d-inline-flex align-items-center" onClick={handleBack}>
          <FiArrowLeft className="me-2" /> Quay lại danh sách
        </button>
        
        <div className="card border-0 shadow-sm rounded-4 mb-4">
          <div className="card-header bg-white border-0 p-4 pb-0">
            <h4 className="fw-bold mb-0 text-primary">Chi tiết Đơn Thuốc #{selectedPrescription.maDonThuoc}</h4>
          </div>
          <div className="card-body p-4">
            <div className="row mb-4">
              <div className="col-md-6">
                <p className="mb-1 text-muted small fw-bold">Bác sĩ kê đơn</p>
                <p className="fw-bold">{selectedPrescription.tenBacSi || '-'}</p>
              </div>
              <div className="col-md-6">
                <p className="mb-1 text-muted small fw-bold">Ngày kê</p>
                <p className="fw-bold">{selectedPrescription.ngayKe ? new Date(selectedPrescription.ngayKe).toLocaleDateString('vi-VN') : '-'}</p>
              </div>
              <div className="col-12 mt-2">
                <p className="mb-1 text-muted small fw-bold">Lời dặn của bác sĩ</p>
                <div className="bg-light p-3 rounded">{selectedPrescription.loiDanBS || 'Không có lời dặn.'}</div>
              </div>
            </div>

            <h5 className="fw-bold mb-3 border-bottom pb-2">Danh sách thuốc</h5>
            {loadingDetails ? (
              <div className="text-center py-3">Đang tải chi tiết...</div>
            ) : details.length === 0 ? (
              <div className="text-muted">Không có thuốc nào trong đơn này.</div>
            ) : (
              <div className="table-responsive">
                <table className="table table-bordered align-middle">
                  <thead className="table-light text-center">
                    <tr>
                      <th rowSpan="2">Tên thuốc</th>
                      <th colSpan="4">Liều lượng / Ngày</th>
                      <th rowSpan="2">Số ngày</th>
                      <th rowSpan="2">Tổng SL</th>
                      <th rowSpan="2">Ghi chú</th>
                    </tr>
                    <tr>
                      <th>Sáng</th>
                      <th>Trưa</th>
                      <th>Chiều</th>
                      <th>Tối</th>
                    </tr>
                  </thead>
                  <tbody>
                    {details.map(d => (
                      <tr key={d.maCTDonThuoc}>
                        <td className="fw-bold">{d.tenThuoc}</td>
                        <td className="text-center">{d.soLuongSang || '-'}</td>
                        <td className="text-center">{d.soLuongTrua || '-'}</td>
                        <td className="text-center">{d.soLuongChieu || '-'}</td>
                        <td className="text-center">{d.soLuongToi || '-'}</td>
                        <td className="text-center">{d.soNgayDung || '-'}</td>
                        <td className="text-center fw-bold text-primary">{d.soLuong} {d.donViTinh}</td>
                        <td>{d.ghiChu || '-'}</td>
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
  }

  return (
    <div className="p-4">
      <h3 className="fw-bold mb-4">Đơn thuốc của bạn</h3>
      
      <div className="card border-0 shadow-sm rounded-4">
        <div className="card-body p-4">
          {prescriptions.length === 0 ? (
            <div className="text-center py-5 text-muted">
              <FiFileText size={64} className="mb-3 opacity-50" />
              <h5 className="fw-bold text-dark">Chưa có dữ liệu</h5>
              <p>Bạn chưa được kê đơn thuốc nào.</p>
            </div>
          ) : (
            <div className="table-responsive">
              <table className="table table-hover align-middle">
                <thead className="table-light">
                  <tr>
                    <th>Mã Đơn Thuốc</th>
                    <th>Ngày kê</th>
                    <th>Mã Phiếu Khám</th>
                    <th>Bác sĩ</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {prescriptions.map(p => (
                    <tr key={p.maDonThuoc}>
                      <td className="fw-bold text-primary">#{p.maDonThuoc}</td>
                      <td>{p.ngayKe ? new Date(p.ngayKe).toLocaleDateString('vi-VN') : '-'}</td>
                      <td>#{p.maPhieuKhamBenh}</td>
                      <td>{p.tenBacSi || '-'}</td>
                      <td>
                        <span className={`badge ${p.trangThai === 'Đã phát' ? 'bg-success' : 'bg-warning text-dark'}`}>
                          {p.trangThai}
                        </span>
                      </td>
                      <td>
                        <button className="btn btn-sm btn-outline-primary" onClick={() => handleViewDetails(p)}>
                          <FiEye className="me-1" /> Xem chi tiết
                        </button>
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

export default Prescriptions;
