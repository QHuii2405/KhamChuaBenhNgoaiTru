import { useEffect, useMemo, useState } from 'react';
import { Link } from 'react-router-dom';
import {
  FiActivity,
  FiArrowRight,
  FiAward,
  FiCalendar,
  FiCreditCard,
  FiHeart,
  FiMapPin,
  FiMenu,
  FiPhone,
  FiSearch,
  FiShield,
  FiUsers
} from 'react-icons/fi';
import api from '../services/api';
import './LandingPage.css';

const image = (path) => `/Images/${path}`;

const heroSlides = [
  {
    eyebrow: 'Bệnh viện đa khoa tiêu chuẩn quốc tế',
    title: 'Kiến tạo sức khỏe, nâng tầm cuộc sống',
    text: 'Hệ thống đặt lịch thông minh, giảm thời gian chờ và kết nối người bệnh với đội ngũ y tế nhanh chóng.',
    image: image('banner-slide-1.jpg'),
    tone: 'blue'
  },
  {
    eyebrow: 'Cơ sở vật chất khang trang',
    title: 'Trang thiết bị hiện đại, đạt chuẩn quốc gia',
    text: 'Không gian khám chữa bệnh an toàn, tiện nghi và vận hành bằng quy trình số liền mạch.',
    image: image('banner-slide-2.jpg'),
    tone: 'green'
  },
  {
    eyebrow: 'Đội ngũ chuyên gia',
    title: 'Y bác sĩ giàu kinh nghiệm, tận tâm',
    text: 'Đồng hành cùng người bệnh từ đặt lịch, khám, thanh toán đến theo dõi hồ sơ sau khám.',
    image: image('banner-slide-3.jpg'),
    tone: 'navy'
  }
];

const LandingPage = () => {
  const [slideIndex, setSlideIndex] = useState(0);
  const [departments, setDepartments] = useState([]);
  const [doctors, setDoctors] = useState([]);
  const [services, setServices] = useState([]);
  const [stats, setStats] = useState({ totalPatients: 0, totalServices: 0 });
  const [search, setSearch] = useState('');

  useEffect(() => {
    const timer = window.setInterval(() => {
      setSlideIndex((value) => (value + 1) % heroSlides.length);
    }, 5200);
    return () => window.clearInterval(timer);
  }, []);

  useEffect(() => {
    const loadData = async () => {
      try {
        const [khoaRes, nhanVienRes, dichVuRes, overviewRes] = await Promise.all([
          api.get('/KhoaApi'),
          api.get('/NhanVienApi').catch(() => ({ data: [] })),
          api.get('/DichVuApi'),
          api.get('/DashboardApi/overview').catch(() => ({ data: {} }))
        ]);

        setDepartments((khoaRes.data || []).filter((item) => item.trangThai !== false).slice(0, 6));
        setDoctors((nhanVienRes.data || []).filter((item) => [3, 4].includes(item.maChucVu)).slice(0, 6));
        setServices(dichVuRes.data || []);
        setStats(overviewRes.data || {});
      } catch {
        setDepartments([]);
        setDoctors([]);
        setServices([]);
      }
    };

    loadData();
  }, []);

  const currentSlide = heroSlides[slideIndex];
  const filteredServices = useMemo(() => {
    const keyword = search.trim().toLowerCase();
    return services
      .filter((service) => !keyword || service.tenDV?.toLowerCase().includes(keyword))
      .slice(0, 8);
  }, [search, services]);

  return (
    <main className="landing-page">
      <header className="landing-nav">
        <a className="landing-brand" href="#top">
          <img src={image('Logo/app_logo.png')} alt="MedicHub" />
          <span>MedicHub</span>
        </a>
        <nav>
          <a href="#gioi-thieu">Giới thiệu</a>
          <a href="#chuyen-khoa">Chuyên khoa</a>
          <a href="#bac-si">Bác sĩ</a>
          <a href="#bang-gia">Bảng giá</a>
        </nav>
        <div className="landing-nav-actions">
          <Link to="/login" className="ghost-link">Đăng nhập</Link>
          <Link to="/patient" className="primary-link"><FiCalendar /> Đặt lịch</Link>
        </div>
        <FiMenu className="landing-menu-icon" />
      </header>

      <section id="top" className={`landing-hero hero-${currentSlide.tone}`}>
        <div className="landing-hero-content">
          <span className="landing-eyebrow"><FiShield /> {currentSlide.eyebrow}</span>
          <h1>{currentSlide.title}</h1>
          <p>{currentSlide.text}</p>
          <div className="landing-hero-actions">
            <Link to="/patient" className="landing-cta"><FiCalendar /> Đặt lịch khám ngay</Link>
            <a href="#bang-gia" className="landing-secondary">Tra cứu giá dịch vụ</a>
          </div>
        </div>
        <div className="landing-hero-media">
          <img src={currentSlide.image} alt={currentSlide.title} />
        </div>
        <div className="landing-hero-dots">
          {heroSlides.map((slide, index) => (
            <button
              key={slide.title}
              aria-label={`Slide ${index + 1}`}
              className={index === slideIndex ? 'active' : ''}
              onClick={() => setSlideIndex(index)}
            />
          ))}
        </div>
      </section>

      <section className="quick-access">
        <Link to="/patient"><FiCalendar /> <span>Đặt lịch khám</span></Link>
        <a href="#bac-si"><FiUsers /> <span>Tìm bác sĩ</span></a>
        <a href="#chuyen-khoa"><FiSearch /> <span>Tìm chuyên khoa</span></a>
        <a href="#lien-he"><FiMapPin /> <span>Xem bản đồ</span></a>
      </section>

      <section id="gioi-thieu" className="landing-section split-section">
        <div>
          <span className="section-kicker">Về chúng tôi</span>
          <h2>Cơ sở hạ tầng và trang thiết bị hiện đại</h2>
          <p>
            MedicHub kết hợp chuyên môn y tế, quy trình số và trải nghiệm đặt lịch thông minh để người bệnh được chăm sóc
            nhanh hơn, minh bạch hơn và ít phải chờ đợi hơn.
          </p>
          <div className="check-grid">
            <span><FiShield /> Không gian an toàn</span>
            <span><FiActivity /> Quy trình thông minh</span>
            <span><FiHeart /> Lấy người bệnh làm trung tâm</span>
          </div>
        </div>
        <div className="about-collage">
          <img src={image('about-building.jpg')} alt="Tòa nhà bệnh viện" />
          <img src={image('about-equipment.jpg')} alt="Trang thiết bị y tế" />
        </div>
      </section>

      <section id="chuyen-khoa" className="landing-section band-section">
        <div className="section-heading">
          <span className="section-kicker">Viện, trung tâm, khoa nổi bật</span>
          <h2>Các chuyên khoa</h2>
        </div>
        <div className="department-grid">
          {departments.map((department) => (
            <article key={department.maKhoa} className="department-card">
              <FiHeart />
              <h3>{department.tenKhoa}</h3>
              <p>{department.moTa || 'Chuyên khoa mũi nhọn, đáp ứng đầy đủ tiêu chuẩn khám chữa bệnh ngoại trú.'}</p>
              <span>Xem chi tiết <FiArrowRight /></span>
            </article>
          ))}
        </div>
      </section>

      <section className="stats-strip">
        <div><strong>{departments.length || 12}+</strong><span>Khoa và phòng ban</span></div>
        <div><strong>{doctors.length || 60}+</strong><span>Y bác sĩ</span></div>
        <div><strong>{stats.totalServices || services.length || 40}+</strong><span>Dịch vụ y tế</span></div>
        <div><strong>{stats.totalPatients || 500}+</strong><span>Hồ sơ người bệnh</span></div>
      </section>

      <section id="bac-si" className="landing-section">
        <div className="section-heading">
          <span className="section-kicker">Tận tâm và giàu kinh nghiệm</span>
          <h2>Đội ngũ bác sĩ</h2>
        </div>
        <div className="doctor-grid">
          {doctors.map((doctor, index) => (
            <article key={doctor.maNV} className="doctor-card">
              <img
                src={doctor.hinhAnh ? image(`doctors/${doctor.hinhAnh}`) : image(index % 2 === 0 ? 'doctors/defaultDoctor_Male.png' : 'doctors/defaultDoctor_Female.png')}
                alt={doctor.hoTen}
                onError={(event) => { event.currentTarget.src = image('doctors/defaultDoctor_Male.png'); }}
              />
              <div>
                <span>{doctor.maChucVu === 3 ? 'Bác sĩ trưởng khoa' : 'Bác sĩ điều trị'}</span>
                <h3>{doctor.hoTen}</h3>
                <p>Mã nhân viên {doctor.maNV}</p>
              </div>
            </article>
          ))}
        </div>
      </section>

      <section id="bang-gia" className="landing-section pricing-section">
        <div className="section-heading">
          <span className="section-kicker">Minh bạch tài chính</span>
          <h2>Bảng giá dịch vụ y tế</h2>
          <p>Tra cứu nhanh các dịch vụ đang có trong hệ thống mới.</p>
        </div>
        <label className="price-search">
          <FiSearch />
          <input value={search} onChange={(event) => setSearch(event.target.value)} placeholder="Gõ tên dịch vụ..." />
        </label>
        <div className="price-table">
          {filteredServices.map((service) => (
            <div key={service.maDV}>
              <span>{service.tenDV}</span>
              <strong>{formatMoney(service.giaDichVu)}</strong>
              <em>{service.coBHYT ? 'Có BHYT' : 'Dịch vụ'}</em>
            </div>
          ))}
        </div>
      </section>

      <section className="feedback-section">
        <img src={image('feedback-cover.jpg')} alt="Đánh giá chất lượng" />
        <div>
          <span className="section-kicker">Chất lượng dịch vụ y tế</span>
          <h2>Đánh giá chất lượng</h2>
          <p>Ý kiến của bạn giúp MedicHub phục vụ tốt hơn trong từng lần thăm khám.</p>
          <div className="rating-row">
            <button>Rất tốt</button>
            <button>Tốt</button>
            <button>Khá</button>
            <button>Cần cải thiện</button>
          </div>
        </div>
      </section>

      <section className="news-section">
        {[
          ['news-1.jpg', 'MedicHub triển khai hệ thống đặt lịch thông minh'],
          ['news-2.jpg', 'Cảnh báo dịch sốt xuất huyết đang vào mùa cao điểm'],
          ['news-3.jpg', 'Hội thảo khoa học: Ứng dụng AI trong chẩn đoán']
        ].map(([src, title]) => (
          <article key={title}>
            <img src={image(src)} alt={title} />
            <span>2026</span>
            <h3>{title}</h3>
          </article>
        ))}
      </section>

      <footer id="lien-he" className="landing-footer">
        <div>
          <h2>MedicHub</h2>
          <p>Hệ thống quản lý khám chữa bệnh ngoại trú và đặt lịch thông minh.</p>
        </div>
        <div><FiPhone /> 1900 6789</div>
        <div><FiCreditCard /> Hỗ trợ BHYT và thanh toán điện tử</div>
        <div><FiAward /> Smart Hospital 2026</div>
      </footer>
    </main>
  );
};

const formatMoney = (value) => new Intl.NumberFormat('vi-VN', { style: 'currency', currency: 'VND' }).format(value || 0);

export default LandingPage;
