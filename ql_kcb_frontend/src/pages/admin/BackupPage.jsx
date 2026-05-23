import { useState, useEffect } from 'react';
import { FiDatabase, FiDownload, FiRefreshCw, FiClock } from 'react-icons/fi';
import api from '../../services/api';

const BackupPage = () => {
  const [backups, setBackups] = useState([]);
  const [loading, setLoading] = useState(false);
  const [actionLoading, setActionLoading] = useState(false);

  useEffect(() => {
    loadBackups();
  }, []);

  const loadBackups = async () => {
    setLoading(true);
    try {
      const res = await api.get('/BackupApi');
      setBackups(res.data);
    } catch (err) {
      console.error(err);
    }
    setLoading(false);
  };

  const handleBackup = async (type) => {
    setActionLoading(true);
    try {
      await api.post(`/BackupApi/create?type=${type}`);
      alert(`Sao lưu ${type} thành công!`);
      loadBackups();
    } catch (err) {
      alert('Lỗi khi sao lưu dữ liệu.');
    }
    setActionLoading(false);
  };

  const handleRestore = async (fileName) => {
    if (!window.confirm(`CẢNH BÁO: Dữ liệu hiện tại sẽ bị ghi đè bởi bản sao lưu "${fileName}". Bạn có chắc chắn muốn phục hồi không?`)) {
      return;
    }
    
    setActionLoading(true);
    try {
      await api.post(`/BackupApi/restore?fileName=${fileName}`);
      alert('Phục hồi dữ liệu thành công!');
    } catch (err) {
      alert('Lỗi khi phục hồi dữ liệu.');
    }
    setActionLoading(false);
  };

  return (
    <div className="animate-fade-in" style={{ padding: '30px' }}>
      <h2 style={{ marginBottom: '24px', color: 'var(--success-color)', display: 'flex', alignItems: 'center', gap: '10px' }}>
        <FiDatabase /> Quản Lý Sao Lưu & Phục Hồi Dữ Liệu
      </h2>

      <div style={{ display: 'grid', gridTemplateColumns: '1fr 2fr', gap: '20px' }}>
        {/* Bảng điều khiển Backup */}
        <div className="glass-panel" style={{ padding: '20px' }}>
          <h3>Tạo Bản Sao Lưu (Backup)</h3>
          <p style={{ color: 'var(--text-muted)', marginBottom: '20px' }}>
            Tạo bản sao lưu an toàn cho hệ thống. Nên thực hiện định kỳ để tránh mất mát dữ liệu.
          </p>
          
          <button 
            className="btn" 
            style={{ width: '100%', marginBottom: '15px', display: 'flex', justifyContent: 'center', gap: '10px' }}
            onClick={() => handleBackup('FULL')}
            disabled={actionLoading}
          >
            {actionLoading ? <FiRefreshCw className="spin" /> : <FiDownload />}
            Sao lưu toàn bộ (Full Backup)
          </button>
          
          <button 
            className="btn btn-outline" 
            style={{ width: '100%', display: 'flex', justifyContent: 'center', gap: '10px' }}
            onClick={() => handleBackup('DIFF')}
            disabled={actionLoading}
          >
            {actionLoading ? <FiRefreshCw className="spin" /> : <FiClock />}
            Sao lưu thay đổi (Differential)
          </button>
        </div>

        {/* Danh sách Backup */}
        <div className="glass-panel" style={{ padding: '20px' }}>
          <h3>Danh sách các bản sao lưu</h3>
          {loading ? <p>Đang tải...</p> : (
            <table style={{ width: '100%', borderCollapse: 'collapse', marginTop: '15px' }}>
              <thead>
                <tr style={{ background: 'rgba(255,255,255,0.1)', textAlign: 'left' }}>
                  <th style={{ padding: '12px' }}>Tên File</th>
                  <th style={{ padding: '12px' }}>Ngày Tạo</th>
                  <th style={{ padding: '12px' }}>Dung Lượng</th>
                  <th style={{ padding: '12px' }}>Thao Tác</th>
                </tr>
              </thead>
              <tbody>
                {backups.map(b => (
                  <tr key={b.fileName} style={{ borderBottom: '1px solid var(--glass-border)' }}>
                    <td style={{ padding: '12px' }}>{b.fileName}</td>
                    <td style={{ padding: '12px' }}>{new Date(b.createdDate).toLocaleString()}</td>
                    <td style={{ padding: '12px' }}>{(b.sizeBytes / 1024 / 1024).toFixed(2)} MB</td>
                    <td style={{ padding: '12px' }}>
                      <button 
                        onClick={() => handleRestore(b.fileName)}
                        className="btn btn-sm btn-outline" 
                        style={{ color: '#ef4444', borderColor: '#ef4444' }}
                        disabled={actionLoading}
                      >
                        <FiRefreshCw style={{ marginRight: '5px' }}/> Phục hồi
                      </button>
                    </td>
                  </tr>
                ))}
                {backups.length === 0 && <tr><td colSpan="4" style={{ padding: '20px', textAlign: 'center' }}>Chưa có bản sao lưu nào</td></tr>}
              </tbody>
            </table>
          )}
        </div>
      </div>
    </div>
  );
};

export default BackupPage;
