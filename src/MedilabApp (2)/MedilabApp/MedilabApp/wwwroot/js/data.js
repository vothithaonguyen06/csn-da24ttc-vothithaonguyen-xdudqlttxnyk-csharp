/* =====================================================================
   data.js - Các hàm tiện ích dùng chung cho giao diện.
   Dữ liệu KHÔNG còn lưu trong trình duyệt: mọi thao tác đọc/ghi đều đi qua
   API (js/api.js) và được lưu trong SQL Server (CSDL QLTTXNYK).
   ===================================================================== */

// Xóa "CSDL giả" cũ (bản giao diện tĩnh) nếu trình duyệt còn giữ, tránh nhầm lẫn khi kiểm tra.
try { localStorage.removeItem('medilab_db'); } catch (e) {}

/* ---------- Hàm tiện ích ---------- */
const esc   = s => String(s ?? '').replace(/[&<>"']/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
const money = n => Number(n || 0).toLocaleString('vi-VN') + ' đ';
const pad   = (n, w = 2) => String(n).padStart(w, '0');
const maBN  = ma => 'BN' + pad(ma, 3);

// Ngày từ API có dạng "2026-10-30T08:15:00" (hoặc "1990-05-12")
function fmtDate(iso) {
  if (!iso) return '';
  const [y, m, d] = String(iso).slice(0, 10).split('-');
  return `${d}/${m}/${y}`;
}
function fmtDateTime(iso) { return iso ? fmtDate(iso) + ' ' + String(iso).slice(11, 16) : ''; }
function isoNow() {
  const d = new Date();
  return `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}T${pad(d.getHours())}:${pad(d.getMinutes())}:${pad(d.getSeconds())}`;
}

/* ---------- Đánh giá Thấp / Bình thường / Cao (cùng quy tắc với 03_KiemTra.sql) ---------- */
function danhGia(giaTri, min, max) {
  giaTri = Number(giaTri); min = Number(min); max = Number(max);
  if (giaTri < min) return 'Thấp';
  if (giaTri > max) return 'Cao';
  return 'Bình thường';
}

/* ---------- Nhãn màu ---------- */
const TT_CLASS = { 'Đã tiếp nhận': 'blue', 'Đã lấy mẫu': 'purple', 'Đang xét nghiệm': 'orange', 'Đã có kết quả': 'green', 'Đã trả kết quả': 'teal' };
const TRANG_THAI = Object.keys(TT_CLASS);
const tagTT   = t => `<span class="tag ${TT_CLASS[t] || 'blue'}">${esc(t)}</span>`;
const tagPay  = t => `<span class="tag ${t === 'Đã thanh toán' ? 'green' : 'red'}">${esc(t)}</span>`;
const tagEval = t => `<span class="tag ${t === 'Thấp' ? 'blue' : t === 'Cao' ? 'red' : 'green'}">${t}</span>`;

// Hiện thông báo lỗi trong một vùng (dùng khi tải dữ liệu thất bại)
const loiHtml = msg => `<p class="note" style="color:var(--danger)">${esc(msg)}</p>`;
