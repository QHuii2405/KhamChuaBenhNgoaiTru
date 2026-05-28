import { NavLink, useNavigate } from 'react-router-dom';
import { FiActivity, FiDollarSign, FiHome, FiLogOut, FiPackage, FiUserPlus } from 'react-icons/fi';

const authKeys = ['jwt_token', 'username', 'displayName', 'role', 'maNV', 'maBN', 'maChucVu', 'maPhong', 'maKhoa'];

const Sidebar = () => {
  const navigate = useNavigate();
  const displayName = localStorage.getItem('displayName') || localStorage.getItem('username') || 'Nhân viên';
  const role = localStorage.getItem('role') || 'Staff';

  const handleLogout = () => {
    authKeys.forEach((key) => localStorage.removeItem(key));
    navigate('/login');
  };

  const allLinks = [
    { path: '/reception', name: 'Tiếp tân', icon: <FiUserPlus />, roles: ['Reception', 'Staff'] },
    { path: '/doctor', name: 'Bác sĩ', icon: <FiActivity />, roles: ['Doctor', 'Staff'] },
    { path: '/cashier', name: 'Thu ngân', icon: <FiDollarSign />, roles: ['Cashier', 'Staff'] },
    { path: '/cls', name: 'Cận lâm sàng', icon: <FiActivity />, roles: ['CLS', 'Staff'] },
    { path: '/pharmacy', name: 'Phát thuốc', icon: <FiPackage />, roles: ['Pharmacy', 'Staff'] }
  ];
  const navLinks = allLinks.filter((link) => link.roles.includes(role));
  const visibleLinks = navLinks.length > 0 ? navLinks : allLinks;

  return (
    <div className="glass-panel" style={{ width: '250px', height: 'calc(100vh - 40px)', margin: '20px', display: 'flex', flexDirection: 'column', padding: '20px', position: 'fixed' }}>
      <div className="nav-brand" style={{ textAlign: 'center', marginBottom: '40px', fontSize: '1.5rem', display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '10px' }}>
        <FiActivity /> MedCare
      </div>

      <div style={{ flex: 1 }}>
        {visibleLinks.map((link) => (
          <NavLink
            key={link.path}
            to={link.path}
            className={({ isActive }) => `sidebar-link ${isActive ? 'active' : ''}`}
            style={({ isActive }) => ({
              display: 'flex',
              alignItems: 'center',
              padding: '12px 15px',
              marginBottom: '10px',
              borderRadius: '8px',
              textDecoration: 'none',
              color: isActive ? 'white' : 'var(--text-muted)',
              background: isActive ? 'rgba(67, 97, 238, 0.2)' : 'transparent',
              borderLeft: isActive ? '4px solid var(--primary-color)' : '4px solid transparent',
              transition: 'all 0.3s ease'
            })}
          >
            <span style={{ marginRight: '15px', fontSize: '1.2rem' }}>{link.icon}</span>
            {link.name}
          </NavLink>
        ))}
      </div>

      <div style={{ marginTop: 'auto', borderTop: '1px solid var(--glass-border)', paddingTop: '20px' }}>
        <div style={{ marginBottom: '15px', color: 'var(--text-main)' }}>
          <FiHome style={{ marginRight: '10px' }} /> {displayName}
        </div>
        <button onClick={handleLogout} className="btn" style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '10px', background: 'rgba(239, 68, 68, 0.8)' }}>
          <FiLogOut /> Đăng xuất
        </button>
      </div>
    </div>
  );
};

export default Sidebar;
