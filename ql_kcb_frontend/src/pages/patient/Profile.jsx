import React, { useState, useEffect } from 'react';
import { FiUser, FiSave } from 'react-icons/fi';
import api from '../../services/api';

const Profile = () => {
  const [profile, setProfile] = useState(null);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [message, setMessage] = useState('');
  const [error, setError] = useState('');

  useEffect(() => {
    const fetchProfile = async () => {
      try {
        const response = await api.get('/BenhNhanPortalApi/profile');
        setProfile(response.data);
      } catch (err) {
        setError('Không thể tải thông tin hồ sơ.');
        console.error(err);
      } finally {
        setLoading(false);
      }
    };
    fetchProfile();
  }, []);

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target;
    setProfile(prev => ({
      ...prev,
      [name]: type === 'checkbox' ? checked : value
    }));
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setSaving(true);
    setMessage('');
    setError('');
    
    try {
      await api.put('/BenhNhanPortalApi/profile', profile);
      setMessage('Cập nhật hồ sơ thành công!');
    } catch (err) {
      setError('Cập nhật thất bại. Vui lòng thử lại sau.');
      console.error(err);
    } finally {
      setSaving(false);
    }
  };

  if (loading) return <div className="p-4 text-center">Đang tải hồ sơ...</div>;
  if (!profile) return <div className="p-4 text-danger">{error}</div>;

  return (
    <div className="p-4">
      <h3 className="fw-bold mb-4">Hồ sơ cá nhân</h3>
      
      <div className="card border-0 shadow-sm rounded-4">
        <div className="card-body p-4 p-md-5">
          {message && <div className="alert alert-success">{message}</div>}
          {error && <div className="alert alert-danger">{error}</div>}
          
          <form onSubmit={handleSubmit}>
            <div className="row g-4">
              <div className="col-md-6">
                <label className="form-label text-muted small fw-bold">Mã Bệnh Nhân</label>
                <input type="text" className="form-control bg-light" value={profile.maBN} readOnly disabled />
              </div>
              <div className="col-md-6">
                <label className="form-label text-muted small fw-bold">Họ và tên</label>
                <input type="text" className="form-control" name="hoTen" value={profile.hoTen || ''} onChange={handleChange} required />
              </div>

              <div className="col-md-6">
                <label className="form-label text-muted small fw-bold">Ngày sinh</label>
                <input type="date" className="form-control" name="ngaySinh" 
                  value={profile.ngaySinh ? profile.ngaySinh.split('T')[0] : ''} 
                  onChange={handleChange} />
              </div>
              <div className="col-md-6">
                <label className="form-label text-muted small fw-bold">Giới tính</label>
                <select className="form-select" name="gioiTinh" value={profile.gioiTinh || ''} onChange={handleChange}>
                  <option value="">-- Chọn giới tính --</option>
                  <option value="Nam">Nam</option>
                  <option value="Nữ">Nữ</option>
                  <option value="Khác">Khác</option>
                </select>
              </div>

              <div className="col-md-6">
                <label className="form-label text-muted small fw-bold">Số điện thoại</label>
                <input type="tel" className="form-control" name="sdt" value={profile.sdt || ''} onChange={handleChange} />
              </div>
              <div className="col-md-6">
                <label className="form-label text-muted small fw-bold">Email</label>
                <input type="email" className="form-control" name="email" value={profile.email || ''} onChange={handleChange} />
              </div>

              <div className="col-md-6">
                <label className="form-label text-muted small fw-bold">CCCD/CMND</label>
                <input type="text" className="form-control" name="cccd" value={profile.cccd || ''} onChange={handleChange} />
              </div>
              <div className="col-md-6">
                <label className="form-label text-muted small fw-bold">Địa chỉ</label>
                <input type="text" className="form-control" name="diaChi" value={profile.diaChi || ''} onChange={handleChange} />
              </div>

              <div className="col-12 mt-4 pt-4 border-top">
                <h5 className="fw-bold mb-4">Thông tin Bảo hiểm Y tế</h5>
              </div>

              <div className="col-12 mb-2">
                <div className="form-check form-switch">
                  <input className="form-check-input" type="checkbox" id="flexSwitchBHYT" name="bhyt" checked={profile.bhyt} onChange={handleChange} />
                  <label className="form-check-label fw-bold ms-2" htmlFor="flexSwitchBHYT">Sử dụng thẻ BHYT</label>
                </div>
              </div>

              {profile.bhyt && (
                <>
                  <div className="col-md-4">
                    <label className="form-label text-muted small fw-bold">Số thẻ BHYT</label>
                    <input type="text" className="form-control" name="soTheBHYT" value={profile.soTheBHYT || ''} onChange={handleChange} />
                  </div>
                  <div className="col-md-4">
                    <label className="form-label text-muted small fw-bold">Hạn sử dụng</label>
                    <input type="date" className="form-control" name="hanSuDungBHYT" 
                      value={profile.hanSuDungBHYT ? profile.hanSuDungBHYT.split('T')[0] : ''} 
                      onChange={handleChange} />
                  </div>
                  <div className="col-md-2">
                    <label className="form-label text-muted small fw-bold">Mức hưởng (%)</label>
                    <input type="number" className="form-control" name="mucHuongBHYT" value={profile.mucHuongBHYT || ''} onChange={handleChange} />
                  </div>
                  <div className="col-md-2">
                    <label className="form-label text-muted small fw-bold">Tuyến khám</label>
                    <select className="form-select" name="tuyenKham" value={profile.tuyenKham || ''} onChange={handleChange}>
                      <option value="">-- Chọn --</option>
                      <option value="Đúng tuyến">Đúng tuyến</option>
                      <option value="Trái tuyến">Trái tuyến</option>
                    </select>
                  </div>
                </>
              )}

              <div className="col-12 mt-5 text-end">
                <button type="submit" className="btn btn-primary rounded-pill px-5 py-2 fw-bold d-inline-flex align-items-center" disabled={saving}>
                  {saving ? 'Đang lưu...' : <><FiSave className="me-2" /> Lưu thay đổi</>}
                </button>
              </div>
            </div>
          </form>
        </div>
      </div>
    </div>
  );
};

export default Profile;
