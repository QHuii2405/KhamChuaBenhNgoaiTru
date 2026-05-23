import { useState, useEffect } from 'react';
import { FiUsers, FiEdit2, FiTrash2, FiPlus } from 'react-icons/fi';
import api from '../../services/api';

const BenhNhanPage = () => {
  const [patients, setPatients] = useState([]);
  const [loading, setLoading] = useState(false);

  // Form state
  const [showForm, setShowForm] = useState(false);
  const [isEditing, setIsEditing] = useState(false);
  const [formData, setFormData] = useState({
    maBN: '', hoTen: '', gioiTinh: 'Nam', ngaySinh: '1990-01-01',
    sdt: '', diaChi: '', cccd: '', bhyt: false, soTheBHYT: ''
  });

  useEffect(() => {
    loadPatients();
  }, []);

  const loadPatients = async () => {
    setLoading(true);
    try {
      const res = await api.get('/BenhNhanApi');
      setPatients(res.data);
    } catch (err) {
      alert('Không thể tải danh sách bệnh nhân');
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
      maBN: '', hoTen: '', gioiTinh: 'Nam', ngaySinh: '1990-01-01',
      sdt: '', diaChi: '', cccd: '', bhyt: false, soTheBHYT: ''
    });
    setShowForm(true);
  };

  const openEditForm = (patient) => {
    setIsEditing(true);
    setFormData({
      ...patient,
      ngaySinh: patient.ngaySinh.split('T')[0] // format for input type="date"
    });
    setShowForm(true);
  };

  const handleDelete = async (id) => {
    if (window.confirm('Bạn có chắc chắn muốn xóa bệnh nhân này?')) {
      try {
        await api.delete(`/BenhNhanApi/${id}`);
        loadPatients();
      } catch (err) {
        alert('Lỗi khi xóa bệnh nhân!');
      }
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
      if (isEditing) {
        await api.put(`/BenhNhanApi/${formData.maBN}`, formData);
      } else {
        await api.post('/BenhNhanApi', formData);
      }
      setShowForm(false);
      loadPatients();
    } catch (err) {
      alert(err.response?.data?.message || 'Có lỗi xảy ra');
    }
  };

  return (
    <div className="glass-panel animate-fade-in" style={{ padding: '30px' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '24px' }}>
        <h2 style={{ color: 'var(--success-color)', display: 'flex', alignItems: 'center', gap: '10px' }}>
          <FiUsers /> Quản Lý Bệnh Nhân
        </h2>
        <button onClick={openAddForm} className="btn" style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
          <FiPlus /> Thêm Mới
        </button>
      </div>

      {showForm && (
        <div style={{ background: 'rgba(255,255,255,0.05)', padding: '20px', borderRadius: '12px', marginBottom: '30px' }}>
          <h3 style={{ marginBottom: '15px' }}>{isEditing ? 'Sửa thông tin' : 'Thêm bệnh nhân mới'}</h3>
          <form onSubmit={handleSubmit} style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '15px' }}>
            <div className="form-group">
              <label>Mã Bệnh Nhân (VD: BN002)</label>
              <input type="text" name="maBN" className="form-control" value={formData.maBN} onChange={handleInputChange} disabled={isEditing} required />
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
              <label>CCCD</label>
              <input type="text" name="cccd" className="form-control" value={formData.cccd} onChange={handleInputChange} />
            </div>
            <div className="form-group" style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
              <input type="checkbox" name="bhyt" checked={formData.bhyt} onChange={handleInputChange} style={{ width: '20px', height: '20px' }} />
              <label style={{ margin: 0 }}>Có Bảo Hiểm Y Tế</label>
            </div>
            {formData.bhyt && (
              <div className="form-group">
                <label>Số Thẻ BHYT</label>
                <input type="text" name="soTheBHYT" className="form-control" value={formData.soTheBHYT} onChange={handleInputChange} />
              </div>
            )}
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
              <th style={{ padding: '12px' }}>Mã BN</th>
              <th style={{ padding: '12px' }}>Họ Tên</th>
              <th style={{ padding: '12px' }}>Giới Tính</th>
              <th style={{ padding: '12px' }}>Ngày Sinh</th>
              <th style={{ padding: '12px' }}>BHYT</th>
              <th style={{ padding: '12px', textAlign: 'center' }}>Thao tác</th>
            </tr>
          </thead>
          <tbody>
            {patients.map(p => (
              <tr key={p.maBN} style={{ borderBottom: '1px solid var(--glass-border)' }}>
                <td style={{ padding: '12px' }}>{p.maBN}</td>
                <td style={{ padding: '12px' }}>{p.hoTen}</td>
                <td style={{ padding: '12px' }}>{p.gioiTinh}</td>
                <td style={{ padding: '12px' }}>{new Date(p.ngaySinh).toLocaleDateString('vi-VN')}</td>
                <td style={{ padding: '12px' }}>{p.bhyt ? 'Có' : 'Không'}</td>
                <td style={{ padding: '12px', display: 'flex', gap: '10px', justifyContent: 'center' }}>
                  <button onClick={() => openEditForm(p)} style={{ background: 'transparent', border: 'none', color: '#60a5fa', cursor: 'pointer', fontSize: '1.2rem' }}><FiEdit2 /></button>
                  <button onClick={() => handleDelete(p.maBN)} style={{ background: 'transparent', border: 'none', color: '#f87171', cursor: 'pointer', fontSize: '1.2rem' }}><FiTrash2 /></button>
                </td>
              </tr>
            ))}
            {patients.length === 0 && (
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

export default BenhNhanPage;
