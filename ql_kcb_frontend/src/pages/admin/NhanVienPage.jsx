import { useState, useEffect } from 'react';
import { FiUsers, FiEdit2, FiTrash2, FiPlus } from 'react-icons/fi';
import api from '../../services/api';

const NhanVienPage = () => {
  const [staffList, setStaffList] = useState([]);
  const [loading, setLoading] = useState(false);

  // Form state
  const [showForm, setShowForm] = useState(false);
  const [isEditing, setIsEditing] = useState(false);
  const [formData, setFormData] = useState({
    maNV: '', hoTen: '', gioiTinh: 'Nam', ngaySinh: '1990-01-01',
    sdt: '', email: '', diaChi: '', trangThai: true
  });

  useEffect(() => {
    loadStaff();
  }, []);

  const loadStaff = async () => {
    setLoading(true);
    try {
      const res = await api.get('/NhanVienApi');
      setStaffList(res.data);
    } catch (err) {
      alert('Không thể tải danh sách nhân viên');
    }
    setLoading(false);
  };

  const handleInputChange = (e) => {
    const value = e.target.type === 'checkbox' ? e.target.checked : e.target.value;
    setFormData({ ...formData, [e.target.name]: value });
  };

  const openAddForm = () => {
    setIsEditing(false);
    setFormData({
      maNV: '', hoTen: '', gioiTinh: 'Nam', ngaySinh: '1990-01-01',
      sdt: '', email: '', diaChi: '', trangThai: true
    });
    setShowForm(true);
  };

  const openEditForm = (staff) => {
    setIsEditing(true);
    setFormData({
      ...staff,
      ngaySinh: staff.ngaySinh ? staff.ngaySinh.split('T')[0] : ''
    });
    setShowForm(true);
  };

  const handleDelete = async (id) => {
    if (window.confirm('Bạn có chắc chắn muốn xóa nhân viên này?')) {
      try {
        await api.delete(`/NhanVienApi/${id}`);
        loadStaff();
      } catch (err) {
        alert('Lỗi khi xóa nhân viên!');
      }
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (isEditing) {
        await api.put(`/NhanVienApi/${formData.maNV}`, formData);
      } else {
        await api.post('/NhanVienApi', formData);
      }
      setShowForm(false);
      loadStaff();
    } catch (err) {
      alert(err.response?.data?.message || 'Có lỗi xảy ra');
    }
  };

  return (
    <div className="glass-panel animate-fade-in" style={{ padding: '30px' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '24px' }}>
        <h2 style={{ color: 'var(--success-color)', display: 'flex', alignItems: 'center', gap: '10px' }}>
          <FiUsers /> Quản Lý Nhân Viên
        </h2>
        <button onClick={openAddForm} className="btn" style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
          <FiPlus /> Thêm Mới
        </button>
      </div>

      {showForm && (
        <div style={{ background: 'rgba(255,255,255,0.05)', padding: '20px', borderRadius: '12px', marginBottom: '30px' }}>
          <h3 style={{ marginBottom: '15px' }}>{isEditing ? 'Sửa thông tin' : 'Thêm nhân viên mới'}</h3>
          <form onSubmit={handleSubmit} style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '15px' }}>
            <div className="form-group">
              <label>Mã Nhân Viên (VD: NV001)</label>
              <input type="text" name="maNV" className="form-control" value={formData.maNV} onChange={handleInputChange} disabled={isEditing} required />
            </div>
            <div className="form-group">
              <label>Họ Tên</label>
              <input type="text" name="hoTen" className="form-control" value={formData.hoTen} onChange={handleInputChange} required />
            </div>
            <div className="form-group">
              <label>Giới Tính</label>
              <select name="gioiTinh" className="form-control" value={formData.gioiTinh} onChange={handleInputChange}>
                <option value="Nam">Nam</option>
                <option value="Nữ">Nữ</option>
              </select>
            </div>
            <div className="form-group">
              <label>Ngày Sinh</label>
              <input type="date" name="ngaySinh" className="form-control" value={formData.ngaySinh} onChange={handleInputChange} required />
            </div>
            <div className="form-group">
              <label>Điện Thoại</label>
              <input type="text" name="sdt" className="form-control" value={formData.sdt} onChange={handleInputChange} />
            </div>
            <div className="form-group">
              <label>Email</label>
              <input type="email" name="email" className="form-control" value={formData.email} onChange={handleInputChange} />
            </div>
            <div className="form-group" style={{ gridColumn: '1 / -1' }}>
              <label>Địa Chỉ</label>
              <input type="text" name="diaChi" className="form-control" value={formData.diaChi} onChange={handleInputChange} />
            </div>
            <div className="form-group" style={{ display: 'flex', alignItems: 'center', gap: '10px', gridColumn: '1 / -1' }}>
              <input type="checkbox" name="trangThai" checked={formData.trangThai} onChange={handleInputChange} style={{ width: '20px', height: '20px' }} />
              <label style={{ margin: 0 }}>Đang làm việc (Trạng thái Active)</label>
            </div>
            <div style={{ gridColumn: '1 / -1', display: 'flex', gap: '10px' }}>
              <button type="submit" className="btn">Lưu Lại</button>
              <button type="button" className="btn" style={{ background: '#64748b' }} onClick={() => setShowForm(false)}>Hủy</button>
            </div>
          </form>
        </div>
      )}

      {loading ? (
        <p>Đang tải dữ liệu...</p>
      ) : (
        <table style={{ width: '100%', borderCollapse: 'collapse', marginTop: '10px' }}>
          <thead>
            <tr style={{ background: 'rgba(255,255,255,0.1)', textAlign: 'left' }}>
              <th style={{ padding: '12px' }}>Mã NV</th>
              <th style={{ padding: '12px' }}>Họ Tên</th>
              <th style={{ padding: '12px' }}>Giới Tính</th>
              <th style={{ padding: '12px' }}>SĐT</th>
              <th style={{ padding: '12px' }}>Trạng Thái</th>
              <th style={{ padding: '12px', textAlign: 'center' }}>Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {staffList.map(p => (
              <tr key={p.maNV} style={{ borderBottom: '1px solid var(--glass-border)' }}>
                <td style={{ padding: '12px' }}>{p.maNV}</td>
                <td style={{ padding: '12px' }}>{p.hoTen}</td>
                <td style={{ padding: '12px' }}>{p.gioiTinh}</td>
                <td style={{ padding: '12px' }}>{p.sdt}</td>
                <td style={{ padding: '12px' }}>
                  <span style={{ padding: '4px 8px', borderRadius: '4px', background: p.trangThai ? 'rgba(16, 185, 129, 0.2)' : 'rgba(239, 68, 68, 0.2)', color: p.trangThai ? '#34d399' : '#fca5a5', fontSize: '0.85rem' }}>
                    {p.trangThai ? 'Đang làm' : 'Đã nghỉ'}
                  </span>
                </td>
                <td style={{ padding: '12px', display: 'flex', gap: '10px', justifyContent: 'center' }}>
                  <button onClick={() => openEditForm(p)} style={{ background: 'transparent', border: 'none', color: '#60a5fa', cursor: 'pointer', fontSize: '1.2rem' }}><FiEdit2 /></button>
                  <button onClick={() => handleDelete(p.maNV)} style={{ background: 'transparent', border: 'none', color: '#f87171', cursor: 'pointer', fontSize: '1.2rem' }}><FiTrash2 /></button>
                </td>
              </tr>
            ))}
            {staffList.length === 0 && (
              <tr>
                <td colSpan="6" style={{ padding: '20px', textAlign: 'center', color: 'var(--text-muted)' }}>Chưa có dữ liệu</td>
              </tr>
            )}
          </tbody>
        </table>
      )}
    </div>
  );
};

export default NhanVienPage;
