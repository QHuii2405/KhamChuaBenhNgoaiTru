import React, { useState, useEffect } from 'react';
import { FiCalendar, FiClock, FiCheckCircle } from 'react-icons/fi';
import api from '../../services/api';

const Booking = () => {
  const [services, setServices] = useState([]);
  const [slots, setSlots] = useState([]);
  const [loadingServices, setLoadingServices] = useState(true);
  const [loadingSlots, setLoadingSlots] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  
  const [successResult, setSuccessResult] = useState(null);
  const [error, setError] = useState('');

  const [formData, setFormData] = useState({
    maDV: '',
    ngayKham: new Date().toISOString().split('T')[0],
    maKhungGio: '',
    lyDo: ''
  });

  useEffect(() => {
    const fetchServices = async () => {
      try {
        const res = await api.get('/BenhNhanPortalApi/dich-vu');
        setServices(res.data);
      } catch (err) {
        console.error(err);
      } finally {
        setLoadingServices(false);
      }
    };
    fetchServices();
  }, []);

  useEffect(() => {
    if (!formData.ngayKham) return;
    const fetchSlots = async () => {
      setLoadingSlots(true);
      try {
        const res = await api.get(`/BenhNhanPortalApi/khung-gio?ngayKham=${formData.ngayKham}`);
        setSlots(res.data);
        setFormData(prev => ({ ...prev, maKhungGio: '' })); // reset slot when date changes
      } catch (err) {
        console.error(err);
      } finally {
        setLoadingSlots(false);
      }
    };
    fetchSlots();
  }, [formData.ngayKham]);

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
  };

  const handleSlotSelect = (slotId) => {
    setFormData(prev => ({ ...prev, maKhungGio: slotId }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!formData.maDV || !formData.maKhungGio) {
      setError('Vui lòng chọn dịch vụ và khung giờ khám.');
      return;
    }
    
    setError('');
    setSubmitting(true);
    try {
      const res = await api.post('/BenhNhanPortalApi/dat-lich', formData);
      if (res.data.success) {
        setSuccessResult(res.data);
      } else {
        setError(res.data.message || 'Lỗi khi đặt lịch.');
      }
    } catch (err) {
      setError(err.response?.data?.message || 'Có lỗi xảy ra khi kết nối máy chủ.');
      console.error(err);
    } finally {
      setSubmitting(false);
    }
  };

  if (successResult) {
    return (
      <div className="p-4 text-center">
        <div className="card border-0 shadow-sm rounded-4 p-5">
          <FiCheckCircle size={64} className="text-success mx-auto mb-4" />
          <h3 className="fw-bold text-success mb-3">Đặt lịch thành công!</h3>
          <p className="lead text-muted mb-4">{successResult.message}</p>
          <div className="bg-light p-4 rounded-4 d-inline-block mx-auto text-start mb-4">
            <p className="mb-2"><strong>Mã phiếu ĐK:</strong> #{successResult.maPhieuDK}</p>
            {successResult.tenQuay && <p className="mb-2"><strong>Quầy tiếp đón:</strong> {successResult.tenQuay}</p>}
            {successResult.maHD && <p className="mb-0"><strong>Mã hóa đơn:</strong> #{successResult.maHD} (Vui lòng thanh toán tại quầy hoặc mục Hóa đơn)</p>}
          </div>
          <br/>
          <button className="btn btn-primary rounded-pill px-4" onClick={() => { setSuccessResult(null); setFormData(prev => ({...prev, maKhungGio: ''})); }}>
            Đặt lịch khác
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="p-4">
      <h3 className="fw-bold mb-4">Đặt lịch khám mới</h3>
      
      <div className="card border-0 shadow-sm rounded-4">
        <div className="card-body p-4 p-md-5">
          {error && <div className="alert alert-danger">{error}</div>}
          
          <form onSubmit={handleSubmit}>
            <div className="row g-4">
              <div className="col-md-6">
                <label className="form-label fw-bold">Dịch vụ khám <span className="text-danger">*</span></label>
                <select className="form-select py-2" name="maDV" value={formData.maDV} onChange={handleChange} required disabled={loadingServices}>
                  <option value="">-- Chọn dịch vụ --</option>
                  {services.map(s => (
                    <option key={s.maDV} value={s.maDV}>{s.tenDV} ({s.giaDichVu.toLocaleString()} đ)</option>
                  ))}
                </select>
              </div>
              
              <div className="col-md-6">
                <label className="form-label fw-bold">Ngày khám <span className="text-danger">*</span></label>
                <input type="date" className="form-control py-2" name="ngayKham" 
                  value={formData.ngayKham} 
                  min={new Date().toISOString().split('T')[0]}
                  onChange={handleChange} required />
              </div>

              <div className="col-12">
                <label className="form-label fw-bold d-flex align-items-center mb-3">
                  Khung giờ <span className="text-danger ms-1">*</span>
                  {loadingSlots && <span className="spinner-border spinner-border-sm text-primary ms-3" role="status"></span>}
                </label>
                <div className="row g-3">
                  {!loadingSlots && slots.length === 0 && (
                    <div className="col-12 text-muted">Không có khung giờ nào trong ngày này.</div>
                  )}
                  {slots.map(slot => (
                    <div key={slot.maKhungGio} className="col-6 col-md-3">
                      <div 
                        className={`card text-center cursor-pointer h-100 ${slot.isFull ? 'bg-light border-light opacity-50' : (formData.maKhungGio === slot.maKhungGio ? 'border-primary bg-primary-subtle' : 'border-secondary-subtle hover-up')}`}
                        style={{ cursor: slot.isFull ? 'not-allowed' : 'pointer', transition: 'all 0.2s' }}
                        onClick={() => !slot.isFull && handleSlotSelect(slot.maKhungGio)}
                      >
                        <div className="card-body p-3">
                          <FiClock className={formData.maKhungGio === slot.maKhungGio ? 'text-primary mb-2' : 'text-muted mb-2'} size={20} />
                          <h6 className={`fw-bold mb-1 ${formData.maKhungGio === slot.maKhungGio ? 'text-primary' : 'text-dark'}`}>{slot.tenKhungGio}</h6>
                          <small className={(slot.isFull || slot.isPast) ? 'text-danger fw-bold' : 'text-success'}>
                            {slot.isPast ? 'Đã qua giờ' : (slot.isFull ? 'Đã kín chỗ' : `Còn ${slot.conTrong} chỗ`)}
                          </small>
                        </div>
                      </div>
                    </div>
                  ))}
                </div>
              </div>

              <div className="col-12">
                <label className="form-label fw-bold">Lý do khám / Triệu chứng</label>
                <textarea className="form-control" name="lyDo" rows="3" value={formData.lyDo} onChange={handleChange} placeholder="Mô tả triệu chứng để bác sĩ có thể chẩn đoán tốt hơn..."></textarea>
              </div>

              <div className="col-12 mt-4 text-center text-md-end">
                <button type="submit" className="btn btn-primary rounded-pill px-5 py-2 fw-bold" disabled={submitting}>
                  {submitting ? 'Đang xử lý...' : 'Xác nhận Đặt lịch'}
                </button>
              </div>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

export default Booking;
