import { useState, useEffect } from 'react';
import { FiUsers, FiDollarSign, FiActivity, FiAlertCircle } from 'react-icons/fi';
import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, BarChart, Bar } from 'recharts';
import api from '../../services/api';

const DashboardPage = () => {
  const [stats, setStats] = useState({ totalPatients: 0, totalInvoices: 0, totalRevenue: 0, totalServices: 0 });
  const [revenue7Days, setRevenue7Days] = useState([]);
  const [revenue12Months, setRevenue12Months] = useState([]);
  const [alerts, setAlerts] = useState({ expiring: 0, lowStock: 0 });
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadDashboardData();
  }, []);

  const loadDashboardData = async () => {
    try {
      const [resOverview, resRev7Days, resRev12Months, resAlerts] = await Promise.all([
        api.get('/DashboardApi/overview'),
        api.get('/DashboardApi/revenue-7-days'),
        api.get('/DashboardApi/revenue-12-months'),
        api.get('/DashboardApi/alerts')
      ]);

      setStats(resOverview.data);
      setRevenue7Days(resRev7Days.data);
      setRevenue12Months(resRev12Months.data);
      setAlerts(resAlerts.data);
    } catch (error) {
      console.error("Lỗi khi tải dữ liệu Dashboard:", error);
    }
    setLoading(false);
  };

  if (loading) {
    return <div style={{ padding: '30px', color: 'var(--text-color)' }}>Đang tải dữ liệu báo cáo...</div>;
  }

  return (
    <div className="animate-fade-in" style={{ padding: '30px' }}>
      <h2 style={{ marginBottom: '24px', color: 'var(--success-color)' }}>Bảng Điều Khiển (Real-time)</h2>

      {/* Stats Cards */}
      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(4, 1fr)', gap: '20px', marginBottom: '30px' }}>
        <div className="glass-panel" style={{ padding: '20px', display: 'flex', alignItems: 'center', gap: '15px' }}>
          <div style={{ background: 'rgba(59, 130, 246, 0.2)', padding: '15px', borderRadius: '12px', color: '#60a5fa', fontSize: '24px' }}>
            <FiUsers />
          </div>
          <div>
            <div style={{ color: 'var(--text-muted)', fontSize: '0.9rem' }}>Tổng Bệnh Nhân</div>
            <div style={{ fontSize: '1.5rem', fontWeight: 'bold' }}>{stats.totalPatients}</div>
          </div>
        </div>

        <div className="glass-panel" style={{ padding: '20px', display: 'flex', alignItems: 'center', gap: '15px' }}>
          <div style={{ background: 'rgba(16, 185, 129, 0.2)', padding: '15px', borderRadius: '12px', color: '#34d399', fontSize: '24px' }}>
            <FiDollarSign />
          </div>
          <div>
            <div style={{ color: 'var(--text-muted)', fontSize: '0.9rem' }}>Doanh Thu (VNĐ)</div>
            <div style={{ fontSize: '1.5rem', fontWeight: 'bold' }}>{stats.totalRevenue.toLocaleString()}</div>
          </div>
        </div>

        <div className="glass-panel" style={{ padding: '20px', display: 'flex', alignItems: 'center', gap: '15px' }}>
          <div style={{ background: 'rgba(139, 92, 246, 0.2)', padding: '15px', borderRadius: '12px', color: '#a78bfa', fontSize: '24px' }}>
            <FiActivity />
          </div>
          <div>
            <div style={{ color: 'var(--text-muted)', fontSize: '0.9rem' }}>Lượt Khám & Dịch Vụ</div>
            <div style={{ fontSize: '1.5rem', fontWeight: 'bold' }}>{stats.totalServices + stats.totalInvoices}</div>
          </div>
        </div>

        <div className="glass-panel" style={{ padding: '20px', display: 'flex', alignItems: 'center', gap: '15px', border: alerts.expiring > 0 || alerts.lowStock > 0 ? '1px solid #f87171' : '' }}>
          <div style={{ background: 'rgba(239, 68, 68, 0.2)', padding: '15px', borderRadius: '12px', color: '#f87171', fontSize: '24px' }}>
            <FiAlertCircle />
          </div>
          <div>
            <div style={{ color: 'var(--text-muted)', fontSize: '0.9rem' }}>Cảnh Báo Kho</div>
            <div style={{ fontSize: '1.1rem', fontWeight: 'bold', color: '#f87171' }}>
              {alerts.expiring} sắp hết hạn<br/>
              {alerts.lowStock} sắp hết hàng
            </div>
          </div>
        </div>
      </div>

      {/* Charts */}
      <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '20px' }}>
        {/* Doanh thu 7 ngày */}
        <div className="glass-panel" style={{ padding: '20px' }}>
          <h3 style={{ marginBottom: '20px' }}>Doanh Thu 7 Ngày Gần Nhất</h3>
          <div style={{ height: '300px' }}>
            <ResponsiveContainer width="100%" height="100%">
              <LineChart data={revenue7Days}>
                <CartesianGrid strokeDasharray="3 3" stroke="rgba(255,255,255,0.1)" />
                <XAxis dataKey="label" stroke="var(--text-muted)" />
                <YAxis stroke="var(--text-muted)" tickFormatter={(value) => (value / 1000000) + 'tr'} />
                <Tooltip contentStyle={{ background: 'var(--glass-bg)', border: '1px solid var(--glass-border)' }} />
                <Line type="monotone" dataKey="value" stroke="#34d399" strokeWidth={3} dot={{ r: 4, fill: '#34d399' }} activeDot={{ r: 8 }} />
              </LineChart>
            </ResponsiveContainer>
          </div>
        </div>

        {/* Doanh thu 12 tháng */}
        <div className="glass-panel" style={{ padding: '20px' }}>
          <h3 style={{ marginBottom: '20px' }}>Biểu Đồ Doanh Thu Năm Nay</h3>
          <div style={{ height: '300px' }}>
            <ResponsiveContainer width="100%" height="100%">
              <BarChart data={revenue12Months}>
                <CartesianGrid strokeDasharray="3 3" stroke="rgba(255,255,255,0.1)" />
                <XAxis dataKey="label" stroke="var(--text-muted)" />
                <YAxis stroke="var(--text-muted)" tickFormatter={(value) => (value / 1000000) + 'tr'} />
                <Tooltip contentStyle={{ background: 'var(--glass-bg)', border: '1px solid var(--glass-border)' }} cursor={{ fill: 'rgba(255,255,255,0.05)' }} />
                <Bar dataKey="value" fill="#60a5fa" radius={[4, 4, 0, 0]} />
              </BarChart>
            </ResponsiveContainer>
          </div>
        </div>
      </div>
    </div>
  );
};

export default DashboardPage;
