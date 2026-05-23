import { useState, useEffect } from 'react';
import { FiArchive, FiCheck, FiX, FiInfo } from 'react-icons/fi';
import api from '../../services/api';

const KhoPage = () => {
  const [activeTab, setActiveTab] = useState('ton-kho');
  const [tonKho, setTonKho] = useState([]);
  const [phieuNhap, setPhieuNhap] = useState([]);
  const [phieuChuyen, setPhieuChuyen] = useState([]);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    loadData();
  }, [activeTab]);

  const loadData = async () => {
    setLoading(true);
    try {
      if (activeTab === 'ton-kho') {
        const res = await api.get('/QuanLyKhoApi/ton-kho');
        setTonKho(res.data);
      } else if (activeTab === 'phieu-nhap') {
        const res = await api.get('/QuanLyKhoApi/phieu-nhap');
        setPhieuNhap(res.data);
      } else if (activeTab === 'phieu-chuyen') {
        const res = await api.get('/QuanLyKhoApi/phieu-chuyen');
        setPhieuChuyen(res.data);
      }
    } catch (err) {
      console.error(err);
      alert('Không thể tải dữ liệu kho');
    }
    setLoading(false);
  };

  const handleAction = async (type, action, id) => {
    const confirmMsg = action === 'duyet' ? 'Duyệt phiếu này?' : 'Hủy phiếu này?';
    if (!window.confirm(confirmMsg)) return;

    try {
      const endpoint = type === 'nhap' ? 'phieu-nhap' : 'phieu-chuyen';
      await api.post(`/QuanLyKhoApi/${endpoint}/${id}/${action}`);
      alert('Thao tác thành công!');
      loadData();
    } catch (err) {
      alert(err.response?.data?.message || 'Có lỗi xảy ra');
    }
  };

  return (
    <div className="animate-fade-in" style={{ padding: '30px' }}>
      <h2 style={{ marginBottom: '24px', color: 'var(--success-color)', display: 'flex', alignItems: 'center', gap: '10px' }}>
        <FiArchive /> Quản Lý Kho Dược
      </h2>

      {/* Tabs */}
      <div style={{ display: 'flex', gap: '10px', marginBottom: '20px' }}>
        <button className={`btn ${activeTab === 'ton-kho' ? '' : 'btn-outline'}`} onClick={() => setActiveTab('ton-kho')}>Tồn Kho</button>
        <button className={`btn ${activeTab === 'phieu-nhap' ? '' : 'btn-outline'}`} onClick={() => setActiveTab('phieu-nhap')}>Phiếu Nhập</button>
        <button className={`btn ${activeTab === 'phieu-chuyen' ? '' : 'btn-outline'}`} onClick={() => setActiveTab('phieu-chuyen')}>Phiếu Chuyển</button>
      </div>

      <div className="glass-panel" style={{ padding: '20px' }}>
        {loading ? <p>Đang tải dữ liệu...</p> : (
          <>
            {activeTab === 'ton-kho' && (
              <table style={{ width: '100%', borderCollapse: 'collapse' }}>
                <thead><tr style={{ background: 'rgba(255,255,255,0.1)', textAlign: 'left' }}><th style={{ padding: '12px' }}>Mã Kho</th><th style={{ padding: '12px' }}>Mã Thuốc</th><th style={{ padding: '12px' }}>Số Lượng</th><th style={{ padding: '12px' }}>Giá Nhập</th></tr></thead>
                <tbody>
                  {tonKho.map(t => (
                    <tr key={t.maTonKho} style={{ borderBottom: '1px solid var(--glass-border)' }}>
                      <td style={{ padding: '12px' }}>{t.maKho}</td>
                      <td style={{ padding: '12px' }}>{t.maThuoc}</td>
                      <td style={{ padding: '12px', fontWeight: 'bold' }}>{t.soLuong}</td>
                      <td style={{ padding: '12px' }}>{t.giaNhap?.toLocaleString()} đ</td>
                    </tr>
                  ))}
                  {tonKho.length === 0 && <tr><td colSpan="4" style={{ padding: '20px', textAlign: 'center' }}>Không có dữ liệu</td></tr>}
                </tbody>
              </table>
            )}

            {activeTab === 'phieu-nhap' && (
              <table style={{ width: '100%', borderCollapse: 'collapse' }}>
                <thead><tr style={{ background: 'rgba(255,255,255,0.1)', textAlign: 'left' }}><th style={{ padding: '12px' }}>Mã Phiếu</th><th style={{ padding: '12px' }}>Ngày Lập</th><th style={{ padding: '12px' }}>Người Lập</th><th style={{ padding: '12px' }}>Trạng Thái</th><th style={{ padding: '12px' }}>Thao Tác</th></tr></thead>
                <tbody>
                  {phieuNhap.map(p => (
                    <tr key={p.maPhieuNhap} style={{ borderBottom: '1px solid var(--glass-border)' }}>
                      <td style={{ padding: '12px' }}>PN{p.maPhieuNhap}</td>
                      <td style={{ padding: '12px' }}>{new Date(p.ngayLap).toLocaleDateString()}</td>
                      <td style={{ padding: '12px' }}>{p.maNV || 'Chưa duyệt'}</td>
                      <td style={{ padding: '12px' }}>
                        <span style={{ padding: '4px 8px', borderRadius: '4px', background: p.trangThai === 'DaDuyet' ? 'rgba(16, 185, 129, 0.2)' : p.trangThai === 'ChoDuyet' ? 'rgba(245, 158, 11, 0.2)' : 'rgba(239, 68, 68, 0.2)' }}>
                          {p.trangThai}
                        </span>
                      </td>
                      <td style={{ padding: '12px', display: 'flex', gap: '10px' }}>
                        {p.trangThai === 'ChoDuyet' && (
                          <>
                            <button onClick={() => handleAction('nhap', 'duyet', p.maPhieuNhap)} className="btn btn-sm" style={{ background: '#10b981' }}><FiCheck /> Duyệt</button>
                            <button onClick={() => handleAction('nhap', 'huy', p.maPhieuNhap)} className="btn btn-sm" style={{ background: '#ef4444' }}><FiX /> Hủy</button>
                          </>
                        )}
                        <button className="btn btn-sm btn-outline"><FiInfo /> Chi tiết</button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}

            {activeTab === 'phieu-chuyen' && (
              <table style={{ width: '100%', borderCollapse: 'collapse' }}>
                <thead><tr style={{ background: 'rgba(255,255,255,0.1)', textAlign: 'left' }}><th style={{ padding: '12px' }}>Mã PC</th><th style={{ padding: '12px' }}>Từ Kho</th><th style={{ padding: '12px' }}>Đến Kho</th><th style={{ padding: '12px' }}>Trạng Thái</th><th style={{ padding: '12px' }}>Thao Tác</th></tr></thead>
                <tbody>
                  {phieuChuyen.map(p => (
                    <tr key={p.maPhieuChuyen} style={{ borderBottom: '1px solid var(--glass-border)' }}>
                      <td style={{ padding: '12px' }}>PC{p.maPhieuChuyen}</td>
                      <td style={{ padding: '12px' }}>Kho {p.maKhoXuat}</td>
                      <td style={{ padding: '12px' }}>Kho {p.maKhoNhap}</td>
                      <td style={{ padding: '12px' }}>
                        <span style={{ padding: '4px 8px', borderRadius: '4px', background: p.trangThai === 'DaDuyet' ? 'rgba(16, 185, 129, 0.2)' : p.trangThai === 'ChoDuyet' ? 'rgba(245, 158, 11, 0.2)' : 'rgba(239, 68, 68, 0.2)' }}>
                          {p.trangThai}
                        </span>
                      </td>
                      <td style={{ padding: '12px', display: 'flex', gap: '10px' }}>
                        {p.trangThai === 'ChoDuyet' && (
                          <>
                            <button onClick={() => handleAction('chuyen', 'duyet', p.maPhieuChuyen)} className="btn btn-sm" style={{ background: '#10b981' }}><FiCheck /> Duyệt</button>
                            <button onClick={() => handleAction('chuyen', 'huy', p.maPhieuChuyen)} className="btn btn-sm" style={{ background: '#ef4444' }}><FiX /> Hủy</button>
                          </>
                        )}
                        <button className="btn btn-sm btn-outline"><FiInfo /> Chi tiết</button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </>
        )}
      </div>
    </div>
  );
};

export default KhoPage;
