const API_BASE = "http://localhost:5073/api";
let currentToken = null;
let currentRole = null;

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

// 1. Initial State Check (Do we have a token in sesion cache?)
document.addEventListener("DOMContentLoaded", () => {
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
        btn.innerText = "Authenticating...";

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
        loginForm.querySelector("button").innerText = "Generate JWT Token";
    }
});

// 3. Navigate to Dashboard
function setAuthState(token, role, name) {
    currentToken = token;
    currentRole = role;

    loginPanel.classList.add("hidden");
    dashboardPanel.classList.remove("hidden");
    
    userBadgeSpan.innerText = `${name} (${role})`;
    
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
    ordersList.innerHTML = `<div class="loading">Fetching data securely...</div>`;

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
        // V1 controller wraps data inside { version: "1.0", data: [...] }
        const orders = resData.data; 

        if (!orders || orders.length === 0) {
            ordersList.innerHTML = `<div class="loading">No orders found in database.</div>`;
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
