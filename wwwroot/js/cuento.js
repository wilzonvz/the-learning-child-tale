/* ==========================================================================
   The Learning Child Tale — Lector completo (antes: javascript/cuento.js)
   Voz (Web Speech API), tamaño de letra y resaltado de párrafo.
   ========================================================================== */

(function () {
    'use strict';

    const cuentoTexto = document.getElementById('cuento-texto');
    if (!cuentoTexto) {
        return;
    }

    const btnEscuchar = document.getElementById('btn-escuchar');
    const btnPausa = document.getElementById('btn-pausa');
    const btnDetener = document.getElementById('btn-detener');
    const btnMas = document.getElementById('btn-mas');
    const btnMenos = document.getElementById('btn-menos');

    /* ---------- Tamaño de letra: normal → grande → enorme → normal ---------- */

    const tamanos = ['', 'grande', 'enorme'];
    let posicionTamano = 0;

    function aplicarTamano() {
        cuentoTexto.className = 'cuento-texto ' + tamanos[posicionTamano];
    }

    if (btnMas) {
        btnMas.addEventListener('click', function () {
            posicionTamano = Math.min(posicionTamano + 1, tamanos.length - 1);
            aplicarTamano();
        });
    }

    if (btnMenos) {
        btnMenos.addEventListener('click', function () {
            posicionTamano = Math.max(posicionTamano - 1, 0);
            aplicarTamano();
        });
    }

    /* ---------- Lector de voz ---------- */

    if (!btnEscuchar || !btnPausa || !btnDetener) {
        return;
    }

    const parrafos = cuentoTexto.querySelectorAll('p');
    const hayVoz = 'speechSynthesis' in window;

    if (!hayVoz) {
        btnEscuchar.hidden = true;
        btnPausa.hidden = true;
        btnDetener.hidden = true;
        return;
    }

    let leyendo = false;

    function resaltar(indiceParrafo) {
        parrafos.forEach(function (parrafo, posicion) {
            parrafo.classList.toggle('parrafo-activo', posicion === indiceParrafo);
        });
    }

    function detenerLectura() {
        leyendo = false;
        window.speechSynthesis.cancel();
        resaltar(-1);
        btnEscuchar.classList.remove('activo');
        btnEscuchar.textContent = '🔊 Escuchar';
        btnPausa.hidden = true;
        btnDetener.hidden = true;
    }

    function leerDesde(posicion) {
        if (posicion >= parrafos.length) {
            detenerLectura();
            return;
        }

        resaltar(posicion);

        const voz = new SpeechSynthesisUtterance(parrafos[posicion].textContent);
        voz.lang = 'en-US';
        voz.rate = 0.92;   // un poco más lento para niños
        voz.pitch = 1.05;

        voz.onend = function () {
            if (leyendo) {
                leerDesde(posicion + 1);
            }
        };

        window.speechSynthesis.speak(voz);
    }

    btnEscuchar.addEventListener('click', function () {
        if (leyendo) {
            return;
        }
        leyendo = true;
        btnEscuchar.classList.add('activo');
        btnEscuchar.textContent = '🔊 Leyendo...';
        btnPausa.hidden = false;
        btnDetener.hidden = false;
        window.speechSynthesis.cancel();
        leerDesde(0);
    });

    btnPausa.addEventListener('click', function () {
        if (!leyendo) {
            return;
        }
        if (window.speechSynthesis.paused) {
            window.speechSynthesis.resume();
            btnPausa.textContent = '⏸ Pausar';
        } else {
            window.speechSynthesis.pause();
            btnPausa.textContent = '▶ Seguir';
        }
    });

    btnDetener.addEventListener('click', detenerLectura);

    // Si el niño cambia de página, cortamos la lectura.
    window.addEventListener('pagehide', function () {
        window.speechSynthesis.cancel();
    });
})();
