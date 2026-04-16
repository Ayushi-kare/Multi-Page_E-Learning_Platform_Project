// ── AUTH ──────────────────────────────────────────────────────
const user = JSON.parse(localStorage.getItem('currentUser') || 'null');
if (!user) window.location.href = 'Login.html';

function escHtml(s) {
  return String(s || '').replace(/&/g,'&amp;').replace(/</g,'&lt;').replace(/>/g,'&gt;');
}

function showToast(msg, isError) {
  const t = document.getElementById('toast');
  t.textContent = msg;
  t.style.background = isError ? '#991b1b' : '#166534';
  t.style.display = 'block';
  setTimeout(() => { t.style.display = 'none'; }, 3000);
}

function logout() {
  localStorage.removeItem('currentUser');
  window.location.href = 'Login.html';
}

// ── STATE ─────────────────────────────────────────────────────
let currentQuizId    = null;
let currentQuizTitle = '';
let currentAnswers   = {};
let currentQs        = [];

// ── LOAD QUIZ BUTTONS FROM API ────────────────────────────────
async function loadQuizButtons() {
  const container = document.getElementById('quizButtonList');
  try {
    // Get all courses first, then all quizzes for each
    const cRes    = await fetch('/api/courses');
    const courses = await cRes.json();

    if (courses.length === 0) {
      container.innerHTML = '<p style="color:#aaa">No courses yet. Quizzes will appear here once courses are added.</p>';
      return;
    }

    const quizFetches = courses.map(c => fetch('/api/quizzes/' + c.courseId).then(r => r.json()));
    const allQuizzes  = await Promise.all(quizFetches);

    const allFlat = [];
    courses.forEach((c, i) => {
      allQuizzes[i].forEach(q => allFlat.push({ ...q, courseTitle: c.title }));
    });

    if (allFlat.length === 0) {
      container.innerHTML = '<p style="color:#aaa">No quizzes available yet.</p>';
      return;
    }

    const colors = ['#0b2c5c','#166534','#7c3aed','#c2410c','#0f766e'];
    container.innerHTML = allFlat.map((q, i) => `
      <button class="quiz-btn" style="background:${colors[i % colors.length]}"
        onclick="startQuiz(${q.quizId},'${escHtml(q.title)}')">
        <span style="font-size:15px">📝 ${escHtml(q.title)}</span>
        <small style="opacity:.75;display:block;font-size:11px">${escHtml(q.courseTitle)}</small>
      </button>
    `).join('');

  } catch(e) {
    container.innerHTML = '<p style="color:#c00">Failed to load quizzes: ' + e.message + '</p>';
  }
}

// ── START QUIZ: fetch questions from API ──────────────────────
async function startQuiz(quizId, title) {
  currentQuizId    = quizId;
  currentQuizTitle = title;
  currentAnswers   = {};
  currentQs        = [];

  const area = document.getElementById('activeQuizArea');
  const result = document.getElementById('result');
  area.style.display   = 'block';
  result.style.display = 'none';
  document.getElementById('submitBtn').style.display  = 'inline-block';
  document.getElementById('retakeBtn').style.display  = 'none';
  document.getElementById('quizTitle').textContent    = title;
  document.getElementById('quizSubtitle').textContent = 'Answer all questions then click Submit';
  document.getElementById('quizContainer').innerHTML  = '<p style="color:#aaa">Loading questions from API…</p>';
  area.scrollIntoView({ behavior: 'smooth' });

  try {
    const res = await fetch('/api/quizzes/' + quizId + '/questions');
    currentQs = await res.json();

    if (currentQs.length === 0) {
      document.getElementById('quizContainer').innerHTML = '<p style="color:#aaa">This quiz has no questions yet.</p>';
      document.getElementById('submitBtn').style.display = 'none';
      return;
    }

    document.getElementById('quizSubtitle').textContent = currentQs.length + ' question' + (currentQs.length !== 1 ? 's' : '') + ' — Answer all to submit';
    renderQuestions();

  } catch(e) {
    document.getElementById('quizContainer').innerHTML = '<p style="color:#c00">Error loading questions: ' + e.message + '</p>';
  }
}

// ── RENDER QUESTIONS ──────────────────────────────────────────
function renderQuestions() {
  const container = document.getElementById('quizContainer');
  container.innerHTML = currentQs.map((q, idx) => `
    <div class="quiz-question" id="qq-${q.questionId}">
      <p><strong>Q${idx + 1}.</strong> ${escHtml(q.questionText)}</p>
      ${['A','B','C','D'].map(opt => `
        <label class="quiz-option" id="opt-${q.questionId}-${opt}">
          <input type="radio" name="q${q.questionId}" value="${opt}"
            onchange="selectAnswer(${q.questionId},'${opt}')"/>
          <span class="opt-letter">${opt}</span>
          <span>${escHtml(q['option' + opt])}</span>
        </label>
      `).join('')}
    </div>
  `).join('');
  updateAnswerCount();
}

// ── TRACK SELECTED ANSWERS ────────────────────────────────────
function selectAnswer(questionId, option) {
  currentAnswers[questionId] = option;

  // Highlight selected, clear others
  ['A','B','C','D'].forEach(opt => {
    const lbl = document.getElementById('opt-' + questionId + '-' + opt);
    if (lbl) {
      lbl.style.background   = opt === option ? '#dbeafe' : '';
      lbl.style.borderColor  = opt === option ? '#2563eb' : '#e2e8f0';
      lbl.style.fontWeight   = opt === option ? '600' : 'normal';
    }
  });

  updateAnswerCount();
}

function updateAnswerCount() {
  const el = document.getElementById('answerCount');
  if (!el) return;
  const answered = Object.keys(currentAnswers).length;
  const total    = currentQs.length;
  el.textContent = answered + ' of ' + total + ' answered';
  el.style.color = answered === total ? '#166534' : '#888';
}

// ── SUBMIT QUIZ → POST /api/quizzes/{id}/submit ───────────────
async function submitQuiz() {
  const unanswered = currentQs.filter(q => !currentAnswers[q.questionId]);
  if (unanswered.length > 0) {
    showToast('Please answer all ' + unanswered.length + ' remaining question(s)', true);
    // Highlight unanswered in red
    unanswered.forEach(q => {
      const box = document.getElementById('qq-' + q.questionId);
      if (box) { box.style.borderColor = '#ef4444'; box.style.background = '#fef2f2'; }
    });
    return;
  }

  document.getElementById('submitBtn').disabled = true;
  document.getElementById('submitBtn').textContent = 'Submitting…';

  try {
    // Build answers object with integer keys (API expects Dictionary<int,string>)
    const answers = {};
    Object.entries(currentAnswers).forEach(([k, v]) => { answers[parseInt(k)] = v; });

    const res  = await fetch('/api/quizzes/' + currentQuizId + '/submit', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ userId: user.userId, answers })
    });

    if (!res.ok) {
      const err = await res.json();
      showToast('Submission error: ' + (err || 'Unknown error'), true);
      return;
    }

    const data = await res.json();
    showResult(data);
    loadResultHistory(); // refresh history from API immediately

  } catch(e) {
    showToast('Error: ' + e.message, true);
  } finally {
    document.getElementById('submitBtn').disabled    = false;
    document.getElementById('submitBtn').textContent = '✅ Submit Quiz';
  }
}

// ── SHOW RESULT ───────────────────────────────────────────────
function showResult(data) {
  document.getElementById('submitBtn').style.display = 'none';
  document.getElementById('retakeBtn').style.display = 'inline-block';

  const gradeColor = { 'A': '#166534', 'B': '#1d4ed8', 'C': '#b45309' };
  const color      = gradeColor[data.grade] || '#64748b';

  const resultEl = document.getElementById('result');
  resultEl.style.display = 'block';
  resultEl.innerHTML = `
    <div class="result-box">
      <div class="result-grade" style="color:${color}">${data.grade}</div>
      <div class="result-score">${data.score} / ${data.total} correct</div>
      <div class="result-pct">${data.percent}%</div>
      <progress value="${data.percent}" max="100" style="width:200px;height:10px;margin:8px 0"></progress>
      <div class="result-msg">${data.grade === 'A' ? '🎉 Excellent work!' : data.grade === 'B' ? '👍 Good job!' : '📖 Keep practising!'}</div>
      <div style="font-size:13px;color:#888;margin-top:8px">Result saved to your profile automatically</div>
    </div>
  `;
  resultEl.scrollIntoView({ behavior: 'smooth' });
}

// ── RETAKE ────────────────────────────────────────────────────
function retakeQuiz() {
  document.getElementById('result').style.display = 'none';
  startQuiz(currentQuizId, currentQuizTitle);
}

// ── LOAD RESULT HISTORY FROM API ──────────────────────────────
async function loadResultHistory() {
  const container = document.getElementById('resultHistoryTable');
  try {
    const res     = await fetch('/api/results/' + user.userId);
    const results = await res.json();

    if (results.length === 0) {
      container.innerHTML = '<p style="color:#aaa;padding:12px">No quiz attempts yet.</p>';
      return;
    }

    const gradeColor = { 'A': '#166534', 'B': '#1d4ed8', 'C': '#b45309' };

    container.innerHTML = `
      <table style="width:100%;border-collapse:collapse;font-size:13px">
        <thead>
          <tr style="background:#f0f4f8">
            <th style="padding:10px 12px;text-align:left">Quiz</th>
            <th style="padding:10px 12px">Score</th>
            <th style="padding:10px 12px">%</th>
            <th style="padding:10px 12px">Grade</th>
            <th style="padding:10px 12px">Date</th>
          </tr>
        </thead>
        <tbody>
          ${results.map(r => `
            <tr style="border-bottom:1px solid #e2e8f0">
              <td style="padding:10px 12px"><strong>${escHtml(r.quizTitle)}</strong></td>
              <td style="padding:10px 12px;text-align:center">${r.score}/${r.totalQuestions}</td>
              <td style="padding:10px 12px;text-align:center">
                <progress value="${r.percent}" max="100" style="width:60px;height:6px"></progress>
                ${r.percent}%
              </td>
              <td style="padding:10px 12px;text-align:center;font-weight:700;color:${gradeColor[r.grade] || '#64748b'}">${r.grade}</td>
              <td style="padding:10px 12px;color:#888">${new Date(r.attemptDate).toLocaleDateString()}</td>
            </tr>
          `).join('')}
        </tbody>
      </table>`;

  } catch(e) {
    container.innerHTML = '<p style="color:#c00">Error loading results: ' + e.message + '</p>';
  }
}

// ── INIT ──────────────────────────────────────────────────────
loadQuizButtons();      // load quiz buttons from API
loadResultHistory();    // load result history from API
