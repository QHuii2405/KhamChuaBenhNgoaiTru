import { useEffect, useState } from 'react';
import { Badge, Button, Card, Col, Container, Form, Row, Spinner, Tab, Table, Tabs } from 'react-bootstrap';
import { FaCheckCircle, FaMicroscope, FaSave, FaUserInjured, FaVial, FaPrint } from 'react-icons/fa';
import { toast } from 'react-toastify';
import api from '../services/api';

const CLSPage = () => {
  const [danhSach, setDanhSach] = useState([]);
  const [currentTab, setCurrentTab] = useState('Chờ thực hiện');
  const [loadingDS, setLoadingDS] = useState(false);
  const [maPhong, setMaPhong] = useState(10);
  const [selectedPhieu, setSelectedPhieu] = useState(null);
  const [chiTiet, setChiTiet] = useState(null);
  const [loadingChiTiet, setLoadingChiTiet] = useState(false);
  const [savingDV, setSavingDV] = useState(null);
  const [ketQuaForm, setKetQuaForm] = useState({});

  useEffect(() => {
    fetchDanhSach();
  }, [currentTab, maPhong]);

  const fetchDanhSach = async () => {
    setLoadingDS(true);
    try {
      const response = await api.get(`/CLSApi/danh-sach/${maPhong}/${currentTab}`);
      setDanhSach(response.data);
      setSelectedPhieu(null);
      setChiTiet(null);
    } catch {
      toast.error('Lỗi khi tải danh sách phiếu CLS');
    } finally {
      setLoadingDS(false);
    }
  };

  const handleSelectPhieu = async (phieu) => {
    setSelectedPhieu(phieu);
    setLoadingChiTiet(true);
    try {
      const response = await api.get(`/CLSApi/chi-tiet/${phieu.maPhieuChiDinh}`);
      setChiTiet(response.data);
      const initialForm = {};
      response.data.danhSachDichVu.forEach((dv) => {
        initialForm[dv.maCTChiDinh] = {
          noiDung: dv.ketQua || '',
          fileBase64: dv.fileKetQua || ''
        };
      });
      setKetQuaForm(initialForm);
    } catch {
      toast.error('Lỗi tải chi tiết phiếu CLS');
    } finally {
      setLoadingChiTiet(false);
    }
  };

  const handleLuuKetQua = async (dv) => {
    const ketQua = ketQuaForm[dv.maCTChiDinh];
    if (!ketQua || !ketQua.noiDung) {
      toast.warning('Vui lòng điền kết quả trước khi lưu.');
      return;
    }

    setSavingDV(dv.maCTChiDinh);
    try {
      const response = await api.post('/CLSApi/xac-nhan', {
        maCTChiDinh: dv.maCTChiDinh,
        noiDungKetQua: ketQua.noiDung,
        fileKetQua: ketQua.fileBase64
      });

      if (response.data.success) {
        toast.success(response.data.message);
        const newDVs = chiTiet.danhSachDichVu.map((item) =>
          item.maCTChiDinh === dv.maCTChiDinh ? { ...item, trangThai: 'Đã thực hiện' } : item
        );
        setChiTiet({ ...chiTiet, danhSachDichVu: newDVs });

        if (newDVs.every((item) => item.trangThai === 'Đã thực hiện')) {
          toast.info('Đã hoàn tất tất cả chỉ định của phiếu này.');
          fetchDanhSach();
        }
      }
    } catch {
      toast.error('Lỗi khi lưu kết quả.');
    } finally {
      setSavingDV(null);
    }
  };

  return (
    <>
      <style type="text/css" media="print">
        {`
          body * {
            visibility: hidden;
          }
          #print-area, #print-area * {
            visibility: visible;
          }
          #print-area {
            position: absolute;
            left: 0;
            top: 0;
            width: 100%;
          }
          .d-print-none {
            display: none !important;
          }
        `}
      </style>
      <Container fluid className="py-4">
      <Row>
        <Col md={4} lg={3}>
          <Card className="shadow-sm h-100 border-0" style={{ borderRadius: '15px' }}>
            <Card.Header className="bg-primary text-white d-flex flex-column gap-2" style={{ borderTopLeftRadius: '15px', borderTopRightRadius: '15px' }}>
              <h5 className="mb-0"><FaMicroscope className="me-2" /> Cận lâm sàng</h5>
              <Form.Select size="sm" value={maPhong} onChange={(e) => setMaPhong(parseInt(e.target.value))}>
                <option value="0">Tất cả phòng</option>
                <option value="10">Phòng 10</option>
                <option value="11">Phòng 11</option>
                <option value="12">Phòng 12</option>
                <option value="13">Phòng 13</option>
                <option value="14">Phòng 14</option>
              </Form.Select>
            </Card.Header>
            <Card.Body className="p-0">
              <Tabs activeKey={currentTab} onSelect={(k) => setCurrentTab(k || 'Chờ thực hiện')} className="nav-justified doctor-tabs" style={{ fontSize: '0.9rem' }}>
                <Tab eventKey="Chờ thực hiện" title="Chờ thực hiện" />
                <Tab eventKey="Hoàn thành" title="Hoàn thành" />
              </Tabs>
              <div className="p-2" style={{ maxHeight: '70vh', overflowY: 'auto' }}>
                {loadingDS ? (
                  <div className="text-center p-4"><Spinner animation="border" variant="primary" /></div>
                ) : danhSach.length === 0 ? (
                  <div className="text-center p-4 text-muted">Không có phiếu cận lâm sàng.</div>
                ) : (
                  danhSach.map((phieu) => (
                    <Card
                      key={phieu.maPhieuChiDinh}
                      className={`mb-2 cursor-pointer patient-card ${selectedPhieu?.maPhieuChiDinh === phieu.maPhieuChiDinh ? 'border-primary' : ''}`}
                      onClick={() => handleSelectPhieu(phieu)}
                      style={{ transition: 'all 0.2s', cursor: 'pointer', backgroundColor: selectedPhieu?.maPhieuChiDinh === phieu.maPhieuChiDinh ? '#f0f8ff' : '#fff' }}
                    >
                      <Card.Body className="p-3">
                        <div className="d-flex justify-content-between align-items-center">
                          <h6 className="mb-1 fw-bold text-primary">{phieu.tenBN}</h6>
                          <Badge bg={phieu.trangThai === 'Hoàn thành' ? 'success' : 'warning'} text={phieu.trangThai === 'Hoàn thành' ? undefined : 'dark'}>
                            {phieu.trangThai}
                          </Badge>
                        </div>
                        <small className="text-muted">{phieu.gioiTinh} - {phieu.tuoi} tuổi</small>
                        <div className="mt-1 small text-muted"><FaUserInjured className="me-1" /> Bác sĩ: {phieu.tenBacSiChiDinh}</div>
                        <div className="mt-1 small text-muted">Ngày: {phieu.ngayChiDinhStr}</div>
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
                <FaVial size={64} className="mb-3 text-secondary opacity-50" />
                <h4>Chọn phiếu chỉ định từ danh sách</h4>
                <p>Kết quả cận lâm sàng sẽ được điền tại đây</p>
              </div>
            </Card>
          ) : loadingChiTiet ? (
            <Card className="shadow-sm h-100 border-0 d-flex justify-content-center align-items-center" style={{ borderRadius: '15px', minHeight: '80vh' }}>
              <Spinner animation="border" variant="primary" />
            </Card>
          ) : chiTiet && (
            <Card className="shadow-sm h-100 border-0" style={{ borderRadius: '15px' }}>
              <Card.Header className="bg-white border-bottom py-3 d-flex justify-content-between align-items-center">
                <div>
                  <h4 className="mb-0 text-primary fw-bold">Phiếu: {chiTiet.maPhieuChiDinh} - {chiTiet.tenBN}</h4>
                  <div className="text-muted mt-1">
                    {chiTiet.gioiTinh} | {chiTiet.tuoi} tuổi | BHYT: {chiTiet.bhyt} | BS chỉ định: {chiTiet.bacSiChiDinh}
                  </div>
                </div>
                {chiTiet.danhSachDichVu.some(dv => dv.trangThai === 'Đã thực hiện') && (
                  <Button variant="outline-primary" onClick={() => window.print()} className="d-print-none">
                    <FaPrint className="me-2" /> In kết quả
                  </Button>
                )}
              </Card.Header>
              <Card.Body id="print-area" style={{ overflowY: 'auto', maxHeight: '75vh' }}>
                <h6 className="fw-bold text-secondary mb-3"><FaVial className="me-2" /> Danh sách dịch vụ yêu cầu</h6>
                <Table hover responsive className="align-middle">
                  <thead className="bg-light">
                    <tr>
                      <th>Tên dịch vụ</th>
                      <th style={{ width: '40%' }}>Kết quả</th>
                      <th className="text-center">Trạng thái</th>
                      <th className="text-center">Hành động</th>
                    </tr>
                  </thead>
                  <tbody>
                    {chiTiet.danhSachDichVu.map((dv) => (
                      <tr key={dv.maCTChiDinh}>
                        <td className="fw-bold text-dark">{dv.tenDV}</td>
                        <td>
                          <Form.Control
                            as="textarea"
                            rows={2}
                            value={ketQuaForm[dv.maCTChiDinh]?.noiDung || ''}
                            onChange={(e) => setKetQuaForm((prev) => ({
                              ...prev,
                              [dv.maCTChiDinh]: { ...prev[dv.maCTChiDinh], noiDung: e.target.value }
                            }))}
                            disabled={dv.trangThai === 'Đã thực hiện'}
                            placeholder="Nhập kết quả chuyên môn..."
                            className="mb-2"
                          />
                          {!dv.fileKetQua && dv.trangThai !== 'Đã thực hiện' && (
                            <Form.Control
                                type="file"
                                size="sm"
                                accept="image/*,application/pdf"
                                onChange={(e) => {
                                  const file = e.target.files[0];
                                  if (file) {
                                      const reader = new FileReader();
                                      reader.onloadend = () => {
                                          setKetQuaForm((prev) => ({
                                              ...prev,
                                              [dv.maCTChiDinh]: { ...prev[dv.maCTChiDinh], fileBase64: reader.result }
                                          }));
                                      };
                                      reader.readAsDataURL(file);
                                  }
                                }}
                            />
                          )}
                          {(dv.fileKetQua || ketQuaForm[dv.maCTChiDinh]?.fileBase64) && (
                            <div className="mt-2">
                                <Badge bg="info">Đã đính kèm File</Badge>
                            </div>
                          )}
                        </td>
                        <td className="text-center">
                          {dv.trangThai === 'Đã thực hiện'
                            ? <Badge bg="success"><FaCheckCircle className="me-1" /> {dv.trangThai}</Badge>
                            : <Badge bg="warning" text="dark">{dv.trangThai}</Badge>}
                        </td>
                        <td className="text-center">
                          {dv.trangThai !== 'Đã thực hiện' && (
                            <Button variant="primary" size="sm" onClick={() => handleLuuKetQua(dv)} disabled={savingDV === dv.maCTChiDinh}>
                              {savingDV === dv.maCTChiDinh ? <Spinner size="sm" animation="border" /> : <><FaSave className="me-1" /> Lưu</>}
                            </Button>
                          )}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </Table>
              </Card.Body>
            </Card>
          )}
        </Col>
      </Row>
    </Container>
    </>
  );
};

export default CLSPage;
