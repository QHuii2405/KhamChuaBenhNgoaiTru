import { useEffect, useState } from 'react';
import api from '../services/api';
import {
  Alert, Badge, Button, Card, Col, Container, Form, Modal, Row, Spinner, Table
} from 'react-bootstrap';
import { FaCheckCircle, FaFileInvoiceDollar, FaHistory, FaMoneyBillWave, FaQrcode, FaPrint } from 'react-icons/fa';
import { toast } from 'react-toastify';

const today = new Date().toISOString().slice(0, 10);

const CashierPage = () => {
  const [activeTab, setActiveTab] = useState('pending');
  const [invoices, setInvoices] = useState([]);
  const [history, setHistory] = useState([]);
  const [selectedInvoice, setSelectedInvoice] = useState(null);
  const [invoiceDetails, setInvoiceDetails] = useState([]);
  const [loading, setLoading] = useState(false);
  const [loadingDetails, setLoadingDetails] = useState(false);
  const [historyRange, setHistoryRange] = useState({ tuNgay: today, denNgay: today });

  const [showModal, setShowModal] = useState(false);
  const [paymentMethod, setPaymentMethod] = useState('Tiền mặt');
  const [processing, setProcessing] = useState(false);
  const [successMsg, setSuccessMsg] = useState('');
  const [errorMsg, setErrorMsg] = useState('');

  const fetchInvoices = async () => {
    setLoading(true);
    try {
      const res = await api.get('/ThuNganApi/danh-sach-no');
      setInvoices(res.data);
    } catch (err) {
      console.error('Lỗi lấy danh sách chờ thu', err);
    } finally {
      setLoading(false);
    }
  };

  const fetchHistory = async () => {
    setLoading(true);
    try {
      const res = await api.get('/ThuNganApi/lich-su', { params: historyRange });
      setHistory(res.data);
    } catch (err) {
      console.error('Lỗi lấy lịch sử thu tiền', err);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchInvoices();
    const interval = setInterval(fetchInvoices, 30000);
    return () => clearInterval(interval);
  }, []);

  useEffect(() => {
    if (activeTab === 'history') {
      fetchHistory();
    }
  }, [activeTab]);

  const handleSelectInvoice = async (invoice) => {
    setSelectedInvoice(invoice);
    setLoadingDetails(true);
    setInvoiceDetails([]);
    setSuccessMsg('');
    setErrorMsg('');

    try {
      const res = await api.get(`/ThuNganApi/chi-tiet/${invoice.maHD}`);
      setInvoiceDetails(res.data);
    } catch (err) {
      console.error('Lỗi lấy chi tiết hóa đơn', err);
    } finally {
      setLoadingDetails(false);
    }
  };

  const handleConfirmPayment = async () => {
    setProcessing(true);
    setErrorMsg('');

    try {
      await api.post('/ThuNganApi/xac-nhan', {
        maHD: selectedInvoice.maHD,
        phuongThucTT: paymentMethod
      });

      setSuccessMsg('Thanh toán thành công. Hồ sơ đã được chuyển sang bước tiếp theo.');
      setTimeout(() => {
        setShowModal(false);
        setSelectedInvoice(null);
        setInvoiceDetails([]);
        setSuccessMsg('');
        fetchInvoices();
      }, 1200);
    } catch (err) {
      setErrorMsg(err.response?.data?.message || 'Có lỗi xảy ra khi thanh toán.');
    } finally {
      setProcessing(false);
    }
  };

  const handlePrintInvoice = async (maHD) => {
    try {
      const res = await api.get(`/ThuNganApi/in-bien-lai/${maHD}`, { responseType: 'blob' });
      const url = window.URL.createObjectURL(new Blob([res.data]));
      const link = document.createElement('a');
      link.href = url;
      link.setAttribute('download', `HoaDon_${maHD}.pdf`);
      document.body.appendChild(link);
      link.click();
      link.parentNode.removeChild(link);
    } catch (err) {
      toast.error('Lỗi khi in biên lai');
    }
  };

  const totalBHYT = invoiceDetails.reduce((sum, item) => sum + item.tienBHYTChiTra, 0);
  const totalPatient = invoiceDetails.reduce((sum, item) => sum + item.tienBenhNhanTra, 0);

  const bankId = 'vietinbank';
  const accountNo = '113366668888';
  const accountName = 'PHONG KHAM DA KHOA';
  const addInfo = selectedInvoice ? `Thanh toan HD ${selectedInvoice.maHD}` : '';
  const qrUrl = `https://img.vietqr.io/image/${bankId}-${accountNo}-compact2.png?amount=${totalPatient}&addInfo=${encodeURIComponent(addInfo)}&accountName=${encodeURIComponent(accountName)}`;

  return (
    <Container fluid className="mt-4">
      <div className="d-flex align-items-center justify-content-between mb-4">
        <h2 className="text-primary mb-0"><FaFileInvoiceDollar /> Quầy thu ngân</h2>
        <div className="d-flex gap-2">
          <Button variant={activeTab === 'pending' ? 'primary' : 'outline-primary'} onClick={() => setActiveTab('pending')}>
            Chờ thu
          </Button>
          <Button variant={activeTab === 'history' ? 'primary' : 'outline-primary'} onClick={() => setActiveTab('history')}>
            <FaHistory className="me-1" /> Lịch sử
          </Button>
        </div>
      </div>

      {activeTab === 'history' ? (
        <HistoryView
          history={history}
          loading={loading}
          range={historyRange}
          setRange={setHistoryRange}
          reload={fetchHistory}
          onPrint={handlePrintInvoice}
        />
      ) : (
        <Row>
          <Col md={5}>
            <Card className="shadow-sm border-0">
              <Card.Header className="bg-primary text-white">
                <h5 className="mb-0">Danh sách bệnh nhân chờ thanh toán</h5>
              </Card.Header>
              <Card.Body className="p-0" style={{ maxHeight: '70vh', overflowY: 'auto' }}>
                {loading ? (
                  <div className="text-center p-4"><Spinner animation="border" variant="primary" /></div>
                ) : invoices.length === 0 ? (
                  <div className="text-center p-4 text-muted">Không có bệnh nhân chờ thanh toán.</div>
                ) : (
                  <Table hover responsive className="mb-0 align-middle">
                    <thead className="table-light">
                      <tr>
                        <th>Mã BN</th>
                        <th>Họ tên</th>
                        <th className="text-end">Số tiền</th>
                      </tr>
                    </thead>
                    <tbody>
                      {invoices.map((inv) => (
                        <tr
                          key={inv.maHD}
                          onClick={() => handleSelectInvoice(inv)}
                          style={{ cursor: 'pointer', backgroundColor: selectedInvoice?.maHD === inv.maHD ? '#e9ecef' : 'transparent' }}
                        >
                          <td>{inv.maBN}</td>
                          <td>
                            <strong>{inv.hoTen}</strong><br />
                            <small className="text-muted">Mã HĐ: {inv.maHD}</small>
                          </td>
                          <td className="text-danger fw-bold text-end">
                            {inv.tongTienBenhNhanTra.toLocaleString('vi-VN')} đ
                          </td>
                        </tr>
                      ))}
                    </tbody>
                  </Table>
                )}
              </Card.Body>
            </Card>
          </Col>

          <Col md={7}>
            <InvoiceDetail
              selectedInvoice={selectedInvoice}
              invoiceDetails={invoiceDetails}
              loadingDetails={loadingDetails}
              totalBHYT={totalBHYT}
              totalPatient={totalPatient}
              openPayment={() => setShowModal(true)}
            />
          </Col>
        </Row>
      )}

      <Modal show={showModal} onHide={() => !processing && setShowModal(false)} centered backdrop="static">
        <Modal.Header closeButton={!processing}>
          <Modal.Title><FaCheckCircle className="text-success me-2" /> Xác nhận thanh toán</Modal.Title>
        </Modal.Header>
        <Modal.Body>
          {successMsg && <Alert variant="success">{successMsg}</Alert>}
          {errorMsg && <Alert variant="danger">{errorMsg}</Alert>}

          {!successMsg && (
            <>
              <div className="text-center mb-4">
                <h5>Tổng tiền cần thu</h5>
                <h2 className="text-danger fw-bold">{totalPatient.toLocaleString('vi-VN')} VNĐ</h2>
              </div>

              <Form.Group className="mb-3">
                <Form.Label className="fw-bold">Phương thức thanh toán</Form.Label>
                <div className="d-flex gap-3">
                  <Form.Check
                    type="radio"
                    id="tm"
                    label={<><FaMoneyBillWave className="me-1 text-success" /> Tiền mặt</>}
                    checked={paymentMethod === 'Tiền mặt'}
                    onChange={() => setPaymentMethod('Tiền mặt')}
                  />
                  <Form.Check
                    type="radio"
                    id="ck"
                    label={<><FaQrcode className="me-1 text-primary" /> Chuyển khoản</>}
                    checked={paymentMethod === 'Chuyển khoản'}
                    onChange={() => setPaymentMethod('Chuyển khoản')}
                  />
                </div>
              </Form.Group>

              {paymentMethod === 'Chuyển khoản' && (
                <div className="text-center mt-3 p-3 bg-light rounded shadow-sm border">
                  <h6 className="fw-bold text-primary mb-2">Quét mã QR để thanh toán</h6>
                  <img src={qrUrl} alt="VietQR Code" style={{ width: '250px', height: '250px', objectFit: 'contain' }} />
                  <p className="mt-2 mb-0 small text-muted">Ngân hàng Vietinbank - {accountNo}</p>
                </div>
              )}

              <div className="mt-3 text-center text-muted small">
                 <em>* Biên lai PDF sẽ được hệ thống tự động gửi vào Email của bệnh nhân sau khi xác nhận.</em>
              </div>
            </>
          )}
        </Modal.Body>
        <Modal.Footer>
          {!successMsg && (
            <>
              <Button variant="secondary" onClick={() => setShowModal(false)} disabled={processing}>Hủy</Button>
              <Button variant="success" onClick={handleConfirmPayment} disabled={processing}>
                {processing ? <><Spinner size="sm" className="me-2" /> Đang xử lý...</> : 'Xác nhận đã thu tiền'}
              </Button>
            </>
          )}
        </Modal.Footer>
      </Modal>
    </Container>
  );
};

const InvoiceDetail = ({ selectedInvoice, invoiceDetails, loadingDetails, totalBHYT, totalPatient, openPayment }) => (
  <Card className="shadow-sm border-0 h-100">
    <Card.Header className="bg-success text-white">
      <h5 className="mb-0">Chi tiết hóa đơn</h5>
    </Card.Header>
    <Card.Body>
      {!selectedInvoice ? (
        <div className="text-center text-muted mt-5">
          <FaFileInvoiceDollar size={50} className="mb-3 opacity-50" />
          <h5>Chọn một hóa đơn bên trái để xem chi tiết</h5>
        </div>
      ) : (
        <>
          <Row className="mb-3">
            <Col md={6}>
              <p className="mb-1"><strong>Bệnh nhân:</strong> {selectedInvoice.hoTen}</p>
              <p className="mb-1"><strong>Mã BN:</strong> {selectedInvoice.maBN}</p>
            </Col>
            <Col md={6} className="text-md-end">
              <p className="mb-1"><strong>Mã hóa đơn:</strong> {selectedInvoice.maHD}</p>
              <p className="mb-1"><strong>Trạng thái:</strong> <Badge bg="warning text-dark">{selectedInvoice.trangThai}</Badge></p>
            </Col>
          </Row>

          <h6 className="mt-4 border-bottom pb-2">Dịch vụ / thuốc</h6>
          {loadingDetails ? (
            <div className="text-center p-4"><Spinner animation="border" variant="success" /></div>
          ) : (
            <div style={{ maxHeight: '40vh', overflowY: 'auto' }}>
              <Table bordered size="sm" className="align-middle">
                <thead className="table-light">
                  <tr>
                    <th>Tên / loại</th>
                    <th className="text-center">SL</th>
                    <th className="text-end">Đơn giá</th>
                    <th className="text-end">BHYT trả</th>
                    <th className="text-end">BN trả</th>
                  </tr>
                </thead>
                <tbody>
                  {invoiceDetails.map((item) => (
                    <tr key={`${item.loaiItem}-${item.maCTHD}`}>
                      <td><Badge bg={item.loaiItem === 'DV' ? 'info' : 'primary'} className="me-2">{item.loaiItem}</Badge>{item.tenDV}</td>
                      <td className="text-center">{item.soLuong}</td>
                      <td className="text-end">{item.donGia.toLocaleString('vi-VN')}</td>
                      <td className="text-end text-success">{item.tienBHYTChiTra.toLocaleString('vi-VN')}</td>
                      <td className="text-end text-danger fw-bold">{item.tienBenhNhanTra.toLocaleString('vi-VN')}</td>
                    </tr>
                  ))}
                  {invoiceDetails.length === 0 && <tr><td colSpan="5" className="text-center">Không có chi tiết.</td></tr>}
                </tbody>
                <tfoot className="table-secondary fw-bold">
                  <tr>
                    <td colSpan="3" className="text-end">Tổng cộng:</td>
                    <td className="text-end text-success">{totalBHYT.toLocaleString('vi-VN')} đ</td>
                    <td className="text-end text-danger fs-5">{totalPatient.toLocaleString('vi-VN')} đ</td>
                  </tr>
                </tfoot>
              </Table>
            </div>
          )}

          <div className="d-flex justify-content-end mt-4 pt-3 border-top">
            <Button variant="success" size="lg" onClick={openPayment} disabled={loadingDetails || invoiceDetails.length === 0}>
              <FaMoneyBillWave className="me-2" /> Thanh toán
            </Button>
          </div>
        </>
      )}
    </Card.Body>
  </Card>
);

const HistoryView = ({ history, loading, range, setRange, reload, onPrint }) => (
  <Card className="shadow-sm border-0">
    <Card.Header className="bg-secondary text-white d-flex align-items-center justify-content-between">
      <h5 className="mb-0">Lịch sử thu tiền</h5>
      <div className="d-flex gap-2 align-items-center">
        <Form.Control type="date" size="sm" value={range.tuNgay} onChange={(e) => setRange({ ...range, tuNgay: e.target.value })} />
        <Form.Control type="date" size="sm" value={range.denNgay} onChange={(e) => setRange({ ...range, denNgay: e.target.value })} />
        <Button size="sm" variant="light" onClick={reload}>Lọc</Button>
      </div>
    </Card.Header>
    <Card.Body className="p-0">
      {loading ? (
        <div className="text-center p-4"><Spinner animation="border" /></div>
      ) : (
        <Table hover responsive className="mb-0 align-middle">
          <thead className="table-light">
            <tr>
              <th>Mã HĐ</th>
              <th>Bệnh nhân</th>
              <th>Ngày thu</th>
              <th>Hình thức</th>
              <th className="text-end">BN trả</th>
              <th>Trạng thái</th>
              <th className="text-center">Hành động</th>
            </tr>
          </thead>
          <tbody>
            {history.map((item) => (
              <tr key={item.maHD}>
                <td>{item.maHD}</td>
                <td><strong>{item.hoTen}</strong><br /><small className="text-muted">{item.maBN} {item.sdt ? `- ${item.sdt}` : ''}</small></td>
                <td>{item.ngayThanhToan ? new Date(item.ngayThanhToan).toLocaleString('vi-VN') : '-'}</td>
                <td>{item.hinhThucThanhToan || '-'}</td>
                <td className="text-end fw-bold">{item.tongTienBenhNhanTra.toLocaleString('vi-VN')} đ</td>
                <td><Badge bg={item.trangThaiThanhToan === 'Đã thanh toán' ? 'success' : 'secondary'}>{item.trangThaiThanhToan}</Badge></td>
                <td className="text-center">
                  <Button variant="outline-primary" size="sm" onClick={() => onPrint(item.maHD)}><FaPrint /> In</Button>
                </td>
              </tr>
            ))}
            {history.length === 0 && <tr><td colSpan="7" className="text-center p-4 text-muted">Chưa có giao dịch trong khoảng ngày này.</td></tr>}
          </tbody>
        </Table>
      )}
    </Card.Body>
  </Card>
);

export default CashierPage;
