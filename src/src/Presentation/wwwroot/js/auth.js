/* QuizApp — shared auth behaviour. No jQuery dependency. */
window.QaAuth = (function () {
    'use strict';

    function ready(fn) {
        if (document.readyState === 'loading') {
            document.addEventListener('DOMContentLoaded', fn, { once: true });
        } else { fn(); }
    }

    /* password visibility — <button data-eye="inputId"> */
    function bindEyes() {
        document.querySelectorAll('[data-eye]').forEach(function (btn) {
            var input = document.getElementById(btn.dataset.eye);
            if (!input) { return; }
            btn.addEventListener('click', function () {
                var show = input.type === 'password';
                input.type = show ? 'text' : 'password';
                btn.setAttribute('aria-pressed', String(show));
                btn.setAttribute('aria-label', show ? 'Hide password' : 'Show password');
                btn.innerHTML = show ? '<i class="bi bi-eye-slash"></i>' : '<i class="bi bi-eye"></i>';
                input.focus();
                var v = input.value; input.value = ''; input.value = v;
            });
        });
    }

    /* caps lock — <div data-caps="inputId"> */
    function bindCaps() {
        document.querySelectorAll('[data-caps]').forEach(function (hint) {
            var input = document.getElementById(hint.dataset.caps);
            if (!input) { return; }
            function check(e) {
                var on = typeof e.getModifierState === 'function' && e.getModifierState('CapsLock');
                hint.classList.toggle('on', !!on);
            }
            input.addEventListener('keydown', check);
            input.addEventListener('keyup', check);
            input.addEventListener('blur', function () { hint.classList.remove('on'); });
        });
    }

    /* live character counter — <input data-counter="spanId"> */
    function bindCounters() {
        document.querySelectorAll('[data-counter]').forEach(function (input) {
            var out = document.getElementById(input.dataset.counter);
            if (!out) { return; }
            var max = parseInt(input.getAttribute('maxlength') || '0', 10);
            function paint() {
                var n = input.value.length;
                out.textContent = max ? n + ' / ' + max : String(n);
                out.classList.toggle('warn', max > 0 && n >= max - 10 && n < max);
                out.classList.toggle('max', max > 0 && n >= max);
            }
            input.addEventListener('input', paint);
            paint();
        });
    }

    /* submit feedback, guarded by unobtrusive validation when present */
    function bindSubmit(formId, btnId) {
        var form = document.getElementById(formId);
        var btn = document.getElementById(btnId);
        if (!form || !btn) { return; }
        var release = null;
        form.addEventListener('submit', function () {
            if (window.jQuery && jQuery.fn.validate) {
                var $f = jQuery(form);
                if ($f.data('validator') && !$f.valid()) { return; }
            }
            btn.classList.add('busy');
            btn.setAttribute('aria-busy', 'true');
            setTimeout(function () { btn.disabled = true; }, 0);
            release = setTimeout(function () {
                btn.classList.remove('busy');
                btn.removeAttribute('aria-busy');
                btn.disabled = false;
            }, 9000);
        });
        window.addEventListener('pagehide', function () {
            if (release) { clearTimeout(release); release = null; }
        });
    }

    /* One interval per demo. Pauses off-screen and on hidden tabs.
       reset() runs once per cycle; paint(elapsed) runs each tick. */
    function schedule(node, cycleMs, reset, paint, stepMs) {
        var reduce = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
        var elapsed = 0, last = 0, visible = true, timer = null;

        reset();
        if (reduce) { paint(cycleMs); return; }

        if ('IntersectionObserver' in window && node) {
            new IntersectionObserver(function (entries) {
                visible = entries[0].isIntersecting;
                last = 0;
            }, { threshold: 0.05 }).observe(node);
        }

        timer = setInterval(function () {
            var now = performance.now();
            if (!visible || document.hidden) { last = now; return; }
            if (!last) { last = now; }
            elapsed += Math.min(now - last, 120);
            last = now;
            if (elapsed >= cycleMs) { elapsed = 0; reset(); }
            paint(elapsed);
        }, stepMs || 55);

        window.addEventListener('pagehide', function () {
            if (timer) { clearInterval(timer); timer = null; }
        });
    }

    ready(function () { bindEyes(); bindCaps(); bindCounters(); });

    return { ready: ready, bindSubmit: bindSubmit, schedule: schedule };
})();