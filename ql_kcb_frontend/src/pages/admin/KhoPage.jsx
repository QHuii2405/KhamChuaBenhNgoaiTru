import React, { useState, useEffect } from 'react';
import { Container, Row, Col, Card, Button, Table, Badge, Spinner, Tabs, Tab, Modal, Form, Alert } from 'react-bootstrap';
import { FaBoxes, FaTruckLoading, FaExchangeAlt, FaPlus, FaCheckCircle, FaExclamationTriangle, FaTrash } from 'react-icons/fa';
import api from '../../services/api';
import { toast } from 'react-toastify';

const KhoPage = () => {
    const [currentTab, setCurrentTab] = useState('ton-kho');
    const [tonKho, setTonKho] = useState([]);
    const [phieuNhap, setPhieuNhap] = useState([]);
    const [phieuChuyen, setPhieuChuyen] = useState([]);
    const [loading, setLoading] = useState(false);

    // Modal states
    const [showNhapModal, setShowNhapModal] = useState(false);
    const [showChuyenModal, setShowChuyenModal] = useState(false);

    // Form states
    const [nhapForm, setNhapForm] = useState({ maNSX: 1, ghiChu: '' });
    const [nhapChiTiet, setNhapChiTiet] = useState([{ maThuoc: 'T001', tenThuoc: 'Paracetamol 500mg', maLo: '', hanSuDung: '', soLuongNhap: 0, donGiaNhap: 0 }]);

    const [chuyenForm, setChuyenForm] = useState({ maKhoNguon: 1, maKhoDich: 2, ghiChu: '' });
    const [chuyenChiTiet, setChuyenChiTiet] = useState([{ maThuoc: 'T001', maLo: '', soLuongChuyen: 0 }]);

    useEffect(() => {
        fetchData(currentTab);
    }, [currentTab]);

    const fetchData = async (tab) => {
        setLoading(true);
        try {
            if (tab === 'ton-kho') {
                const res = await api.get('/KhoApi/ton-kho');
                setTonKho(res.data);
            } else if (tab === 'phieu-nhap') {
                const res = await api.get('/KhoApi/phieu-nhap');
                setPhieuNhap(res.data);
            } else if (tab === 'phieu-chuyen') {
                const res = await api.get('/KhoApi/phieu-chuyen');
                setPhieuChuyen(res.data);
            }
        } catch (error) {
            toast.error("Lỗi khi tải dữ liệu");
        } finally {
            setLoading(false);
        }
    };

    const danhSachThuoc = [
        { maThuoc: 'T001', tenThuoc: 'Paracetamol 500mg' },
        { maThuoc: 'T002', tenThuoc: 'Amoxicillin 250mg' },
        { maThuoc: 'T003', tenThuoc: 'Vitamin C' }
    ];

    const handleAddRowNhap = () => {
        setNhapChiTiet([...nhapChiTiet, { maThuoc: 'T001', tenThuoc: 'Paracetamol 500mg', maLo: '', hanSuDung: '', soLuongNhap: 0, donGiaNhap: 0 }]);
    };
    
    const handleRemoveRowNhap = (index) => {
        setNhapChiTiet(nhapChiTiet.filter((_, i) => i !== index));
    };

    const handleUpdateRowNhap = (index, field, value) => {
        const newRows = [...nhapChiTiet];
        newRows[index][field] = value;
        if (field === 'maThuoc') {
            const t = danhSachThuoc.find(x => x.maThuoc === value);
            if (t) newRows[index].tenThuoc = t.tenThuoc;
        }
        setNhapChiTiet(newRows);
    };

    const handleAddRowChuyen = () => {
        setChuyenChiTiet([...chuyenChiTiet, { maThuoc: 'T001', maLo: '', soLuongChuyen: 0 }]);
    };
    
    const handleRemoveRowChuyen = (index) => {
        setChuyenChiTiet(chuyenChiTiet.filter((_, i) => i !== index));
    };

    const handleUpdateRowChuyen = (index, field, value) => {
        const newRows = [...chuyenChiTiet];
        newRows[index][field] = value;
        setChuyenChiTiet(newRows);
    };

    const handleCreatePhieuNhap = async (e) => {
        e.preventDefault();
        if (nhapChiTiet.length === 0) return toast.warning('Vui lòng thêm ít nhất 1 loại thuốc');
        
        // format hanSuDung to ISO if valid
        const formattedChiTiet = nhapChiTiet.map(item => ({
            ...item,
            hanSuDung: item.hanSuDung ? new Date(item.hanSuDung).toISOString() : new Date().toISOString()
        }));

        const payload = {
            maNSX: nhapForm.maNSX,
            ghiChu: nhapForm.ghiChu,
            chiTiet: formattedChiTiet
        };

        try {
            const res = await api.post('/KhoApi/tao-phieu-nhap', payload);
            if (res.data.success) {
                toast.success(res.data.message);
                setShowNhapModal(false);
                setNhapChiTiet([{ maThuoc: 'T001', tenThuoc: 'Paracetamol 500mg', maLo: '', hanSuDung: '', soLuongNhap: 0, donGiaNhap: 0 }]);
                fetchData(currentTab);
            }
        } catch (error) {
            toast.error("Lỗi khi tạo phiếu nhập");
        }
    };

    const handleCreatePhieuChuyen = async (e) => {
        e.preventDefault();
        if (chuyenChiTiet.length === 0) return toast.warning('Vui lòng thêm ít nhất 1 loại thuốc');

        const payload = {
            maKhoNguon: chuyenForm.maKhoNguon,
            maKhoDich: chuyenForm.maKhoDich,
            ghiChu: chuyenForm.ghiChu,
            chiTiet: chuyenChiTiet
        };
        try {
            const res = await api.post('/KhoApi/tao-phieu-chuyen', payload);
            if (res.data.success) {
                toast.success(res.data.message);
                setShowChuyenModal(false);
                setChuyenChiTiet([{ maThuoc: 'T001', maLo: '', soLuongChuyen: 0 }]);
                fetchData(currentTab);
            }
        } catch (error) {
            toast.error(error.response?.data?.message || "Lỗi khi tạo phiếu chuyển");
        }
    };

    return (
        <Container fluid className="py-4">
            <h3 className="mb-4 text-primary fw-bold"><FaBoxes className="me-2" /> Quản Lý Kho & Vật Tư Y Tế</h3>
            
            <Card className="shadow-sm border-0" style={{ borderRadius: '15px' }}>
                <Card.Header className="bg-white pt-3 pb-0 border-0">
                    <Tabs activeKey={currentTab} onSelect={(k) => setCurrentTab(k)} className="custom-tabs fs-5">
                        <Tab eventKey="ton-kho" title={<><FaBoxes className="me-2" /> Tồn Kho</>} />
                        <Tab eventKey="phieu-nhap" title={<><FaTruckLoading className="me-2" /> Nhập Kho</>} />
                        <Tab eventKey="phieu-chuyen" title={<><FaExchangeAlt className="me-2" /> Chuyển Kho</>} />
                    </Tabs>
                </Card.Header>
                <Card.Body className="p-4 bg-light" style={{ minHeight: '60vh' }}>
                    {loading ? (
                        <div className="text-center py-5"><Spinner animation="border" variant="primary" /></div>
                    ) : (
                        <>
                            {currentTab === 'ton-kho' && (
                                <div>
                                    <h5 className="mb-3 text-secondary">Danh sách tồn kho hiện tại</h5>
                                    <Table hover responsive className="bg-white shadow-sm rounded">
                                        <thead className="bg-primary text-white">
                                            <tr>
                                                <th>Kho</th>
                                                <th>Mã Thuốc</th>
                                                <th>Tên Thuốc</th>
                                                <th>Số Lô</th>
                                                <th>Hạn Sử Dụng</th>
                                                <th className="text-center">Số Lượng</th>
                                                <th>Giá Nhập</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            {tonKho.length === 0 ? (
                                                <tr><td colSpan="7" className="text-center py-3">Không có dữ liệu</td></tr>
                                            ) : (
                                                tonKho.map(tk => (
                                                    <tr key={tk.maTonKho}>
                                                        <td className="fw-bold text-dark">{tk.tenKho}</td>
                                                        <td>{tk.maThuoc}</td>
                                                        <td className="fw-bold text-primary">{tk.tenThuoc}</td>
                                                        <td><Badge bg="secondary">{tk.maLo}</Badge></td>
                                                        <td>{tk.hanSuDungStr}</td>
                                                        <td className="text-center fw-bold fs-5 text-success">{tk.soLuongTon} {tk.donViTinh}</td>
                                                        <td>{tk.giaNhap.toLocaleString()} VNĐ</td>
                                                    </tr>
                                                ))
                                            )}
                                        </tbody>
                                    </Table>
                                </div>
                            )}

                            {currentTab === 'phieu-nhap' && (
                                <div>
                                    <div className="d-flex justify-content-between mb-3 align-items-center">
                                        <h5 className="text-secondary mb-0">Lịch sử Phiếu Nhập Kho</h5>
                                        <Button variant="primary" onClick={() => setShowNhapModal(true)}>
                                            <FaPlus className="me-1" /> Lập Phiếu Nhập
                                        </Button>
                                    </div>
                                    <Table hover responsive className="bg-white shadow-sm rounded">
                                        <thead className="bg-info text-white">
                                            <tr>
                                                <th>Mã Phiếu</th>
                                                <th>Ngày Lập</th>
                                                <th>Nhà Cung Cấp</th>
                                                <th>Người Lập</th>
                                                <th>Tổng Tiền</th>
                                                <th>Trạng Thái</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            {phieuNhap.length === 0 ? (
                                                <tr><td colSpan="6" className="text-center py-3">Không có phiếu nhập</td></tr>
                                            ) : (
                                                phieuNhap.map(pn => (
                                                    <tr key={pn.maPhieuNhap}>
                                                        <td className="fw-bold">PN{pn.maPhieuNhap.toString().padStart(4, '0')}</td>
                                                        <td>{pn.ngayLapStr}</td>
                                                        <td>{pn.nhaCungCap}</td>
                                                        <td>{pn.nguoiLap}</td>
                                                        <td className="fw-bold text-danger">{pn.tongTienNhap.toLocaleString()} VNĐ</td>
                                                        <td><Badge bg="success"><FaCheckCircle className="me-1"/> {pn.trangThai}</Badge></td>
                                                    </tr>
                                                ))
                                            )}
                                        </tbody>
                                    </Table>
                                </div>
                            )}

                            {currentTab === 'phieu-chuyen' && (
                                <div>
                                    <div className="d-flex justify-content-between mb-3 align-items-center">
                                        <h5 className="text-secondary mb-0">Lịch sử Phiếu Chuyển Kho</h5>
                                        <Button variant="warning" onClick={() => setShowChuyenModal(true)}>
                                            <FaExchangeAlt className="me-1" /> Lập Phiếu Chuyển
                                        </Button>
                                    </div>
                                    <Table hover responsive className="bg-white shadow-sm rounded">
                                        <thead className="bg-warning text-dark">
                                            <tr>
                                                <th>Mã Phiếu</th>
                                                <th>Ngày Lập</th>
                                                <th>Kho Nguồn</th>
                                                <th>Kho Đích</th>
                                                <th>Người Lập</th>
                                                <th>Trạng Thái</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            {phieuChuyen.length === 0 ? (
                                                <tr><td colSpan="6" className="text-center py-3">Không có phiếu chuyển</td></tr>
                                            ) : (
                                                phieuChuyen.map(pc => (
                                                    <tr key={pc.maPhieuChuyen}>
                                                        <td className="fw-bold">PC{pc.maPhieuChuyen.toString().padStart(4, '0')}</td>
                                                        <td>{pc.ngayLapStr}</td>
                                                        <td className="fw-bold text-secondary">{pc.khoNguon}</td>
                                                        <td className="fw-bold text-primary">{pc.khoDich}</td>
                                                        <td>{pc.nguoiLap}</td>
                                                        <td><Badge bg="success"><FaCheckCircle className="me-1"/> {pc.trangThai}</Badge></td>
                                                    </tr>
                                                ))
                                            )}
                                        </tbody>
                                    </Table>
                                </div>
                            )}
                        </>
                    )}
                </Card.Body>
            </Card>

            {/* Modal Lập Phiếu Nhập */}
            <Modal show={showNhapModal} onHide={() => setShowNhapModal(false)} size="xl" backdrop="static">
                <Modal.Header closeButton className="bg-primary text-white">
                    <Modal.Title><FaTruckLoading className="me-2" /> Lập Phiếu Nhập Kho</Modal.Title>
                </Modal.Header>
                <Modal.Body>
                    <Form onSubmit={handleCreatePhieuNhap}>
                        <Row className="mb-3">
                            <Col md={6}>
                                <Form.Group>
                                    <Form.Label>Nhà sản xuất</Form.Label>
                                    <Form.Select value={nhapForm.maNSX} onChange={(e) => setNhapForm({...nhapForm, maNSX: parseInt(e.target.value)})}>
                                        <option value={1}>Dược Hậu Giang</option>
                                        <option value={2}>Codupha</option>
                                    </Form.Select>
                                </Form.Group>
                            </Col>
                            <Col md={6}>
                                <Form.Group>
                                    <Form.Label>Ghi chú</Form.Label>
                                    <Form.Control type="text" value={nhapForm.ghiChu} onChange={(e) => setNhapForm({...nhapForm, ghiChu: e.target.value})} placeholder="Ghi chú phiếu nhập" />
                                </Form.Group>
                            </Col>
                        </Row>
                        
                        <h6 className="mt-4 mb-3 border-bottom pb-2">Chi Tiết Nhập</h6>
                        <Table size="sm" bordered>
                            <thead className="bg-light">
                                <tr>
                                    <th>Thuốc</th>
                                    <th>Số Lô</th>
                                    <th>Hạn Sử Dụng</th>
                                    <th>SL Nhập</th>
                                    <th>Đơn Giá Nhập</th>
                                    <th></th>
                                </tr>
                            </thead>
                            <tbody>
                                {nhapChiTiet.map((item, index) => (
                                    <tr key={index}>
                                        <td>
                                            <Form.Select size="sm" value={item.maThuoc} onChange={(e) => handleUpdateRowNhap(index, 'maThuoc', e.target.value)}>
                                                {danhSachThuoc.map(t => <option key={t.maThuoc} value={t.maThuoc}>{t.tenThuoc}</option>)}
                                            </Form.Select>
                                        </td>
                                        <td><Form.Control size="sm" type="text" value={item.maLo} onChange={(e) => handleUpdateRowNhap(index, 'maLo', e.target.value)} required /></td>
                                        <td><Form.Control size="sm" type="date" value={item.hanSuDung} onChange={(e) => handleUpdateRowNhap(index, 'hanSuDung', e.target.value)} required /></td>
                                        <td><Form.Control size="sm" type="number" min="1" value={item.soLuongNhap} onChange={(e) => handleUpdateRowNhap(index, 'soLuongNhap', parseInt(e.target.value) || 0)} required /></td>
                                        <td><Form.Control size="sm" type="number" min="0" value={item.donGiaNhap} onChange={(e) => handleUpdateRowNhap(index, 'donGiaNhap', parseInt(e.target.value) || 0)} required /></td>
                                        <td className="text-center"><Button variant="danger" size="sm" onClick={() => handleRemoveRowNhap(index)}><FaTrash /></Button></td>
                                    </tr>
                                ))}
                            </tbody>
                        </Table>
                        <Button variant="outline-primary" size="sm" onClick={handleAddRowNhap}><FaPlus className="me-1"/> Thêm dòng</Button>

                        <div className="d-flex justify-content-end mt-4 pt-3 border-top">
                            <Button variant="secondary" onClick={() => setShowNhapModal(false)} className="me-2">Hủy</Button>
                            <Button variant="primary" type="submit">Xác Nhận Nhập</Button>
                        </div>
                    </Form>
                </Modal.Body>
            </Modal>

            {/* Modal Lập Phiếu Chuyển */}
            <Modal show={showChuyenModal} onHide={() => setShowChuyenModal(false)} size="lg" backdrop="static">
                <Modal.Header closeButton className="bg-warning">
                    <Modal.Title><FaExchangeAlt className="me-2" /> Lập Phiếu Chuyển Kho</Modal.Title>
                </Modal.Header>
                <Modal.Body>
                    <Form onSubmit={handleCreatePhieuChuyen}>
                        <Row className="mb-3">
                            <Col md={4}>
                                <Form.Group>
                                    <Form.Label>Kho Nguồn</Form.Label>
                                    <Form.Select value={chuyenForm.maKhoNguon} onChange={(e) => setChuyenForm({...chuyenForm, maKhoNguon: parseInt(e.target.value)})}>
                                        <option value={1}>Kho Tổng</option>
                                    </Form.Select>
                                </Form.Group>
                            </Col>
                            <Col md={4}>
                                <Form.Group>
                                    <Form.Label>Kho Đích</Form.Label>
                                    <Form.Select value={chuyenForm.maKhoDich} onChange={(e) => setChuyenForm({...chuyenForm, maKhoDich: parseInt(e.target.value)})}>
                                        <option value={2}>Quầy Thuốc</option>
                                    </Form.Select>
                                </Form.Group>
                            </Col>
                            <Col md={4}>
                                <Form.Group>
                                    <Form.Label>Ghi chú</Form.Label>
                                    <Form.Control type="text" value={chuyenForm.ghiChu} onChange={(e) => setChuyenForm({...chuyenForm, ghiChu: e.target.value})} placeholder="Ghi chú chuyển" />
                                </Form.Group>
                            </Col>
                        </Row>

                        <h6 className="mt-4 mb-3 border-bottom pb-2">Chi Tiết Chuyển</h6>
                        <Table size="sm" bordered>
                            <thead className="bg-light">
                                <tr>
                                    <th>Thuốc</th>
                                    <th>Số Lô</th>
                                    <th>SL Chuyển</th>
                                    <th></th>
                                </tr>
                            </thead>
                            <tbody>
                                {chuyenChiTiet.map((item, index) => (
                                    <tr key={index}>
                                        <td>
                                            <Form.Select size="sm" value={item.maThuoc} onChange={(e) => handleUpdateRowChuyen(index, 'maThuoc', e.target.value)}>
                                                {danhSachThuoc.map(t => <option key={t.maThuoc} value={t.maThuoc}>{t.tenThuoc}</option>)}
                                            </Form.Select>
                                        </td>
                                        <td><Form.Control size="sm" type="text" value={item.maLo} onChange={(e) => handleUpdateRowChuyen(index, 'maLo', e.target.value)} required /></td>
                                        <td><Form.Control size="sm" type="number" min="1" value={item.soLuongChuyen} onChange={(e) => handleUpdateRowChuyen(index, 'soLuongChuyen', parseInt(e.target.value) || 0)} required /></td>
                                        <td className="text-center"><Button variant="danger" size="sm" onClick={() => handleRemoveRowChuyen(index)}><FaTrash /></Button></td>
                                    </tr>
                                ))}
                            </tbody>
                        </Table>
                        <Button variant="outline-warning" size="sm" onClick={handleAddRowChuyen}><FaPlus className="me-1"/> Thêm dòng</Button>

                        <div className="d-flex justify-content-end mt-4 pt-3 border-top">
                            <Button variant="secondary" onClick={() => setShowChuyenModal(false)} className="me-2">Hủy</Button>
                            <Button variant="warning" type="submit">Xác Nhận Chuyển</Button>
                        </div>
                    </Form>
                </Modal.Body>
            </Modal>
        </Container>
    );
};

export default KhoPage;
