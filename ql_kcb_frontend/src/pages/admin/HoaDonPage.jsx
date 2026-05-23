import { useState, useEffect } from 'react';
import { FiDollarSign, FiSearch, FiFileText } from 'react-icons/fi';
import api from '../../services/api';

const HoaDonPage = () => {
  const [hoaDons, setHoaDons] = useState([]);
  const [loading, setLoading] = useState(false);
  const [searchTerm, setSearchTerm] = useState('');
  
  // Modal state
  const [selectedHD, setSelectedHD] = useState(null);
  const [hdDetails, setHdDetails] = useState({ dichVu: [], thuoc: [] });

  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    setLoading(true);
    try {
      const res = await api.get('/HoaDonApi');
      setHoaDons(res.data);
    } catch (err) {
      console.error(err);
      alert('Không thể tải dữ liệu hóa đơn');
    }
    setLoading(false);
  };

  const viewDetails = async (hd) => {
    setSelectedHD(hd);
    try {
      const res = await api.get(`/HoaDonApi/${hd.maHD}/chi-tiet`);
      setHdDetails(res.data);
    } catch (err) {
      alert('Không thể tải chi tiết');
    }
  };

  const filteredHoaDon = hoaDons.filter(h => 
    h.maHD.toString().includes(searchTerm) || 
    h.maBN?.toLowerCase().includes(searchTerm.toLowerCase())
  );

  return (
    <div className="animate-fade-in" style={{ padding: '30px' }}>
      <h2 style={{ marginBottom: '24px', color: 'var(--success-color)', display: 'flex', alignItems: 'center', gap: '10px' }}>
        <FiDollarSign /> Quản Lý Hóa Đơn & Tài Chính
      </h2>

      <div className="glass-panel" style={{ padding: '20px' }}>
        <div style={{ display: 'flex', gap: '10px', marginBottom: '20px' }}>
          <div style={{ display: 'flex', alignItems: 'center', background: 'rgba(255,255,255,0.05)', padding: '10px 15px', borderRadius: '8px', flex: 1, border: '1px solid var(--glass-border)' }}>
            <FiSearch style={{ color: 'var(--text-muted)', marginRight: '10px' }} />
            <input 
              type="text" 
              placeholder="Tìm theo Mã HĐ hoặc Mã Bệnh Nhân..." 
              value={searchTerm}
              onChange={(e) => setSearchTerm(e.target.value)}
              style={{ background: 'transparent', border: 'none', color: 'white', width: '100%', outline: 'none' }}
            />
          </div>
        </div>

        {loading ? <p>Đang tải dữ liệu...</p> : (
          <table style={{ width: '100%', borderCollapse: 'collapse' }}>
            <thead>
              <tr style={{ background: 'rgba(255,255,255,0.1)', textAlign: 'left' }}>
                <th style={{ padding: '12px' }}>Mã HĐ</th>
                <th style={{ padding: '12px' }}>Mã BN</th>
                <th style={{ padding: '12px' }}>Ngày Thu</th>
                <th style={{ padding: '12px' }}>Bệnh Nhân Trả</th>
                <th style={{ padding: '12px' }}>BHYT Trả</th>
                <th style={{ padding: '12px' }}>Trạng Thái</th>
                <th style={{ padding: '12px' }}>Thao Tác</th>
              </tr>
            </thead>
            <tbody>
              {filteredHoaDon.map(h => (
                <tr key={h.maHD} style={{ borderBottom: '1px solid var(--glass-border)' }}>
                  <td style={{ padding: '12px' }}>HD{h.maHD}</td>
                  <td style={{ padding: '12px' }}>{h.maBN}</td>
                  <td style={{ padding: '12px' }}>{h.ngayThanhToan ? new Date(h.ngayThanhToan).toLocaleDateString() : '-'}</td>
                  <td style={{ padding: '12px', fontWeight: 'bold', color: 'var(--success-color)' }}>{h.tongTienBenhNhanTra?.toLocaleString()} đ</td>
                  <td style={{ padding: '12px' }}>{h.tongTienBHYTChiTra?.toLocaleString()} đ</td>
                  <td style={{ padding: '12px' }}>
                    <span style={{ padding: '4px 8px', borderRadius: '4px', background: h.trangThaiThanhToan === 'DaThanhToan' ? 'rgba(16, 185, 129, 0.2)' : 'rgba(245, 158, 11, 0.2)' }}>
                      {h.trangThaiThanhToan || 'Chưa thanh toán'}
                    </span>
                  </td>
                  <td style={{ padding: '12px' }}>
                    <button onClick={() => viewDetails(h)} className="btn btn-sm btn-outline"><FiFileText /> Chi tiết</button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      {/* Modal Chi Tiết */}
      {selectedHD && (
        <div style={{ position: 'fixed', top: 0, left: 0, right: 0, bottom: 0, background: 'rgba(0,0,0,0.7)', display: 'flex', justifyContent: 'center', alignItems: 'center', zIndex: 1000 }}>
          <div className="glass-panel" style={{ width: '800px', maxWidth: '90%', maxHeight: '90vh', overflowY: 'auto', padding: '30px' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '20px' }}>
              <h3 style={{ margin: 0 }}>Chi Tiết Hóa Đơn HD{selectedHD.maHD}</h3>
              <button className="btn btn-sm btn-outline" onClick={() => setSelectedHD(null)}>Đóng</button>
            </div>
            
            <div style={{ marginBottom: '20px' }}>
              <p>Mã Bệnh Nhân: {selectedHD.maBN}</p>
              <p>Ngày thanh toán: {selectedHD.ngayThanhToan ? new Date(selectedHD.ngayThanhToan).toLocaleString() : '-'}</p>
              <p>Tổng tiền Bệnh nhân cần trả: <strong style={{ color: 'var(--success-color)' }}>{selectedHD.tongTienBenhNhanTra?.toLocaleString()} đ</strong></p>
              <p>Bảo hiểm y tế chi trả: {selectedHD.tongTienBHYTChiTra?.toLocaleString()} đ</p>
            </div>

            <h4>Chi tiết dịch vụ</h4>
            <table style={{ width: '100%', borderCollapse: 'collapse', marginBottom: '20px', fontSize: '0.9em' }}>
              <thead><tr style={{ background: 'rgba(255,255,255,0.05)', textAlign: 'left' }}><th style={{ padding: '8px' }}>Mã DV</th><th style={{ padding: '8px' }}>Đơn Giá</th><th style={{ padding: '8px' }}>BHYT Chi Trả</th><th style={{ padding: '8px' }}>BN Trả</th></tr></thead>
              <tbody>
                {hdDetails.dichVu.map(dv => (
                  <tr key={dv.maCTHD} style={{ borderBottom: '1px solid rgba(255,255,255,0.1)' }}>
                    <td style={{ padding: '8px' }}>{dv.maDV}</td>
                    <td style={{ padding: '8px' }}>{dv.donGia?.toLocaleString()} đ</td>
                    <td style={{ padding: '8px' }}>{dv.tienBHYTChiTra?.toLocaleString()} đ</td>
                    <td style={{ padding: '8px' }}>{dv.tienBenhNhanTra?.toLocaleString()} đ</td>
                  </tr>
                ))}
                {hdDetails.dichVu.length === 0 && <tr><td colSpan="4" style={{ padding: '8px' }}>Không có</td></tr>}
              </tbody>
            </table>

            <h4>Chi tiết thuốc</h4>
            <table style={{ width: '100%', borderCollapse: 'collapse', fontSize: '0.9em' }}>
              <thead><tr style={{ background: 'rgba(255,255,255,0.05)', textAlign: 'left' }}><th style={{ padding: '8px' }}>Mã Đơn Thuốc</th><th style={{ padding: '8px' }}>Tổng Tiền Gốc</th><th style={{ padding: '8px' }}>BHYT Chi Trả</th><th style={{ padding: '8px' }}>BN Trả</th></tr></thead>
              <tbody>
                {hdDetails.thuoc.map(t => (
                  <tr key={t.maCTHD} style={{ borderBottom: '1px solid rgba(255,255,255,0.1)' }}>
                    <td style={{ padding: '8px' }}>{t.maDonThuoc}</td>
                    <td style={{ padding: '8px' }}>{t.tongTienGoc?.toLocaleString()} đ</td>
                    <td style={{ padding: '8px' }}>{t.tienBHYTChiTra?.toLocaleString()} đ</td>
                    <td style={{ padding: '8px' }}>{t.tienBenhNhanTra?.toLocaleString()} đ</td>
                  </tr>
                ))}
                {hdDetails.thuoc.length === 0 && <tr><td colSpan="4" style={{ padding: '8px' }}>Không có</td></tr>}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
};

export default HoaDonPage;
