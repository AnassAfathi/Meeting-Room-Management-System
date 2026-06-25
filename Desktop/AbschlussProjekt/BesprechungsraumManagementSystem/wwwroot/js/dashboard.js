let rooms = [];
let reservations = [];
let allReservations = [];

function getToken() {
    return localStorage.getItem("token");
}
function isAdmin() {
    const token = getToken();

    if (!token) {
        return false;
    }

    const payload = JSON.parse(atob(token.split(".")[1]));

    return payload.role === "Admin" ||
        payload["http://schemas.microsoft.com/ws/2008/06/identity/claims/role"] === "Admin";
}

function roomIcon() {
    return `<svg width="20" height="20" fill="none" stroke="currentColor" stroke-width="1.8" viewBox="0 0 24 24">
        <rect x="3" y="3" width="18" height="18" rx="2" />
        <path d="M9 3v18M3 9h6M3 15h6" />
    </svg>`;
}

function calIcon() {
    return `<svg width="15" height="15" fill="none" stroke="currentColor" stroke-width="2" viewBox="0 0 24 24">
        <rect x="3" y="4" width="18" height="18" rx="2" />
        <path d="M16 2v4M8 2v4M3 10h18" />
    </svg>`;
}

function peopleIcon() {
    return `<svg width="13" height="13" fill="none" stroke="currentColor" stroke-width="1.8" viewBox="0 0 24 24">
        <path d="M17 21v-2a4 4 0 0 0-4-4H5a4 4 0 0 0-4 4v2" />
        <circle cx="9" cy="7" r="4" />
        <path d="M23 21v-2a4 4 0 0 0-3-3.87M16 3.13a4 4 0 0 1 0 7.75" />
    </svg>`;
}

function buildCard(room, isReservation = false) {
    return `
    <div class="card">
        <div class="card-header">
            <div class="room-icon">${roomIcon()}</div>
            <div class="room-info">
                <h3>${room.name}</h3>
                <div class="capacity">${peopleIcon()} Capacity: ${room.capacity} people</div>
            </div>
        </div>

        <p class="description">${room.desc ?? ""}</p>

        <div class="tags">
            ${(room.tags ?? []).map(t => `<span class="tag">${t}</span>`).join("")}
        </div>

        ${isReservation
            ? `<button class="btn-reserve" style="background:#dc2626" onclick="cancelReservation(${room.id})">
                  ${calIcon()} Cancel Reservation
                </button>`
            : `<button class="btn-reserve" onclick="reserve(${room.id})">
               ${calIcon()} Reserve Room
                </button>`
        }
    </div>`;
}

function renderRooms(list) {
    document.getElementById("rooms-grid").innerHTML =
        list.map(room => buildCard(room)).join("");
}

function renderReservations() {
    const grid = document.getElementById("reservations-grid");
    const empty = document.getElementById("empty-reservations");

    if (!grid) return;

    if (reservations.length === 0) {
        grid.innerHTML = "";
        empty.style.display = "block";
    } else {
        empty.style.display = "none";
        grid.innerHTML = reservations
            .map(r => buildReservationCard(r, true))
            .join("");
    }

    document.getElementById("res-count").textContent = reservations.length;
    document.getElementById("active-count").textContent =
        reservations.length + " Active Reservation" + (reservations.length !== 1 ? "s" : "");
}

function switchTab(tab, el) {
    document.querySelectorAll(".tab").forEach(t => t.classList.remove("active"));
    el.classList.add("active");

    const tabRooms = document.getElementById("tab-rooms");
    const tabRes = document.getElementById("tab-reservations");
    const tabAllRes =document.getElementById("tab-allReservations");

    tabRooms.style.display = "none";
    tabRes.style.display = "none";
    tabAllRes.style.display = "none";

    if (tab === "rooms") {
        tabRooms.style.display = "";
    }
    else if (tab === "reservations") {
        tabRes.style.display = "block";
        renderReservations();
    }
    else if (tab === "allReservations") {
        tabAllRes.style.display = "block";
        renderAllReservations();
    }
}

async function loadRooms() {
    const token = getToken();

    if (!token) {
        window.location.href = "/Login";
        return;
    }

    const response = await fetch("/api/Rooms", {
        headers: {
            "Authorization": "Bearer " + token
        }
    });

    if (!response.ok) {
        alert("Rooms could not be loaded.");
        return;
    }

    const data = await response.json();

    rooms = data.items.map(room => ({
        id: room.id,
        name: room.name,
        capacity: room.capacity,
        desc: room.description ?? "",
        location: room.location,
        type: room.type,
        tags: [room.type, room.location, room.roomCode]
    }));

    renderRooms(rooms);
}

async function loadReservations() {
    const token = getToken();

    if (!token) {
        window.location.href = "/Login";
        return;
    }

    const response = await fetch("/api/Reservations/my", {
        headers: {
            "Authorization": "Bearer " + token
        }
    });

    if (!response.ok) {
        reservations = [];
        renderReservations();
        return;
    }

    const data = await response.json();

    reservations = data.map(reservation => {
        const start = new Date(reservation.startTime);
        const end = new Date(reservation.endTime);

        return {
            id: reservation.id,
            roomId: reservation.roomId,
            name: reservation.room?.name ?? "Room " + reservation.roomId,
            employeeName: "Me",
            date: formatDate(reservation.startTime),
            time: formatTime(reservation.startTime) + " - " + formatTime(reservation.endTime),
            purpose: reservation.purpose ?? "",

            rawDate: reservation.startTime.substring(0, 10),
            rawStartTime: reservation.startTime.substring(11, 16),
            rawEndTime: reservation.endTime.substring(11, 16)
        };
    });

    renderReservations();
}

function formatDate(value) {
    return new Date(value).toLocaleDateString([], {
        timeZone: "UTC"
    });
}

function formatTime(value) {
    return new Date(value).toLocaleTimeString([], {
        hour: "2-digit",
        minute: "2-digit",
        timeZone: "UTC"
    });
}

function filterRooms() {
    const q = document.getElementById("search-input").value.toLowerCase();

    const filtered = rooms.filter(r =>
        r.name.toLowerCase().includes(q) ||
        r.desc.toLowerCase().includes(q) ||
        r.location.toLowerCase().includes(q) ||
        r.type.toLowerCase().includes(q)
    );

    renderRooms(filtered);
}

async function reserve(id) {
    const room = rooms.find(r => r.id === id);

    document.getElementById("reservationId").value = "";
    document.getElementById("selectedRoomId").value = id;
    document.getElementById("modalTitle").innerText = "Reserve " + room.name;
    document.getElementById("saveReservationBtn").innerText = "Confirm Reservation";

    document.getElementById("reservationDate").value = "";
    document.getElementById("startTime").value = "";
    document.getElementById("endTime").value = "";
    document.getElementById("purpose").value = "";

    const modal = document.getElementById("reservationModal");
    modal.style.display = "";
    modal.classList.add("open");
    document.body.style.overflow = "hidden";
}
function closeReservationModal() {
    const modal = document.getElementById("reservationModal");
    modal.classList.remove("open");
    document.body.style.overflow = "";
}

async function cancelReservation(id) {
    const token = getToken();

    const response = await fetch(`/api/Reservations/${id}`, {
        method: "DELETE",
        headers: {
            "Authorization": "Bearer " + token
        }
    });

    if (response.ok) {
        await loadReservations();
    } else {
        alert("Reservation could not be cancelled.");
    }
}
async function saveReservation() {
    const token = getToken();

    const reservationId = document.getElementById("reservationId").value;
    const roomId = parseInt(document.getElementById("selectedRoomId").value);
    const date = document.getElementById("reservationDate").value;
    const start = document.getElementById("startTime").value;
    const end = document.getElementById("endTime").value;
    const purpose = document.getElementById("purpose").value;

    if (!date || !start || !end || !purpose) {
        alert("Please fill all fields.");
        return;
    }

    const body = {
        roomId: roomId,
        purpose: purpose,
        startTime: date + "T" + start + ":00Z",
        endTime: date + "T" + end + ":00Z"
    };

    const url = reservationId
        ? `/api/Reservations/${reservationId}`
        : "/api/Reservations";

    const method = reservationId ? "PUT" : "POST";

    const response = await fetch(url, {
        method: method,
        headers: {
            "Content-Type": "application/json",
            "Authorization": "Bearer " + token
        },
        body: JSON.stringify(body)
    });

    if (response.ok) {
        closeReservationModal();
        await loadReservations();
        switchTab("reservations", document.querySelectorAll(".tab")[1]);
    } else {
        const error = await response.json().catch(() => null);
        alert(error?.message || "Reservation could not be saved.");
    }
}

document.querySelectorAll(".admin-only").forEach(element => {
    element.style.display = isAdmin() ? "" : "none";
});
document.addEventListener("DOMContentLoaded", async function () {
    document.querySelectorAll(".admin-only").forEach(element => {
        element.style.display = isAdmin() ? "" : "none";
    });

    document.getElementById("tab-rooms").style.display = "";
    document.getElementById("tab-reservations").style.display = "none";
    // Cache le modal au démarrage
    const modal = document.getElementById("reservationModal");
    modal.removeAttribute("style");   
    modal.classList.remove("open");

    // Ferme si on clique sur le fond sombre
    modal.addEventListener("click", function (e) {
        if (e.target === modal) closeReservationModal();
    });

    await loadRooms();
    await loadReservations();

    if (isAdmin()) {
        await loadAllReservations();
    }
});
function editReservation(id) {
    const reservation = reservations.find(r => r.id === id);

    if (!reservation) {
        alert("Reservation not found.");
        return;
    }

    document.getElementById("reservationId").value = reservation.id;
    document.getElementById("selectedRoomId").value = reservation.roomId;

    document.getElementById("modalTitle").innerText = "Update Reservation";
    document.getElementById("saveReservationBtn").innerText = "Update Reservation";

    document.getElementById("reservationDate").value = reservation.rawDate;
    document.getElementById("startTime").value = reservation.rawStartTime;
    document.getElementById("endTime").value = reservation.rawEndTime;
    document.getElementById("purpose").value = reservation.purpose;

    document.getElementById("reservationModal").classList.add("open");
    document.body.style.overflow = "hidden";
}
async function loadAllReservations() {
    if (!isAdmin())
        return;

    const response = await fetch("/api/Reservations", {
        headers: {
            "Authorization": "Bearer " + getToken()
        }
    });

    if (!response.ok)
        return;

    const data = await response.json();

    allReservations = data;

    renderAllReservations();
}

function renderAllReservations() {
    const grid = document.getElementById("all-reservations-grid");

    if (!grid) return;

    grid.innerHTML = allReservations
        .map(r => buildReservationCard(r, false))
        .join("");
}
function buildReservationCard(r, showActions = false) {
    return `
        <div class="reservation-card">
            ${showActions ? `
                <div class="reservation-edit" onclick="editReservation(${r.id})" title="Edit">✏️</div>
                <div class="reservation-delete" onclick="cancelReservation(${r.id})">🗑</div>
            ` : ""}

            <h3>${r.name}</h3>

            <div class="reservation-row">
                <span>👤 ${r.employeeName ?? "Me"}</span>
                <span>📅 ${r.date}</span>
            </div>

            <div class="reservation-row">
                <span>🕒 ${r.time}</span>
            </div>

            <p class="reservation-purpose">"${r.purpose}"</p>
        </div>
    `;
}