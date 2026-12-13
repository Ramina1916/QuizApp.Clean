/* QuizApp — register: strength meter, match indicator, live builder stage. */
(function () {
    'use strict';

    var STEPS = [
        {
            tag: 'Multiple choice', q: 'Which C# keyword prevents a class from being inherited?',
            opts: ['static', 'sealed', 'readonly', 'abstract'], answer: 1
        },
        {
            tag: 'Multiple choice', q: 'Which lifetime creates one instance per HTTP request?',
            opts: ['Singleton', 'Transient', 'Scoped', 'Hosted'], answer: 2
        },
        {
            tag: 'Multiple choice', q: 'What does EF Core use to detect changes before saving?',
            opts: ['Change tracker', 'Query cache', 'Migration log', 'Connection pool'], answer: 0
        }
    ];
    var LETTERS = ['A', 'B', 'C', 'D'];
    var TYPE_MS = 1500, OPT_MS = 1650, OPT_GAP = 220, MARK_MS = 2900, CYCLE = 4200;

    /* Mirrors IdentityOptions: length 8, upper, lower, digit, non-alphanumeric. */
    var RULES = {
        len: function (v) { return v.length >= 8; },
        upper: function (v) { return /[A-Z]/.test(v); },
        lower: function (v) { return /[a-z]/.test(v); },
        digit: function (v) { return /[0-9]/.test(v); },
        symbol: function (v) { return /[^A-Za-z0-9]/.test(v); }
    };
    var WORDS = ['Too weak', 'Weak', 'Fair', 'Strong', 'Excellent'];

    QaAuth.ready(function () {
        QaAuth.bindSubmit('registerForm', 'goBtn');
        bindStrength();
        bindBuilder();
    });

    /* ── strength + match ── */
    function bindStrength() {
        var pw = document.getElementById('pwInput');
        var again = document.getElementById('pwConfirm');
        var label = document.getElementById('pwLabel');
        var match = document.getElementById('matchHint');
        var bars = Array.from(document.querySelectorAll('#pwBars i'));
        if (!pw || !again || !label || !match || bars.length === 0) { return; }

        function paintMatch() {
            if (!again.value.length) {
                match.className = 'qa-match';
                match.textContent = '';
                return;
            }
            var ok = again.value === pw.value;
            match.className = 'qa-match on ' + (ok ? 'ok' : 'no');
            match.innerHTML = ok
                ? '<i class="bi bi-check-circle-fill"></i> Passwords match'
                : '<i class="bi bi-x-circle-fill"></i> Passwords do not match yet';
        }

        function paintStrength() {
            var v = pw.value, met = 0;
            Object.keys(RULES).forEach(function (key) {
                var ok = RULES[key](v);
                var li = document.querySelector('#pwRules li[data-rule="' + key + '"]');
                if (li) { li.classList.toggle('met', ok); }
                if (ok) { met++; }
            });
            var level = v.length === 0 ? 0 : Math.max(1, Math.min(4, met - 1));
            bars.forEach(function (bar, i) { bar.className = i < level ? 's' + level : ''; });
            label.textContent = v.length === 0
                ? 'Strength — waiting for input'
                : 'Strength — ' + WORDS[level] + (met === 5 ? ' · meets all requirements' : '');
            paintMatch();
        }

        pw.addEventListener('input', paintStrength);
        again.addEventListener('input', paintMatch);
        paintStrength();
    }

    /* ── live builder stage ── */
    function bindBuilder() {
        var demo = document.getElementById('demo');
        var elTag = document.getElementById('bTag');
        var elQ = document.getElementById('bQ');
        var elCaret = document.getElementById('bCaret');
        var elOpts = document.getElementById('bOpts');
        var elDots = document.getElementById('bDots');
        var elCount = document.getElementById('bCount');
        var elUnit = document.getElementById('bUnit');
        var elPts = document.getElementById('bPts');
        var elMin = document.getElementById('bMin');
        if (!demo || !elOpts || !elQ || !elDots) { return; }

        var rows = LETTERS.map(function (L) {
            var li = document.createElement('li');
            li.className = 'qa-opt';
            li.innerHTML = '<b>' + L + '</b><span></span><i class="mark bi bi-check-lg"></i>';
            elOpts.appendChild(li);
            return li;
        });
        var dots = STEPS.map(function () {
            var d = document.createElement('i');
            elDots.appendChild(d);
            return d;
        });

        var index = 0, first = true, shown = 0, marked = false, lastLen = -1;

        function reset() {
            if (!first) { index = (index + 1) % STEPS.length; }
            first = false;

            var s = STEPS[index];
            elTag.textContent = s.tag;
            elQ.textContent = '';
            elCaret.classList.remove('off');
            rows.forEach(function (row, i) {
                row.className = 'qa-opt';
                row.querySelector('span').textContent = s.opts[i];
            });
            dots.forEach(function (d, i) {
                d.className = i < index ? 'done' : (i === index ? 'on' : '');
            });
            elCount.textContent = String(index + 1);
            elUnit.textContent = index === 0 ? 'question' : 'questions';
            elPts.textContent = String((index + 1) * 10);
            elMin.textContent = String(index + 1);

            shown = 0; marked = false; lastLen = -1;
        }

        function paint(ms) {
            var s = STEPS[index];

            var n = Math.round(s.q.length * Math.min(1, ms / TYPE_MS));
            if (n !== lastLen) {
                elQ.textContent = s.q.slice(0, n);
                lastLen = n;
                elCaret.classList.toggle('off', n >= s.q.length);
            }

            var want = Math.max(0, Math.min(4, Math.floor((ms - OPT_MS) / OPT_GAP) + 1));
            while (shown < want) { rows[shown].classList.add('show'); shown++; }

            if (!marked && ms >= MARK_MS) {
                rows.forEach(function (row, i) {
                    row.classList.add(i === s.answer ? 'right' : 'dim');
                });
                dots[index].className = 'done';
                marked = true;
            }
        }

        QaAuth.schedule(demo, CYCLE, reset, paint, 55);
    }
})();