// =========================================================================
// MÓDULO DE PROTECCIÓN ANTI-COPIA E IMPRESIÓN (Senderismo Entre Amigos)
// =========================================================================

window.SenderismoProtection = {
    init: function () {
        // Bloquear clic derecho en toda el área protegida (con excepción expresa para fotos ampliadas)
        document.addEventListener('contextmenu', function (e) {
            if (e.target.closest('.allow-copy') || e.target.closest('.photo-lightbox-modal')) {
                return true; // Permitir menú contextual y copia en la excepción
            }
            if (e.target.closest('.protected-zone') || document.body.classList.contains('portal-private-active')) {
                e.preventDefault();
                return false;
            }
        }, false);

        // Bloquear atajos de teclado de copiado, guardado e impresión
        document.addEventListener('keydown', function (e) {
            if (e.target.closest('.allow-copy') || e.target.closest('.photo-lightbox-modal')) {
                return true; // Permitir copiar en la excepción
            }
            const isProtected = document.querySelector('.protected-zone') !== null || document.body.classList.contains('portal-private-active');
            if (!isProtected) return;

            // Ctrl/Cmd + C (Copiar)
            if ((e.ctrlKey || e.metaKey) && (e.key === 'c' || e.key === 'C')) {
                e.preventDefault();
                return false;
            }

            // Ctrl/Cmd + S (Guardar página)
            if ((e.ctrlKey || e.metaKey) && (e.key === 's' || e.key === 'S')) {
                e.preventDefault();
                return false;
            }

            // Ctrl/Cmd + P (Imprimir)
            if ((e.ctrlKey || e.metaKey) && (e.key === 'p' || e.key === 'P')) {
                e.preventDefault();
                alert('La impresión y exportación directa de este portal privado están restringidas.');
                return false;
            }

            // Ctrl/Cmd + U (Ver código fuente)
            if ((e.ctrlKey || e.metaKey) && (e.key === 'u' || e.key === 'U')) {
                e.preventDefault();
                return false;
            }

            // F12 (DevTools)
            if (e.key === 'F12') {
                e.preventDefault();
                return false;
            }
        }, false);

        // Prevenir arrastre de imágenes y textos
        document.addEventListener('dragstart', function (e) {
            if (e.target.closest('.protected-zone')) {
                e.preventDefault();
                return false;
            }
        }, false);
    },

    setPrivatePortalActive: function (active) {
        if (active) {
            document.body.classList.add('portal-private-active');
        } else {
            document.body.classList.remove('portal-private-active');
        }
    }
};

// Inicialización automática
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', window.SenderismoProtection.init);
} else {
    window.SenderismoProtection.init();
}
