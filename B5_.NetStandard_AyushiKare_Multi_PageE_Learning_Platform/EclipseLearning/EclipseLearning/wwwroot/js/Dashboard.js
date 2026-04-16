// ── AUTH ──────────────────────────────────────────────────────
const user = JSON.parse(localStorage.getItem('currentUser') || 'null');
if (!user) window.location.href = 'Login.html';

document.getElementById('topBarUser').textContent   = 'Welcome, ' + user.fullName + '!';
document.getElementById('heroGreeting').textContent = 'Welcome back, ' + user.fullName + '! 👋';

function escHtml(s) {
  return String(s || '').replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;');
}

function logout() {
  localStorage.removeItem('currentUser');
  window.location.href = 'Login.html';
}

// ── LOAD ALL DASHBOARD DATA FROM API ─────────────────────────
// Every call hits the real database — so if an admin adds a course
// through Swagger or the backend, it shows up here on next load.
async function loadDashboard() {
  try {

    // ── 1. Courses from API ───────────────────────────────────
    // GET /api/courses → shared catalogue (same for all students)
    const cRes    = await fetch('/api/courses');
    const courses = await cRes.json();

    // Stat boxes
    const totalLessons = courses.reduce((sum, c) => sum + (c.lessonCount || 0), 0);
    document.getElementById('dstat-enrolled').textContent = courses.length;
    document.getElementById('dstat-lessons').textContent  = totalLessons;

    // Course catalogue list
    const courseListEl = document.getElementById('dashCourseList');
    if (courses.length === 0) {
      courseListEl.innerHTML = '<p style="color:#aaa;font-size:13px">No courses in the catalogue yet.</p>';
    } else {
      courseListEl.innerHTML = courses.map(c => `
        <div class="dash-course-row">
          <span class="dash-badge">${escHtml(c.title)}</span>
          <span style="font-size:13px;color:#555">${escHtml(c.description || '')}</span>
          <span style="font-size:12px;color:#aaa;margin-left:auto">
            ${c.lessonCount} lesson${c.lessonCount !== 1 ? 's' : ''}
          </span>
          <a href="Courses.html" style="font-size:12px;color:#2563eb;text-decoration:none;flex-shrink:0">
            View →
          </a>
        </div>
      `).join('');
    }

    // ── 2. Progress bars per course ───────────────────────────
    // Progress is stored in localStorage per user — each student has their own
    const progressEl = document.getElementById('progressBarsSection');
    if (courses.length === 0) {
      progressEl.innerHTML = '<p style="color:#aaa;font-size:13px">No courses yet.</p>';
    } else {
      progressEl.innerHTML = courses.map(c => {
        const key     = 'lessons_' + user.userId + '_' + c.courseId;
        const checked = JSON.parse(localStorage.getItem(key) || '[]');
        const pct     = c.lessonCount > 0
          ? Math.round(checked.length / c.lessonCount * 100) : 0;
        const color   = pct === 100 ? '#166534' : pct > 0 ? '#b45309' : '#64748b';
        const label   = pct === 100 ? 'Completed ✅' : pct > 0 ? 'In Progress' : 'Not Started';

        return `
          <div style="margin-bottom:16px">
            <div style="display:flex;justify-content:space-between;
                        font-size:13px;margin-bottom:4px">
              <span style="font-weight:600">${escHtml(c.title)}</span>
              <span style="color:${color};font-weight:600">${pct}% — ${label}</span>
            </div>
            <progress value="${pct}" max="100"
              style="width:100%;height:10px"></progress>
          </div>`;
      }).join('');
    }

    // ── 3. Quiz results from API ──────────────────────────────
    // GET /api/results/{userId} → only THIS user's results
    const rRes    = await fetch('/api/results/' + user.userId);
    const results = await rRes.json();

    if (results.length > 0) {
      const best = results.reduce((a, b) => a.percent > b.percent ? a : b);
      document.getElementById('dstat-score').textContent = best.score + '/' + best.totalQuestions;
      document.getElementById('dstat-grade').textContent = best.grade;

      const gColor = { A:'#166534', B:'#1d4ed8', C:'#b45309' };
      document.getElementById('dashResultList').innerHTML = `
        <table style="width:100%;border-collapse:collapse;font-size:13px">
          <thead>
            <tr style="background:#f0f4f8">
              <th style="padding:8px 12px;text-align:left">Quiz</th>
              <th style="padding:8px 12px;text-align:center">Score</th>
              <th style="padding:8px 12px;text-align:center">%</th>
              <th style="padding:8px 12px;text-align:center">Grade</th>
              <th style="padding:8px 12px;text-align:left">Date</th>
            </tr>
          </thead>
          <tbody>
            ${results.slice(0, 5).map(r => `
              <tr style="border-bottom:1px solid #e2e8f0">
                <td style="padding:8px 12px"><strong>${escHtml(r.quizTitle)}</strong></td>
                <td style="padding:8px 12px;text-align:center">${r.score}/${r.totalQuestions}</td>
                <td style="padding:8px 12px;text-align:center">
                  <progress value="${r.percent}" max="100"
                    style="width:50px;height:6px;vertical-align:middle"></progress>
                  ${r.percent}%
                </td>
                <td style="padding:8px 12px;text-align:center;font-weight:700;
                           color:${gColor[r.grade]||'#64748b'}">${r.grade}</td>
                <td style="padding:8px 12px;color:#888;font-size:12px">
                  ${new Date(r.attemptDate).toLocaleDateString()}
                </td>
              </tr>
            `).join('')}
          </tbody>
        </table>
        ${results.length > 5
          ? `<p style="font-size:12px;color:#888;margin-top:8px;text-align:right">
               Showing latest 5 of ${results.length} — <a href="Profile.html">see all</a>
             </p>`
          : ''}`;
    } else {
      document.getElementById('dashResultList').innerHTML =
        '<p style="color:#aaa;font-size:13px">No quiz results yet. <a href="Quiz.html">Take a quiz →</a></p>';
    }

  } catch(e) {
    console.error('Dashboard error:', e);
    document.getElementById('dashCourseList').innerHTML =
      '<p style="color:#c00;font-size:13px">Could not load data: ' + e.message + '</p>';
  }
}

// ── INIT ─────────────────────────────────────────────────────
loadDashboard();
