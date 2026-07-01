// ══════════════════════════════════════════════
//  pasteleria.js — Slider + Modales
// ══════════════════════════════════════════════

// ── SLIDER DEL LOGIN ──────────────────────────
let currentSlide = 0;
const slides = document.querySelectorAll('.slide');
const dots = document.querySelectorAll('.dot');

function goSlide(n) {
    if (!slides.length) return;
    slides[currentSlide].classList.remove('active');
    dots[currentSlide].classList.remove('active');
    currentSlide = n;
    slides[currentSlide].classList.add('active');
    dots[currentSlide].classList.add('active');
}

if (slides.length) {
    setInterval(() => goSlide((currentSlide + 1) % slides.length), 3500);
}

// ── MODALES ──────────────────────────────────
function abrirModal(id) {
    const el = document.getElementById(id);
    if (el) el.classList.add('show');
}

function cerrarModal(id) {
    const el = document.getElementById(id);
    if (el) el.classList.remove('show');
}

// Cerrar modal haciendo click en el fondo oscuro
document.addEventListener('click', (e) => {
    if (e.target.classList.contains('modal-overlay')) {
        e.target.classList.remove('show');
    }
});

// Cerrar modales con la tecla Escape
document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') {
        document.querySelectorAll('.modal-overlay.show').forEach(m => m.classList.remove('show'));
    }
});

// ── FILTRO DE CATEGORÍAS (vista cliente) ─────
function filtrarCategoria(categoria, btn) {
    // Actualizar botón activo
    document.querySelectorAll('.cat-tab').forEach(t => t.classList.remove('active'));
    btn.classList.add('active');

    // Mostrar/ocultar tarjetas
    document.querySelectorAll('.postre-card').forEach(card => {
        if (categoria === 'Todos' || card.dataset.categoria === categoria) {
            card.style.display = '';
        } else {
            card.style.display = 'none';
        }
    });
}