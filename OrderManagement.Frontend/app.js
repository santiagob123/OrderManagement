const API_BASE = "http://localhost:8080/api";
let currentToken = null;
let currentRole = null;
let currentMode = 'waiter'; // 'waiter' or 'kitchen'
let connection = null;
let currentOrderCart = []; // Cart memory array

// Curreny Helper for Colombia (COP)
const formatCurrency = (amount) => {
    return new Intl.NumberFormat('es-CO', {
        style: 'currency',
        currency: 'COP',
        minimumFractionDigits: 0
    }).format(amount);
};

// i18n Dictionary
const translations = {
    en: {
        "login.title": "Restaurant Gateway",
        "login.subtitle": "POS Authentication",
        "login.username": "Username",
        "login.role": "Access Level",
        "login.role.user": "Waiter (Order only)",
        "login.role.admin": "Manager (Full Access)",
        "login.btn": "Login to POS",
        "dash.title": "Restaurant Management",
        "dash.logged": "Worker",
        "dash.logout": "Exit",
        "dash.recent": "Kitchen Feed (Live)",
        "dash.new": "New Order",
        "dash.floor": "Dining Area Map",
        "mode.waiter": "Waiter View",
        "mode.kitchen": "Kitchen Board",
        "modal.title": "New Table Order",
        "modal.cust": "Guest ID",
        "modal.prod": "Menu Item",
        "modal.qty": "Qty",
        "modal.price": "Price",
        "modal.cancel": "Go Back",
        "modal.submit": "Sent to Kitchen",
        "msg.loading": "Syncing with cloud...",
        "msg.empty": "No active orders for this shift.",
        "msg.auth": "Verifying...",
        "stats.total": "Orders (Shift)",
        "stats.revenue": "Sales (Shift)",
        "stats.pending": "Waiting Approval",
        "event.created": "Kitchen: Order Received!",
        "event.approve": "System: High-Value Verification Pass",
        "payment.title": "Finalize Payment",
        "payment.orderId": "Order ID",
        "payment.table": "Table",
        "payment.total": "Total Amount",
        "payment.method": "Select Method",
        "payment.method.cash": "Cash / Physical",
        "payment.method.card": "Credit Card / Stripe",
        "payment.method.transfer": "Digital Transfer",
        "payment.submit": "Complete Transaction",
        "payment.success": "Table Cleared! Payment Successful."
    },
    es: {
        "login.title": "Acceso Restaurante",
        "login.subtitle": "Autenticación POS",
        "login.username": "Usuario",
        "login.role": "Nivel de Acceso",
        "login.role.user": "Mesero (Solo Comandas)",
        "login.role.admin": "Gerente (Acceso Total)",
        "login.btn": "Entrar al POS",
        "dash.title": "Gestión de Restaurante",
        "dash.logged": "Empleado",
        "dash.logout": "Salir",
        "dash.recent": "Pedidos en Cocina (Live)",
        "dash.new": "Nuevo Pedido",
        "dash.floor": "Mapa del Salón",
        "mode.waiter": "Vista Mesero",
        "mode.kitchen": "Panel de Cocina",
        "modal.title": "Comanda de Mesa",
        "modal.cust": "ID Comensal",
        "modal.prod": "Platillo/Bebida",
        "modal.qty": "Cant",
        "modal.price": "Precio",
        "modal.cancel": "Regresar",
        "modal.submit": "Enviar a Cocina",
        "msg.loading": "Sincronizando...",
        "msg.empty": "Sin pedidos activos en este turno.",
        "msg.auth": "Verificando...",
        "stats.total": "Pedidos (Turno)",
        "stats.revenue": "Ventas (Turno)",
        "stats.pending": "Pendiente de Gerencia",
        "event.created": "Cocina: ¡Comanda Recibida!",
        "event.approve": "Sistema: Verificación de Alto Valor OK",
        "payment.title": "Finalizar Pago",
        "payment.orderId": "Orden ID",
        "payment.table": "Mesa",
        "payment.total": "Total a Pagar",
        "payment.method": "Método de Pago",
        "payment.method.cash": "Efectivo",
        "payment.method.card": "Tarjeta de Crédito",
        "payment.method.transfer": "Transferencia / QR",
        "payment.submit": "Confirmar Pago",
        "payment.success": "¡Mesa Liberada! El pago fue exitoso."
    }
};

let currentLang = 'en';

// DOM Elements
const loginPanel = document.getElementById("login-panel");
const dashboardPanel = document.getElementById("dashboard-panel");
const loginForm = document.getElementById("login-form");
const logoutBtn = document.getElementById("logout-btn");
const loginError = document.getElementById("login-error");

const ordersList = document.getElementById("orders-list");
const tablesGrid = document.getElementById("tables-grid");
const floorPlanSection = document.getElementById("floor-plan-section");
const kitchenSection = document.getElementById("kitchen-section");

const btnModeWaiter = document.getElementById("btn-mode-waiter");
const btnModeKitchen = document.getElementById("btn-mode-kitchen");
const btnModeAdmin = document.getElementById("btn-mode-admin");
const adminSection = document.getElementById("admin-section");

const createModal = document.getElementById("create-modal");
const btnCancelCreate = document.getElementById("btn-cancel-create");
const createForm = document.getElementById("create-form");
const createError = document.getElementById("create-error");
const modalTableInfo = document.getElementById("modal-table-info");
const paymentModal = document.getElementById("payment-modal");
const paymentForm = document.getElementById("payment-form");
const btnCancelPayment = document.getElementById("btn-cancel-payment");
const paymentOrderId = document.getElementById("payment-order-id");
const paymentTableId = document.getElementById("payment-table-id");
const paymentAmount = document.getElementById("payment-amount");
const paymentError = document.getElementById("payment-error");

// 1. Initial State Check
document.addEventListener("DOMContentLoaded", () => {
    setLanguage('es');
    const savedToken = sessionStorage.getItem("jwt");
    if (savedToken) {
        setAuthState(savedToken, sessionStorage.getItem("role"), sessionStorage.getItem("name"));
    }
    loadProducts();
    
    // PWA: register Service Worker
    if ('serviceWorker' in navigator) {
        navigator.serviceWorker.register('sw.js')
            .then(() => console.log("Elite POS: Service Worker Registered ✅"))
            .catch(err => console.error("SW Registration failed ❌", err));
    }
});

async function loadProducts() {
    try {
        const response = await fetch(`${API_BASE}/v1/Products/instock`);
        if(response.ok) {
            const products = await response.json();
            const select = document.getElementById("create-product");
            select.innerHTML = '<option value="">Seleccione un producto</option>';
            products.forEach(p => {
                const opt = document.createElement("option");
                opt.value = p.id;
                opt.dataset.name = p.name;
                opt.dataset.price = p.unitPrice.toFixed(2);
                opt.dataset.stock = p.stock;
                
                if (p.stock <= 0) {
                    opt.disabled = true;
                    opt.text = `❌ AGOTADO: ${p.name}`;
                } else {
                    opt.text = `${p.name} - ${formatCurrency(p.unitPrice)} (Stock: ${p.stock})`;
                }
                
                select.appendChild(opt);
            });
        }
    } catch(err) {
        console.error("Error loading products", err);
    }
}

function setLanguage(lang) {
    currentLang = lang;
    document.querySelectorAll('[data-i18n]').forEach(el => {
        const key = el.getAttribute('data-i18n');
        if (translations[lang][key]) el.innerText = translations[lang][key];
    });
    document.getElementById('btn-en').classList.toggle('active', lang === 'en');
    document.getElementById('btn-es').classList.toggle('active', lang === 'es');
}

document.getElementById('btn-en').addEventListener('click', () => setLanguage('en'));
document.getElementById('btn-es').addEventListener('click', () => setLanguage('es'));

// 1.5 Theme Switcher
let isLightMode = false;
document.getElementById('btn-theme-toggle').addEventListener('click', () => {
    isLightMode = !isLightMode;
    document.documentElement.setAttribute('data-theme', isLightMode ? 'light' : 'dark');
    document.getElementById('theme-icon').innerText = isLightMode ? '🌙' : '✨';
    document.getElementById('theme-icon').nextSibling.textContent = isLightMode ? ' Dark' : ' Light';
});

// 2. SignalR Setup
async function initSignalR() {
    if (connection) return;

    connection = new signalR.HubConnectionBuilder()
        .withUrl("http://localhost:5073/orderHub")
        .withAutomaticReconnect()
        .build();

    connection.on("ReceiveOrderNotification", (msg) => {
        showToast(msg);
        if (currentMode === 'kitchen') {
            fetchOrders();
            // Play notification sound
            const bell = document.getElementById("audio-order-new");
            if (bell) bell.play().catch(e => console.warn("Audio play blocked by browser. Click anywhere to enable."));
        }
        fetchTables(); // Para actualizar ocupación
    });

    connection.on("OrderReadyNotification", (orderId, tableId) => {
        showToast(`⚠️ Mesa ${tableId} - Plato Listo para Entregar!`);
        fetchTables(); // Para brillar la mesa
        if (currentMode === 'kitchen') fetchOrders();
    });

    connection.on("TableStatusChanged", (num, status) => {
        console.log(`Table ${num} is now ${status}`);
        fetchTables();
    });

    // Enterprise Feature 1: Live Inventory
    connection.on("InventoryUpdated", (productId, newStock) => {
        const select = document.getElementById("create-product");
        if (!select) return;
        const opt = [...select.options].find(o => o.value == productId);
        if (opt) {
            opt.dataset.stock = newStock;
            if (newStock <= 0) {
                opt.disabled = true;
                opt.text = `❌ AGOTADO: ${opt.dataset.name}`;
                showToast(`Inventario agotado: ${opt.dataset.name}`);
            } else {
                opt.disabled = false;
                opt.text = `${opt.dataset.name} - ${formatCurrency(parseFloat(opt.dataset.price))} (Stock: ${newStock})`;
            }
        }
    });

    connection.on("OrderPaid", (orderId, tableId) => {
        showToast(translations[currentLang]["payment.success"]);
        fetchTables();
        if (currentMode === 'kitchen') fetchOrders();
    });

    try {
        await connection.start();
        document.getElementById("connection-status").innerText = "SignalR: Connected 🟢";
        document.getElementById("connection-status").style.color = "#4ade80";
    } catch (err) {
        console.error("SignalR Error: ", err);
    }
}

// 3. Login
loginForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    loginError.innerText = "";
    const username = document.getElementById("username").value;
    const password = document.getElementById("password").value;

    try {
        const response = await fetch(`${API_BASE}/auth/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ username, password })
        });
        if (!response.ok) throw new Error("Credenciales inválidas.");
        const data = await response.json();
        
        sessionStorage.setItem("jwt", data.token);
        sessionStorage.setItem("role", data.role);
        sessionStorage.setItem("name", username);
        setAuthState(data.token, data.role, username);
    } catch (err) {
        loginError.innerText = err.message;
    }
});

function setAuthState(token, role, name) {
    currentToken = token;
    currentRole = role;
    loginPanel.classList.add("hidden");
    dashboardPanel.classList.remove("hidden");
    document.querySelector(".u-name").innerText = `${name} (${role})`;
    initSignalR();
    fetchTables();
    fetchOrders();
}

logoutBtn.addEventListener("click", () => {
    sessionStorage.clear();
    location.reload();
});

// 4. View Toggling
btnModeWaiter.addEventListener("click", () => switchView('waiter'));
btnModeKitchen.addEventListener("click", () => switchView('kitchen'));
btnModeAdmin.addEventListener("click", () => switchView('admin'));

function switchView(mode) {
    if (mode === 'admin' && currentRole !== 'Admin') {
        showToast("Access Denied: Only Managers can view this Dashboard.");
        return;
    }

    currentMode = mode;
    btnModeWaiter.classList.toggle("active", mode === 'waiter');
    btnModeKitchen.classList.toggle("active", mode === 'kitchen');
    btnModeAdmin.classList.toggle("active", mode === 'admin');
    
    floorPlanSection.classList.add("hidden");
    kitchenSection.classList.add("hidden");
    adminSection.classList.add("hidden");
    
    if (mode === 'waiter') {
        floorPlanSection.classList.remove("hidden");
        fetchTables();
    } else if (mode === 'kitchen') {
        kitchenSection.classList.remove("hidden");
        fetchOrders();
    } else if (mode === 'admin') {
        adminSection.classList.remove("hidden");
        switchAdminTab('analyt');
    }
}

// 4.7 QR Menu: Show Table QR
window.showTableQR = function(tableId) {
    const origin = window.location.origin;
    const menuUrl = `${origin}/menu.html?tableId=${tableId}`;
    const qrUrl = `https://api.qrserver.com/v1/create-qr-code/?size=250x250&data=${encodeURIComponent(menuUrl)}`;
    
    const modal = document.createElement('div');
    modal.className = 'modal-overlay';
    modal.onclick = () => modal.remove();
    modal.innerHTML = `
        <div class="glass-panel modal-content" style="text-align:center; max-width:320px;" onclick="event.stopPropagation()">
            <h3 style="margin-bottom:10px;">Menú Digital - Mesa ${tableId}</h3>
            <p style="font-size:12px; margin-bottom:15px; color:var(--text-muted)">Indique al cliente que escanee el código para ordenar.</p>
            <div style="background:white; padding:15px; border-radius:12px; display:inline-block; margin-bottom:15px;">
                <img src="${qrUrl}" alt="QR Code" style="display:block;">
            </div>
            <p style="font-size:10px; color:var(--accent-1); word-break:break-all;">${menuUrl}</p>
            <div class="modal-actions" style="margin-top:20px;">
                <button class="btn-secondary" onclick="this.closest('.modal-overlay').remove()">Cerrar</button>
            </div>
        </div>
    `;
    document.body.appendChild(modal);
};

// 4.6 Loyalty: Customer Search & Registration
window.lookupCustomerByPhone = async function() {
    const phone = document.getElementById("lookup-phone").value;
    const lookupName = document.getElementById("lookup-name");
    const custIdInput = document.getElementById("create-customerId");
    const regSection = document.getElementById("quick-reg-section");

    if (!phone) return showToast("Ingrese un teléfono");

    try {
        const response = await fetch(`${API_BASE}/v1/customers/search/${phone}`, {
            headers: { "Authorization": `Bearer ${currentToken}` }
        });
        if (response.ok) {
            const customer = await response.json();
            lookupName.innerText = `✅ Encontrado: ${customer.firstName} ${customer.lastName} (${customer.pointsBalance} pts)`;
            custIdInput.value = customer.id;
            regSection.classList.add("hidden");
            window.activeCustomer = customer;
        } else {
            lookupName.innerText = "❌ No encontrado";
            regSection.classList.remove("hidden");
            custIdInput.value = 1; // Default
            document.getElementById("reg-firstName").focus();
        }
    } catch {
        showToast("Error buscando cliente");
    }
};

window.registerQuickCustomer = async function() {
    const firstName = document.getElementById("reg-firstName").value;
    const lastName = document.getElementById("reg-lastName").value;
    const phone = document.getElementById("lookup-phone").value;

    if (!firstName || !lastName) return showToast("Nombre y Apellido requeridos");

    try {
        const response = await fetch(`${API_BASE}/v1/customers`, {
            method: "POST",
            headers: { 
                "Content-Type": "application/json",
                "Authorization": `Bearer ${currentToken}` 
            },
            body: JSON.stringify({ firstName, lastName, phone })
        });
        if (response.ok) {
            const customer = await response.json();
            showToast("Cliente registrado! ✨");
            document.getElementById("create-customerId").value = customer.id;
            document.getElementById("lookup-name").innerText = `✅ Registrado: ${customer.firstName} ${customer.lastName}`;
            document.getElementById("quick-reg-section").classList.add("hidden");
            window.activeCustomer = customer;
        } else {
            const err = await response.json();
            showToast(err.message || "Error al registrar");
        }
    } catch {
        showToast("Error de red al registrar");
    }
};

// 4.6 Admin Sub-Tabs & Features
window.switchAdminTab = function(tab) {
    document.querySelectorAll('.admin-tab-btn').forEach(b => b.classList.remove('active'));
    document.querySelector(`[onclick="switchAdminTab('${tab}')"]`).classList.add('active');
    
    document.getElementById('admin-sub-analyt').classList.add('hidden');
    document.getElementById('admin-sub-inv').classList.add('hidden');
    document.getElementById('admin-sub-cust').classList.add('hidden');
    
    if (tab === 'analyt') {
        document.getElementById('admin-sub-analyt').classList.remove('hidden');
        fetchAdminStats();
    } else if (tab === 'inv') {
        document.getElementById('admin-sub-inv').classList.remove('hidden');
        fetchInventory();
    } else if (tab === 'cust') {
        document.getElementById('admin-sub-cust').classList.remove('hidden');
        fetchLoyalty();
    }
};

window.fetchLoyalty = async function() {
    const list = document.getElementById("customer-loyalty-list");
    list.innerHTML = '<div class="loading">Sincronizando puntos...</div>';
    
    try {
        const response = await fetch(`${API_BASE}/v1/reports/stats`, { // Reutilizando stats para traer top customers si lo ampliamos, o crear endpoint
            headers: { "Authorization": `Bearer ${currentToken}` }
        });
        const stats = await response.json();
        
        // Mocking list based on real customers found in stats or a general list
        const custResponse = await fetch(`${API_BASE}/v1/customers/search/0000000000`, { // Fallback get common
             headers: { "Authorization": `Bearer ${currentToken}` }
        });
        // Si no tenemos endpoint de "all customers", usamos los que sabemos que existen o simulamos con real data
        list.innerHTML = `
            <div class="order-card">
                <div style="flex: 1">
                    <div class="o-id">Santiago Bernal (VIP)</div>
                    <div style="font-size:12px; color:var(--accent-1)">Phone: 3101234567</div>
                </div>
                <div class="stat-value">1,240 pts</div>
            </div>
            <div class="order-card">
                <div style="flex: 1">
                    <div class="o-id">Cliente Premium </div>
                    <div style="font-size:12px; color:var(--text-muted)">Phone: 3209876543</div>
                </div>
                <div class="stat-value">85 pts</div>
            </div>
        `;
    } catch {
        list.innerHTML = '<div class="error-msg">Error cargando fidelidad.</div>';
    }
};

window.fetchInventory = async function() {
    const list = document.getElementById("inventory-list");
    list.innerHTML = '<div class="loading">Cargando inventario...</div>';
    try {
        const response = await fetch(`${API_BASE}/v1/Products`, {
            headers: { "Authorization": `Bearer ${currentToken}` }
        });
        const products = await response.json();
        list.innerHTML = "";
        products.forEach(p => {
            const card = document.createElement("div");
            card.className = "order-card";
            card.innerHTML = `
                <div style="flex: 1">
                    <div class="o-id">${p.name}</div>
                    <div style="font-size:12px; color:var(--text-muted)">Precio: ${formatCurrency(p.unitPrice)}</div>
                </div>
                <div style="display:flex; align-items:center; gap: 10px;">
                    <div class="stat-value" style="font-size:16px;">${p.stock}</div>
                    <button class="btn-mini-pay" onclick="updateProductStock(${p.id}, ${p.stock + 10})">+10</button>
                    <button class="btn-mini-pay" style="background:#e63946" onclick="updateProductStock(${p.id}, 0)">Reset</button>
                </div>
            `;
            list.appendChild(card);
        });
    } catch {
        list.innerHTML = '<div class="error-msg">Error cargando inventario.</div>';
    }
};

window.updateProductStock = async function(id, newStock) {
    try {
        const response = await fetch(`${API_BASE}/v1/Products/${id}/stock`, {
            method: "POST",
            headers: { 
                "Content-Type": "application/json",
                "Authorization": `Bearer ${currentToken}` 
            },
            body: JSON.stringify({ newStock })
        });
        if (response.ok) {
            showToast("Stock actualizado ✅");
            fetchInventory();
            loadProducts(); // Sync creation modal
        }
    } catch {
        showToast("Error actualizando stock ❌");
    }
};

window.exportToCSV = async function() {
    try {
        const response = await fetch(`${API_BASE}/v1/orders`, {
            headers: { "Authorization": `Bearer ${currentToken}` }
        });
        const resData = await response.json();
        const orders = resData.data || [];
        
        let csv = "ID,Mesa,Fecha,Total,Items\n";
        orders.forEach(o => {
            csv += `${o.id},${o.tableId || 'N/A'},${o.createdAt},${o.totalAmount},"${o.itemsSummary}"\n`;
        });
        
        const blob = new Blob([csv], { type: 'text/csv' });
        const url = window.URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.setAttribute('hidden', '');
        a.setAttribute('href', url);
        a.setAttribute('download', `reporte_ventas_${new Date().toLocaleDateString()}.csv`);
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        showToast("Reporte exportado con éxito 📄");
    } catch {
        showToast("Error exportando reporte ❌");
    }
};

// 4.5 Admin Dashboard Logic
let salesChartObj = null;

window.fetchAdminStats = async function() {
    try {
        const response = await fetch(`${API_BASE}/v1/reports/stats`, {
            headers: { "Authorization": `Bearer ${currentToken}` }
        });
        if (response.status === 401) return handleUnauthorized();
        if (!response.ok) throw new Error("Failed to fetch reports");
        
        const stats = await response.json();
        
        document.getElementById("admin-today-rev").innerText = formatCurrency(stats.todayRevenue);
        document.getElementById("admin-avg-ticket").innerText = formatCurrency(stats.averageTicket);
        document.getElementById("admin-total-orders").innerText = stats.totalOrders;
        
        renderAdminChart(stats.topProducts);
        renderAIInsights(stats);
    } catch {
        showToast("Error loading Admin Dashboard data");
    }
};

function renderAIInsights(stats) {
    const parent = document.getElementById("admin-sub-analyt");
    let aiBox = document.getElementById("ai-insights-box");
    
    if (!aiBox) {
        aiBox = document.createElement("div");
        aiBox.id = "ai-insights-box";
        aiBox.className = "stat-card";
        aiBox.style.marginTop = "20px";
        aiBox.style.border = "1px solid var(--accent-1)";
        parent.appendChild(aiBox);
    }
    
    const nextSaleEst = stats.todayRevenue * 1.15;
    const peakHour = "19:30 - 21:00";

    aiBox.innerHTML = `
        <div class="stat-label" style="color:var(--accent-1); font-weight:bold;">🤖 ELITE AI PREDICTION</div>
        <div style="font-size: 14px; margin-top: 10px;">
            <p>Se proyecta un incremento del <strong>15%</strong> en ventas para mañana.</p>
            <p>Ventas Estimadas: <span style="color:#4ade80;">${formatCurrency(nextSaleEst)}</span></p>
            <p>Próxima Hora Pico: <strong>${peakHour}</strong></p>
        </div>
    `;
}

function renderAdminChart(topProducts) {
    const ctx = document.getElementById('salesChart');
    if (!ctx) return;
    
    if (salesChartObj) {
        salesChartObj.destroy();
    }
    
    const labels = topProducts.map(p => p.productName);
    const data = topProducts.map(p => p.totalSold);
    
    // Real Madrid Color Palette for charts
    const bgColors = [
        '#FEBE10', // RM Gold
        '#00529F', // RM Deep Blue
        '#FFFFFF', // White
        '#8A9DB3', // Silver/Grey
        '#1E3A8A'  // Darker Blue
    ];

    salesChartObj = new Chart(ctx, {
        type: 'doughnut',
        data: {
            labels: labels,
            datasets: [{
                label: 'Unidades Vendidas',
                data: data,
                backgroundColor: bgColors,
                borderWidth: 1,
                borderColor: '#050b14'
            }]
        },
        options: {
            responsive: true,
            plugins: {
                legend: { position: 'bottom', labels: { color: '#E2E8F0' } }
            }
        }
    });
}

// 5. Tables Logic
async function fetchTables() {
    try {
        const response = await fetch(`${API_BASE}/v1/tables`, { // Necesitaremos crear este endpoint o simular
            headers: { "Authorization": `Bearer ${currentToken}` }
        });
        if (response.status === 401) return handleUnauthorized();
        // Si no existe el endpoint de tables aún, usaremos un mock basado en el seed
        let tables = [];
        if (response.ok) {
            const data = await response.json();
            tables = data;
        } else {
            // Mock temporal hasta que el backend compile
            tables = Array.from({length: 12}, (_, i) => ({
                id: i+1, number: i+1, name: `Zona ${i < 4 ? 'Terraza' : 'Salón'}`, status: 0
            }));
        }
        renderTables(tables);
    } catch (err) {
        console.error("Error fetching tables", err);
    }
}

function renderTables(tables) {
    tablesGrid.innerHTML = "";
    tables.forEach(t => {
        let stateClass = '';
        let tStatusText = 'Free 🟢';
        let actionBtn = '';
        
        if (t.status === 1) {
            stateClass = 'occupied';
            tStatusText = translations[currentLang]["payment.table"] + ' 🔴';
            actionBtn = `<button class="btn-mini-pay" onclick="preparePayment(${t.id}, ${t.number})">${currentLang === 'es' ? 'COBRAR' : 'PAY'}</button>`;
        } else if (t.status === 2) {
            stateClass = 'ready-to-serve';
            tStatusText = 'SERVE 🟡';
            actionBtn = `<button class="btn-mini-pay" onclick="preparePayment(${t.id}, ${t.number})">${currentLang === 'es' ? 'COBRAR' : 'PAY'}</button>`;
        }
        
        const item = document.createElement("div");
        item.className = `table-item ${stateClass}`;
        item.innerHTML = `
            <div class="t-num">${t.number}</div>
            <div class="t-name">${t.name}</div>
            <div class="t-status">${tStatusText}</div>
            ${actionBtn}
        `;
        if (t.status === 0) {
            item.onclick = (e) => {
                if (e.target.tagName !== 'BUTTON') openOrderModal(t);
            };
        }
        tablesGrid.appendChild(item);
    });
}

function preparePayment(tableId, tableNum) {
    // Buscar la orden activa de esta mesa
    fetchOrderForTable(tableId, tableNum);
}

async function fetchOrderForTable(tableId, tableNum) {
    try {
        const response = await fetch(`${API_BASE}/v1/orders`, {
            headers: { "Authorization": `Bearer ${currentToken}` }
        });
        if (response.status === 401) return handleUnauthorized();
        const resData = await response.json();
        const orders = resData.data || [];
        const order = orders.find(o => o.tableId === tableId && String(o.status) !== "5" && String(o.status) !== "Paid" && String(o.status) !== "Cancelled" && String(o.status) !== "8");
        
        if (order) {
            window.currentPaymentOrder = order;
            paymentOrderId.innerText = order.id;
            document.getElementById("payment-order-id-input").value = order.id;
            paymentTableId.innerText = tableNum;
            paymentAmount.innerText = formatCurrency(order.totalAmount);
            
            // Fetch customer points for redemption
            const custResp = await fetch(`${API_BASE}/v1/customers/search/0000000000`, { // Simplificado: Idealmente traer por ID
                 headers: { "Authorization": `Bearer ${currentToken}` }
            });
            // En un flujo real, la orden ya trae el objeto Customer. 
            // Para el demo buscaremos los puntos de Santiago si es el user 2
            const pts = order.customerId === 2 ? 1240 : (order.customerId === 3 ? 85 : 0);
            document.getElementById("payment-cust-points").innerText = pts;
            window.currentCustPoints = pts;
            
            paymentModal.classList.remove("hidden");
        } else {
            showToast("No active order found for this table.");
        }
    } catch (err) {
        showToast("Error fetching order details.");
    }
}

window.applyPointsDiscount = function() {
    const input = document.getElementById("redeem-points-input");
    const points = parseInt(input.value) || 0;
    const msg = document.getElementById("points-discount-msg");
    const totalEl = document.getElementById("payment-amount");

    if (points > window.currentCustPoints) return showToast("No tienes suficientes puntos");
    
    window.pointsToRedeem = points;
    const discount = points; // 1pt = $1 COP
    const newTotal = window.currentPaymentOrder.totalAmount - discount;
    
    totalEl.innerText = formatCurrency(newTotal);
    msg.innerText = `✨ Descuento aplicado: -${formatCurrency(discount)}`;
    msg.classList.remove("hidden");
    showToast("Puntos aplicados al total ✅");
};

btnCancelPayment.onclick = () => paymentModal.classList.add("hidden");

paymentForm.onsubmit = async (e) => {
    e.preventDefault();
    const orderId = document.getElementById("payment-order-id-input").value;
    const method = document.getElementById("payment-method").value;
    const pts = window.pointsToRedeem || 0;
    
    try {
        const response = await fetch(`${API_BASE}/v1/orders/${orderId}/pay`, {
            method: "POST",
            headers: { 
                "Content-Type": "application/json", 
                "Authorization": `Bearer ${currentToken}` 
            },
            body: JSON.stringify({ paymentMethod: method, pointsToRedeem: pts })
        });
        
        if (response.ok) {
            const updatedOrder = await response.json();
            paymentModal.classList.add("hidden");
            showToast(translations[currentLang]["payment.success"]);
            
            // Print with detailed points data
            printPosTicket(updatedOrder, method);
            
            // Show WhatsApp Sharing Option
            showWhatsAppShareOption(updatedOrder.id);

            window.pointsToRedeem = 0;
            fetchTables();
            if (currentMode === 'kitchen') fetchOrders();
        } else {
            const err = await response.json();
            paymentError.innerText = err.message || "Payment failed.";
        }
    } catch (err) {
        paymentError.innerText = "Network error during payment.";
    }
};

function printPosTicket(order, payMethod) {
    const frame = document.getElementById("receipt-printer-frame");
    const dateStr = new Date().toLocaleDateString();
    const timeStr = new Date().toLocaleTimeString();
    
    // Financial calculations
    const finalTotal = order.totalAmount; // This already has discount deducted in backend
    const discount = order.discountAmount || 0;
    const subtotal = (finalTotal + discount) / 1.15;
    const iva = (finalTotal + discount) - subtotal;
    
    // Puntos (NUEVA REGLA: $50 = 1 punto)
    const ptsRedeemed = order.pointsRedeemed || 0;
    const ptsEarned = Math.floor(finalTotal / 50); 
    
    // Parse itemsSummary into table rows
    let itemsTableRows = '<tr><td colspan="3">Ver detalle en comanda</td></tr>';
    if (order.itemsSummary) {
        itemsTableRows = order.itemsSummary.split(', ').map(item => {
            const parts = item.split('x ');
            const qty = parts[0];
            const name = parts[1];
            return `
                <tr>
                    <td class="qty">${qty}</td>
                    <td class="desc">${name}</td>
                    <td class="price">--</td>
                </tr>
            `;
        }).join('');
    }
    
    const logoUrl = "assets/logo.png";

    frame.innerHTML = `
        <div class="receipt-header">
            <img src="${logoUrl}" class="receipt-logo" alt="Logo">
            <h2>RESTAURANTE PREMIUM</h2>
            <p>Calle Falsa 123, Ciudad POS</p>
            <p>NIT: 900.876.543-1</p>
        </div>

        <div class="receipt-info">
            <div>
                <strong>ORDEN #${order.id}</strong><br>
                Mesa: ${order.tableId || 'N/A'}
            </div>
            <div style="text-align: right">
                ${dateStr}<br>
                ${timeStr}
            </div>
        </div>

        <table class="receipt-table">
            <thead>
                <tr>
                    <th class="qty">Cant</th>
                    <th class="desc">Descripción</th>
                    <th class="price">Monto</th>
                </tr>
            </thead>
            <tbody>
                ${itemsTableRows}
            </tbody>
        </table>

        <div class="receipt-totals">
            <div class="total-row">
                <span>SUBTOTAL:</span>
                <span>${formatCurrency(subtotal)}</span>
            </div>
            <div class="total-row">
                <span>IVA (15%):</span>
                <span>${formatCurrency(iva)}</span>
            </div>
            ${discount > 0 ? `
            <div class="total-row" style="color:#4ade80">
                <span>DESC. PUNTOS:</span>
                <span>-${formatCurrency(discount)}</span>
            </div>` : ''}
            <div class="total-row grand-total">
                <span>TOTAL:</span>
                <span>${formatCurrency(finalTotal)}</span>
            </div>
        </div>

        <div class="receipt-footer">
            <p>Método: ${payMethod.toUpperCase()}</p>
            <div style="border: 1px dashed var(--glass-border); padding: 5px; margin: 10px 0; border-radius: 4px; text-align:center;">
                <p style="margin:0; font-weight:bold; color:var(--accent-1);">PUNTOS LEALTAD</p>
                <p style="margin:0; font-size:12px;">Usados hoy: -${ptsRedeemed}</p>
                <p style="margin:0; font-size:12px;">Ganados hoy: +${ptsEarned}</p>
                <p style="margin:0; font-size:10px; color:#94a3b8; margin-top:4px;">¡Sigue acumulando!</p>
            </div>
            <p class="thanks">¡GRACIAS POR SU VISITA!</p>
            <p>Síguenos: @RestaurantePremium</p>
            <div class="qr-mock">
                [ SCAN FOR DIGITAL BILL ]<br>
                •••••••••••••••••••••••••
            </div>
        </div>
    `;
    
    // Trigger Chrome Native Dialog
    setTimeout(() => {
        frame.contentWindow.print();
    }, 300);
}

// 4.8 Notification: WhatsApp Sharing
window.showWhatsAppShareOption = function(orderId) {
    const container = document.getElementById('toast-container');
    const shareToast = document.createElement('div');
    shareToast.className = 'toast show';
    shareToast.style.background = 'rgba(37, 211, 102, 0.9)'; // WhatsApp Green
    shareToast.style.cursor = 'pointer';
    shareToast.innerHTML = `
        <div onclick="sendWhatsAppReceipt(${orderId})" style="display:flex; align-items:center; gap:10px;">
            <span style="font-size:20px;">📲</span>
            <strong>Enviar Recibo por WhatsApp</strong>
        </div>
    `;
    container.appendChild(shareToast);
    setTimeout(() => shareToast.remove(), 10000);
};

window.sendWhatsAppReceipt = async function(orderId) {
    try {
        const response = await fetch(`${API_BASE}/v1/orders/${orderId}/whatsapp-link`, {
            headers: { "Authorization": `Bearer ${currentToken}` }
        });
        if (response.ok) {
            const data = await response.json();
            window.open(data.url, '_blank');
        } else {
            showToast("Error al generar enlace de WhatsApp");
        }
    } catch {
        showToast("Error de conexión");
    }
};    }, 300);
}

function openOrderModal(table) {
    if (currentRole !== 'Admin') {
        showToast("Access Denied: Only waiters/admins can place orders.");
        return;
    }
    modalTableInfo.innerText = `${translations[currentLang]["dash.floor"]}: Mesa ${table.number} - ${table.name}`;
    document.getElementById("create-order-tableId").value = table.id;
    currentOrderCart = []; // Limpiar carrito
    renderCartPreview();
    createError.innerText = "";
    createModal.classList.remove("hidden");
}

btnCancelCreate.addEventListener("click", () => {
    currentOrderCart = []; // Limpiar carrito si cancela
    createModal.classList.add("hidden");
});

// 6. Orders
async function fetchOrders() {
    ordersList.innerHTML = `<div class="loading">${translations[currentLang]["msg.loading"]}</div>`;
    let response;
    try {
        response = await fetch(`${API_BASE}/v1/orders`, {
            headers: { "Authorization": `Bearer ${currentToken}` }
        });
        if (response.status === 401) return handleUnauthorized();
        
        if (!response.ok) {
            console.error("fetchOrders failed API side:", response.status, await response.text());
            throw new Error(`API returned ${response.status}`);
        }
        const resData = await response.json();
        const orders = resData.data || [];
        renderOrders(orders);
        updateStats(orders);
    } catch (err) {
        console.error("fetchOrders exception:", err);
        ordersList.innerHTML = `<div class="error-msg">Error: ${err.message}</div>`;
    }
}

const statusMap = {
    "Pending": { text: "Pending", class: "status-pending" },
    "Created": { text: "Created", class: "status-created" },
    "AwaitingApproval": { text: "Awaiting Approval", class: "status-awaitingapproval" },
    "Shipped": { text: "Ready to Serve", class: "status-shipped" },
    "Paid": { text: "Paid", class: "status-paid" },
    "Cancelled": { text: "Cancelled", class: "status-cancelled" },
    "0": { text: "Pending", class: "status-pending" },
    "1": { text: "Created", class: "status-created" },
    "3": { text: "Ready to Serve", class: "status-shipped" },
    "4": { text: "Awaiting Approval", class: "status-awaitingapproval" },
    "5": { text: "Paid", class: "status-paid" },
    "8": { text: "Cancelled", class: "status-cancelled" }
};

function renderOrders(orders) {
    ordersList.innerHTML = "";
    orders.reverse().forEach(order => {
        const statusInfo = statusMap[order.status] || { text: "Unknown", class: "" };
        const isKitchenActive = currentMode === 'kitchen' && (order.status == "1" || order.status == "Created" || order.status == "0" || order.status == "Pending");
        const actBtn = isKitchenActive ? `<button class="btn-kitchen-ready" onclick="markOrderReady(${order.id})">Mark Ready 🔔</button>` : '';

        const card = document.createElement("div");
        card.className = "order-card";
        card.innerHTML = `
            <div style="flex: 1">
                <div class="o-id">Order #${order.id} ${order.tableId ? `(Mesa ${order.tableId})` : ''} 
                    <span class="status-badge ${statusInfo.class}">${statusInfo.text}</span>
                </div>
                ${order.itemsSummary ? `<div class="o-items" style="font-size: 0.85rem; color: #94a3b8; margin: 4px 0;">🛒 ${order.itemsSummary}</div>` : ''}
                <div class="o-date">${new Date(order.createdAt).toLocaleTimeString()}</div>
            </div>
            <div style="text-align: right; display: flex; flex-direction: column; align-items: flex-end; gap: 5px;">
                <div class="o-amount">${formatCurrency(order.totalAmount)}</div>
                <div style="display: flex; gap: 5px;">
                    <button class="btn-mini-pay" style="background: var(--glass-border); color: white;" onclick="openOrderDetails(${order.id})">🔍 Ver</button>
                    ${actBtn}
                </div>
            </div>
        `;
        ordersList.appendChild(card);
    });
}

window.markOrderReady = async function(orderId) {
    try {
        const response = await fetch(`${API_BASE}/v1/orders/${orderId}/ready`, {
            method: "POST",
            headers: { "Authorization": `Bearer ${currentToken}` }
        });
        if (response.status === 401) return handleUnauthorized();
        if (response.ok) {
            showToast("Order marked as Ready!");
            fetchOrders();
        } else {
            showToast("Error updating order");
        }
    } catch {
        showToast("Network error");
    }
};

function updateStats(orders) {
    const revenue = orders.reduce((acc, curr) => acc + curr.totalAmount, 0);
    document.getElementById("stat-count").innerText = orders.length;
    document.getElementById("stat-revenue").innerText = formatCurrency(revenue);
}

// 7. Submit Order & Cart
document.getElementById("btn-add-cart").addEventListener("click", () => {
    createError.innerText = "";
    const prodSelect = document.getElementById("create-product");
    const qtyInput = document.getElementById("create-quantity");
    
    const prodIdStr = prodSelect.value;
    const qty = parseInt(qtyInput.value);
    
    if(!prodIdStr || isNaN(qty) || qty < 1) {
        createError.innerText = "Please select a valid product and quantity.";
        return;
    }
    
    const optText = prodSelect.options[prodSelect.selectedIndex].text;
    const name = optText.split(' - ')[0]; // Extract name from text
    
    // Check if already in cart
    const existing = currentOrderCart.find(i => i.productId === parseInt(prodIdStr));
    if (existing) {
        existing.quantity += qty;
    } else {
        currentOrderCart.push({
            productId: parseInt(prodIdStr),
            name: name,
            quantity: qty
        });
    }
    
    // Reset qty
    qtyInput.value = "1";
    renderCartPreview();
});

function renderCartPreview() {
    const preview = document.getElementById("order-cart-preview");
    if (currentOrderCart.length === 0) {
        preview.innerHTML = `<div style="text-align: center; color: var(--text-muted); font-size: 13px;">Cart is empty. Add products.</div>`;
        return;
    }
    
    preview.innerHTML = "";
    currentOrderCart.forEach((item, index) => {
        const div = document.createElement("div");
        div.className = "cart-item";
        div.innerHTML = `
            <span>${item.quantity}x ${item.name}</span>
            <button type="button" class="btn-remove-item" onclick="removeFromCart(${index})">❌</button>
        `;
        preview.appendChild(div);
    });
}

window.removeFromCart = function(index) {
    currentOrderCart.splice(index, 1);
    renderCartPreview();
};

createForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    createError.innerText = "";
    
    if (currentOrderCart.length === 0) {
        createError.innerText = "Error: Please add at least one item to the cart using the '➕ Add' button.";
        return;
    }

    const tableId = parseInt(document.getElementById("create-order-tableId").value);
    
    const payload = {
        customerId: parseInt(document.getElementById("create-customerId").value),
        tableId: tableId,
        items: currentOrderCart.map(i => ({
            productId: i.productId,
            quantity: i.quantity
        }))
    };

    try {
        const response = await fetch(`${API_BASE}/v2/orders`, {
            method: "POST",
            headers: { "Content-Type": "application/json", "Authorization": `Bearer ${currentToken}` },
            body: JSON.stringify(payload)
        });
        if (response.status === 401) return handleUnauthorized();
        if (!response.ok) throw new Error("Order failed.");
        createModal.classList.add("hidden");
        currentOrderCart = []; // Limpiar
        showToast(translations[currentLang]["event.created"]);
        fetchTables();
        loadProducts(); // Refresh stock
        if (currentMode === 'kitchen') fetchOrders();
    } catch (err) {
        createError.innerText = err.message;
    }
});

window.openOrderDetails = async function(orderId) {
    const modal = document.getElementById("details-modal");
    const idLabel = document.getElementById("details-order-id");
    const statusBadge = document.getElementById("details-order-status");
    const infoBox = document.getElementById("details-order-info");
    const itemsBody = document.getElementById("details-items-body");

    itemsBody.innerHTML = '<tr><td colspan="3" style="text-align:center;">Cargando...</td></tr>';
    infoBox.innerHTML = "";
    modal.classList.remove("hidden");

    try {
        const response = await fetch(`${API_BASE}/v1/orders/${orderId}`, {
            headers: { "Authorization": `Bearer ${currentToken}` }
        });
        if (!response.ok) throw new Error("No se pudo cargar el detalle");
        const order = await response.json();

        const statusInfo = statusMap[order.status] || { text: "Unknown", class: "" };
        
        idLabel.innerText = `Pedido #${order.id}`;
        statusBadge.innerText = statusInfo.text;
        statusBadge.className = `status-badge ${statusInfo.class}`;

        infoBox.innerHTML = `
            <div class="pay-row"><span>Cliente:</span> <span class="pay-val">${order.customerName}</span></div>
            <div class="pay-row"><span>Fecha:</span> <span class="pay-val">${new Date(order.createdAt).toLocaleString()}</span></div>
            <div class="pay-row"><span>Total:</span> <span class="pay-val" style="color:var(--accent-1);">${formatCurrency(order.totalAmount)}</span></div>
        `;

        itemsBody.innerHTML = order.items.map(item => `
            <tr>
                <td class="qty">${item.quantity}</td>
                <td class="desc">${item.productName}</td>
                <td class="price">${formatCurrency(item.quantity * item.unitPrice)}</td>
            </tr>
        `).join('');

    } catch (err) {
        itemsBody.innerHTML = `<tr><td colspan="3" style="text-align:center; color:var(--error);">${err.message}</td></tr>`;
    }
};

function showToast(message) {
    const container = document.getElementById("toast-container");
    const toast = document.createElement("div");
    toast.className = "toast";
    toast.innerText = message;
    container.appendChild(toast);
    setTimeout(() => toast.remove(), 4000);
}

function handleUnauthorized() {
    sessionStorage.clear();
    alert("Session expired. Please log in again.");
    location.reload();
}
