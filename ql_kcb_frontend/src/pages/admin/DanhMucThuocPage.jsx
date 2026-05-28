import { useState, useEffect } from 'react';
import { FiList, FiEdit2, FiTrash2, FiPlus } from 'react-icons/fi';
import api from '../../services/api';
import { toast } from 'react-toastify';

const DanhMucThuocPage = () => {
  const [categories, setCategories] = useState([]);
  const [loading, setLoading] = useState(false);
  const [showForm, setShowForm] = useState(false);
  const [isEditing, setIsEditing] = useState(false);
  const [formData, setFormData] = useState({
    maDanhMuc: '', tenDanhMuc: '', moTa: ''
  });

  useEffect(() => { loadData(); }, []);

  const loadData = async () => {
    setLoading(true);
    try {
      const res = await api.get('/DanhMucThuocApi');
      setCategories(res.data);
    } catch (err) { toast.error('Không thể tải danh mục thuốc'); }
    setLoading(false);
  };

  const handleChange = (e) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const openAdd = () => {
    setIsEditing(false);
    setFormData({ maDanhMuc: '', tenDanhMuc: '', moTa: '' });
    setShowForm(true);
  };

  const openEdit = (item) => {
    setIsEditing(true);
    setFormData(item);
    setShowForm(true);
  };

  const handleDelete = async (id) => {
    if (window.confirm('Xóa loại thuốc này?')) {
        try {
            await api.delete(`/DanhMucThuocApi/${id}`);
            toast.success('Xóa thành công');
            loadData();
        } catch(err) {
            toast.error('Có lỗi xảy ra khi xóa');
        }
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    try {
        if (isEditing) {
            await api.put(`/DanhMucThuocApi/${formData.maDanhMuc}`, formData);
            toast.success('Cập nhật thành công');
        }
        else {
            await api.post('/DanhMucThuocApi', formData);
            toast.success('Thêm mới thành công');
        }
        setShowForm(false);
        loadData();
    } catch(err) {
        toast.error(err.response?.data?.message || 'Có lỗi xảy ra');
    }
  };

  return (
    <div className="animate-fade-in" style={{ padding: '30px' }}>
      <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '20px' }}>
        <h2 style={{ color: 'var(--success-color)', display: 'flex', alignItems: 'center', gap: '10px' }}><FiList /> Quản Lý Loại Thuốc</h2>
        <button onClick={openAdd} className="btn"><FiPlus /> Thêm Loại Thuốc</button>
      </div>

      {showForm && (
        <div className="glass-panel" style={{ padding: '20px', marginBottom: '20px' }}>
          <form onSubmit={handleSubmit} style={{ display: 'grid', gridTemplateColumns: '1fr', gap: '15px' }}>
            <div className="form-group"><label>Mã Loại Thuốc</label><input type="text" name="maDanhMuc" className="form-control" value={formData.maDanhMuc} onChange={handleChange} disabled={isEditing} required /></div>
            <div className="form-group"><label>Tên Loại Thuốc</label><input type="text" name="tenDanhMuc" className="form-control" value={formData.tenDanhMuc} onChange={handleChange} required /></div>
            <div className="form-group"><label>Mô Tả</label><textarea name="moTa" className="form-control" value={formData.moTa} onChange={handleChange} rows="3" /></div>
            <div style={{ display: 'flex', gap: '10px' }}>
              <button type="submit" className="btn">Lưu</button>
              <button type="button" className="btn" style={{ background: '#64748b' }} onClick={() => setShowForm(false)}>Hủy</button>
            </div>
          </form>
        </div>
      )}

      {loading ? <p>Đang tải...</p> : (
        <table className="glass-panel" style={{ width: '100%', borderCollapse: 'collapse' }}>
          <thead><tr style={{ background: 'rgba(255,255,255,0.1)', textAlign: 'left' }}><th style={{ padding: '12px' }}>Mã</th><th style={{ padding: '12px' }}>Tên Loại Thuốc</th><th style={{ padding: '12px' }}>Mô Tả</th><th style={{ padding: '12px' }}>Thao tác</th></tr></thead>
          <tbody>
            {categories.map(t => (
              <tr key={t.maDanhMuc} style={{ borderBottom: '1px solid var(--glass-border)' }}>
                <td style={{ padding: '12px' }}>{t.maDanhMuc}</td>
                <td style={{ padding: '12px' }}>{t.tenDanhMuc}</td>
                <td style={{ padding: '12px' }}>{t.moTa}</td>
                <td style={{ padding: '12px', display: 'flex', gap: '10px' }}>
                  <button onClick={() => openEdit(t)} style={{ background: 'transparent', border: 'none', color: '#60a5fa', cursor: 'pointer' }}><FiEdit2 /></button>
                  <button onClick={() => handleDelete(t.maDanhMuc)} style={{ background: 'transparent', border: 'none', color: '#f87171', cursor: 'pointer' }}><FiTrash2 /></button>
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      )}
    </div>
  );
};
export default DanhMucThuocPage;
