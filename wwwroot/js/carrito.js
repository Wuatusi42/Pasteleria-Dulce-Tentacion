/ ══════════════════════════════════════════════
//  carrito.js — Lógica del carrito de compras
// ══════════════════════════════════════════════

// Estado del carrito (array en memoria)
let carrito = [];

// ── Agregar producto al carrito ───────────────
function agregarAlCarrito(id, nombre, precio, emoji) {
    const existente = carrito.find(item => item.id === id);
    if (existente) {
        existente.cantidad++;
    } else {
        carrito.push({ id, nombre, precio: parseFloat(precio), emoji, cantidad: 1 });
    }
    renderCarrito();
    // Abrir el panel del carrito al agregar
    abrirModal('modalCarrito');
}

// ── Cambiar cantidad de un item ───────────────
function cambiarCantidad(id, delta) {
    const item = carrito.find(i => i.id === id);
    if (!item) return;
    item.cantidad += delta;
    if (item.cantidad <= 0) {
        carrito = carrito.filter(i => i.id !== id);
    }
    renderCarrito();
}

// ── Eliminar item ─────────────────────────────
function eliminarItem(id) {
    carrito = carrito.filter(i => i.id !== id);
    renderCarrito();
}

// ── Renderizar el carrito en el DOM ──────────
function renderCarrito() {
    const contenedor = document.getElementById('carritoItems');
    const totalEl = document.getElementById('carritoTotal');
    const countEl = document.getElementById('cartCount');
    if (!contenedor) return;

    if (carrito.length === 0) {
        contenedor.innerHTML = '<p class="carrito-empty">Tu carrito está vacío 🍬<br>¡Agrega algo delicioso!</p>';
    } else {
        contenedor.innerHTML = carrito.map(item => `
            <div class="carrito-item">
                <div class="carrito-emoji">${item.emoji}</div>
                <div class="carrito-info">
                    <div class="carrito-name">${item.nombre}</div>
                    <div class="carrito-price">$${item.precio.toFixed(2)}</div>
                    <div class="carrito-qty">
                        <button class="qty-btn" onclick="cambiarCantidad(${item.id}, -1)">−</button>
                        <span class="qty-num">${item.cantidad}</span>
                        <button class="qty-btn" onclick="cambiarCantidad(${item.id}, 1)">+</button>
                    </div>
                </div>
                <button class="carrito-del" onclick="eliminarItem(${item.id})" title="Eliminar">✕</button>
            </div>
        `).join('');
    }

    // Total
    const total = carrito.reduce((sum, item) => sum + item.precio * item.cantidad, 0);
    if (totalEl) totalEl.textContent = '$' + total.toFixed(2);

    // Badge del navbar
    const totalItems = carrito.reduce((sum, item) => sum + item.cantidad, 0);
    if (countEl) countEl.textContent = totalItems;
}

// ── Confirmar pedido ──────────────────────────
function confirmarPedido() {
    if (carrito.length === 0) {
        alert('Tu carrito está vacío. Agrega algún postre primero 🍰');
        return;
    }
    // Aquí enviarías el pedido al servidor con fetch/POST
    // Por ahora mostramos un mensaje y vaciamos el carrito
    alert('¡Pedido confirmado! 🎉\nTe notificaremos cuando esté listo.');
    carrito = [];
    renderCarrito();
    cerrarModal('modalCarrito');
}

// Inicializar el carrito al cargar la página
renderCarrito();
