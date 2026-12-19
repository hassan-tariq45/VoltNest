// Live password strength meter: <div class="pw-meter" data-for="InputId"></div>
(function () {
  document.querySelectorAll('.pw-meter').forEach(function (box) {
    var input = document.getElementById(box.getAttribute('data-for'));
    if (!input) return;
    box.innerHTML =
      '<div class="progress"><div class="progress-bar" style="width:0"></div></div>' +
      '<div class="small mt-1 pw-label text-muted">Password strength</div>' +
      '<ul class="small list-unstyled mb-0 mt-1 pw-rules"></ul>';
    var bar = box.querySelector('.progress-bar'), label = box.querySelector('.pw-label'), list = box.querySelector('.pw-rules');
    function update() {
      var v = input.value;
      var rules = [
        ['At least 8 characters', v.length >= 8],
        ['An uppercase letter (A-Z)', /[A-Z]/.test(v)],
        ['A lowercase letter (a-z)', /[a-z]/.test(v)],
        ['A number (0-9)', /\d/.test(v)]
      ];
      var score = rules.filter(function (r) { return r[1]; }).length;
      if (/[^A-Za-z0-9]/.test(v)) score++;
      if (v.length >= 12) score++;
      var levels = [['Too weak', 'bg-danger', 10], ['Weak', 'bg-danger', 25], ['Fair', 'bg-warning', 45], ['Good', 'bg-info', 65], ['Strong', 'bg-success', 85], ['Very strong', 'bg-success', 100]];
      var lvl = v.length === 0 ? ['Password strength', 'bg-secondary', 0] : levels[Math.min(score, 5)];
      bar.className = 'progress-bar ' + lvl[1]; bar.style.width = lvl[2] + '%';
      label.textContent = v.length === 0 ? 'Password strength' : 'Strength: ' + lvl[0];
      list.innerHTML = rules.map(function (r) { return '<li class="' + (r[1] ? 'ok' : '') + '">' + r[0] + '</li>'; }).join('');
    }
    input.addEventListener('input', update); update();
  });
})();
