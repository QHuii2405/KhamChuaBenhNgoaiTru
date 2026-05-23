import { NavLink } from 'react-router-dom';
import { FiHome, FiUserPlus, FiActivity, FiDollarSign, FiPackage, FiLogOut, FiUsers } from 'react-icons/fi';
import { useNavigate } from 'react-router-dom';

const Sidebar = () => {
  const navigate = useNavigate();
  const username = localStorage.getItem('username') || 'Admin';

  const handleLogout = () => {
    localStorage.removeItem('jwt_token');
    localStorage.removeItem('username');
    navigate('/login');
  };

  const navLinks = [
    { path: '/admin/benh-nhan', name: 'DS Bệnh Nhân', icon: <FiUsers /> },
    { path: '/reception', name: 'Tiếp Tân', icon: <FiUserPlus /> },
    { path: '/doctor', name: 'Bác Sĩ', icon: <FiActivity /> },
    { path: '/cashier', name: 'Thu Ngân', icon: <FiDollarSign /> },
    { path: '/pharmacy', name: 'Phát Thuốc', icon: <FiPackage /> }
  ];

  return (
    <div className="glass-panel" style={{ width: '250px', height: 'calc(100vh - 40px)', margin: '20px', display: 'flex', flexDirection: 'column', padding: '20px', position: 'fixed' }}>
      <div className="nav-brand" style={{ textAlign: 'center', marginBottom: '40px', fontSize: '1.5rem', display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '10px' }}>
        <FiActivity /> MedCare
      </div>

      <div style={{ flex: 1 }}>
        {navLinks.map((link) => (
          <NavLink 
            key={link.path} 
            to={link.path}
            className={({isActive}) => `sidebar-link ${isActive ? 'active' : ''}`}
            style={({isActive}) => ({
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
          <FiHome style={{ marginRight: '10px' }} /> {username}
        </div>
        <button onClick={handleLogout} className="btn" style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '10px', background: 'rgba(239, 68, 68, 0.8)' }}>
          <FiLogOut /> Đăng xuất
        </button>
      </div>
    </div>
  );
};

export default Sidebar;
