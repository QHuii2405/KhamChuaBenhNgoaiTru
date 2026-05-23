import { useState, useEffect } from 'react';
import { FiSettings, FiEdit2, FiTrash2, FiPlus } from 'react-icons/fi';
import api from '../../services/api';

const DichVuPage = () => {
  const [services, setServices] = useState([]);
  const [loading, setLoading] = useState(false);
  const [showForm, setShowForm] = useState(false);
  const [isEditing, setIsEditing] = useState(false);
  const [formData, setFormData] = useState({
    maDV: '', tenDV: '', maLoaiDV: 'KHAM', giaDichVu: 0, donViTinh: 'Lần', coBHYT: true, trangThai: true
  });

  useEffect(() => { loadData(); }, []);

  const loadData = async () => {
    setLoading(true);
    try {
      const res = await api.get('/DichVuApi');
      setServices(res.data);
    } catch (err) { alert('Không thể tải dữ liệu dịch vụ'); }
    setLoading(false);
  };

  const handleChange = (e) => {
    const value = e.target.type === 'checkbox' ? e.target.checked : e.target.value;
    setFormData({ ...formData, [e.target.name]: value });
  };

  const openAdd = () => {
    setIsEditing(false);
    setFormData({ maDV: '', tenDV: '', maLoaiDV: 'KHAM', giaDichVu: 0, donViTinh: 'Lần', coBHYT: true, trangThai: true });
    setShowForm(true);
  };

  const openEdit = (item) => {
    setIsEditing(true);
    setFormData(item);
    setShowForm(true);
  };

  const handleDelete = async (id) => {
    if (window.confirm('Xóa dịch vụ này?')) {
      await api.delete(`/DichVuApi/${id}`);
      loadData();
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (isEditing) await api.put(`/DichVuApi/${formData.maDV}`, formData);
    else await api.post('/DichVuApi', formData);
    setShowForm(false);
    loadData();
  };

  return (
    <div className="animate-fade-in" style={{ padding: '30px' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '20px' }}>
        <h2 style={{ color: 'var(--success-color)', display: 'flex', alignItems: 'center', gap: '10px' }}><FiSettings /> Quản Lý Dịch Vụ Cận Lâm Sàng</h2>
        <button onClick={openAdd} className="btn"><FiPlus /> Thêm Dịch Vụ</button>
      </div>

      {showForm && (
        <div className="glass-panel" style={{ padding: '20px', marginBottom: '20px' }}>
          <form onSubmit={handleSubmit} style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '15px' }}>
            <div className="form-group"><label>Mã Dịch Vụ</label><input type="text" name="maDV" className="form-control" value={formData.maDV} onChange={handleChange} disabled={isEditing} required /></div>
            <div className="form-group"><label>Tên Dịch Vụ</label><input type="text" name="tenDV" className="form-control" value={formData.tenDV} onChange={handleChange} required /></div>
            <div className="form-group"><label>Giá Dịch Vụ (VNĐ)</label><input type="number" name="giaDichVu" className="form-control" value={formData.giaDichVu} onChange={handleChange} /></div>
            <div className="form-group"><label>Đơn Vị Tính</label><input type="text" name="donViTinh" className="form-control" value={formData.donViTinh} onChange={handleChange} /></div>
            <div className="form-group" style={{ display: 'flex', gap: '20px', alignItems: 'center' }}>
              <label><input type="checkbox" name="coBHYT" checked={formData.coBHYT} onChange={handleChange} /> Có BHYT</label>
              <label><input type="checkbox" name="trangThai" checked={formData.trangThai} onChange={handleChange} /> Hoạt động</label>
            </div>
            <div style={{ gridColumn: '1 / -1', display: 'flex', gap: '10px' }}>
              <button type="submit" className="btn">Lưu</button>
              <button type="button" className="btn" style={{ background: '#64748b' }} onClick={() => setShowForm(false)}>Hủy</button>
            </div>
          </form>
        </div>
      )}

      <table className="glass-panel" style={{ width: '100%', borderCollapse: 'collapse' }}>
        <thead><tr style={{ background: 'rgba(255,255,255,0.1)', textAlign: 'left' }}><th style={{ padding: '12px' }}>Mã DV</th><th style={{ padding: '12px' }}>Tên Dịch Vụ</th><th style={{ padding: '12px' }}>Giá Tiền</th><th style={{ padding: '12px' }}>BHYT</th><th style={{ padding: '12px' }}>Thao tác</th></tr></thead>
        <tbody>
          {services.map(t => (
            <tr key={t.maDV} style={{ borderBottom: '1px solid var(--glass-border)' }}>
              <td style={{ padding: '12px' }}>{t.maDV}</td>
              <td style={{ padding: '12px' }}>{t.tenDV}</td>
              <td style={{ padding: '12px' }}>{t.giaDichVu?.toLocaleString()} đ</td>
              <td style={{ padding: '12px' }}>{t.coBHYT ? 'Có' : 'Không'}</td>
              <td style={{ padding: '12px', display: 'flex', gap: '10px' }}>
                <button onClick={() => openEdit(t)} style={{ background: 'transparent', border: 'none', color: '#60a5fa', cursor: 'pointer' }}><FiEdit2 /></button>
                <button onClick={() => handleDelete(t.maDV)} style={{ background: 'transparent', border: 'none', color: '#f87171', cursor: 'pointer' }}><FiTrash2 /></button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};
export default DichVuPage;
