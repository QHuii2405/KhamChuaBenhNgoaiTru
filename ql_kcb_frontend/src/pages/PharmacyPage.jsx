import { useEffect, useState } from 'react';
import { Badge, Button, Card, Col, Container, Row, Spinner, Tab, Table, Tabs } from 'react-bootstrap';
import { FaCheckCircle, FaClipboardList, FaPills, FaUserInjured } from 'react-icons/fa';
import { toast } from 'react-toastify';
import api from '../services/api';

const PharmacyPage = () => {
  const [danhSach, setDanhSach] = useState([]);
  const [currentTab, setCurrentTab] = useState('Chờ phát');
  const [loadingDS, setLoadingDS] = useState(false);
  const [selectedPhieu, setSelectedPhieu] = useState(null);
  const [chiTiet, setChiTiet] = useState(null);
  const [loadingChiTiet, setLoadingChiTiet] = useState(false);
  const [saving, setSaving] = useState(false);
  const [danhSachLichSu, setDanhSachLichSu] = useState([]);

  useEffect(() => {
    fetchDanhSach();
  }, [currentTab]);

  const fetchDanhSach = async () => {
    setLoadingDS(true);
    try {
      if (currentTab === 'Lịch sử') {
        const response = await api.get(`/PhatThuocApi/lich-su`);
        setDanhSachLichSu(response.data);
      } else {
        const response = await api.get(`/PhatThuocApi/danh-sach/${currentTab}`);
        setDanhSach(response.data);
      }
      setSelectedPhieu(null);
      setChiTiet(null);
    } catch {
      toast.error('Lỗi khi tải danh sách đơn thuốc');
    } finally {
      setLoadingDS(false);
    }
  };

  const handleSelectPhieu = async (phieu) => {
    setSelectedPhieu(phieu);
    setLoadingChiTiet(true);
    try {
      const response = await api.get(`/PhatThuocApi/chi-tiet/${phieu.maDonThuoc}`);
      setChiTiet(response.data);
    } catch {
      toast.error('Lỗi tải chi tiết đơn thuốc');
    } finally {
      setLoadingChiTiet(false);
    }
  };

  const handleXacNhanPhat = async () => {
    if (!selectedPhieu) return;

    setSaving(true);
    try {
      const response = await api.post(`/PhatThuocApi/xac-nhan/${selectedPhieu.maDonThuoc}`);
      if (response.data.success) {
        toast.success(response.data.message);
        fetchDanhSach();
      }
    } catch (error) {
      toast.error(error.response?.data?.message || 'Lỗi khi phát thuốc');
    } finally {
      setSaving(false);
    }
  };

  return (
    <Container fluid className="py-4">
      <Row>
        <Col md={4} lg={3}>
          <Card className="shadow-sm h-100 border-0" style={{ borderRadius: '15px' }}>
            <Card.Header className="bg-success text-white d-flex flex-column gap-2" style={{ borderTopLeftRadius: '15px', borderTopRightRadius: '15px' }}>
              <h5 className="mb-0"><FaPills className="me-2" /> Quầy phát thuốc</h5>
              <small>Quầy 22</small>
            </Card.Header>
            <Card.Body className="p-0">
              <Tabs activeKey={currentTab} onSelect={(k) => setCurrentTab(k || 'Chờ phát')} className="nav-justified doctor-tabs" style={{ fontSize: '0.9rem' }}>
                <Tab eventKey="Chờ phát" title="Chờ phát" />
                <Tab eventKey="Đã phát thuốc" title="Đã phát" />
                <Tab eventKey="Lịch sử" title="Lịch sử" />
              </Tabs>
              <div className="p-2" style={{ maxHeight: '70vh', overflowY: 'auto' }}>
                {loadingDS ? (
                  <div className="text-center p-4"><Spinner animation="border" variant="success" /></div>
                ) : currentTab === 'Lịch sử' ? (
                  danhSachLichSu.length === 0 ? (
                    <div className="text-center p-4 text-muted">Không có lịch sử phát thuốc.</div>
                  ) : (
                    danhSachLichSu.map((hs, idx) => (
                      <Card key={idx} className="mb-2 shadow-sm" style={{ cursor: 'pointer', backgroundColor: selectedPhieu?.maDonThuoc === hs.maDonThuoc ? '#f0fff0' : '#fff' }} onClick={() => handleSelectPhieu(hs)}>
                        <Card.Body className="p-3">
                          <div className="d-flex justify-content-between align-items-center">
                            <h6 className="mb-1 fw-bold text-success">Đơn #{hs.maDonThuoc}</h6>
                            <Badge bg="secondary">Xem CT</Badge>
                          </div>
                          <h6 className="mb-1">{hs.tenBN}</h6>
                          <small className="text-muted">{hs.gioiTinh} - {hs.tuoi} tuổi</small>
                          <div className="mt-1 small text-muted">Phát: {hs.ngayPhatStr}</div>
                          <div className="mt-1 small text-muted">Bởi: {hs.nguoiPhat}</div>
                        </Card.Body>
                      </Card>
                    ))
                  )
                ) : danhSach.length === 0 ? (
                  <div className="text-center p-4 text-muted">Không có đơn thuốc nào.</div>
                ) : (
                  danhSach.map((phieu) => (
                    <Card
                      key={phieu.maDonThuoc}
                      className={`mb-2 cursor-pointer patient-card ${selectedPhieu?.maDonThuoc === phieu.maDonThuoc ? 'border-success' : ''}`}
                      onClick={() => handleSelectPhieu(phieu)}
                      style={{ transition: 'all 0.2s', cursor: 'pointer', backgroundColor: selectedPhieu?.maDonThuoc === phieu.maDonThuoc ? '#f0fff0' : '#fff' }}
                    >
                      <Card.Body className="p-3">
                        <div className="d-flex justify-content-between align-items-center">
                          <h6 className="mb-1 fw-bold text-success">{phieu.tenBN}</h6>
                          <Badge bg={phieu.trangThaiThanhToan === 'Đã thanh toán' ? 'primary' : 'danger'}>
                            {phieu.trangThaiThanhToan}
                          </Badge>
                        </div>
                        <small className="text-muted">{phieu.gioiTinh} - {phieu.tuoi} tuổi</small>
                        <div className="mt-1 small text-muted"><FaUserInjured className="me-1" /> BS kê đơn: {phieu.tenBacSi}</div>
                        <div className="mt-1 small text-muted">Thời gian: {phieu.ngayKeStr}</div>
                        <div className="mt-1"><Badge bg={phieu.trangThai === 'Đã phát thuốc' ? 'success' : 'warning'} text={phieu.trangThai === 'Đã phát thuốc' ? undefined : 'dark'}>{phieu.trangThai}</Badge></div>
                      </Card.Body>
                    </Card>
                  ))
                )}
              </div>
            </Card.Body>
          </Card>
        </Col>

        <Col md={8} lg={9}>
          {!selectedPhieu ? (
            <Card className="shadow-sm h-100 border-0 d-flex justify-content-center align-items-center bg-light" style={{ borderRadius: '15px', minHeight: '80vh' }}>
              <div className="text-center text-muted">
                <FaClipboardList size={64} className="mb-3 text-secondary opacity-50" />
                <h4>Chọn đơn thuốc từ danh sách</h4>
                <p>Chi tiết các loại thuốc cần phát sẽ hiển thị tại đây</p>
              </div>
            </Card>
          ) : loadingChiTiet ? (
            <Card className="shadow-sm h-100 border-0 d-flex justify-content-center align-items-center" style={{ borderRadius: '15px', minHeight: '80vh' }}>
              <Spinner animation="border" variant="success" />
            </Card>
          ) : chiTiet && (
            <Card className="shadow-sm h-100 border-0" style={{ borderRadius: '15px' }}>
              <Card.Header className="bg-white border-bottom py-3">
                <Row className="align-items-center">
                  <Col>
                    <h4 className="mb-0 text-success fw-bold">Mã đơn: #{chiTiet.maDonThuoc} - {chiTiet.tenBN}</h4>
                    <div className="text-muted mt-1">
                      {chiTiet.gioiTinh} | {chiTiet.tuoi} tuổi | BHYT: {chiTiet.bhyt} | BS kê đơn: {chiTiet.bacSiKeDon}
                    </div>
                  </Col>
                  <Col className="text-end">
                    {(selectedPhieu.trangThai && selectedPhieu.trangThai !== 'Đã phát thuốc' && currentTab !== 'Lịch sử') ? (
                      <Button 
                        variant="success" 
                        size="lg" 
                        className="px-4" 
                        onClick={handleXacNhanPhat} 
                        disabled={saving || chiTiet.danhSachThuoc.some(t => t.soLuong > t.soLuongTonKho)}
                      >
                        {saving ? <Spinner size="sm" animation="border" /> : <><FaCheckCircle className="me-2" /> Xác nhận phát thuốc</>}
                      </Button>
                    ) : (
                      <Badge bg="success" className="p-2" style={{ fontSize: '1rem' }}><FaCheckCircle className="me-2" /> Đã hoàn thành phát thuốc</Badge>
                    )}
                  </Col>
                </Row>
              </Card.Header>

              <Card.Body style={{ overflowY: 'auto', maxHeight: '75vh' }}>
                <h6 className="fw-bold text-secondary mb-3"><FaPills className="me-2" /> Danh sách thuốc</h6>
                <Table hover responsive bordered className="align-middle bg-white">
                  <thead className="bg-light">
                    <tr>
                      <th>STT</th>
                      <th>Tên thuốc</th>
                      <th className="text-center">Số lượng</th>
                      <th className="text-center">Tồn kho</th>
                      <th className="text-center">ĐVT</th>
                      <th>Cách dùng</th>
                    </tr>
                  </thead>
                  <tbody>
                    {chiTiet.danhSachThuoc.map((thuoc, idx) => {
                      const isOutOfStock = thuoc.soLuong > thuoc.soLuongTonKho;
                      return (
                        <tr key={thuoc.maCTDonThuoc} className={isOutOfStock ? 'table-danger' : ''}>
                          <td>{idx + 1}</td>
                          <td className={`fw-bold ${isOutOfStock ? 'text-danger' : 'text-dark'}`}>{thuoc.tenThuoc}</td>
                          <td className={`text-center fw-bold fs-5 ${isOutOfStock ? 'text-danger' : 'text-primary'}`}>{thuoc.soLuong}</td>
                          <td className={`text-center fw-bold fs-5 ${isOutOfStock ? 'text-danger' : 'text-success'}`}>{thuoc.soLuongTonKho}</td>
                          <td className="text-center">{thuoc.donViTinh}</td>
                          <td>{thuoc.cachDung}</td>
                        </tr>
                      );
                    })}
                  </tbody>
                </Table>

                <Card className="mt-4 border-warning bg-light">
                  <Card.Body>
                    <h6 className="fw-bold text-warning mb-2">Lời dặn của bác sĩ:</h6>
                    <p className="mb-0">{chiTiet.loiDan || 'Không có lời dặn.'}</p>
                  </Card.Body>
                </Card>
              </Card.Body>
            </Card>
          )}
        </Col>
      </Row>
    </Container>
  );
};

export default PharmacyPage;
