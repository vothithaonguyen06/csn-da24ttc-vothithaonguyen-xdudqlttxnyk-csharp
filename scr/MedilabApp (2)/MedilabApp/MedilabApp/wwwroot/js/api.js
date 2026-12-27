async function api(url, method = 'GET', body) {
  const res = await fetch(url, {
    method,
    credentials: 'include',
    headers: body ? { 'Content-Type': 'application/json' } : {},
    body: body ? JSON.stringify(body) : undefined
  });

  if (res.status === 401) {
    sessionStorage.removeItem('medilab_user');
    if (!location.pathname.endsWith('login.html')) {
      location.replace('login.html');
    }
    return null;
  }

  let data = null;
  try {
    data = await res.json();
  } catch (e) {}

  if (!res.ok) {
    const loi = data && (data.message || (data.errors && Object.values(data.errors)[0][0]) || data.title);
    throw new Error(loi || 'Có lỗi xảy ra, vui lòng thử lại.');
  }

  return data;
}