/* =====================================================
   app.js - JavaScript dùng chung cho giao diện MEDILAB
   1. Kiểm tra dữ liệu nhập (form)
   2. Tìm kiếm / lọc bảng
   3. Tính tổng tiền khi chọn xét nghiệm
   Mỗi phần chỉ chạy nếu trang có phần tử tương ứng.
   ===================================================== */

/* ---------- 1. KIỂM TRA DỮ LIỆU NHẬP ---------- */

// Mỗi quy tắc trả về chuỗi lỗi, hoặc "" nếu hợp lệ
const rules = {
  required: v => (v.trim() === '' ? 'Không được để trống.' : ''),
  // Số điện thoại VN: bắt đầu bằng 0 (hoặc +84), tổng 10 số
  phone: v => (/^(0|\+84)\d{9}$/.test(v.trim()) ? '' : 'Số điện thoại phải gồm 10 chữ số, bắt đầu bằng 0.'),
  // Ngày sinh: không ở tương lai, không trước năm 1900
  birth: v => {
    if (!v) return 'Vui lòng chọn ngày sinh.';
    const d = new Date(v), now = new Date();
    if (d > now) return 'Ngày sinh không được ở tương lai.';
    if (d.getFullYear() < 1900) return 'Ngày sinh không hợp lệ.';
    return '';
  }
};

// Hiện / xóa lỗi. HTML cần: <input ...> ngay sau là <small class="error"></small>
function showError(input, msg) {
  const box = input.nextElementSibling;
  if (box && box.classList.contains('error')) box.textContent = msg;
  input.classList.toggle('invalid', msg !== '');
}

// Kiểm tra 1 ô theo data-rule, ví dụ data-rule="required,phone"
function validateInput(input) {
  const list = (input.dataset.rule || '').split(',').filter(Boolean);
  for (const name of list) {
    const msg = rules[name](input.value);
    if (msg) { showError(input, msg); return false; }
  }
  showError(input, '');
  return true;
}

document.querySelectorAll('form.js-validate').forEach(form => {
  const inputs = form.querySelectorAll('[data-rule]');
  inputs.forEach(i => i.addEventListener('blur', () => validateInput(i)));
  form.addEventListener('submit', e => {
    let ok = true;
    inputs.forEach(i => { if (!validateInput(i)) ok = false; });
    if (!ok) e.preventDefault();      // còn lỗi thì chặn; trang sẽ kiểm tra e.defaultPrevented
  });
});

/* ---------- 2. TÌM KIẾM / LỌC BẢNG ---------- */

// Bỏ dấu tiếng Việt để gõ "nguyen" vẫn tìm ra "Nguyễn"
const normalize = s => s.normalize('NFD').replace(/[\u0300-\u036f]/g, '')
                        .replace(/đ/g, 'd').replace(/Đ/g, 'D').toLowerCase();

// HTML cần: <input data-search-for="idBang"> và <table id="idBang">
document.querySelectorAll('[data-search-for]').forEach(box => {
  const table = document.getElementById(box.dataset.searchFor);
  if (!table) return;
  box.addEventListener('input', () => {
    const kw = normalize(box.value.trim());
    table.querySelectorAll('tbody tr').forEach(row => { row.hidden = !normalize(row.textContent).includes(kw); });
  });
});

/* ---------- 3. TÍNH TỔNG TIỀN PHIẾU XÉT NGHIỆM ---------- */

// HTML cần: <table id="tests"> với <tr data-price="30000"> (cột 3 là tên), <ul id="list">, <b id="total">
// Trang gọi capNhatTong() sau khi tạo các dòng; bảng tự gọi lại khi tick / bỏ tick.
function capNhatTong() {
  const table = document.getElementById('tests'), list = document.getElementById('list'), totalEl = document.getElementById('total');
  if (!table || !list || !totalEl) return;
  let total = 0;
  list.innerHTML = '';
  table.querySelectorAll('tr[data-price]').forEach(r => {
    const checked = r.querySelector('input[type=checkbox]').checked;
    r.classList.toggle('selected', checked);
    if (!checked) return;
    const price = Number(r.dataset.price);
    total += price;
    const li = document.createElement('li');
    const a = document.createElement('span'), b = document.createElement('span');
    a.textContent = r.children[2].textContent;
    b.textContent = price.toLocaleString('vi-VN') + ' đ';
    li.append(a, b);
    list.appendChild(li);
  });
  if (!total) list.innerHTML = '<li class="empty">Chưa chọn xét nghiệm nào.</li>';
  totalEl.textContent = total.toLocaleString('vi-VN') + ' đ';
}
(function () {
  const t = document.getElementById('tests');
  if (t) t.addEventListener('change', capNhatTong);
})();
