// Small page helpers. Everything that matters is rendered on the server; this only drives the
// bits of the approved screens that need a click or a clock.
(function () {
    // Seat hold countdown on the seat map.
    var clock = document.querySelector('[data-hold-clock]');
    if (clock) {
        var remaining = parseInt(clock.getAttribute('data-hold-clock') || '0', 10);
        setInterval(function () {
            if (remaining <= 0) return;
            remaining -= 1;
            var minutes = String(Math.floor(remaining / 60)).padStart(2, '0');
            var seconds = String(remaining % 60).padStart(2, '0');
            clock.textContent = minutes + ':' + seconds;
        }, 1000);
    }

    // Seat selection: keep the chosen seats inside the party size.
    var map = document.querySelector('[data-seat-map]');
    if (map) {
        var limit = parseInt(map.getAttribute('data-seat-limit') || '1', 10);
        var boxes = Array.prototype.slice.call(map.querySelectorAll('input[type=checkbox][data-seat]'));

        function refresh() {
            var picked = boxes.filter(function (b) { return b.checked; });
            boxes.forEach(function (b) {
                b.closest('label').classList.toggle('selected', b.checked);
                if (!b.checked) b.disabled = picked.length >= limit;
            });
            var counter = document.querySelector('[data-seat-count]');
            if (counter) counter.textContent = picked.length + ' of ' + limit + ' selected';
            var label = document.querySelector('[data-seat-label]');
            if (label) {
                label.textContent = picked.length
                    ? picked.map(function (b) { return b.getAttribute('data-seat'); }).join(', ')
                    : '—';
            }
        }

        boxes.forEach(function (box) { box.addEventListener('change', refresh); });
        refresh();
    }

    // Points slider: show how much the redemption is worth.
    var slider = document.querySelector('[data-points-slider]');
    if (slider) {
        var output = document.querySelector('[data-points-value]');
        var update = function () {
            if (output) output.textContent = Math.round(parseInt(slider.value || '0', 10) / 10) + ' EGP';
        };
        slider.addEventListener('input', update);
        update();
    }
})();
