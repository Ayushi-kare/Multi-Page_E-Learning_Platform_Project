// ── AUTH ──────────────────────────────────────────────────────
const user = JSON.parse(localStorage.getItem('currentUser') || 'null');
if (!user) window.location.href = 'Login.html';

function escHtml(s) {
  return String(s || '').replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;');
}

function showToast(msg, isError) {
  const t = document.getElementById('toast');
  t.textContent   = msg;
  t.style.background = isError ? '#991b1b' : '#166534';
  t.style.display = 'block';
  setTimeout(() => { t.style.display = 'none'; }, 3000);
}

function logout() {
  localStorage.removeItem('currentUser');
  window.location.href = 'Login.html';
}

// ── RENDER STATIC USER INFO FROM LOCALSTORAGE ─────────────────
function renderUserInfo() {
  document.getElementById('pName').textContent    = user.fullName  || '—';
  document.getElementById('pEmail').textContent   = user.email     || '—';
  document.getElementById('heroName').textContent = user.fullName  || '';
  document.getElementById('avatarEl').textContent = user.fullName  ? user.fullName[0].toUpperCase() : '?';
  document.getElementById('pJoined').textContent  = user.createdAt
    ? new Date(user.createdAt).toLocaleDateString('en-IN', { year:'numeric', month:'long', day:'numeric' })
    : '—';
  // Pre-fill update inputs
  document.getElementById('updateName').value  = user.fullName || '';
  document.getElementById('updateEmail').value = user.email    || '';
}

// ── UPDATE PROFILE → PUT /api/users/{id} ─────────────────────
// Only the student can update their own name and email.
// The change is saved to the database and reflected immediately on screen.
async function updateProfile() {
  const fullName = document.getElementById('updateName').value.trim();
  const email    = document.getElementById('updateEmail').value.trim();
  const msgEl    = document.getElementById('updateMsg');
  msgEl.textContent = '';

  if (!fullName || !email) {
    msgEl.textContent = '⚠ Name and email are both required.';
    msgEl.style.color = '#991b1b';
    return;
  }

  try {
    // PUT /api/users/{id} → updates name + email in the database
    const res = await fetch('/api/users/' + user.userId, {
      method: 'PUT',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ fullName, email })
    });

    if (res.ok) {
      const updated = await res.json();

      // Update localStorage so navbar and other pages stay in sync
      const stored = JSON.parse(localStorage.getItem('currentUser'));
      stored.fullName = updated.fullName;
      stored.email    = updated.email;
      localStorage.setItem('currentUser', JSON.stringify(stored));

      // Reflect immediately on screen without any page reload
      document.getElementById('pName').textContent    = updated.fullName;
      document.getElementById('pEmail').textContent   = updated.email;
      document.getElementById('heroName').textContent = updated.fullName;
      document.getElementById('avatarEl').textContent = updated.fullName[0].toUpperCase();

      msgEl.textContent = '✅ Profile updated successfully!';
      msgEl.style.color = '#166534';
      showToast('Profile saved!');
    } else {
      const err = await res.json();
      msgEl.textContent = '❌ ' + (err.title || 'Update failed. Please try again.');
      msgEl.style.color = '#991b1b';
    }
  } catch(e) {
    msgEl.textContent = '❌ Server error: ' + e.message;
    msgEl.style.color = '#991b1b';
  }
}

// ── LOAD QUIZ RESULTS FROM API ────────────────────────────────
// GET /api/results/{userId} — returns only THIS user's results
async function loadResults() {
  try {
    const res     = await fetch('/api/results/' + user.userId);
    const results = await res.json();

    // Summary card
    const summaryEl = document.getElementById('quizSummary');
    if (results.length === 0) {
      summaryEl.innerHTML = `
        <p style="color:#aaa;font-size:13px">
          No quiz attempts yet.
          <a href="Quiz.html" style="color:#2563eb">Take a quiz →</a>
        </p>`;
    } else {
      const best  = results.reduce((a, b) => a.percent > b.percent ? a : b);
      const avg   = Math.round(results.reduce((s, r) => s + r.percent, 0) / results.length);
      const gColor = { A:'#166534', B:'#1d4ed8', C:'#b45309' };

      summaryEl.innerHTML = `
        <div style="display:grid;grid-template-columns:repeat(3,1fr);gap:10px;margin-bottom:14px">
          <div style="text-align:center;background:#f0fdf4;border-radius:8px;padding:12px">
            <div style="font-size:24px;font-weight:800;color:#166534">${results.length}</div>
            <div style="font-size:11px;color:#888">Attempts</div>
          </div>
          <div style="text-align:center;background:#eff6ff;border-radius:8px;padding:12px">
            <div style="font-size:24px;font-weight:800;color:#1d4ed8">${avg}%</div>
            <div style="font-size:11px;color:#888">Avg Score</div>
          </div>
          <div style="text-align:center;background:#fdf4ff;border-radius:8px;padding:12px">
            <div style="font-size:24px;font-weight:800;color:${gColor[best.grade]||'#64748b'}">${best.grade}</div>
            <div style="font-size:11px;color:#888">Best Grade</div>
          </div>
        </div>
        <div style="font-size:12px;color:#888">
          Best: <strong>${escHtml(best.quizTitle)}</strong> — ${best.score}/${best.totalQuestions} (${best.percent}%)
        </div>`;
    }

    // Full results table
    const tbody = document.getElementById('fullResultsBody');
    if (results.length === 0) {
      tbody.innerHTML = '<tr><td colspan="5" style="text-align:center;color:#aaa;padding:20px">No quiz results yet</td></tr>';
      return;
    }

    const gColor = { A:'#166534', B:'#1d4ed8', C:'#b45309' };
    tbody.innerHTML = results.map(r => `
      <tr>
        <td><strong>${escHtml(r.quizTitle)}</strong></td>
        <td style="text-align:center">${r.score} / ${r.totalQuestions}</td>
        <td style="text-align:center">
          <progress value="${r.percent}" max="100"
            style="width:60px;height:6px;margin-right:4px;vertical-align:middle"></progress>
          ${r.percent}%
        </td>
        <td style="text-align:center;font-weight:700;color:${gColor[r.grade]||'#64748b'}">${r.grade}</td>
        <td style="color:#888;font-size:12px">
          ${new Date(r.attemptDate).toLocaleDateString('en-IN', {day:'numeric',month:'short',year:'numeric'})}
        </td>
      </tr>
    `).join('');

  } catch(e) {
    document.getElementById('quizSummary').innerHTML =
      '<p style="color:#c00;font-size:13px">Error loading results: ' + e.message + '</p>';
  }
}

// ── LOAD COURSES FROM API ─────────────────────────────────────
// GET /api/courses — shows the shared course catalogue
// Note: courses are shared across all users (like any real LMS).
// Each user's progress is stored separately in localStorage.
async function loadCourses() {
  try {
    const res     = await fetch('/api/courses');
    const courses = await res.json();

    document.getElementById('courseBadge').textContent =
      courses.length + ' available';

    const el = document.getElementById('coursesList');
    if (courses.length === 0) {
      el.innerHTML = '<p style="color:#aaa;font-size:13px">No courses available yet.</p>';
      return;
    }

    el.innerHTML = courses.map(c => {
      // Get this user's progress for this course from localStorage
      const key     = 'lessons_' + user.userId + '_' + c.courseId;
      const checked = JSON.parse(localStorage.getItem(key) || '[]');
      const pct     = c.lessonCount > 0
        ? Math.round(checked.length / c.lessonCount * 100) : 0;
      const pctColor = pct === 100 ? '#166534' : pct > 0 ? '#b45309' : '#64748b';

      return `
        <div style="padding:10px 0;border-bottom:1px solid #e2e8f0;font-size:13px">
          <div style="display:flex;justify-content:space-between;align-items:center">
            <strong>${escHtml(c.title)}</strong>
            <span style="font-size:12px;font-weight:600;color:${pctColor}">${pct}%</span>
          </div>
          <progress value="${pct}" max="100"
            style="width:100%;height:6px;margin-top:4px;display:block"></progress>
          <div style="font-size:11px;color:#aaa;margin-top:2px">
            ${c.lessonCount} lesson${c.lessonCount !== 1 ? 's' : ''}
          </div>
        </div>`;
    }).join('');

  } catch(e) {
    document.getElementById('coursesList').innerHTML =
      '<p style="color:#c00;font-size:13px">Error: ' + e.message + '</p>';
  }
}

// ── LOAD EVERYTHING FROM API ──────────────────────────────────
async function loadProfile() {
  await Promise.all([ loadResults(), loadCourses() ]);
}

// ── INIT ──────────────────────────────────────────────────────
renderUserInfo();   // instant — from localStorage
loadProfile();      // async — fresh data from API
