/* QuizApp — login stage: self-playing quiz. */
(function () {
    'use strict';

    var QUESTIONS = [
        {
            tag: 'Multiple choice', q: 'Which access modifier limits a member to its own assembly?',
            opts: ['private', 'internal', 'protected', 'public'], answer: 1, pick: 1
        },
        {
            tag: 'Multiple choice', q: 'What does a LINQ Where() call return?',
            opts: ['bool', 'int', 'IEnumerable<T>', 'void'], answer: 2, pick: 2
        },
        {
            tag: 'True / False', q: 'Which modifier must a method declare before it can use await?',
            opts: ['async', 'yield', 'lock', 'sealed'], answer: 0, pick: 3
        },
        {
            tag: 'Multiple choice', q: 'In EF Core, which call writes tracked changes to the database?',
            opts: ['SaveChanges()', 'Commit()', 'Flush()', 'Apply()'], answer: 0, pick: 0
        }
    ];
    var LETTERS = ['A', 'B', 'C', 'D'];
    var CYCLE = 3400, PICK_AT = 1000, REVEAL_AT = 1850, CIRC = 2 * Math.PI * 16;

    QaAuth.ready(function () {
        QaAuth.bindSubmit('loginForm', 'goBtn');

        var demo = document.getElementById('demo');
        var elQ = document.getElementById('dQ');
        var elTag = document.getElementById('dTag');
        var elOpts = document.getElementById('dOpts');
        var elDots = document.getElementById('dDots');
        var elScore = document.getElementById('dScore');
        var elBar = document.getElementById('dBar');
        var elSec = document.getElementById('dSec');
        var elTimer = document.getElementById('dTimer');
        if (!demo || !elOpts) { return; }

        var rows = LETTERS.map(function (L) {
            var li = document.createElement('li');
            li.className = 'qa-opt';
            li.innerHTML = '<b>' + L + '</b><span></span><i class="mark bi"></i>';
            elOpts.appendChild(li);
            return li;
        });
        var dots = QUESTIONS.map(function () {
            var d = document.createElement('i');
            elDots.appendChild(d);
            return d;
        });

        var index = 0, score = 0, phase = 0, lastSec = '';

        function reset() {
            var item = QUESTIONS[index];
            elTag.textContent = item.tag;
            elQ.textContent = item.q;
            rows.forEach(function (row, i) {
                row.className = 'qa-opt';
                row.querySelector('span').textContent = item.opts[i];
                row.querySelector('i.mark').className = 'mark bi';
            });
            dots.forEach(function (d, i) {
                if (i === index) { d.className = 'on'; }
                else if (i > index) { d.className = ''; }
            });
            elBar.setAttribute('stroke-dashoffset', '0');
            lastSec = '';
            phase = 0;
        }

        function reveal() {
            var item = QUESTIONS[index];
            var hit = item.pick === item.answer;
            rows.forEach(function (row, i) {
                row.classList.remove('picked');
                var mark = row.querySelector('i.mark');
                if (i === item.answer) { row.classList.add('right'); mark.className = 'mark bi bi-check-lg'; }
                else if (i === item.pick) { row.classList.add('wrong'); mark.className = 'mark bi bi-x-lg'; }
                else { row.classList.add('dim'); }
            });
            if (hit) { score++; }
            dots[index].className = hit ? 'done' : 'miss';
            elScore.textContent = String(score);
            phase = 2;
        }

        function paint(ms) {
            if (phase === 0 && ms >= PICK_AT) {
                rows[QUESTIONS[index].pick].classList.add('picked');
                phase = 1;
            }
            if (phase === 1 && ms >= REVEAL_AT) { reveal(); }

            var left = Math.max(0, CYCLE - ms);
            elBar.setAttribute('stroke-dashoffset', String(CIRC * (1 - left / CYCLE)));
            var sec = String(Math.max(1, Math.ceil(left / 1000)));
            if (sec !== lastSec) { elSec.textContent = sec; lastSec = sec; }
            elTimer.classList.toggle('low', left < 1100);

            if (ms >= CYCLE - 60) {
                index++;
                if (index >= QUESTIONS.length) { index = 0; score = 0; elScore.textContent = '0'; }
            }
        }

        QaAuth.schedule(demo, CYCLE, reset, paint, 55);
    });
})();