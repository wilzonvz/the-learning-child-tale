/* ==========================================================================
   The Learning Child Tale — Funciones compartidas (antes: javascript/script.js)
   Los favoritos ya no están en localStorage: se guardan en la base de datos
   mediante una petición POST a /Favorito.
   ========================================================================== */

(function () {
    'use strict';

    function obtenerToken() {
        const campo = document.querySelector('#formulario-token input[name="__RequestVerificationToken"]');
        return campo ? campo.value : '';
    }

    /* ---------- Favoritos (delegación de eventos) ---------- */

    document.addEventListener('click', async function (evento) {
        const boton = evento.target.closest('[data-favorito]');
        if (!boton || boton.dataset.procesando === 'si') {
            return;
        }

        evento.preventDefault();
        boton.dataset.procesando = 'si';

        try {
            const respuesta = await fetch('/Favorito', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    'RequestVerificationToken': obtenerToken()
                },
                body: JSON.stringify({ cuentoId: boton.dataset.favorito })
            });

            if (!respuesta.ok) {
                throw new Error('El servidor devolvió ' + respuesta.status);
            }

            const datos = await respuesta.json();
            const activado = datos.favorito === true;

            boton.classList.toggle('activo', activado);
            boton.setAttribute('aria-pressed', String(activado));
            boton.textContent = activado
                ? (boton.dataset.textoFavorito || '❤️')
                : (boton.dataset.textoNoFavorito || '🤍');

            // Si estamos viendo solo favoritos y se quita uno, repintamos el catálogo.
            const enCatalogo = window.location.pathname.toLowerCase().endsWith('/cuentos');
            const filtro = new URLSearchParams(window.location.search).get('filtro');
            if (enCatalogo && filtro === 'Favoritos') {
                window.location.reload();
            }
        } catch (error) {
            console.error('No se pudo guardar el favorito:', error);
        } finally {
            boton.dataset.procesando = 'no';
        }
    });

    /* ---------- Animación de aparición al hacer scroll ---------- */

    function activarRevelado() {
        const elementos = document.querySelectorAll('[data-revelar]');

        if (!('IntersectionObserver' in window)) {
            elementos.forEach(function (elemento) {
                elemento.classList.add('visible');
            });
            return;
        }

        const observador = new IntersectionObserver(function (entradas) {
            entradas.forEach(function (entrada) {
                if (entrada.isIntersecting) {
                    entrada.target.classList.add('visible');
                    observador.unobserve(entrada.target);
                }
            });
        }, { threshold: 0.12 });

        elementos.forEach(function (elemento) {
            observador.observe(elemento);
        });
    }

    document.addEventListener('DOMContentLoaded', activarRevelado);
})();
