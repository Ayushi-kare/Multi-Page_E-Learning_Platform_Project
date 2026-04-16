// ── AUTH ──────────────────────────────────────────────────────
const user = JSON.parse(localStorage.getItem('currentUser') || 'null');
if (!user) window.location.href = 'Login.html';

function escHtml(s) {
  return String(s || '')
    .replace(/&/g, '&amp;')
    .replace(/</g, '&lt;')
    .replace(/>/g, '&gt;');
}

function logout() {
  localStorage.removeItem('currentUser');
  window.location.href = 'Login.html';
}

// ── LOAD ALL COURSES + LESSONS FROM API ───────────────────────
// This hits GET /api/courses and GET /api/courses/{id}/lessons
// every time the page loads or Refresh is clicked.
// Any course or lesson added/edited/deleted through Swagger or
// the backend will appear here immediately on next load.
// Students cannot add, edit, or delete anything from this page.
async function loadCourses() {
  try {
    // GET /api/courses — returns all courses from the database
    const res     = await fetch('/api/courses');
    const courses = await res.json();

    // ── Course Cards ──────────────────────────────────────────
    const cardSection = document.getElementById('courseCards');
    if (courses.length === 0) {
      cardSection.innerHTML =
        '<p style="padding:20px;color:#aaa">No courses available yet.</p>';
    } else {
      cardSection.innerHTML = courses.map(c => `
        <div class="course-card">
          <h3>${escHtml(c.title)}</h3>
          <p>${escHtml(c.description)}</p>
          <div style="font-size:12px;color:#888;margin-bottom:16px">
            ${c.lessonCount} lesson${c.lessonCount !== 1 ? 's' : ''}
          </div>
          <button class="btn btn-warning btn-sm"
            onclick="scrollToRow(${c.courseId})">
            View Lessons ↓
          </button>
        </div>
      `).join('');
    }

    // ── Course Detail Table ───────────────────────────────────
    const tbody = document.getElementById('courseTableBody');

    if (courses.length === 0) {
      tbody.innerHTML =
        '<tr><td colspan="5" style="text-align:center;color:#aaa;padding:24px">No courses yet</td></tr>';
      return;
    }

    // Fetch lessons for every course in parallel
    // GET /api/courses/{id}/lessons for each course
    const lessonFetches = courses.map(c =>
      fetch('/api/courses/' + c.courseId + '/lessons').then(r => r.json())
    );
    const allLessons = await Promise.all(lessonFetches);

    tbody.innerHTML = courses.map((c, i) => {
      const lessons = allLessons[i];

      // Each student's lesson progress is stored separately in
      // localStorage keyed by userId + courseId — so two students
      // have completely independent progress for the same course.
      const checkedKey   = 'lessons_' + user.userId + '_' + c.courseId;
      const savedChecked = JSON.parse(localStorage.getItem(checkedKey) || '[]');

      const pct = lessons.length > 0
        ? Math.round(savedChecked.length / lessons.length * 100)
        : 0;

      const statusText  = pct === 100
        ? 'Completed ✅' : pct > 0 ? 'In Progress' : 'Not Started';
      const statusColor = pct === 100
        ? '#166534'      : pct > 0 ? '#b45309'     : '#64748b';

      // Lessons list — checkbox only, no edit/delete buttons
      const lessonHtml = lessons.length === 0
        ? '<li style="color:#aaa;font-size:12px">No lessons added yet</li>'
        : lessons.map(l => {
            const isChecked = savedChecked.includes(l.lessonId);
            return `
              <li style="margin-bottom:10px">
                <label style="display:flex;align-items:flex-start;
                              gap:8px;cursor:pointer;font-size:13px">
                  <input type="checkbox"
                    ${isChecked ? 'checked' : ''}
                    style="margin-top:2px;cursor:pointer;width:15px;height:15px"
                    onchange="toggleLesson(
                      ${c.courseId},
                      ${l.lessonId},
                      ${lessons.length},
                      this
                    )"/>
                  <div>
                    <span style="font-weight:500">${escHtml(l.title)}</span>
                    ${l.content
                      ? `<div style="font-size:11px;color:#888;margin-top:2px">
                           ${escHtml(l.content.substring(0, 80))}
                           ${l.content.length > 80 ? '…' : ''}
                         </div>`
                      : ''}
                  </div>
                </label>
              </li>`;
          }).join('');

      return `
        <tr id="row-${c.courseId}">
          <td>
            <strong>${escHtml(c.title)}</strong>
          </td>
          <td style="font-size:13px;color:#555;max-width:180px">
            ${escHtml(c.description)}
          </td>
          <td>
            <ol style="padding-left:16px;margin:0">
              ${lessonHtml}
            </ol>
          </td>
          <td style="min-width:130px">
            <progress
              id="prog-${c.courseId}"
              value="${pct}"
              max="100"
              style="width:90px;height:8px;display:block;margin-bottom:4px">
            </progress>
            <span id="pct-${c.courseId}" style="font-size:12px">
              ${pct}%
            </span>
          </td>
          <td>
            <span
              id="status-${c.courseId}"
              style="color:${statusColor};font-weight:600;font-size:13px">
              ${statusText}
            </span>
          </td>
        </tr>`;
    }).join('');

  } catch(e) {
    console.error('Error loading courses:', e);
    document.getElementById('courseTableBody').innerHTML = `
      <tr>
        <td colspan="5" style="color:#c00;padding:20px">
          Could not load courses. Make sure the API is running. (${e.message})
        </td>
      </tr>`;
  }
}

// ── LESSON PROGRESS CHECKBOX ──────────────────────────────────
// Student marks a lesson complete — progress is per student,
// stored in localStorage. Two students on the same course
// each have their own independent progress.
function toggleLesson(courseId, lessonId, totalLessons, checkbox) {
  const key  = 'lessons_' + user.userId + '_' + courseId;
  let saved  = JSON.parse(localStorage.getItem(key) || '[]');

  if (checkbox.checked) {
    if (!saved.includes(lessonId)) saved.push(lessonId);
  } else {
    saved = saved.filter(id => id !== lessonId);
  }
  localStorage.setItem(key, JSON.stringify(saved));

  // Update progress bar and status live without reloading
  const pct    = Math.round(saved.length / totalLessons * 100);
  const prog   = document.getElementById('prog-'   + courseId);
  const pctEl  = document.getElementById('pct-'    + courseId);
  const statEl = document.getElementById('status-' + courseId);

  if (prog)   prog.value           = pct;
  if (pctEl)  pctEl.textContent    = pct + '%';
  if (statEl) {
    if (pct === 100) {
      statEl.textContent  = 'Completed ✅';
      statEl.style.color  = '#166534';
    } else if (pct > 0) {
      statEl.textContent  = 'In Progress';
      statEl.style.color  = '#b45309';
    } else {
      statEl.textContent  = 'Not Started';
      statEl.style.color  = '#64748b';
    }
  }
}

function scrollToRow(id) {
  const el = document.getElementById('row-' + id);
  if (el) el.scrollIntoView({ behavior: 'smooth', block: 'start' });
}

// ── INIT — fetch from API on every page load ──────────────────
loadCourses();