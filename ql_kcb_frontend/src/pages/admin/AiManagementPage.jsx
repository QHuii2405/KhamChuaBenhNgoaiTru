import { useState, useEffect } from 'react';
import { FiCpu, FiPlay, FiSettings, FiCheckCircle } from 'react-icons/fi';
import api from '../../services/api';

const AiManagementPage = () => {
  const [status, setStatus] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadStatus();
    const interval = setInterval(loadStatus, 5000);
    return () => clearInterval(interval);
  }, []);

  const loadStatus = async () => {
    try {
      const res = await api.get('/AiApi/status');
      setStatus(res.data);
    } catch (err) {
      console.error(err);
    }
    setLoading(false);
  };

  const handleTrain = async () => {
    if (!window.confirm("Bắt đầu tiến trình huấn luyện AI (có thể tốn tài nguyên server)?")) return;
    try {
      await api.post('/AiApi/train');
      alert('Đã bắt đầu huấn luyện!');
      loadStatus();
    } catch (err) {
      alert(err.response?.data?.message || 'Lỗi');
    }
  };

  if (loading) return <div style={{ padding: '30px' }}>Đang tải...</div>;

  return (
    <div className="animate-fade-in" style={{ padding: '30px' }}>
      <h2 style={{ marginBottom: '24px', color: 'var(--success-color)', display: 'flex', alignItems: 'center', gap: '10px' }}>
        <FiCpu /> Quản Lý AI (Trí Tuệ Nhân Tạo)
      </h2>

      <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '20px' }}>
        {/* Trạng thái AI */}
        <div className="glass-panel" style={{ padding: '20px' }}>
          <h3>Trạng Thái Mô Hình</h3>
          <div style={{ marginTop: '20px', display: 'flex', flexDirection: 'column', gap: '15px' }}>
            <div>
              <span style={{ color: 'var(--text-muted)' }}>Tên Mô Hình: </span>
              <strong>{status?.modelName}</strong>
            </div>
            <div>
              <span style={{ color: 'var(--text-muted)' }}>Độ Chính Xác (Accuracy): </span>
              <strong style={{ color: '#10b981' }}>{status?.accuracy}%</strong>
            </div>
            <div>
              <span style={{ color: 'var(--text-muted)' }}>Lần Huấn Luyện Cuối: </span>
              <strong>{status?.lastTrained}</strong>
            </div>
            <div>
              <span style={{ color: 'var(--text-muted)' }}>Trạng Thái Hiện Tại: </span>
              {status?.isTraining ? (
                <span style={{ padding: '4px 8px', borderRadius: '4px', background: 'rgba(59, 130, 246, 0.2)', color: '#60a5fa' }}>Đang Huấn Luyện...</span>
              ) : (
                <span style={{ padding: '4px 8px', borderRadius: '4px', background: 'rgba(16, 185, 129, 0.2)', color: '#34d399' }}><FiCheckCircle style={{ marginRight: '5px' }}/>Sẵn Sàng</span>
              )}
            </div>
          </div>

          <div style={{ marginTop: '30px' }}>
            <button 
              className="btn" 
              onClick={handleTrain} 
              disabled={status?.isTraining}
              style={{ width: '100%', display: 'flex', justifyContent: 'center', gap: '10px' }}
            >
              <FiPlay /> {status?.isTraining ? 'Đang Xử Lý...' : 'Huấn Luyện Ngay (Train Now)'}
            </button>
          </div>
        </div>

        {/* Cấu hình tự động */}
        <div className="glass-panel" style={{ padding: '20px' }}>
          <h3>Cấu Hình Huấn Luyện Tự Động</h3>
          <p style={{ color: 'var(--text-muted)', marginBottom: '20px' }}>Lên lịch để hệ thống tự động học từ dữ liệu khám bệnh mới.</p>
          
          <div style={{ marginBottom: '15px' }}>
            <label style={{ display: 'block', marginBottom: '8px' }}>Tần suất</label>
            <select className="form-control">
              <option>Hàng Ngày (Vào lúc nửa đêm)</option>
              <option>Hàng Tuần (Cuối tuần)</option>
              <option>Hàng Tháng</option>
              <option>Tắt Tự Động</option>
            </select>
          </div>
          
          <div style={{ marginBottom: '15px' }}>
            <label style={{ display: 'block', marginBottom: '8px' }}>Ngưỡng dữ liệu tối thiểu (Số lượng bệnh án mới)</label>
            <input type="number" className="form-control" defaultValue={100} />
          </div>

          <button className="btn btn-outline" style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
            <FiSettings /> Lưu Cấu Hình
          </button>
        </div>
      </div>
    </div>
  );
};

export default AiManagementPage;
