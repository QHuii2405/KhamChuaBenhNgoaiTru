import React, { useState, useEffect } from 'react';
import { FiDollarSign, FiEye, FiArrowLeft, FiCreditCard } from 'react-icons/fi';
import api from '../../services/api';

const Invoices = () => {
  const [invoices, setInvoices] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  
  const [selectedInvoice, setSelectedInvoice] = useState(null);
  const [details, setDetails] = useState(null);
  const [loadingDetails, setLoadingDetails] = useState(false);
  const [paying, setPaying] = useState(false);

  const fetchInvoices = async () => {
    try {
      const res = await api.get('/BenhNhanPortalApi/hoa-don');
      setInvoices(res.data);
    } catch (err) {
      setError('Không thể tải danh sách hóa đơn.');
      console.error(err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchInvoices();
  }, []);

  const handleViewDetails = async (invoice) => {
    setSelectedInvoice(invoice);
    setLoadingDetails(true);
    try {
      const res = await api.get(`/BenhNhanPortalApi/hoa-don/${invoice.maHD}`);
      setDetails(res.data);
    } catch (err) {
      alert('Không thể tải chi tiết hóa đơn.');
    } finally {
      setLoadingDetails(false);
    }
  };

  const handleBack = () => {
    setSelectedInvoice(null);
    setDetails(null);
  };

  const handleThanhToanOnline = async (maHD) => {
    setPaying(true);
    try {
      const res = await api.post('/ThanhToanOnlineApi/vnpay-url', {
        maHD: maHD,
        returnUrl: window.location.origin + '/payment-callback'
      });
      if (res.data.success && res.data.paymentUrl) {
        window.location.href = res.data.paymentUrl;
      } else {
        alert(res.data.message || 'Không thể tạo giao dịch thanh toán.');
      }
    } catch (err) {
      alert('Lỗi kết nối khi gọi cổng thanh toán.');
    } finally {
      setPaying(false);
    }
  };

  if (loading) return <div className="p-4 text-center">Đang tải hóa đơn...</div>;
  if (error) return <div className="p-4 text-danger">{error}</div>;

  if (selectedInvoice) {
    return (
      <div className="p-4">
        <button className="btn btn-light mb-4 d-inline-flex align-items-center" onClick={handleBack}>
          <FiArrowLeft className="me-2" /> Quay lại danh sách
        </button>
        
        <div className="card border-0 shadow-sm rounded-4 mb-4">
          <div className="card-header bg-white border-0 p-4 pb-0 d-flex justify-content-between align-items-center">
            <h4 className="fw-bold mb-0 text-primary">Chi tiết Hóa Đơn #{selectedInvoice.maHD}</h4>
            <span className={`badge ${selectedInvoice.trangThaiThanhToan === 'Đã thanh toán' ? 'bg-success' : 'bg-warning text-dark'} fs-6 px-3 py-2`}>
              {selectedInvoice.trangThaiThanhToan}
            </span>
          </div>
          <div className="card-body p-4">
            <div className="row mb-4 bg-light p-3 rounded-3 g-3">
              <div className="col-md-3">
                <p className="mb-1 text-muted small fw-bold">Phiếu Khám</p>
                <p className="fw-bold mb-0">#{selectedInvoice.maPhieuKhamBenh || 'N/A'}</p>
              </div>
              <div className="col-md-3">
                <p className="mb-1 text-muted small fw-bold">Phiếu ĐK</p>
                <p className="fw-bold mb-0">#{selectedInvoice.maPhieuDK || 'N/A'}</p>
              </div>
              <div className="col-md-3">
                <p className="mb-1 text-muted small fw-bold">Ngày Khám</p>
                <p className="fw-bold mb-0">{selectedInvoice.ngayKham ? new Date(selectedInvoice.ngayKham).toLocaleDateString('vi-VN') : '-'}</p>
              </div>
              <div className="col-md-3">
                <p className="mb-1 text-muted small fw-bold">Hình thức TT</p>
                <p className="fw-bold mb-0">{selectedInvoice.hinhThucThanhToan || '-'}</p>
              </div>
            </div>

            <h5 className="fw-bold mb-3 border-bottom pb-2">Các dịch vụ / thuốc</h5>
            {loadingDetails ? (
              <div className="text-center py-3">Đang tải chi tiết...</div>
            ) : !details || !details.chiTiet || details.chiTiet.length === 0 ? (
              <div className="text-muted">Không có chi tiết nào.</div>
            ) : (
              <div className="table-responsive mb-4">
                <table className="table table-bordered align-middle">
                  <thead className="table-light">
                    <tr>
                      <th>Loại</th>
                      <th>Tên Dịch Vụ / Thuốc</th>
                      <th className="text-center">Số lượng</th>
                      <th className="text-end">Đơn giá</th>
                      <th className="text-end">BHYT trả</th>
                      <th className="text-end">Thành tiền (BN trả)</th>
                    </tr>
                  </thead>
                  <tbody>
                    {details.chiTiet.map((d, idx) => (
                      <tr key={idx}>
                        <td>
                          <span className={`badge ${d.loai === 'Dịch vụ' ? 'bg-info text-dark' : 'bg-primary'}`}>{d.loai}</span>
                        </td>
                        <td className="fw-bold">{d.tenDichVuThuoc}</td>
                        <td className="text-center">{d.soLuong}</td>
                        <td className="text-end">{d.donGia.toLocaleString('vi-VN')} đ</td>
                        <td className="text-end text-success">{d.bhytChiTra.toLocaleString('vi-VN')} đ</td>
                        <td className="text-end fw-bold text-danger">{d.thanhTien.toLocaleString('vi-VN')} đ</td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}

            <div className="row justify-content-end">
              <div className="col-md-6 col-lg-5">
                <div className="card border-primary bg-primary-subtle border-opacity-25 shadow-sm">
                  <div className="card-body">
                    <div className="d-flex justify-content-between mb-2">
                      <span className="text-muted fw-bold">Tổng tiền gốc:</span>
                      <span>{selectedInvoice.tongTienGoc.toLocaleString('vi-VN')} đ</span>
                    </div>
                    <div className="d-flex justify-content-between mb-2">
                      <span className="text-success fw-bold">Tổng BHYT chi trả:</span>
                      <span className="text-success">-{selectedInvoice.tongTienBHYTChiTra.toLocaleString('vi-VN')} đ</span>
                    </div>
                    <hr className="border-secondary opacity-25" />
                    <div className="d-flex justify-content-between align-items-center">
                      <span className="fw-bold fs-5 text-primary">BN CẦN THANH TOÁN:</span>
                      <span className="fw-bold fs-4 text-danger">{selectedInvoice.tongTienBenhNhanTra.toLocaleString('vi-VN')} đ</span>
                    </div>
                  </div>
                </div>

                {selectedInvoice.trangThaiThanhToan === 'Chưa thanh toán' && (
                  <div className="d-grid mt-4">
                    <button 
                      className="btn btn-success btn-lg rounded-pill fw-bold d-flex align-items-center justify-content-center"
                      onClick={() => handleThanhToanOnline(selectedInvoice.maHD)}
                      disabled={paying}
                    >
                      {paying ? 'Đang chuyển hướng...' : <><FiCreditCard className="me-2" size={20}/> Thanh toán Online VNPay</>}
                    </button>
                  </div>
                )}
              </div>
            </div>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="p-4">
      <h3 className="fw-bold mb-4">Hóa đơn & Thanh toán</h3>
      
      <div className="card border-0 shadow-sm rounded-4">
        <div className="card-body p-4">
          {invoices.length === 0 ? (
            <div className="text-center py-5 text-muted">
              <FiDollarSign size={64} className="mb-3 opacity-50" />
              <h5 className="fw-bold text-dark">Chưa có hóa đơn</h5>
              <p>Bạn không có hóa đơn dịch vụ nào cần thanh toán.</p>
            </div>
          ) : (
            <div className="table-responsive">
              <table className="table table-hover align-middle">
                <thead className="table-light">
                  <tr>
                    <th>Mã Hóa Đơn</th>
                    <th>Ngày Khám</th>
                    <th>Tổng Tiền</th>
                    <th>BHYT Trả</th>
                    <th>BN Trả</th>
                    <th>Trạng thái</th>
                    <th>Thao tác</th>
                  </tr>
                </thead>
                <tbody>
                  {invoices.map(hd => (
                    <tr key={hd.maHD}>
                      <td className="fw-bold text-primary">#{hd.maHD}</td>
                      <td>{hd.ngayKham ? new Date(hd.ngayKham).toLocaleDateString('vi-VN') : '-'}</td>
                      <td>{hd.tongTienGoc.toLocaleString('vi-VN')} đ</td>
                      <td className="text-success">{hd.tongTienBHYTChiTra.toLocaleString('vi-VN')} đ</td>
                      <td className="fw-bold text-danger">{hd.tongTienBenhNhanTra.toLocaleString('vi-VN')} đ</td>
                      <td>
                        <span className={`badge ${hd.trangThaiThanhToan === 'Đã thanh toán' ? 'bg-success' : 'bg-warning text-dark'}`}>
                          {hd.trangThaiThanhToan}
                        </span>
                      </td>
                      <td>
                        <button className="btn btn-sm btn-outline-primary" onClick={() => handleViewDetails(hd)}>
                          <FiEye className="me-1" /> Chi tiết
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

export default Invoices;
