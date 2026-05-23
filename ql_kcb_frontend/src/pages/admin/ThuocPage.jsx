import { useState, useEffect } from 'react';
import { FiBox, FiEdit2, FiTrash2, FiPlus } from 'react-icons/fi';
import api from '../../services/api';

const ThuocPage = () => {
  const [medicines, setMedicines] = useState([]);
  const [loading, setLoading] = useState(false);
  const [showForm, setShowForm] = useState(false);
  const [isEditing, setIsEditing] = useState(false);
  const [formData, setFormData] = useState({
    maThuoc: '', tenThuoc: '', quyCach: '', donViCoBan: 'Viên',
    duongDung: 'Uống', giaBan: 0, coBHYT: true, trangThai: true
  });

  useEffect(() => { loadData(); }, []);

  const loadData = async () => {
    setLoading(true);
    try {
      const res = await api.get('/ThuocApi');
      setMedicines(res.data);
    } catch (err) { alert('Không thể tải dữ liệu thuốc'); }
    setLoading(false);
  };

  const handleChange = (e) => {
    const value = e.target.type === 'checkbox' ? e.target.checked : e.target.value;
    setFormData({ ...formData, [e.target.name]: value });
  };

  const openAdd = () => {
    setIsEditing(false);
    setFormData({ maThuoc: '', tenThuoc: '', quyCach: '', donViCoBan: 'Viên', duongDung: 'Uống', giaBan: 0, coBHYT: true, trangThai: true });
    setShowForm(true);
  };

  const openEdit = (item) => {
    setIsEditing(true);
    setFormData(item);
    setShowForm(true);
  };

  const handleDelete = async (id) => {
    if (window.confirm('Xóa thuốc này?')) {
      await api.delete(`/ThuocApi/${id}`);
      loadData();
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (isEditing) await api.put(`/ThuocApi/${formData.maThuoc}`, formData);
    else await api.post('/ThuocApi', formData);
    setShowForm(false);
    loadData();
  };

  return (
    <div className="animate-fade-in" style={{ padding: '30px' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '20px' }}>
        <h2 style={{ color: 'var(--success-color)', display: 'flex', alignItems: 'center', gap: '10px' }}><FiBox /> Quản Lý Thuốc</h2>
        <button onClick={openAdd} className="btn"><FiPlus /> Thêm Thuốc</button>
      </div>

      {showForm && (
        <div className="glass-panel" style={{ padding: '20px', marginBottom: '20px' }}>
          <form onSubmit={handleSubmit} style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '15px' }}>
            <div className="form-group"><label>Mã Thuốc</label><input type="text" name="maThuoc" className="form-control" value={formData.maThuoc} onChange={handleChange} disabled={isEditing} required /></div>
            <div className="form-group"><label>Tên Thuốc</label><input type="text" name="tenThuoc" className="form-control" value={formData.tenThuoc} onChange={handleChange} required /></div>
            <div className="form-group"><label>Đơn Vị</label><input type="text" name="donViCoBan" className="form-control" value={formData.donViCoBan} onChange={handleChange} /></div>
            <div className="form-group"><label>Đường Dùng</label><input type="text" name="duongDung" className="form-control" value={formData.duongDung} onChange={handleChange} /></div>
            <div className="form-group"><label>Giá Bán (VNĐ)</label><input type="number" name="giaBan" className="form-control" value={formData.giaBan} onChange={handleChange} /></div>
            <div className="form-group" style={{ display: 'flex', gap: '20px', alignItems: 'center' }}>
              <label><input type="checkbox" name="coBHYT" checked={formData.coBHYT} onChange={handleChange} /> Có BHYT</label>
              <label><input type="checkbox" name="trangThai" checked={formData.trangThai} onChange={handleChange} /> Đang bán</label>
            </div>
            <div style={{ gridColumn: '1 / -1', display: 'flex', gap: '10px' }}>
              <button type="submit" className="btn">Lưu</button>
              <button type="button" className="btn" style={{ background: '#64748b' }} onClick={() => setShowForm(false)}>Hủy</button>
            </div>
          </form>
        </div>
      )}

      <table className="glass-panel" style={{ width: '100%', borderCollapse: 'collapse' }}>
        <thead><tr style={{ background: 'rgba(255,255,255,0.1)', textAlign: 'left' }}><th style={{ padding: '12px' }}>Mã</th><th style={{ padding: '12px' }}>Tên Thuốc</th><th style={{ padding: '12px' }}>Đơn vị</th><th style={{ padding: '12px' }}>Giá Bán</th><th style={{ padding: '12px' }}>BHYT</th><th style={{ padding: '12px' }}>Thao tác</th></tr></thead>
        <tbody>
          {medicines.map(t => (
            <tr key={t.maThuoc} style={{ borderBottom: '1px solid var(--glass-border)' }}>
              <td style={{ padding: '12px' }}>{t.maThuoc}</td>
              <td style={{ padding: '12px' }}>{t.tenThuoc}</td>
              <td style={{ padding: '12px' }}>{t.donViCoBan}</td>
              <td style={{ padding: '12px' }}>{t.giaBan?.toLocaleString()} đ</td>
              <td style={{ padding: '12px' }}>{t.coBHYT ? 'Có' : 'Không'}</td>
              <td style={{ padding: '12px', display: 'flex', gap: '10px' }}>
                <button onClick={() => openEdit(t)} style={{ background: 'transparent', border: 'none', color: '#60a5fa', cursor: 'pointer' }}><FiEdit2 /></button>
                <button onClick={() => handleDelete(t.maThuoc)} style={{ background: 'transparent', border: 'none', color: '#f87171', cursor: 'pointer' }}><FiTrash2 /></button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};
export default ThuocPage;
