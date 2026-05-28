import React, { useEffect } from 'react';
import { Link } from 'react-router-dom';
import { FiCalendar, FiUser, FiSearch, FiMapPin, FiCheckCircle, FiArrowRight } from 'react-icons/fi';

const HomePage = () => {
  useEffect(() => {
    // Re-initialize AOS when component mounts
    if (window.AOS) {
      window.AOS.init({ duration: 800, once: true, offset: 50 });
      window.AOS.refresh();
    }
  }, []);

  const dsChuyenKhoa = [
    { id: 1, name: 'Khoa Nội Tổng Hợp', desc: 'Chuyên khoa mũi nhọn của bệnh viện, đáp ứng đầy đủ tiêu chuẩn y tế quốc gia.' },
    { id: 2, name: 'Khoa Ngoại Thần Kinh', desc: 'Đội ngũ chuyên gia phẫu thuật thần kinh hàng đầu, ứng dụng công nghệ hiện đại.' },
    { id: 3, name: 'Khoa Nhi', desc: 'Chăm sóc sức khỏe toàn diện cho trẻ em với không gian thân thiện.' }
  ];

  const dsBacSi = [
    { id: 1, ten: 'PGS.TS Nguyễn Văn A', chucVu: 'Trưởng Khoa Nội', khoa: 'Khoa Nội Tổng Hợp', hinhAnh: '/Images/doctors/doctor1.jpg' },
    { id: 2, ten: 'TS.BS Trần Thị B', chucVu: 'Bác sĩ chuyên khoa II', khoa: 'Khoa Ngoại Thần Kinh', hinhAnh: '/Images/doctors/doctor2.jpg' },
    { id: 3, ten: 'ThS.BS Lê Văn C', chucVu: 'Phó Khoa Nhi', khoa: 'Khoa Nhi', hinhAnh: '/Images/doctors/doctor3.jpg' }
  ];

  return (
    <div className="home-page">
      {/* Hero Section (Carousel) */}
      <section className="hero-section p-0">
        <div id="heroCarousel" className="carousel slide" data-bs-ride="carousel" data-bs-interval="5000">
          <div className="carousel-indicators mb-5">
            <button type="button" data-bs-target="#heroCarousel" data-bs-slide-to="0" className="active" aria-current="true"></button>
            <button type="button" data-bs-target="#heroCarousel" data-bs-slide-to="1"></button>
            <button type="button" data-bs-target="#heroCarousel" data-bs-slide-to="2"></button>
          </div>

          <div className="carousel-inner">
            <div className="carousel-item active" style={{ background: 'linear-gradient(135deg, #0a58ca 0%, #0d6efd 100%)', padding: '120px 0 200px 0' }}>
              <div className="container">
                <div className="row align-items-center">
                  <div className="col-lg-6">
                    <div className="badge bg-white text-primary px-3 py-2 rounded-pill mb-3 fw-bold shadow-sm d-inline-flex align-items-center">
                      <FiCheckCircle className="text-success me-1" /> Bệnh viện Đa khoa Tiêu chuẩn Quốc tế
                    </div>
                    <h1 className="display-4 fw-bold mb-4 text-white" style={{ lineHeight: 1.2 }}>Kiến tạo sức khỏe<br />Nâng tầm cuộc sống</h1>
                    <p className="lead mb-4 text-white-50">Hệ thống đặt lịch thông minh, giảm thiểu thời gian chờ đợi. Kết nối chuyên gia y tế hàng đầu với bạn một cách nhanh chóng.</p>
                    <div className="d-flex gap-3 mt-4">
                      <Link to="/patient" className="btn btn-warning btn-lg fw-bold rounded-pill px-4 shadow-lg hover-up text-dark d-flex align-items-center">
                        <FiCalendar className="me-2" /> Đặt lịch khám ngay
                      </Link>
                    </div>
                  </div>
                  <div className="col-lg-6 d-none d-lg-block hero-img-wrapper">
                    <img src="/Images/banner-slide-1.jpg" alt="Slide 1" className="img-fluid rounded-4 shadow-lg border border-4 border-white" style={{ transform: 'rotate(2deg)', height: '400px', width: '100%', objectFit: 'cover' }} />
                  </div>
                </div>
              </div>
            </div>

            <div className="carousel-item" style={{ background: 'linear-gradient(135deg, #145a32 0%, #198754 100%)', padding: '120px 0 200px 0' }}>
              <div className="container">
                <div className="row align-items-center">
                  <div className="col-lg-6">
                    <div className="badge bg-white text-success px-3 py-2 rounded-pill mb-3 fw-bold shadow-sm d-inline-flex align-items-center">
                      <FiCheckCircle className="text-danger me-1" /> Cơ sở vật chất khang trang
                    </div>
                    <h1 className="display-4 fw-bold mb-4 text-white" style={{ lineHeight: 1.2 }}>Trang thiết bị hiện đại<br />Đạt chuẩn quốc gia</h1>
                    <p className="lead mb-4 text-white-50">Chúng tôi không ngừng nâng cấp cơ sở vật chất, mang đến môi trường khám chữa bệnh an toàn, tiện nghi và hiệu quả nhất.</p>
                    <div className="d-flex gap-3 mt-4">
                      <a href="#chuyen-khoa" className="btn btn-light btn-lg fw-bold rounded-pill px-4 shadow-lg hover-up text-success">
                        Khám phá chuyên khoa
                      </a>
                    </div>
                  </div>
                  <div className="col-lg-6 d-none d-lg-block hero-img-wrapper">
                    <img src="/Images/banner-slide-2.jpg" alt="Slide 2" className="img-fluid rounded-4 shadow-lg border border-4 border-white" style={{ transform: 'rotate(-2deg)', height: '400px', width: '100%', objectFit: 'cover' }} />
                  </div>
                </div>
              </div>
            </div>

            <div className="carousel-item" style={{ background: 'linear-gradient(135deg, #052c65 0%, #0a58ca 100%)', padding: '120px 0 200px 0' }}>
              <div className="container">
                <div className="row align-items-center">
                  <div className="col-lg-6">
                    <div className="badge bg-white text-primary px-3 py-2 rounded-pill mb-3 fw-bold shadow-sm d-inline-flex align-items-center">
                      <FiUser className="text-warning me-1" /> Đội ngũ chuyên gia
                    </div>
                    <h1 className="display-4 fw-bold mb-4 text-white" style={{ lineHeight: 1.2 }}>Hơn 200+ Y Bác sĩ<br />Giàu kinh nghiệm</h1>
                    <p className="lead mb-4 text-white-50">Đội ngũ chuyên gia, giáo sư, tiến sĩ đầu ngành luôn sẵn sàng phục vụ và đồng hành cùng sức khỏe của bạn.</p>
                    <div className="d-flex gap-3 mt-4">
                      <a href="#doi-ngu" className="btn btn-warning btn-lg fw-bold rounded-pill px-4 shadow-lg hover-up text-dark d-flex align-items-center">
                        Gặp gỡ Bác sĩ
                      </a>
                    </div>
                  </div>
                  <div className="col-lg-6 d-none d-lg-block hero-img-wrapper">
                    <img src="/Images/banner-slide-3.jpg" alt="Slide 3" className="img-fluid rounded-4 shadow-lg border border-4 border-white" style={{ transform: 'rotate(1deg)', height: '400px', width: '100%', objectFit: 'cover' }} />
                  </div>
                </div>
              </div>
            </div>
          </div>

          <button className="carousel-control-prev" type="button" data-bs-target="#heroCarousel" data-bs-slide="prev">
            <span className="carousel-control-prev-icon" aria-hidden="true" style={{ width: '3rem', height: '3rem' }}></span>
            <span className="visually-hidden">Previous</span>
          </button>
          <button className="carousel-control-next" type="button" data-bs-target="#heroCarousel" data-bs-slide="next">
            <span className="carousel-control-next-icon" aria-hidden="true" style={{ width: '3rem', height: '3rem' }}></span>
            <span className="visually-hidden">Next</span>
          </button>
        </div>
      </section>

      {/* Quick Access */}
      <div className="container quick-access-container">
        <div className="row g-3 justify-content-center">
          <div className="col-6 col-lg-3" data-aos="fade-up" data-aos-delay="100">
            <Link to="/patient" className="text-decoration-none">
              <div className="card h-100 border-0 shadow-sm rounded-4 text-center py-4 hover-up">
                <div className="mb-2 text-primary display-5"><FiCalendar /></div>
                <h6 className="fw-bold text-dark mb-0">Đặt lịch khám</h6>
              </div>
            </Link>
          </div>
          <div className="col-6 col-lg-3" data-aos="fade-up" data-aos-delay="200">
            <a href="#doi-ngu" className="text-decoration-none">
              <div className="card h-100 border-0 shadow-sm rounded-4 text-center py-4 hover-up">
                <div className="mb-2 text-success display-5"><FiUser /></div>
                <h6 className="fw-bold text-dark mb-0">Tìm Bác sĩ</h6>
              </div>
            </a>
          </div>
          <div className="col-6 col-lg-3" data-aos="fade-up" data-aos-delay="300">
            <a href="#chuyen-khoa" className="text-decoration-none">
              <div className="card h-100 border-0 shadow-sm rounded-4 text-center py-4 hover-up">
                <div className="mb-2 text-info display-5"><FiSearch /></div>
                <h6 className="fw-bold text-dark mb-0">Tìm Chuyên khoa</h6>
              </div>
            </a>
          </div>
          <div className="col-6 col-lg-3" data-aos="fade-up" data-aos-delay="400">
            <a href="#" className="text-decoration-none">
              <div className="card h-100 border-0 shadow-sm rounded-4 text-center py-4 hover-up">
                <div className="mb-2 text-danger display-5"><FiMapPin /></div>
                <h6 className="fw-bold text-dark mb-0">Xem bản đồ</h6>
              </div>
            </a>
          </div>
        </div>
      </div>

      {/* About Us */}
      <section id="gioi-thieu" className="py-5 mt-5">
        <div className="container py-5">
          <div className="row align-items-center g-5">
            <div className="col-lg-6" data-aos="fade-right">
              <span className="section-subtitle">Về chúng tôi</span>
              <h2 className="fw-bold text-dark mt-2 display-6 mb-4">Cơ sở hạ tầng, <br />trang thiết bị hiện đại hàng đầu</h2>
              <p className="text-muted" style={{ textAlign: 'justify', lineHeight: 1.8 }}>
                Bệnh viện DigiMed Clinic là một trong những công trình y tế hiện đại tiêu biểu, được đầu tư xây dựng với định hướng kết hợp hài hòa giữa công năng chuyên môn cao, kiến trúc hiện đại và không gian xanh nhân văn, hướng đến mục tiêu chữa lành toàn diện cho người bệnh.
              </p>
              <div className="d-flex gap-3 mt-4">
                <div className="d-flex align-items-center text-primary fw-bold"><FiCheckCircle className="me-2" />Không gian xanh</div>
                <div className="d-flex align-items-center text-primary fw-bold"><FiCheckCircle className="me-2" />Trang bị chuẩn Châu Âu</div>
              </div>
              <a href="#" className="btn btn-primary rounded-pill px-4 mt-4 fw-bold hover-up text-white">Tìm hiểu thêm <FiArrowRight className="ms-1" /></a>
            </div>
            <div className="col-lg-6" data-aos="fade-left">
              <div className="position-relative">
                  <img src="/Images/about-building.jpg" className="img-fluid rounded-4 shadow-lg" alt="Tòa nhà bệnh viện" />
                  <img src="/Images/about-equipment.jpg" className="img-fluid rounded-4 shadow-lg border border-4 border-white position-absolute" style={{ width: '55%', bottom: '-40px', left: '-40px' }} alt="Máy MRI/CT" />
              </div>
            </div>
          </div>
        </div>
      </section>

      {/* Chuyên Khoa */}
      <section id="chuyen-khoa" className="py-5 mt-5 bg-light">
        <div className="container py-5">
          <div className="text-center section-title-wrapper" data-aos="fade-up">
            <span className="section-subtitle">Viện, Trung tâm, Khoa nổi bật</span>
            <h2 className="fw-bold text-dark mt-2 display-6">Các Chuyên Khoa</h2>
            <div className="section-line"></div>
          </div>
          <div className="row g-4">
            {dsChuyenKhoa.map((khoa, index) => (
              <div key={khoa.id} className="col-md-6 col-lg-4" data-aos="fade-up" data-aos-delay={(index + 1) * 100}>
                <div className="card border-0 shadow-sm h-100 hover-up rounded-4 overflow-hidden">
                  <div className="card-body p-4">
                    <div className="d-flex align-items-center mb-3">
                      <div className="bg-primary-subtle text-primary rounded p-3 me-3">
                        <FiSearch size={24} />
                      </div>
                      <h5 className="fw-bold mb-0 text-dark">{khoa.name}</h5>
                    </div>
                    <p className="text-muted small line-clamp-2 mb-4">{khoa.desc}</p>
                    <a href="#" className="text-primary text-decoration-none fw-bold">Xem chi tiết <FiArrowRight className="ms-1" /></a>
                  </div>
                </div>
              </div>
            ))}
          </div>
          <div className="text-center mt-5" data-aos="fade-up">
              <a href="#" className="btn btn-outline-success btn-lg rounded-pill px-5 fw-bold hover-up">
                  Xem toàn bộ Chuyên khoa <FiArrowRight className="ms-2" />
              </a>
          </div>
        </div>
      </section>

      {/* Stats */}
      <section className="py-5 bg-primary text-white" style={{ background: 'linear-gradient(45deg, #0d6efd, #0dcaf0)' }}>
        <div className="container py-5">
          <div className="row g-4 text-center">
            <div className="col-6 col-md-3" data-aos="zoom-in" data-aos-delay="100">
              <h2 className="fw-bold display-4 mb-0">15+</h2>
              <div className="section-line bg-white my-3"></div>
              <p className="fs-5 mb-0">Khoa & Phòng ban</p>
            </div>
            <div className="col-6 col-md-3" data-aos="zoom-in" data-aos-delay="200">
              <h2 className="fw-bold display-4 mb-0">200+</h2>
              <div className="section-line bg-white my-3"></div>
              <p className="fs-5 mb-0">Y Bác sĩ & Cán bộ</p>
            </div>
            <div className="col-6 col-md-3" data-aos="zoom-in" data-aos-delay="300">
              <h2 className="fw-bold display-4 mb-0">50+</h2>
              <div className="section-line bg-white my-3"></div>
              <p className="fs-5 mb-0">Phòng khám dịch vụ</p>
            </div>
            <div className="col-6 col-md-3" data-aos="zoom-in" data-aos-delay="400">
              <h2 className="fw-bold display-4 mb-0">10k+</h2>
              <div className="section-line bg-white my-3"></div>
              <p className="fs-5 mb-0">Lượt khám mỗi năm</p>
            </div>
          </div>
        </div>
      </section>

      {/* Đội ngũ Bác sĩ */}
      <section id="doi-ngu" className="py-5">
          <div className="container py-5">
              <div className="text-center section-title-wrapper" data-aos="fade-up">
                  <span className="section-subtitle">Tận tâm & Giàu kinh nghiệm</span>
                  <h2 className="fw-bold text-dark mt-2 display-6">Đội ngũ Bác sĩ</h2>
                  <div className="section-line"></div>
              </div>

              <div className="row g-4 justify-content-center">
                  {dsBacSi.map((bs, index) => (
                      <div key={bs.id} className="col-sm-6 col-lg-4" data-aos="fade-up" data-aos-delay={(index + 1) * 100}>
                          <div className="card card-doctor border-0 shadow-sm rounded-4 hover-up h-100">
                              <div className="img-overflow-hidden" style={{ background: '#f1f5f9' }}>
                                  <img src={bs.hinhAnh} className="card-img-top w-100" style={{ height: '350px', objectFit: 'cover', objectPosition: 'top' }} alt={bs.ten} 
                                    onError={(e) => { e.target.src = 'https://ui-avatars.com/api/?name=' + bs.ten + '&size=350&background=e2e8f0&color=64748b' }} />
                              </div>
                              <div className="card-body text-center p-4">
                                  <p className="text-muted small mb-1 fw-bold text-uppercase">{bs.chucVu}</p>
                                  <h5 className="fw-bold text-dark mb-3">{bs.ten}</h5>
                                  <span className="badge bg-primary-subtle text-primary rounded-pill px-3 py-2 border border-primary-subtle">{bs.khoa}</span>
                              </div>
                          </div>
                      </div>
                  ))}
              </div>

              <div className="text-center mt-5" data-aos="fade-up">
                  <a href="#" className="btn btn-primary text-white btn-lg rounded-pill px-5 shadow hover-up">
                      Xem toàn bộ Bác sĩ <FiArrowRight className="ms-2" />
                  </a>
              </div>
          </div>
      </section>
      
      {/* Feedback */}
      <section className="py-5 bg-light">
          <div className="container py-5">
              <div className="row bg-white rounded-4 shadow-sm overflow-hidden" data-aos="fade-up">
                  <div className="col-lg-5 p-0 d-none d-lg-block">
                      <img src="/Images/feedback-cover.jpg" className="w-100 h-100" style={{ objectFit: 'cover' }} alt="Ghi nhận đánh giá" />
                  </div>
                  <div className="col-lg-7 p-5">
                      <span className="text-primary fw-bold text-uppercase tracking-wide">Chất lượng dịch vụ y tế hàng đầu</span>
                      <h2 className="fw-bold text-dark mt-2 mb-4">Đánh giá chất lượng</h2>
                      <p className="text-muted mb-4">Vui lòng cho biết ý kiến của bạn để chúng tôi phục vụ bạn tốt hơn!</p>
      
                      <form>
                          <div className="d-flex flex-wrap gap-2 mb-4">
                              <button type="button" className="btn btn-outline-success fw-bold text-dark rounded-pill active">😍 Rất tốt</button>
                              <button type="button" className="btn btn-outline-primary fw-bold text-dark rounded-pill">😊 Tốt</button>
                              <button type="button" className="btn btn-outline-warning fw-bold text-dark rounded-pill">😐 Khá</button>
                              <button type="button" className="btn btn-outline-secondary fw-bold text-dark rounded-pill">😕 Trung bình</button>
                              <button type="button" className="btn btn-outline-danger fw-bold text-dark rounded-pill">😞 Chưa tốt</button>
                          </div>
      
                          <div className="row g-3">
                              <div className="col-md-6">
                                  <input type="text" className="form-control bg-light border-0 py-3" placeholder="Họ và tên" />
                              </div>
                              <div className="col-md-6">
                                  <input type="text" className="form-control bg-light border-0 py-3" placeholder="Số điện thoại" />
                              </div>
                              <div className="col-12">
                                  <input type="email" className="form-control bg-light border-0 py-3" placeholder="Email" />
                              </div>
                              <div className="col-12">
                                  <textarea className="form-control bg-light border-0 py-3" rows="3" placeholder="Ghi chú hoặc ý kiến đóng góp..."></textarea>
                              </div>
                              <div className="col-12 text-end mt-3">
                                  <button type="button" className="btn btn-primary rounded-pill px-5 py-2 fw-bold hover-up text-white">Gửi nhận xét</button>
                              </div>
                          </div>
                      </form>
                  </div>
              </div>
          </div>
      </section>

      {/* Tin tức */}
      <section id="tin-tuc" className="py-5 bg-white">
          <div className="container py-5">
              <div className="text-center section-title-wrapper" data-aos="fade-up">
                  <span className="section-subtitle">Cập nhật liên tục</span>
                  <h2 className="fw-bold text-dark mt-2 display-6">Tin tức & Sự kiện</h2>
                  <div className="section-line"></div>
              </div>
      
              <div className="row g-4">
                  <div className="col-md-4" data-aos="fade-up" data-aos-delay="100">
                      <div className="card border-0 shadow-sm rounded-4 hover-up h-100">
                          <div className="img-overflow-hidden">
                              <img src="/Images/news-1.jpg" className="card-img-top news-img w-100" alt="News 1" />
                          </div>
                          <div className="card-body p-4">
                              <div className="d-flex align-items-center text-muted small mb-3">
                                  <FiCalendar className="me-2 text-primary" /> 16/03/2026
                              </div>
                              <h5 className="fw-bold text-dark mb-3 line-clamp-2"><a href="#" className="text-dark text-decoration-none">MedicHub triển khai hệ thống đặt lịch thông minh</a></h5>
                              <p className="text-muted small line-clamp-2">Bệnh viện chính thức áp dụng công nghệ số vào quy trình đăng ký khám, giúp người bệnh tiết kiệm thời gian.</p>
                          </div>
                      </div>
                  </div>
      
                  <div className="col-md-4" data-aos="fade-up" data-aos-delay="200">
                      <div className="card border-0 shadow-sm rounded-4 hover-up h-100">
                          <div className="img-overflow-hidden">
                              <img src="/Images/news-2.jpg" className="card-img-top news-img w-100" alt="News 2" />
                          </div>
                          <div className="card-body p-4">
                              <div className="d-flex align-items-center text-muted small mb-3">
                                  <FiCalendar className="me-2 text-primary" /> 13/03/2026
                              </div>
                              <h5 className="fw-bold text-dark mb-3 line-clamp-2"><a href="#" className="text-dark text-decoration-none">Cảnh báo dịch sốt xuất huyết đang vào mùa cao điểm</a></h5>
                              <p className="text-muted small line-clamp-2">Các chuyên gia y tế khuyến cáo người dân chủ động phòng chống muỗi đốt, dọn dẹp vệ sinh môi trường sống.</p>
                          </div>
                      </div>
                  </div>
      
                  <div className="col-md-4" data-aos="fade-up" data-aos-delay="300">
                      <div className="card border-0 shadow-sm rounded-4 hover-up h-100">
                          <div className="img-overflow-hidden">
                              <img src="/Images/news-3.jpg" className="card-img-top news-img w-100" alt="News 3" />
                          </div>
                          <div className="card-body p-4">
                              <div className="d-flex align-items-center text-muted small mb-3">
                                  <FiCalendar className="me-2 text-primary" /> 08/03/2026
                              </div>
                              <h5 className="fw-bold text-dark mb-3 line-clamp-2"><a href="#" className="text-dark text-decoration-none">Hội thảo khoa học: Ứng dụng AI trong chẩn đoán</a></h5>
                              <p className="text-muted small line-clamp-2">Sự kiện thu hút hơn 200 giáo sư, tiến sĩ và y bác sĩ trong ngành cùng thảo luận về tương lai trí tuệ nhân tạo.</p>
                          </div>
                      </div>
                  </div>
              </div>
          </div>
      </section>

    </div>
  );
};

export default HomePage;
