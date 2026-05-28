import React, { useState, useEffect, useRef } from 'react';
import { Container, Row, Col, Card, Form, Button, Table, Badge, Spinner, Tabs, Tab, Modal, InputGroup } from 'react-bootstrap';
import { FaUserMd, FaNotesMedical, FaPills, FaVial, FaSave, FaCheck, FaTimes, FaSearch, FaStethoscope, FaMagic, FaExclamationTriangle } from 'react-icons/fa';
import api from '../services/api';
import { toast } from 'react-toastify';

const DoctorPage = () => {
    const [danhSachPhieu, setDanhSachPhieu] = useState([]);
    const [currentTab, setCurrentTab] = useState('Đang khám');
    const [loadingDanhSach, setLoadingDanhSach] = useState(false);
    const [selectedPhieu, setSelectedPhieu] = useState(null);
    const [chiTietPhieu, setChiTietPhieu] = useState(null);
    const [loadingChiTiet, setLoadingChiTiet] = useState(false);
    const [viewKqModal, setViewKqModal] = useState({ show: false, data: null });
    const [danhSachBenhNhan, setDanhSachBenhNhan] = useState([]);
    const [historyModal, setHistoryModal] = useState({ show: false, data: [], loading: false, patient: null });

    // Dictionaries
    const [danhMucBenh, setDanhMucBenh] = useState([]);
    const [danhMucThuoc, setDanhMucThuoc] = useState([]);
    const [danhMucDV, setDanhMucDV] = useState([]);

    // Form data
    const [formData, setFormData] = useState({
        maPhieuKhamBenh: 0,
        trieuChung: '',
        ketLuan: '',
        chieuCao: '',
        canNang: '',
        nhietDo: '',
        huyetApTamThu: '',
        huyetApTamTruong: '',
        mach: '',
        nhipTho: '',
        spO2: '',
        yeuCauCanLamSang: false,
        danhSachMaBenh: [],
        donThuoc: [],
        chiDinhs: [],
        danDo: '',
        ngayTaiKham: ''
    });

    const [aiRecommendations, setAiRecommendations] = useState([]);
    const [loadingAI, setLoadingAI] = useState(false);
    
    // For Autocomplete/Search
    const [searchBenh, setSearchBenh] = useState('');
    const [searchThuoc, setSearchThuoc] = useState('');
    const [searchDV, setSearchDV] = useState('');

    useEffect(() => {
        fetchDictionaries();
        fetchDanhSach(currentTab);
    }, [currentTab]);

    const fetchDictionaries = async () => {
        try {
            const [resBenh, resThuoc, resDV] = await Promise.all([
                api.get('/BacSiApi/danh-sach-benh'),
                api.get('/BacSiApi/danh-sach-thuoc'),
                api.get('/BacSiApi/danh-sach-dv')
            ]);
            setDanhMucBenh(resBenh.data);
            setDanhMucThuoc(resThuoc.data);
            setDanhMucDV(resDV.data);
        } catch (error) {
            console.error("Error fetching dictionaries", error);
            toast.error("Không thể tải danh mục!");
        }
    };

    const fetchDanhSach = async (trangThai) => {
        setLoadingDanhSach(true);
        try {
            if (trangThai === 'Tra cứu') {
                const response = await api.get('/BacSiApi/danh-sach-benh-nhan');
                setDanhSachBenhNhan(response.data);
            } else {
                const response = await api.get(`/BacSiApi/danh-sach/${trangThai}`);
                setDanhSachPhieu(response.data);
            }
        } catch (error) {
            toast.error("Lỗi khi tải danh sách");
        } finally {
            setLoadingDanhSach(false);
        }
    };

    const handleViewHistory = async (patient) => {
        setHistoryModal({ show: true, data: [], loading: true, patient });
        try {
            const res = await api.get(`/BacSiApi/lich-su-kham/${patient.maBN}`);
            setHistoryModal({ show: true, data: res.data, loading: false, patient });
        } catch (error) {
            toast.error("Lỗi khi tải lịch sử khám");
            setHistoryModal(prev => ({ ...prev, loading: false }));
        }
    };

    const handleSelectPhieu = async (phieu) => {
        if (phieu.trangThai === "Chờ khám") {
            try {
                await api.post(`/BacSiApi/tiep-nhan/${phieu.maPhieuKhamBenh}`);
                toast.success("Tiếp nhận bệnh nhân thành công");
                fetchDanhSach(currentTab);
            } catch (error) {
                toast.error("Lỗi khi tiếp nhận");
                return;
            }
        }

        setSelectedPhieu(phieu);
        setLoadingChiTiet(true);
        try {
            const response = await api.get(`/BacSiApi/chi-tiet/${phieu.maPhieuKhamBenh}`);
            const data = response.data;
            setChiTietPhieu(data);
            
            setFormData({
                maPhieuKhamBenh: data.maPhieuKhamBenh,
                trieuChung: data.trieuChung || '',
                ketLuan: data.ketLuan || '',
                chieuCao: data.chieuCao || '',
                canNang: data.canNang || '',
                nhietDo: data.nhietDo || '',
                huyetApTamThu: data.huyetApTamThu || '',
                huyetApTamTruong: data.huyetApTamTruong || '',
                mach: data.mach || '',
                nhipTho: data.nhipTho || '',
                spO2: data.spO2 || '',
                yeuCauCanLamSang: false,
                danhSachMaBenh: data.danhSachBenh?.map(b => b.maBenh) || [],
                donThuoc: data.danhSachThuoc?.map(t => ({
                    maThuoc: t.maThuoc,
                    soLuongSang: t.soLuongSang || 0,
                    soLuongTrua: t.soLuongTrua || 0,
                    soLuongChieu: t.soLuongChieu || 0,
                    soLuongToi: t.soLuongToi || 0,
                    soNgayDung: t.soNgayDung || 0,
                    tongSoLuong: t.soLuong || 0,
                    ghiChu: t.ghiChu || ''
                })) || [],
                chiDinhs: data.danhSachDichVu?.map(dv => ({
                    maDV: dv.maDV,
                    maPhong: dv.maPhong
                })) || [],
                danDo: data.danDo || '',
                ngayTaiKham: data.ngayTaiKhamStr || ''
            });

            // Reset AI state
            setAiRecommendations([]);
            
        } catch (error) {
            toast.error("Lỗi khi tải chi tiết khám");
        } finally {
            setLoadingChiTiet(false);
        }
    };

    const handleFormChange = (e) => {
        const { name, value, type, checked } = e.target;
        setFormData(prev => ({
            ...prev,
            [name]: type === 'checkbox' ? checked : value
        }));
    };

    // AI Recommend
    const getAiRecommendations = async () => {
        if (formData.danhSachMaBenh.length === 0) {
            toast.warning("Vui lòng chọn ít nhất 1 chẩn đoán bệnh trước khi gọi AI!");
            return;
        }

        setLoadingAI(true);
        try {
            // Lấy mã bệnh đầu tiên để AI gợi ý
            const mainDiseaseId = formData.danhSachMaBenh[0];
            const response = await api.get(`/BacSiApi/goi-y-thuoc?nodeId=${mainDiseaseId}&top_k=5`);
            if (response.data.success || response.data.goiY?.length > 0) {
                setAiRecommendations(response.data.goiY);
                toast.success("Đã lấy gợi ý từ AI!");
            } else {
                toast.info(response.data.message || "Không có gợi ý phù hợp.");
            }
        } catch (error) {
            toast.error("Lỗi kết nối AI Server!");
        } finally {
            setLoadingAI(false);
        }
    };

    const handleAddThuoc = (thuoc) => {
        if (formData.donThuoc.find(t => t.maThuoc === thuoc.maThuoc)) {
            toast.warning("Thuốc này đã có trong đơn!");
            return;
        }
        setFormData(prev => ({
            ...prev,
            donThuoc: [...prev.donThuoc, {
                maThuoc: thuoc.maThuoc,
                tenThuoc: thuoc.tenThuoc,
                soLuongSang: 0,
                soLuongTrua: 0,
                soLuongChieu: 0,
                soLuongToi: 0,
                soNgayDung: 1,
                tongSoLuong: 1,
                ghiChu: ''
            }]
        }));
        setSearchThuoc('');
    };

    const handleAddDichVu = async (dv) => {
        if (formData.chiDinhs.find(d => d.maDV === dv.maDV)) {
            toast.warning("Dịch vụ này đã được chỉ định!");
            return;
        }

        let maPhong = 0;
        try {
            const res = await api.get(`/BacSiApi/phong-dich-vu/${dv.maDV}`);
            maPhong = res.data?.[0]?.maPhong || 0;
        } catch {
            maPhong = 0;
        }

        setFormData(prev => ({
            ...prev,
            chiDinhs: [...prev.chiDinhs, {
                maDV: dv.maDV,
                tenDV: dv.tenDV,
                maPhong
            }]
        }));
        setSearchDV('');
    };

    const handleRemoveThuoc = (maThuoc) => {
        setFormData(prev => ({
            ...prev,
            donThuoc: prev.donThuoc.filter(t => t.maThuoc !== maThuoc)
        }));
    };

    const handleRemoveDichVu = (maDV) => {
        setFormData(prev => ({
            ...prev,
            chiDinhs: prev.chiDinhs.filter(d => d.maDV !== maDV)
        }));
    };

    const handleLuuKhamBenh = async () => {
        if (!formData.maPhieuKhamBenh) {
            toast.error("Vui lòng chọn một phiếu khám");
            return;
        }

        try {
            const response = await api.post('/BacSiApi/luu-kham-benh', formData);
            if (response.data.success) {
                toast.success(response.data.message);
                setSelectedPhieu(null);
                fetchDanhSach(currentTab);
            }
        } catch (error) {
            toast.error(error.response?.data?.message || "Lỗi lưu phiếu khám");
        }
    };

    return (
        <Container fluid className="py-4">
            <Row>
                {/* Left Panel - Danh sách bệnh nhân */}
                <Col md={4} lg={3}>
                    <Card className="shadow-sm h-100 border-0" style={{ borderRadius: '15px' }}>
                        <Card.Header className="bg-primary text-white" style={{ borderTopLeftRadius: '15px', borderTopRightRadius: '15px' }}>
                            <h5 className="mb-0"><FaUserMd className="me-2" /> Bệnh Nhân</h5>
                        </Card.Header>
                        <Card.Body className="p-0">
                            <Tabs activeKey={currentTab} onSelect={(k) => setCurrentTab(k)} className="nav-justified doctor-tabs" style={{ fontSize: '0.9rem' }}>
                                <Tab eventKey="Chờ khám" title="Chờ Khám"></Tab>
                                <Tab eventKey="Đang khám" title="Đang Khám"></Tab>
                                <Tab eventKey="Hoàn thành" title="Hoàn Thành"></Tab>
                                <Tab eventKey="Tra cứu" title="Tra cứu"></Tab>
                            </Tabs>
                            <div className="p-2" style={{ maxHeight: '70vh', overflowY: 'auto' }}>
                                {loadingDanhSach ? (
                                    <div className="text-center p-4"><Spinner animation="border" variant="primary" /></div>
                                ) : currentTab === 'Tra cứu' ? (
                                    danhSachBenhNhan.length === 0 ? (
                                        <div className="text-center p-4 text-muted">Không có dữ liệu</div>
                                    ) : (
                                        <div className="mb-2">
                                            <Form.Control type="text" placeholder="Tìm kiếm bệnh nhân..." className="mb-2" 
                                                onChange={(e) => {
                                                    const val = e.target.value.toLowerCase();
                                                    const filtered = danhSachBenhNhan.filter(bn => bn.hoTen.toLowerCase().includes(val) || bn.sdt?.includes(val));
                                                    // In a real app we'd keep original list separate, but for simplicity:
                                                }} 
                                            />
                                            {danhSachBenhNhan.map((bn, idx) => (
                                                <Card key={idx} className="mb-2 cursor-pointer patient-card" onClick={() => handleViewHistory(bn)}>
                                                    <Card.Body className="p-3">
                                                        <div className="d-flex justify-content-between align-items-center">
                                                            <h6 className="mb-1 fw-bold text-primary">{bn.hoTen}</h6>
                                                            <Badge bg="info">Xem LS</Badge>
                                                        </div>
                                                        <small className="text-muted">{bn.gioiTinh} - {bn.tuoi} tuổi - {bn.sdt}</small>
                                                    </Card.Body>
                                                </Card>
                                            ))}
                                        </div>
                                    )
                                ) : danhSachPhieu.length === 0 ? (
                                    <div className="text-center p-4 text-muted">Không có dữ liệu</div>
                                ) : (
                                    danhSachPhieu.map(phieu => (
                                        <Card 
                                            key={phieu.maPhieuKhamBenh} 
                                            className={`mb-2 cursor-pointer patient-card ${selectedPhieu?.maPhieuKhamBenh === phieu.maPhieuKhamBenh ? 'border-primary' : ''}`}
                                            onClick={() => handleSelectPhieu(phieu)}
                                            style={{ transition: 'all 0.2s', cursor: 'pointer', backgroundColor: selectedPhieu?.maPhieuKhamBenh === phieu.maPhieuKhamBenh ? '#f0f8ff' : '#fff' }}
                                        >
                                            <Card.Body className="p-3">
                                                <div className="d-flex justify-content-between align-items-center">
                                                    <h6 className="mb-1 fw-bold text-primary">{phieu.stt}. {phieu.tenBN}</h6>
                                                    <Badge bg={phieu.trangThai === 'Chờ khám' ? 'warning' : phieu.trangThai === 'Hoàn thành' ? 'success' : 'info'}>
                                                        {phieu.trangThai}
                                                    </Badge>
                                                </div>
                                                <small className="text-muted">{phieu.gioiTinh} - {phieu.tuoi} tuổi</small>
                                                <div className="mt-1 small text-truncate" style={{ maxWidth: '100%' }}>Lý do: {phieu.lyDoDenKham}</div>
                                            </Card.Body>
                                        </Card>
                                    ))
                                )}
                            </div>
                        </Card.Body>
                    </Card>
                </Col>

                {/* Right Panel - Chi tiết khám */}
                <Col md={8} lg={9}>
                    {!selectedPhieu ? (
                        <Card className="shadow-sm h-100 border-0 d-flex justify-content-center align-items-center bg-light" style={{ borderRadius: '15px', minHeight: '80vh' }}>
                            <div className="text-center text-muted">
                                <FaStethoscope size={64} className="mb-3 text-secondary opacity-50" />
                                <h4>Chọn bệnh nhân từ danh sách</h4>
                                <p>Thông tin khám bệnh sẽ hiển thị tại đây</p>
                            </div>
                        </Card>
                    ) : loadingChiTiet ? (
                        <Card className="shadow-sm h-100 border-0 d-flex justify-content-center align-items-center" style={{ borderRadius: '15px', minHeight: '80vh' }}>
                            <Spinner animation="border" variant="primary" />
                        </Card>
                    ) : chiTietPhieu && (
                        <Card className="shadow-sm h-100 border-0" style={{ borderRadius: '15px' }}>
                            <Card.Header className="bg-white border-bottom py-3">
                                <Row className="align-items-center">
                                    <Col>
                                        <h4 className="mb-0 text-primary fw-bold">{chiTietPhieu.tenBN}</h4>
                                        <div className="text-muted mt-1">
                                            {chiTietPhieu.gioiTinh} | {chiTietPhieu.tuoi} tuổi | BHYT: {chiTietPhieu.bhyt ? <Badge bg="success">Có ({chiTietPhieu.mucHuongBHYT}%)</Badge> : <Badge bg="secondary">Không</Badge>}
                                        </div>
                                    </Col>
                                    <Col className="text-end">
                                        <Button variant="primary" size="lg" className="px-4" onClick={handleLuuKhamBenh}>
                                            <FaSave className="me-2" /> Lưu Kết Quả
                                        </Button>
                                    </Col>
                                </Row>
                            </Card.Header>

                            <Card.Body style={{ overflowY: 'auto', maxHeight: '70vh' }}>
                                <Row>
                                    {/* Sinh Hiệu */}
                                    <Col md={12} className="mb-4">
                                        <h6 className="fw-bold text-secondary mb-3"><FaNotesMedical className="me-2"/> Sinh hiệu & Chỉ số</h6>
                                        <Row className="g-3">
                                            <Col md={2} sm={4}><Form.Group><Form.Label>Chiều cao (cm)</Form.Label><Form.Control type="number" name="chieuCao" value={formData.chieuCao} onChange={handleFormChange} /></Form.Group></Col>
                                            <Col md={2} sm={4}><Form.Group><Form.Label>Cân nặng (kg)</Form.Label><Form.Control type="number" name="canNang" value={formData.canNang} onChange={handleFormChange} /></Form.Group></Col>
                                            <Col md={2} sm={4}><Form.Group><Form.Label>Nhiệt độ (°C)</Form.Label><Form.Control type="number" name="nhietDo" value={formData.nhietDo} onChange={handleFormChange} /></Form.Group></Col>
                                            <Col md={3} sm={6}><Form.Group><Form.Label>Huyết áp (mmHg)</Form.Label>
                                                <div className="d-flex align-items-center">
                                                    <Form.Control type="number" name="huyetApTamThu" value={formData.huyetApTamThu} onChange={handleFormChange} placeholder="Thu" />
                                                    <span className="mx-2">/</span>
                                                    <Form.Control type="number" name="huyetApTamTruong" value={formData.huyetApTamTruong} onChange={handleFormChange} placeholder="Trương" />
                                                </div>
                                            </Form.Group></Col>
                                            <Col md={1} sm={3}><Form.Group><Form.Label>Nhịp tim</Form.Label><Form.Control type="number" name="mach" value={formData.mach} onChange={handleFormChange} /></Form.Group></Col>
                                            <Col md={1} sm={3}><Form.Group><Form.Label>Nhịp thở</Form.Label><Form.Control type="number" name="nhipTho" value={formData.nhipTho} onChange={handleFormChange} /></Form.Group></Col>
                                            <Col md={1} sm={3}><Form.Group><Form.Label>SpO2 (%)</Form.Label><Form.Control type="number" name="spO2" value={formData.spO2} onChange={handleFormChange} /></Form.Group></Col>
                                        </Row>
                                    </Col>

                                    {/* Khám Lâm Sàng */}
                                    <Col md={12} className="mb-4">
                                        <h6 className="fw-bold text-secondary mb-3"><FaStethoscope className="me-2"/> Khám lâm sàng</h6>
                                        <Row className="g-3">
                                            <Col md={6}>
                                                <Form.Group>
                                                    <Form.Label>Lý do khám / Triệu chứng <span className="text-danger">*</span></Form.Label>
                                                    <Form.Control as="textarea" rows={3} name="trieuChung" value={formData.trieuChung} onChange={handleFormChange} required />
                                                </Form.Group>
                                            </Col>
                                            <Col md={6}>
                                                <Form.Group>
                                                    <Form.Label>Kết luận lâm sàng</Form.Label>
                                                    <Form.Control as="textarea" rows={3} name="ketLuan" value={formData.ketLuan} onChange={handleFormChange} />
                                                </Form.Group>
                                            </Col>
                                        </Row>
                                    </Col>

                                    {/* Danh sách Kết quả CLS (Nếu có) */}
                                    {chiTietPhieu.ketQuaCLS && chiTietPhieu.ketQuaCLS.length > 0 && (
                                        <Col md={12} className="mb-4 animate-fade-in">
                                            <Card className="border border-success bg-light rounded-3 shadow-sm">
                                                <Card.Header className="bg-success text-white fw-bold">
                                                    <FaCheck className="me-2"/> Đã có Kết Quả Cận Lâm Sàng
                                                </Card.Header>
                                                <Card.Body className="p-0">
                                                    <Table size="sm" hover className="mb-0 bg-white align-middle">
                                                        <thead className="bg-light">
                                                            <tr>
                                                                <th>Dịch vụ</th>
                                                                <th>Người thực hiện</th>
                                                                <th>Thời gian</th>
                                                                <th className="text-center">Hành động</th>
                                                            </tr>
                                                        </thead>
                                                        <tbody>
                                                            {chiTietPhieu.ketQuaCLS.map((kq, idx) => (
                                                                <tr key={idx}>
                                                                    <td className="fw-bold text-primary">{kq.tenDV}</td>
                                                                    <td>{kq.nguoiThucHien}</td>
                                                                    <td>{kq.ngayThucHienStr}</td>
                                                                    <td className="text-center">
                                                                        <Button size="sm" variant="outline-success" onClick={() => setViewKqModal({ show: true, data: kq })}>
                                                                            Xem Kết Quả
                                                                        </Button>
                                                                    </td>
                                                                </tr>
                                                            ))}
                                                        </tbody>
                                                    </Table>
                                                </Card.Body>
                                            </Card>
                                        </Col>
                                    )}

                                    {/* Nhánh CLS vs Kê Đơn */}
                                    <Col md={12} className="mb-4">
                                        <Card className="border-0 bg-light p-3 rounded-3 shadow-sm">
                                            <Form.Check 
                                                type="switch"
                                                id="switch-cls"
                                                label={<span className="fw-bold ms-2 text-primary">Yêu cầu Cận Lâm Sàng</span>}
                                                name="yeuCauCanLamSang"
                                                checked={formData.yeuCauCanLamSang}
                                                onChange={handleFormChange}
                                                style={{ fontSize: '1.1rem' }}
                                            />
                                            {formData.yeuCauCanLamSang && (
                                                <div className="mt-3 animate-fade-in">
                                                    <h6 className="fw-bold"><FaVial className="me-2"/> Chỉ định Cận Lâm Sàng</h6>
                                                    <InputGroup className="mb-3 mt-2">
                                                        <Form.Select value={searchDV} onChange={(e) => setSearchDV(e.target.value)}>
                                                            <option value="">-- Chọn dịch vụ --</option>
                                                            {danhMucDV.map(dv => <option key={dv.maDV} value={dv.maDV}>{dv.tenDV} - {dv.giaDichVu.toLocaleString()}đ</option>)}
                                                        </Form.Select>
                                                        <Button variant="outline-primary" onClick={() => {
                                                            const dv = danhMucDV.find(d => d.maDV === searchDV);
                                                            if (dv) handleAddDichVu(dv);
                                                        }}>Thêm Dịch Vụ</Button>
                                                    </InputGroup>
                                                    
                                                    {formData.chiDinhs.length > 0 && (
                                                        <Table size="sm" bordered hover className="bg-white">
                                                            <thead>
                                                                <tr>
                                                                    <th>Mã DV</th>
                                                                    <th>Tên DV</th>
                                                                    <th>Phòng TH (Auto)</th>
                                                                    <th className="text-center">Xóa</th>
                                                                </tr>
                                                            </thead>
                                                            <tbody>
                                                                {formData.chiDinhs.map(c => (
                                                                    <tr key={c.maDV}>
                                                                        <td>{c.maDV}</td>
                                                                        <td>{c.tenDV || danhMucDV.find(d => d.maDV === c.maDV)?.tenDV}</td>
                                                                        <td>P.{c.maPhong}</td>
                                                                        <td className="text-center">
                                                                            <Button variant="link" className="text-danger p-0" onClick={() => handleRemoveDichVu(c.maDV)}><FaTimes/></Button>
                                                                        </td>
                                                                    </tr>
                                                                ))}
                                                            </tbody>
                                                        </Table>
                                                    )}
                                                </div>
                                            )}
                                        </Card>
                                    </Col>

                                    {/* Chẩn Đoán & Kê Đơn */}
                                    {!formData.yeuCauCanLamSang && (
                                        <Col md={12} className="mb-4 animate-fade-in">
                                            <h6 className="fw-bold text-secondary mb-3"><FaPills className="me-2"/> Chẩn đoán & Kê đơn thuốc</h6>
                                            
                                            <div className="mb-4">
                                                <Form.Label className="fw-bold">Chẩn đoán (Bệnh)</Form.Label>
                                                <Form.Select multiple style={{ height: '120px' }} 
                                                    value={formData.danhSachMaBenh}
                                                    onChange={(e) => {
                                                        const values = Array.from(e.target.selectedOptions, option => option.value);
                                                        setFormData(prev => ({...prev, danhSachMaBenh: values}));
                                                    }}
                                                >
                                                    {danhMucBenh.map(b => (
                                                        <option key={b.maBenh} value={b.maBenh}>{b.maBenh} - {b.tenBenh}</option>
                                                    ))}
                                                </Form.Select>
                                                <Form.Text className="text-muted">Giữ Ctrl hoặc Kéo chuột để chọn nhiều bệnh.</Form.Text>
                                            </div>

                                            <Card className="border border-info mb-4 shadow-sm">
                                                <Card.Header className="bg-info text-white d-flex justify-content-between align-items-center">
                                                    <span className="fw-bold"><FaMagic className="me-2"/> Trợ lý AI Gợi ý Thuốc</span>
                                                    <Button variant="light" size="sm" onClick={getAiRecommendations} disabled={loadingAI}>
                                                        {loadingAI ? <Spinner size="sm" animation="border" /> : 'Nhận Gợi Ý'}
                                                    </Button>
                                                </Card.Header>
                                                <Card.Body>
                                                    {aiRecommendations.length > 0 ? (
                                                        <Row className="g-2">
                                                            {aiRecommendations.map((ai, idx) => (
                                                                <Col md={4} key={idx}>
                                                                    <Card className="h-100 border-0 bg-light">
                                                                        <Card.Body className="p-2 d-flex flex-column">
                                                                            <h6 className="mb-1 text-primary">{ai.target_node}</h6>
                                                                            <small className="text-muted mb-2">Độ tin cậy: {(ai.score * 100).toFixed(1)}%</small>
                                                                            <Button size="sm" variant="outline-success" className="mt-auto" onClick={() => {
                                                                                const thuoc = danhMucThuoc.find(t => t.tenThuoc.toLowerCase().includes(ai.target_node.toLowerCase()));
                                                                                if (thuoc) handleAddThuoc(thuoc);
                                                                                else toast.warning("Không tìm thấy mã thuốc tương ứng trong danh mục!");
                                                                            }}>Thêm vào Đơn</Button>
                                                                        </Card.Body>
                                                                    </Card>
                                                                </Col>
                                                            ))}
                                                        </Row>
                                                    ) : (
                                                        <div className="text-muted text-center py-3">Chưa có gợi ý. Chọn bệnh và bấm "Nhận Gợi Ý".</div>
                                                    )}
                                                </Card.Body>
                                            </Card>

                                            <div>
                                                <Form.Label className="fw-bold">Kê đơn</Form.Label>
                                                <InputGroup className="mb-3">
                                                    <Form.Select value={searchThuoc} onChange={(e) => setSearchThuoc(e.target.value)}>
                                                        <option value="">-- Chọn thuốc --</option>
                                                        {danhMucThuoc.map(t => <option key={t.maThuoc} value={t.maThuoc}>{t.tenThuoc} - {t.donViCoBan}</option>)}
                                                    </Form.Select>
                                                    <Button variant="outline-primary" onClick={() => {
                                                        const t = danhMucThuoc.find(x => x.maThuoc === searchThuoc);
                                                        if (t) handleAddThuoc(t);
                                                    }}>Thêm Thuốc</Button>
                                                </InputGroup>

                                                {formData.donThuoc.length > 0 && (
                                                    <Table size="sm" responsive bordered className="align-middle">
                                                        <thead className="bg-light">
                                                            <tr>
                                                                <th style={{width: '25%'}}>Tên Thuốc</th>
                                                                <th>Sáng</th>
                                                                <th>Trưa</th>
                                                                <th>Chiều</th>
                                                                <th>Tối</th>
                                                                <th>Ngày</th>
                                                                <th>Tổng</th>
                                                                <th style={{width: '20%'}}>Cách dùng</th>
                                                                <th></th>
                                                            </tr>
                                                        </thead>
                                                        <tbody>
                                                            {formData.donThuoc.map((dt, idx) => (
                                                                <tr key={dt.maThuoc}>
                                                                    <td className="fw-bold text-primary">{dt.tenThuoc || danhMucThuoc.find(x=>x.maThuoc===dt.maThuoc)?.tenThuoc}</td>
                                                                    <td><Form.Control size="sm" type="number" min="0" value={dt.soLuongSang} onChange={e => {
                                                                        const arr = [...formData.donThuoc];
                                                                        arr[idx].soLuongSang = parseFloat(e.target.value) || 0;
                                                                        setFormData({...formData, donThuoc: arr});
                                                                    }}/></td>
                                                                    <td><Form.Control size="sm" type="number" min="0" value={dt.soLuongTrua} onChange={e => {
                                                                        const arr = [...formData.donThuoc];
                                                                        arr[idx].soLuongTrua = parseFloat(e.target.value) || 0;
                                                                        setFormData({...formData, donThuoc: arr});
                                                                    }}/></td>
                                                                    <td><Form.Control size="sm" type="number" min="0" value={dt.soLuongChieu} onChange={e => {
                                                                        const arr = [...formData.donThuoc];
                                                                        arr[idx].soLuongChieu = parseFloat(e.target.value) || 0;
                                                                        setFormData({...formData, donThuoc: arr});
                                                                    }}/></td>
                                                                    <td><Form.Control size="sm" type="number" min="0" value={dt.soLuongToi} onChange={e => {
                                                                        const arr = [...formData.donThuoc];
                                                                        arr[idx].soLuongToi = parseFloat(e.target.value) || 0;
                                                                        setFormData({...formData, donThuoc: arr});
                                                                    }}/></td>
                                                                    <td><Form.Control size="sm" type="number" min="1" value={dt.soNgayDung} onChange={e => {
                                                                        const arr = [...formData.donThuoc];
                                                                        arr[idx].soNgayDung = parseInt(e.target.value) || 1;
                                                                        setFormData({...formData, donThuoc: arr});
                                                                    }}/></td>
                                                                    <td><Form.Control size="sm" type="number" min="1" value={dt.tongSoLuong} onChange={e => {
                                                                        const arr = [...formData.donThuoc];
                                                                        arr[idx].tongSoLuong = parseFloat(e.target.value) || 1;
                                                                        setFormData({...formData, donThuoc: arr});
                                                                    }}/></td>
                                                                    <td><Form.Control size="sm" type="text" placeholder="Ghi chú" value={dt.ghiChu} onChange={e => {
                                                                        const arr = [...formData.donThuoc];
                                                                        arr[idx].ghiChu = e.target.value;
                                                                        setFormData({...formData, donThuoc: arr});
                                                                    }}/></td>
                                                                    <td className="text-center"><Button variant="link" className="text-danger p-0" onClick={() => handleRemoveThuoc(dt.maThuoc)}><FaTimes/></Button></td>
                                                                </tr>
                                                            ))}
                                                        </tbody>
                                                    </Table>
                                                )}
                                            </div>
                                            <Row className="mt-3">
                                                <Col md={8}>
                                                    <Form.Group>
                                                        <Form.Label>Dặn dò của Bác sĩ</Form.Label>
                                                        <Form.Control type="text" name="danDo" value={formData.danDo} onChange={handleFormChange} placeholder="Uống nhiều nước, kiêng dầu mỡ..." />
                                                    </Form.Group>
                                                </Col>
                                                <Col md={4}>
                                                    <Form.Group>
                                                        <Form.Label>Ngày tái khám</Form.Label>
                                                        <Form.Control type="date" name="ngayTaiKham" value={formData.ngayTaiKham} onChange={handleFormChange} />
                                                    </Form.Group>
                                                </Col>
                                            </Row>
                                        </Col>
                                    )}
                                </Row>
                            </Card.Body>
                        </Card>
                    )}
                </Col>
            </Row>

            {/* Modal Xem Kết Quả CLS */}
            <Modal show={viewKqModal.show} onHide={() => setViewKqModal({ show: false, data: null })} size="lg" centered>
                <Modal.Header closeButton className="bg-success text-white">
                    <Modal.Title><FaCheck className="me-2"/> Kết Quả Cận Lâm Sàng</Modal.Title>
                </Modal.Header>
                <Modal.Body>
                    {viewKqModal.data && (
                        <div>
                            <h5 className="text-primary fw-bold mb-3">{viewKqModal.data.tenDV}</h5>
                            <Row className="mb-3">
                                <Col md={6}><strong>Người thực hiện:</strong> {viewKqModal.data.nguoiThucHien}</Col>
                                <Col md={6}><strong>Thời gian:</strong> {viewKqModal.data.ngayThucHienStr}</Col>
                            </Row>
                            <div className="p-3 bg-light border rounded mb-3">
                                <h6><strong>Kết luận chuyên môn:</strong></h6>
                                <p className="mb-0" style={{ whiteSpace: 'pre-wrap' }}>{viewKqModal.data.noiDungKetQua}</p>
                            </div>
                            {viewKqModal.data.fileKetQua && (
                                <div>
                                    <h6><strong>File đính kèm:</strong></h6>
                                    <a href={viewKqModal.data.fileKetQua} target="_blank" rel="noreferrer" className="btn btn-sm btn-outline-primary">
                                        Tải file / Xem hình ảnh
                                    </a>
                                </div>
                            )}
                        </div>
                    )}
                </Modal.Body>
                <Modal.Footer>
                    <Button variant="secondary" onClick={() => setViewKqModal({ show: false, data: null })}>Đóng</Button>
                </Modal.Footer>
            </Modal>

            {/* Modal Lịch sử khám */}
            <Modal show={historyModal.show} onHide={() => setHistoryModal({ show: false, data: [], loading: false, patient: null })} size="xl" scrollable centered>
                <Modal.Header closeButton className="bg-primary text-white">
                    <Modal.Title><FaNotesMedical className="me-2"/> Lịch sử khám bệnh: {historyModal.patient?.hoTen}</Modal.Title>
                </Modal.Header>
                <Modal.Body className="bg-light">
                    {historyModal.loading ? (
                        <div className="text-center p-5"><Spinner animation="border" variant="primary"/></div>
                    ) : historyModal.data.length === 0 ? (
                        <div className="text-center p-5 text-muted">Chưa có lịch sử khám bệnh.</div>
                    ) : (
                        historyModal.data.map((hs, idx) => (
                            <Card key={idx} className="mb-3 shadow-sm border-0">
                                <Card.Header className="bg-white border-bottom fw-bold text-primary d-flex justify-content-between">
                                    <span>Phiếu khám: {hs.maPhieuKhamBenh}</span>
                                    <span>Ngày: {new Date(hs.ngayKham).toLocaleDateString('vi-VN')}</span>
                                </Card.Header>
                                <Card.Body>
                                    <Row className="mb-2">
                                        <Col md={6}><strong>Bác sĩ khám:</strong> {hs.bacSi}</Col>
                                        <Col md={6}><strong>Lý do đến khám:</strong> {hs.lyDoDenKham}</Col>
                                    </Row>
                                    <Row className="mb-2">
                                        <Col md={12}><strong>Chẩn đoán:</strong> {hs.chanDoan?.join(', ')}</Col>
                                    </Row>
                                    <Row className="mb-2">
                                        <Col md={12}><strong>Kết luận:</strong> {hs.ketLuan}</Col>
                                    </Row>
                                    {hs.dichVu?.length > 0 && (
                                        <Row className="mb-2">
                                            <Col md={12}><strong>Dịch vụ CLS:</strong> {hs.dichVu.join(', ')}</Col>
                                        </Row>
                                    )}
                                    {hs.thuoc?.length > 0 && (
                                        <div className="mt-3">
                                            <strong>Đơn thuốc:</strong>
                                            <Table size="sm" bordered hover className="mt-1 bg-white">
                                                <thead className="bg-light">
                                                    <tr>
                                                        <th>Tên thuốc</th>
                                                        <th>Số lượng</th>
                                                        <th>Đơn vị</th>
                                                        <th>Cách dùng</th>
                                                    </tr>
                                                </thead>
                                                <tbody>
                                                    {hs.thuoc.map((t, tidx) => (
                                                        <tr key={tidx}>
                                                            <td>{t.tenThuoc}</td>
                                                            <td>{t.soLuong}</td>
                                                            <td>{t.donViTinh}</td>
                                                            <td>{t.cachDung}</td>
                                                        </tr>
                                                    ))}
                                                </tbody>
                                            </Table>
                                        </div>
                                    )}
                                </Card.Body>
                            </Card>
                        ))
                    )}
                </Modal.Body>
                <Modal.Footer>
                    <Button variant="secondary" onClick={() => setHistoryModal({ show: false, data: [], loading: false, patient: null })}>Đóng</Button>
                </Modal.Footer>
            </Modal>
        </Container>
    );
};

export default DoctorPage;
