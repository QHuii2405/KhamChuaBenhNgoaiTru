import React, { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { FiCalendar, FiUser, FiLogOut, FiMenu } from 'react-icons/fi';

const ClientLayout = ({ children }) => {
  const navigate = useNavigate();
  const [isScrolled, setIsScrolled] = useState(false);
  const [showNav, setShowNav] = useState(true);
  const [lastScrollY, setLastScrollY] = useState(0);

  const token = localStorage.getItem('jwt_token');
  const role = localStorage.getItem('role');
  const displayName = localStorage.getItem('displayName') || 'Bệnh nhân';
  
  const isAuthenticated = !!token && role === 'Patient';

  useEffect(() => {
    const handleScroll = () => {
      if (typeof window !== 'undefined') {
        const currentScrollY = window.scrollY;
        if (currentScrollY > lastScrollY && currentScrollY > 150) {
          setShowNav(false);
        } else {
          setShowNav(true);
        }
        setIsScrolled(currentScrollY > 50);
        setLastScrollY(currentScrollY);
      }
    };

    window.addEventListener('scroll', handleScroll);
    return () => window.removeEventListener('scroll', handleScroll);
  }, [lastScrollY]);

  const handleLogout = (e) => {
    e.preventDefault();
    ['jwt_token', 'username', 'displayName', 'role', 'maBN'].forEach(k => localStorage.removeItem(k));
    navigate('/login');
  };

  return (
    <div style={{ background: '#f8f9fa', minHeight: '100vh', display: 'flex', flexDirection: 'column' }}>
      <nav 
        className={`navbar navbar-expand-lg navbar-client fixed-top py-3 ${isScrolled ? 'shadow-sm' : ''}`}
        style={{ top: showNav ? '0' : '-100px', transition: 'top 0.4s ease-in-out, box-shadow 0.3s' }}
      >
        <div className="container">
          <Link className="navbar-brand brand-logo-wrap" to="/">
            <div className="brand-icon-circle">
              <img src="/Images/Logo/app_favicon.png" alt="DigiMed" style={{ width: '100%', height: '100%', objectFit: 'contain' }} />
            </div>
            <div className="brand-logo-text">
              <span className="brand-name">DigiMed</span>
              <span className="brand-sub">Clinic</span>
            </div>
          </Link>

          <button className="navbar-toggler border-0 shadow-none" type="button" data-bs-toggle="collapse" data-bs-target="#navbarNav">
            <FiMenu size={24} />
          </button>

          <div className="collapse navbar-collapse" id="navbarNav">
            <ul className="navbar-nav ms-auto align-items-center">
              <li className="nav-item"><Link className="nav-link" to="/">Trang chủ</Link></li>
              <li className="nav-item"><a className="nav-link" href="#gioi-thieu">Giới thiệu</a></li>
              <li className="nav-item"><a className="nav-link" href="#chuyen-khoa">Chuyên khoa</a></li>
              <li className="nav-item"><a className="nav-link" href="#doi-ngu">Bác sĩ</a></li>
              <li className="nav-item"><a className="nav-link" href="#tin-tuc">Tin tức</a></li>

              <li className="nav-item ms-lg-4 mt-3 mt-lg-0">
                <Link to="/patient" className="btn-appointment">
                  <FiCalendar className="me-2" /> Đặt lịch
                </Link>
              </li>

              <li className="nav-item ms-lg-4 mt-3 mt-lg-0">
                {isAuthenticated ? (
                  <div className="dropdown">
                    <a className="btn-login dropdown-toggle text-decoration-none" href="#" role="button" data-bs-toggle="dropdown" aria-expanded="false">
                      Chào, {displayName}
                    </a>
                    <ul className="dropdown-menu dropdown-menu-end shadow-sm border-0 mt-2" style={{ borderRadius: '12px', minWidth: '220px' }}>
                      <li><Link className="dropdown-item" to="/patient">Cổng bệnh nhân</Link></li>
                      <li><hr className="dropdown-divider" /></li>
                      <li><a className="dropdown-item text-danger" href="#" onClick={handleLogout}><FiLogOut className="me-2" />Đăng xuất</a></li>
                    </ul>
                  </div>
                ) : (
                  <Link to="/login" className="btn-login">
                    <FiUser className="me-2" /> Đăng nhập
                  </Link>
                )}
              </li>
            </ul>
          </div>
        </div>
      </nav>

      <div style={{ marginTop: '85px', flex: 1 }}>
        {children}
      </div>

      <footer className="footer-client mt-5">
        <div className="container">
          <div className="row g-4">
            <div className="col-lg-4">
              <h5 className="fw-bold mb-4 text-white">DIGIMED CLINIC</h5>
              <p className="small text-secondary" style={{ lineHeight: 1.8 }}>
                Hệ thống quản lý y tế thông minh, kết nối bác sĩ và bệnh nhân. Nâng tầm trải nghiệm chăm sóc sức khỏe cho người Việt.
              </p>
            </div>
            <div className="col-lg-2 offset-lg-1">
              <h6 className="fw-bold mb-4 text-white">Dịch vụ</h6>
              <ul className="list-unstyled">
                <li><Link to="/patient" className="footer-link">Đặt lịch khám bệnh</Link></li>
                <li><a href="#" className="footer-link">Bảng giá dịch vụ</a></li>
                <li><a href="#" className="footer-link">Liên hệ hỗ trợ</a></li>
              </ul>
            </div>
            <div className="col-lg-3">
              <h6 className="fw-bold mb-4 text-white">Thông tin liên hệ</h6>
              <p className="small mb-3 text-secondary">786 Nguyễn Kiệm, Quận Gò Vấp, TP.HCM</p>
              <p className="small mb-3 text-secondary">Hotline: 1900 1175</p>
              <p className="small text-secondary">Email: cskh@medichub.vn</p>
            </div>
          </div>
          <hr className="mt-5 border-secondary" />
          <div className="text-center small text-secondary">
            © 2026 Hệ thống Quản lý Y tế DigiMed Clinic.
          </div>
        </div>
      </footer>
    </div>
  );
};

export default ClientLayout;
