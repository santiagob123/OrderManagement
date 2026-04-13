const API_BASE = "http://localhost:5073/api";
let currentToken = null;
let currentRole = null;
let currentMode = 'waiter'; // 'waiter' or 'kitchen'
let connection = null;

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
});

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

// 2. SignalR Setup
async function initSignalR() {
    if (connection) return;

    connection = new signalR.HubConnectionBuilder()
        .withUrl("http://localhost:5073/orderHub")
        .withAutomaticReconnect()
        .build();

    connection.on("ReceiveOrderNotification", (msg) => {
        showToast(msg);
        if (currentMode === 'kitchen') fetchOrders();
        fetchTables(); // Para actualizar ocupación
    });

    connection.on("TableStatusChanged", (num, status) => {
        console.log(`Table ${num} is now ${status}`);
        fetchTables();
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
    const role = document.getElementById("role").value;

    try {
        const response = await fetch(`${API_BASE}/auth/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ username, role })
        });
        if (!response.ok) throw new Error("Credenciales inválidas.");
        const data = await response.json();
        
        sessionStorage.setItem("jwt", data.token);
        sessionStorage.setItem("role", role);
        sessionStorage.setItem("name", username);
        setAuthState(data.token, role, username);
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

function switchView(mode) {
    currentMode = mode;
    btnModeWaiter.classList.toggle("active", mode === 'waiter');
    btnModeKitchen.classList.toggle("active", mode === 'kitchen');
    
    if (mode === 'waiter') {
        floorPlanSection.classList.remove("hidden");
        kitchenSection.classList.add("hidden");
        fetchTables();
    } else {
        floorPlanSection.classList.add("hidden");
        kitchenSection.classList.remove("hidden");
        fetchOrders();
    }
}

// 5. Tables Logic
async function fetchTables() {
    try {
        const response = await fetch(`${API_BASE}/v1/tables`, { // Necesitaremos crear este endpoint o simular
            headers: { "Authorization": `Bearer ${currentToken}` }
        });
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
        const item = document.createElement("div");
        item.className = `table-item ${t.status === 1 ? 'occupied' : ''}`;
        item.innerHTML = `
            <div class="t-num">${t.number}</div>
            <div class="t-name">${t.name}</div>
            <div class="t-status">${t.status === 1 ? translations[currentLang]["payment.table"] + ' 🔴' : 'Free 🟢'}</div>
            ${t.status === 1 ? `<button class="btn-mini-pay" onclick="preparePayment(${t.id}, ${t.number})">${currentLang === 'es' ? 'COBRAR' : 'PAY'}</button>` : ''}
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
        const resData = await response.json();
        const orders = resData.data || [];
        // Encontrar la última orden activa (no pagada) de la mesa
        const order = orders.find(o => o.tableId === tableId && o.status !== 5); // 5 = Paid (estimado)
        
        if (order) {
            paymentOrderId.innerText = order.id;
            document.getElementById("payment-order-id-input").value = order.id;
            paymentTableId.innerText = tableNum;
            paymentAmount.innerText = `$${order.totalAmount.toFixed(2)}`;
            paymentModal.classList.remove("hidden");
        } else {
            showToast("No active order found for this table.");
        }
    } catch (err) {
        showToast("Error fetching order details.");
    }
}

btnCancelPayment.onclick = () => paymentModal.classList.add("hidden");

paymentForm.onsubmit = async (e) => {
    e.preventDefault();
    const orderId = document.getElementById("payment-order-id-input").value;
    const method = document.getElementById("payment-method").value;
    
    try {
        const response = await fetch(`${API_BASE}/v1/orders/${orderId}/pay`, {
            method: "POST",
            headers: { 
                "Content-Type": "application/json", 
                "Authorization": `Bearer ${currentToken}` 
            },
            body: JSON.stringify({ paymentMethod: method })
        });
        
        if (response.ok) {
            paymentModal.classList.add("hidden");
            showToast(translations[currentLang]["payment.success"]);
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

function openOrderModal(table) {
    if (currentRole !== 'Admin') {
        showToast("Access Denied: Only waiters/admins can place orders.");
        return;
    }
    modalTableInfo.innerText = `${translations[currentLang]["dash.floor"]}: Mesa ${table.number} - ${table.name}`;
    document.getElementById("create-order-tableId").value = table.id;
    createModal.classList.remove("hidden");
}

btnCancelCreate.addEventListener("click", () => createModal.classList.add("hidden"));

// 6. Orders
async function fetchOrders() {
    ordersList.innerHTML = `<div class="loading">${translations[currentLang]["msg.loading"]}</div>`;
    try {
        const response = await fetch(`${API_BASE}/v1/orders`, {
            headers: { "Authorization": `Bearer ${currentToken}` }
        });
        const resData = await response.json();
        const orders = resData.data || [];
        renderOrders(orders);
        updateStats(orders);
    } catch (err) {
        ordersList.innerHTML = `<div class="error-msg">Error sync.</div>`;
    }
}

const statusMap = {
    0: { text: "Pending", class: "status-pending" },
    1: { text: "Created", class: "status-created" },
    4: { text: "Awaiting Approval", class: "status-awaitingapproval" }
};

function renderOrders(orders) {
    ordersList.innerHTML = "";
    orders.reverse().forEach(order => {
        const statusInfo = statusMap[order.status] || { text: "Unknown", class: "" };
        const card = document.createElement("div");
        card.className = "order-card";
        card.innerHTML = `
            <div style="flex: 1">
                <div class="o-id">Order #${order.id} ${order.tableId ? `(Mesa ${order.tableId})` : ''} 
                    <span class="status-badge ${statusInfo.class}">${statusInfo.text}</span>
                </div>
                <div class="o-date">${new Date(order.createdAt).toLocaleTimeString()}</div>
            </div>
            <div class="o-amount">$${order.totalAmount.toFixed(2)}</div>
        `;
        ordersList.appendChild(card);
    });
}

function updateStats(orders) {
    const revenue = orders.reduce((acc, curr) => acc + curr.totalAmount, 0);
    document.getElementById("stat-count").innerText = orders.length;
    document.getElementById("stat-revenue").innerText = `$${revenue.toLocaleString()}`;
}

// 7. Submit Order
createForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    const tableId = parseInt(document.getElementById("create-order-tableId").value);
    const payload = {
        customerId: parseInt(document.getElementById("create-customerId").value),
        tableId: tableId,
        items: [{
            productName: document.getElementById("create-product").value,
            quantity: parseInt(document.getElementById("create-quantity").value),
            unitPrice: parseFloat(document.getElementById("create-price").value)
        }]
    };

    try {
        const response = await fetch(`${API_BASE}/v1/orders`, {
            method: "POST",
            headers: { "Content-Type": "application/json", "Authorization": `Bearer ${currentToken}` },
            body: JSON.stringify(payload)
        });
        if (!response.ok) throw new Error("Order failed.");
        createModal.classList.add("hidden");
        showToast(translations[currentLang]["event.created"]);
        fetchTables();
        if (currentMode === 'kitchen') fetchOrders();
    } catch (err) {
        createError.innerText = err.message;
    }
});

function showToast(message) {
    const container = document.getElementById("toast-container");
    const toast = document.createElement("div");
    toast.className = "toast";
    toast.innerText = message;
    container.appendChild(toast);
    setTimeout(() => toast.remove(), 4000);
}
