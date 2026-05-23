import { useState, useEffect } from 'react';
import { FiHome, FiEdit2, FiTrash2, FiPlus } from 'react-icons/fi';
import api from '../../services/api';

const KhoaPhongPage = () => {
  const [departments, setDepartments] = useState([]);
  const [rooms, setRooms] = useState([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    setLoading(true);
    try {
      const [resKhoa, resPhong] = await Promise.all([
        api.get('/KhoaApi'),
        api.get('/PhongApi')
      ]);
      setDepartments(resKhoa.data);
      setRooms(resPhong.data);
    } catch (err) {
      alert('Không thể tải dữ liệu Khoa/Phòng');
    }
    setLoading(false);
  };

  // Khoa handlers
  const handleAddKhoa = async () => {
    const tenKhoa = prompt('Nhập tên khoa mới:');
    if (tenKhoa) {
      try {
        await api.post('/KhoaApi', { tenKhoa, trangThai: true });
        loadData();
      } catch (err) { alert('Lỗi khi thêm khoa'); }
    }
  };

  const handleDeleteKhoa = async (id) => {
    if (window.confirm('Xóa khoa này sẽ ảnh hưởng đến các phòng bên trong. Tiếp tục?')) {
      try {
        await api.delete(`/KhoaApi/${id}`);
        loadData();
      } catch (err) { alert('Lỗi khi xóa khoa'); }
    }
  };

  // Phong handlers
  const handleAddPhong = async () => {
    const tenPhong = prompt('Nhập tên phòng mới:');
    if (tenPhong) {
      try {
        await api.post('/PhongApi', { tenPhong, trangThai: true, maKhoa: departments[0]?.maKhoa });
        loadData();
      } catch (err) { alert('Lỗi khi thêm phòng'); }
    }
  };

  const handleDeletePhong = async (id) => {
    if (window.confirm('Xóa phòng này?')) {
      try {
        await api.delete(`/PhongApi/${id}`);
        loadData();
      } catch (err) { alert('Lỗi khi xóa phòng'); }
    }
  };

  return (
    <div className="animate-fade-in" style={{ padding: '30px' }}>
      <h2 style={{ marginBottom: '24px', color: 'var(--success-color)', display: 'flex', alignItems: 'center', gap: '10px' }}>
        <FiHome /> Quản Lý Khoa & Phòng
      </h2>

      <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '30px' }}>
        {/* Cột Khoa */}
        <div className="glass-panel" style={{ padding: '20px' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '15px' }}>
            <h3>Danh sách Khoa</h3>
            <button onClick={handleAddKhoa} className="btn btn-sm"><FiPlus /> Thêm Khoa</button>
          </div>
          <table style={{ width: '100%', borderCollapse: 'collapse' }}>
            <thead>
              <tr style={{ background: 'rgba(255,255,255,0.1)', textAlign: 'left' }}>
                <th style={{ padding: '10px' }}>ID</th>
                <th style={{ padding: '10px' }}>Tên Khoa</th>
                <th style={{ padding: '10px' }}>Trạng Thái</th>
                <th style={{ padding: '10px', textAlign: 'center' }}>Xóa</th>
              </tr>
            </thead>
            <tbody>
              {departments.map(k => (
                <tr key={k.maKhoa} style={{ borderBottom: '1px solid var(--glass-border)' }}>
                  <td style={{ padding: '10px' }}>{k.maKhoa}</td>
                  <td style={{ padding: '10px' }}>{k.tenKhoa}</td>
                  <td style={{ padding: '10px' }}>{k.trangThai ? 'Hoạt động' : 'Tạm dừng'}</td>
                  <td style={{ padding: '10px', textAlign: 'center' }}>
                    <button onClick={() => handleDeleteKhoa(k.maKhoa)} style={{ background: 'transparent', border: 'none', color: '#f87171', cursor: 'pointer' }}><FiTrash2 /></button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>

        {/* Cột Phòng */}
        <div className="glass-panel" style={{ padding: '20px' }}>
          <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '15px' }}>
            <h3>Danh sách Phòng</h3>
            <button onClick={handleAddPhong} className="btn btn-sm"><FiPlus /> Thêm Phòng</button>
          </div>
          <table style={{ width: '100%', borderCollapse: 'collapse' }}>
            <thead>
              <tr style={{ background: 'rgba(255,255,255,0.1)', textAlign: 'left' }}>
                <th style={{ padding: '10px' }}>ID</th>
                <th style={{ padding: '10px' }}>Tên Phòng</th>
                <th style={{ padding: '10px' }}>Thuộc Khoa</th>
                <th style={{ padding: '10px', textAlign: 'center' }}>Xóa</th>
              </tr>
            </thead>
            <tbody>
              {rooms.map(p => {
                const khoa = departments.find(k => k.maKhoa === p.maKhoa);
                return (
                  <tr key={p.maPhong} style={{ borderBottom: '1px solid var(--glass-border)' }}>
                    <td style={{ padding: '10px' }}>{p.maPhong}</td>
                    <td style={{ padding: '10px' }}>{p.tenPhong}</td>
                    <td style={{ padding: '10px' }}>{khoa ? khoa.tenKhoa : 'N/A'}</td>
                    <td style={{ padding: '10px', textAlign: 'center' }}>
                      <button onClick={() => handleDeletePhong(p.maPhong)} style={{ background: 'transparent', border: 'none', color: '#f87171', cursor: 'pointer' }}><FiTrash2 /></button>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};

export default KhoaPhongPage;
