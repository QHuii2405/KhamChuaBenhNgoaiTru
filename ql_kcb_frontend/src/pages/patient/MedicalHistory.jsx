import React, { useState, useEffect } from 'react';
import { FiActivity, FiSearch } from 'react-icons/fi';
import api from '../../services/api';

const MedicalHistory = () => {
  const [history, setHistory] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [searchTerm, setSearchTerm] = useState('');

  useEffect(() => {
    const fetchHistory = async () => {
      try {
        const res = await api.get('/BenhNhanPortalApi/lich-su-kham');
        setHistory(res.data);
      } catch (err) {
        setError('Không thể tải lịch sử khám bệnh.');
        console.error(err);
      } finally {
        setLoading(false);
      }
    };
    fetchHistory();
  }, []);

  const filteredHistory = history.filter(h => 
    (h.tenKhoa && h.tenKhoa.toLowerCase().includes(searchTerm.toLowerCase())) ||
    (h.tenBacSi && h.tenBacSi.toLowerCase().includes(searchTerm.toLowerCase())) ||
    (h.lyDoDenKham && h.lyDoDenKham.toLowerCase().includes(searchTerm.toLowerCase()))
  );

  if (loading) return <div className="p-4 text-center">Đang tải lịch sử...</div>;
  if (error) return <div className="p-4 text-danger">{error}</div>;

  return (
    <div className="p-4">
      <div className="d-flex justify-content-between align-items-center mb-4 flex-wrap gap-3">
        <h3 className="fw-bold mb-0">Lịch sử khám bệnh</h3>
        <div className="input-group" style={{ maxWidth: '300px' }}>
          <span className="input-group-text bg-white border-end-0"><FiSearch /></span>
          <input 
            type="text" 
            className="form-control border-start-0 ps-0" 
            placeholder="Tìm kiếm..." 
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
        </div>
      </div>
      
      <div className="card border-0 shadow-sm rounded-4">
        <div className="card-body p-4">
          {filteredHistory.length === 0 ? (
            <div className="text-center py-5 text-muted">
              <FiActivity size={64} className="mb-3 opacity-50" />
              <h5 className="fw-bold text-dark">Chưa có dữ liệu</h5>
              <p>Bạn chưa có lịch sử khám bệnh nào hoặc không tìm thấy kết quả phù hợp.</p>
            </div>
          ) : (
            <div className="table-responsive">
              <table className="table table-hover align-middle">
                <thead className="table-light">
                  <tr>
                    <th>Mã Phiếu Khám</th>
                    <th>Ngày khám</th>
                    <th>Lý do đến khám</th>
                    <th>Chuyên khoa</th>
                    <th>Bác sĩ</th>
                    <th>Kết luận</th>
                    <th>Trạng thái</th>
                  </tr>
                </thead>
                <tbody>
                  {filteredHistory.map(h => (
                    <tr key={h.maPhieuKhamBenh}>
                      <td className="fw-bold text-primary">#{h.maPhieuKhamBenh}</td>
                      <td>{h.ngayKham ? new Date(h.ngayKham).toLocaleDateString('vi-VN') : '-'}</td>
                      <td>{h.lyDoDenKham || '-'}</td>
                      <td>{h.tenKhoa || '-'}</td>
                      <td>{h.tenBacSi || '-'}</td>
                      <td style={{ maxWidth: '200px' }} className="text-truncate" title={h.ketLuan}>
                        {h.ketLuan || '-'}
                      </td>
                      <td>
                        <span className={`badge ${h.trangThai === 'Đã hoàn thành' ? 'bg-success' : 'bg-secondary'}`}>
                          {h.trangThai}
                        </span>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </div>
      </div>
    </div>
  );
};

export default MedicalHistory;
