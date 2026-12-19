document.querySelectorAll(".print").forEach(button => button.addEventListener("click", () => window.print()));
if (location.pathname === "/work/kitchen") {
  // A failed reconnect reloads the authorized snapshot, including any missed tickets.
  const socket = new WebSocket((location.protocol === "https:" ? "wss://" : "ws://") + location.host + "/operations/live");
  const separator = String.fromCharCode(30);
  socket.onopen = () => socket.send(JSON.stringify({protocol:"json",version:1}) + separator);
  socket.onmessage = event => {
    for (const data of event.data.split(separator).filter(Boolean)) {
      const message = JSON.parse(data);
      if (message.target === "Changed") location.reload();
      if (message.type === 6 && socket.readyState === WebSocket.OPEN) socket.send(JSON.stringify({type:6})+separator);
    }
  };
  socket.onclose = () => setTimeout(() => location.reload(), 15000);
}
const orderForm = document.querySelector("#pos-order");
if (orderForm) {
  function summarize() {
    const rows = [...orderForm.querySelectorAll("[data-item]")].filter(el => Number(el.value) > 0);
    const portions = rows.reduce((sum, el) => sum + Number(el.value), 0);
    const total = rows.reduce((sum, el) => {
      const option = el.closest("label").querySelector("select").selectedOptions[0];
      const net = Number(el.dataset.price) + Number(option.dataset.price || 0);
      const linePrice = Math.round((net * (1 + Number(orderForm.dataset.fee) / 100) + Number.EPSILON) * 100) / 100;
      return sum + Number(el.value) * linePrice;
    }, 0);
    document.querySelector("#pos-summary").textContent = portions
      ? rows.map(el => el.value + " × " + el.dataset.item).join(", ") + " · Total "+orderForm.dataset.currency + total.toFixed(2)
      : "Select menu items";
  }
  orderForm.addEventListener("input", summarize);
}
const navToggle = document.querySelector(".menu-toggle");
if (navToggle) {
  navToggle.addEventListener("click", () => {
    const collapsed = document.querySelector(".shell").classList.toggle("collapsed");
    navToggle.setAttribute("aria-expanded", String(!collapsed));
  });
}
const showPassword = document.querySelector("#show-password");
if (showPassword) showPassword.addEventListener("change", () => {
  document.querySelector("[name=password]").type = showPassword.checked ? "text" : "password";
});

const returningGuest = document.querySelector('select[name="Profile"]');
if (returningGuest) {
  const newGuestName = document.querySelector('input[name="Name"]');
  const updateGuestName = () => {
    newGuestName.required = !returningGuest.value;
    newGuestName.disabled = Boolean(returningGuest.value);
  };
  returningGuest.addEventListener("change", updateGuestName);
  updateGuestName();
}

