/* =====================================================================
   layout.js - Menu trái + thanh trên + kiểm tra đăng nhập / phân quyền.
   Mọi trang (trừ login và tra cứu) gọi initLayout() một lần ở đầu.
   Nhờ vậy menu chỉ viết ở MỘT nơi (sau này tương ứng _Layout.cshtml của .NET).
   ===================================================================== */
const MENU = [
  { k: 'home',  t: 'Trang chủ',          h: 'trang-chu.html' },
  { k: 'bn',    t: 'Quản lý bệnh nhân',  h: 'benh-nhan.html' },
  { k: 'xn',    t: 'Loại xét nghiệm',    h: 'loai-xet-nghiem.html' },
  { k: 'phieu', t: 'Phiếu xét nghiệm',   h: 'tao-phieu.html' },
  { k: 'kq',    t: 'Kết quả xét nghiệm', h: 'ket-qua.html' },
  { k: 'tt',    t: 'Thanh toán',         h: 'thanh-toan.html' },
  { k: 'tk',    t: 'Thống kê',           h: 'thong-ke.html', roles: ['Quản lý'] }   // chỉ Quản lý thấy
];

function currentUser() {
  try { return JSON.parse(sessionStorage.getItem('medilab_user')); } catch (e) { return null; }
}
async function logout() { try { await fetch('/api/auth/logout', { method: 'POST', credentials: 'include' }); } catch (e) {} sessionStorage.removeItem('medilab_user'); location.href = 'login.html'; }
/* active: mã mục menu đang mở; roles: (tuỳ chọn) vai trò được vào trang này */
function initLayout(active, title, sub, roles) {
  const u = currentUser();
  if (!u) { location.replace('login.html'); throw new Error('Chưa đăng nhập'); }   // throw để dừng code của trang
  if (roles && !roles.includes(u.vaiTro)) {
    alert('Chức năng này chỉ dành cho: ' + roles.join(', ') + '.');
    location.replace('trang-chu.html'); throw new Error('Không đủ quyền');
  }
  const items = MENU.filter(m => !m.roles || m.roles.includes(u.vaiTro))
    .map(m => `<a href="${m.h}"${m.k === active ? ' class="active"' : ''}>${m.t}</a>`).join('');
  document.getElementById('sidebar').innerHTML =
    `<div class="brand">MEDILAB<small>Quản lý xét nghiệm</small></div>
     <nav class="menu">${items}<a href="#" onclick="logout();return false">Đăng xuất</a></nav>
     <div class="copy">© 2026 MEDILAB</div>`;
  document.getElementById('topbar').innerHTML =
    `<h1>Tổng quan hệ thống</h1>
     <div class="user">${esc(u.ten)} | ${u.vaiTro}<span class="avatar">${esc(u.ten.trim().split(' ').pop()[0])}</span></div>`;
  document.getElementById('content').insertAdjacentHTML('afterbegin',
    `<div class="page-head"><h2>${title}</h2><p>${sub}</p></div>`);
  return u;
}
