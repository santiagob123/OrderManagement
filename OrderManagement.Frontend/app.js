const API_BASE = "http://localhost:5073/api";
let currentToken = null;
let currentRole = null;

// i18n Dictionary
const translations = {
    en: {
        "login.title": "Secure Gateway",
        "login.subtitle": "Authenticating into OrderManagement",
        "login.username": "Username",
        "login.role": "Role (Permission scope)",
        "login.role.user": "Standard User (Read-Only)",
        "login.role.admin": "Administrator (Create allowed)",
        "login.btn": "Generate JWT Token",
        "dash.title": "Orders Dashboard",
        "dash.logged": "Logged as",
        "dash.logout": "Log Out",
        "dash.recent": "Recent Orders (V1)",
        "dash.new": "➕ New Order (Admin)",
        "modal.title": "Create New Order",
        "modal.cust": "Customer ID (Int)",
        "modal.prod": "Product Name",
        "modal.qty": "Quantity",
        "modal.price": "Unit Price ($)",
        "modal.cancel": "Cancel",
        "modal.submit": "Submit to API",
        "msg.loading": "Fetching data securely...",
        "msg.empty": "No orders found in database.",
        "msg.auth": "Authenticating..."
    },
    es: {
        "login.title": "Acceso Seguro",
        "login.subtitle": "Autenticándose en OrderManagement",
        "login.username": "Nombre de Usuario",
        "login.role": "Rol (Nivel de Permisos)",
        "login.role.user": "Usuario Estándar (Solo lectura)",
        "login.role.admin": "Administrador (Permite creación)",
        "login.btn": "Generar Token JWT",
        "dash.title": "Panel de Órdenes",
        "dash.logged": "Conectado como",
        "dash.logout": "Cerrar Sesión",
        "dash.recent": "Órdenes Recientes (V1)",
        "dash.new": "➕ Nueva Orden (Admin)",
        "modal.title": "Crear Nueva Orden",
        "modal.cust": "ID de Cliente (Int)",
        "modal.prod": "Nombre del Producto",
        "modal.qty": "Cantidad",
        "modal.price": "Precio Unitario ($)",
        "modal.cancel": "Cancelar",
        "modal.submit": "Enviar a la API",
        "msg.loading": "Obteniendo datos de forma segura...",
        "msg.empty": "No se encontraron órdenes.",
        "msg.auth": "Autenticando..."
    }
};

let currentLang = 'en';

// DOM Elements
const loginPanel = document.getElementById("login-panel");
const dashboardPanel = document.getElementById("dashboard-panel");
const loginForm = document.getElementById("login-form");
const logoutBtn = document.getElementById("logout-btn");
const loginError = document.getElementById("login-error");
const userBadgeSpan = document.querySelector("#user-badge span");

const ordersList = document.getElementById("orders-list");
const btnShowCreate = document.getElementById("btn-show-create");
const createModal = document.getElementById("create-modal");
const btnCancelCreate = document.getElementById("btn-cancel-create");
const createForm = document.getElementById("create-form");
const createError = document.getElementById("create-error");

// Language Logic
function setLanguage(lang) {
    currentLang = lang;
    document.querySelectorAll('[data-i18n]').forEach(el => {
        const key = el.getAttribute('data-i18n');
        if (translations[lang][key]) {
            el.innerText = translations[lang][key];
        }
    });
    
    document.getElementById('btn-en').classList.toggle('active', lang === 'en');
    document.getElementById('btn-es').classList.toggle('active', lang === 'es');
}

document.getElementById('btn-en').addEventListener('click', () => setLanguage('en'));
document.getElementById('btn-es').addEventListener('click', () => setLanguage('es'));

// 1. Initial State Check
document.addEventListener("DOMContentLoaded", () => {
    setLanguage('en');
    const savedToken = sessionStorage.getItem("jwt");
    const savedRole = sessionStorage.getItem("role");
    const savedName = sessionStorage.getItem("name");

    if (savedToken) {
        setAuthState(savedToken, savedRole, savedName);
    }
});

// 2. Login Logic
loginForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    loginError.innerText = "";
    
    const username = document.getElementById("username").value;
    const role = document.getElementById("role").value;

    try {
        const btn = loginForm.querySelector("button");
        const ogText = btn.innerText;
        btn.innerText = translations[currentLang]["msg.auth"];

        // Calling public mock endpoint
        const response = await fetch(`${API_BASE}/auth/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ username, role })
        });

        if (!response.ok) throw new Error("Connection failed or endpoint missing.");

        const data = await response.json();
        
        sessionStorage.setItem("jwt", data.token);
        sessionStorage.setItem("role", role);
        sessionStorage.setItem("name", username);
        
        setAuthState(data.token, role, username);

    } catch (err) {
        loginError.innerText = err.message || "Failed to contact API. Is it running on port 5073?";
    } finally {
        loginForm.querySelector("button").innerText = translations[currentLang]["login.btn"];
    }
});

// 3. Navigate to Dashboard
function setAuthState(token, role, name) {
    currentToken = token;
    currentRole = role;

    loginPanel.classList.add("hidden");
    dashboardPanel.classList.remove("hidden");
    
    document.querySelector(".u-name").innerText = `${name} (${role})`;
    
    // Only admins can see the create button
    if(role === 'Admin') {
        btnShowCreate.classList.remove("hidden");
    } else {
        btnShowCreate.classList.add("hidden");
    }

    fetchOrders();
}

// 4. Logout Logic
logoutBtn.addEventListener("click", () => {
    sessionStorage.clear();
    currentToken = null;
    currentRole = null;
    
    dashboardPanel.classList.add("hidden");
    loginPanel.classList.remove("hidden");
});

// 5. Fetch Orders Logic (Uses the Bearer Token)
async function fetchOrders() {
    ordersList.innerHTML = `<div class="loading">${translations[currentLang]["msg.loading"]}</div>`;

    try {
        const response = await fetch(`${API_BASE}/v1/orders`, {
            headers: {
                "Authorization": `Bearer ${currentToken}`
            }
        });

        if (response.status === 401) {
            logoutBtn.click();
            alert("Token expired or unauthorized. Please login again.");
            return;
        }

        const resData = await response.json();
        const orders = resData.data; 

        if (!orders || orders.length === 0) {
            ordersList.innerHTML = `<div class="loading">${translations[currentLang]["msg.empty"]}</div>`;
            return;
        }

        renderOrders(orders);

    } catch (err) {
        ordersList.innerHTML = `<div class="error-msg">Failed to load orders. Check API connection.</div>`;
    }
}

function renderOrders(orders) {
    ordersList.innerHTML = "";
    
    orders.forEach(order => {
        const date = new Date(order.createdAt).toLocaleDateString();
        
        const card = document.createElement("div");
        card.className = "order-card";
        card.innerHTML = `
            <div>
                <div class="o-id">Order #${order.id}</div>
                <div class="o-date">Customer: ${order.customer?.email || order.customerId} • ${date}</div>
            </div>
            <div class="o-amount">$${order.totalAmount.toFixed(2)}</div>
        `;
        ordersList.appendChild(card);
    });
}

// 6. Create Order Modal Toggles
btnShowCreate.addEventListener("click", () => createModal.classList.remove("hidden"));
btnCancelCreate.addEventListener("click", () => {
    createModal.classList.add("hidden");
    createError.innerText = "";
});

// 7. Create Order Submission Logic
createForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    createError.innerText = "";

    const customerId = parseInt(document.getElementById("create-customerId").value);
    const product = document.getElementById("create-product").value;
    const quantity = parseInt(document.getElementById("create-quantity").value);
    const price = parseFloat(document.getElementById("create-price").value);

    const payload = {
        customerId,
        items: [{ productName: product, quantity, unitPrice: price }]
    };

    try {
        const btn = createForm.querySelector(".btn-primary");
        btn.innerText = "Processing...";

        const response = await fetch(`${API_BASE}/v1/orders`, {
            method: "POST",
            headers: {
                "Content-Type": "application/json",
                "Authorization": `Bearer ${currentToken}`
            },
            body: JSON.stringify(payload)
        });

        if (response.status === 403) {
            throw new Error("Forbidden. Admin role required to create orders.");
        }
        
        if (!response.ok) {
            const errDetails = await response.text();
            throw new Error(`API Error: ${response.status} - ${errDetails}`);
        }

        // Success
        createModal.classList.add("hidden");
        fetchOrders(); // Refresh the list
        
        // Reset form randomly a bit for UX
        document.getElementById("create-product").value = "Random Widget " + Math.floor(Math.random()*100);

    } catch (err) {
        createError.innerText = err.message;
    } finally {
         createForm.querySelector(".btn-primary").innerText = "Submit to API";
    }
});
