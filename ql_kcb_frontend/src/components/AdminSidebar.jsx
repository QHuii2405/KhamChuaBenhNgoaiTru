import { useState } from 'react';
import { NavLink, useNavigate } from 'react-router-dom';
import {
  FiBox, FiChevronDown, FiChevronRight, FiCpu, FiDatabase, FiDollarSign,
  FiGrid, FiHome, FiLogOut, FiSettings, FiUsers
} from 'react-icons/fi';

const authKeys = ['jwt_token', 'username', 'displayName', 'role', 'maNV', 'maBN', 'maChucVu', 'maPhong', 'maKhoa'];

const AdminSidebar = () => {
  const navigate = useNavigate();
  const displayName = localStorage.getItem('displayName') || localStorage.getItem('username') || 'Quản trị';
  const role = localStorage.getItem('role') || 'Admin';

  const [expandedGroups, setExpandedGroups] = useState({
    'Tổng quan': true,
    'Nhân sự': false,
    'Cơ sở vật chất': false,
    'Kho dược': role === 'Warehouse',
    'Tài chính': false,
    'Hệ thống': false
  });

  const handleLogout = () => {
    authKeys.forEach((key) => localStorage.removeItem(key));
    navigate('/login');
  };

  const toggleGroup = (groupName) => {
    setExpandedGroups((prev) => ({
      ...prev,
      [groupName]: !prev[groupName]
    }));
  };

  const menuGroups = [
    {
      name: 'Tổng quan',
      icon: <FiGrid />,
      links: [
        { path: '/admin/dashboard', name: 'Dashboard' }
      ]
    },
    {
      name: 'Nhân sự',
      icon: <FiUsers />,
      links: [
        { path: '/admin/benh-nhan', name: 'QL bệnh nhân' },
        { path: '/admin/nhan-vien', name: 'QL nhân viên' }
      ]
    },
    {
      name: 'Cơ sở vật chất',
      icon: <FiHome />,
      links: [
        { path: '/admin/khoa-phong', name: 'Khoa và phòng' },
        { path: '/admin/dich-vu', name: 'QL dịch vụ' }
      ]
    },
    {
      name: 'Kho dược',
      icon: <FiBox />,
      links: [
        { path: '/admin/kho', name: 'Tồn kho và nhập chuyển' },
        { path: '/admin/danh-muc-thuoc', name: 'Danh mục thuốc (Loại thuốc)' },
        { path: '/admin/thuoc', name: 'Danh sách thuốc' }
      ]
    },
    {
      name: 'Tài chính',
      icon: <FiDollarSign />,
      links: [
        { path: '/admin/hoa-don', name: 'Hóa đơn khám bệnh' }
      ]
    },
    {
      name: 'Hệ thống',
      icon: <FiSettings />,
      links: [
        { path: '/admin/backup', name: 'Sao lưu', icon: <FiDatabase /> },
        { path: '/admin/ai-config', name: 'Cấu hình AI', icon: <FiCpu /> }
      ]
    }
  ];
  const visibleGroups = role === 'Warehouse'
    ? menuGroups.filter((group) => group.name === 'Kho dược')
    : menuGroups;

  return (
    <div className="glass-panel" style={{
      width: '280px',
      height: 'calc(100vh - 40px)',
      margin: '20px',
      display: 'flex',
      flexDirection: 'column',
      padding: '20px',
      position: 'fixed',
      background: 'rgba(15, 23, 42, 0.8)',
      overflowY: 'auto'
    }}>
      <div className="nav-brand" style={{ textAlign: 'center', marginBottom: '30px', fontSize: '1.5rem', display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '10px', color: '#f59e0b' }}>
        <FiSettings /> Admin Panel
      </div>

      <div style={{ flex: 1 }}>
        {visibleGroups.map((group) => (
          <div key={group.name} style={{ marginBottom: '10px' }}>
            <div
              onClick={() => toggleGroup(group.name)}
              style={{
                display: 'flex',
                alignItems: 'center',
                justifyContent: 'space-between',
                padding: '12px 15px',
                borderRadius: '8px',
                cursor: 'pointer',
                color: 'var(--text-main)',
                background: expandedGroups[group.name] ? 'rgba(255, 255, 255, 0.05)' : 'transparent',
                fontWeight: 'bold',
                transition: 'background 0.2s'
              }}
            >
              <div style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
                {group.icon}
                <span>{group.name}</span>
              </div>
              {expandedGroups[group.name] ? <FiChevronDown /> : <FiChevronRight />}
            </div>

            {expandedGroups[group.name] && (
              <div style={{ paddingLeft: '20px', marginTop: '5px' }}>
                {group.links.map((link) => (
                  <NavLink
                    key={link.path}
                    to={link.path}
                    className={({ isActive }) => `sidebar-link ${isActive ? 'active' : ''}`}
                    style={({ isActive }) => ({
                      display: 'flex',
                      alignItems: 'center',
                      padding: '10px 15px',
                      marginBottom: '4px',
                      borderRadius: '6px',
                      textDecoration: 'none',
                      color: isActive ? 'white' : 'var(--text-muted)',
                      background: isActive ? 'rgba(245, 158, 11, 0.2)' : 'transparent',
                      borderLeft: isActive ? '3px solid #f59e0b' : '3px solid transparent',
                      fontSize: '0.95rem',
                      transition: 'all 0.3s ease'
                    })}
                  >
                    {link.icon && <span style={{ marginRight: '10px' }}>{link.icon}</span>}
                    {link.name}
                  </NavLink>
                ))}
              </div>
            )}
          </div>
        ))}
      </div>

      <div style={{ marginTop: '20px', borderTop: '1px solid var(--glass-border)', paddingTop: '20px' }}>
        <div style={{ marginBottom: '15px', color: 'var(--text-main)', fontSize: '0.9rem' }}>
          <FiHome style={{ marginRight: '10px' }} /> {displayName}
        </div>
        <button onClick={handleLogout} className="btn" style={{ width: '100%', display: 'flex', alignItems: 'center', justifyContent: 'center', gap: '10px', background: 'rgba(239, 68, 68, 0.8)' }}>
          <FiLogOut /> Đăng xuất
        </button>
      </div>
    </div>
  );
};

export default AdminSidebar;
