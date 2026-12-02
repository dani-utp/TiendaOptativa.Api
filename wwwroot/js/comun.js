/* =====================================================================
   comun.js: funciones compartidas por todas las páginas
   ===================================================================== */

// Misma dirección que la API (la página se sirve desde el mismo proyecto).
// Si abres los HTML desde otro servidor, cambia por: "http://localhost:8000"
const API_BASE = "";

const RUTAS_POR_ROL = {
  administrador: "admin.html",
  almacenista: "almacenista.html",
  ventas: "ventas.html",
};
const ETIQUETA_ROL = { administrador: "Administrador", almacenista: "Almacenista", ventas: "Ventas" };

const $ = (id) => document.getElementById(id);

function normalizarRol(rol) {
  const r = String(rol ?? "").trim().toLowerCase();
  return r === "admin" ? "administrador" : r;
}

/* ---------- Sesión (solo en esta pestaña del navegador) ---------- */
const Sesion = {
  obtener() {
    try { return JSON.parse(sessionStorage.getItem("usuario")); } catch { return null; }
  },
  guardar(u) {
    sessionStorage.setItem("usuario", JSON.stringify({ ...u, rol: normalizarRol(u.rol) }));
  },
  salir() {
    sessionStorage.removeItem("usuario");
    location.href = "index.html";
  },
  // Devuelve el usuario si puede estar en esta página; si no, lo redirige.
  requerir(rolesPermitidos) {
    const u = this.obtener();
    if (!u) { location.replace("index.html"); return null; }
    if (!rolesPermitidos.includes(u.rol)) {
      location.replace(RUTAS_POR_ROL[u.rol] || "index.html");
      return null;
    }
    return u;
  },
};

/* ---------- Llamadas a la API ---------- */
async function api(ruta, { metodo = "GET", cuerpo } = {}) {
  let resp;
  try {
    resp = await fetch(API_BASE + ruta, {
      method: metodo,
      headers: cuerpo ? { "Content-Type": "application/json" } : undefined,
      body: cuerpo ? JSON.stringify(cuerpo) : undefined,
    });
  } catch {
    throw new Error("No se pudo conectar con la API. Revisa que el proyecto esté corriendo.");
  }
  let datos = null;
  try { datos = await resp.json(); } catch { /* respuesta sin cuerpo */ }
  if (!resp.ok) throw new Error((datos && datos.detail) || `Error ${resp.status}`);
  return datos;
}

function enviarMovimiento({ id_producto, tipo_movimiento, cantidad, motivo }) {
  return api("/movimientos", { metodo: "POST", cuerpo: { id_producto, tipo_movimiento, cantidad, motivo } });
}

/* ---------- Utilidades de pantalla ---------- */
function esc(texto) {
  return String(texto ?? "").replace(/[&<>"']/g, (c) =>
    ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
}

const moneda = (n) => Number(n).toLocaleString("es-MX", { style: "currency", currency: "MXN" });

function fechaCorta(iso) {
  if (!iso) return "";
  const d = new Date(iso);
  return isNaN(d) ? esc(iso) : d.toLocaleString("es-MX", { dateStyle: "short", timeStyle: "short" });
}

function coincide(busqueda, ...campos) {
  const q = busqueda.trim().toLowerCase();
  return !q || campos.some((c) => String(c ?? "").toLowerCase().includes(q));
}

function toast(mensaje, tipo = "ok") {
  let area = $("toasts");
  if (!area) {
    area = document.createElement("div");
    area.id = "toasts";
    area.setAttribute("aria-live", "polite");
    document.body.appendChild(area);
  }
  const t = document.createElement("div");
  t.className = "toast" + (tipo === "error" ? " error" : "");
  t.textContent = mensaje;
  area.appendChild(t);
  setTimeout(() => t.remove(), 4500);
}

// Bloquea el botón mientras se procesa y muestra el error si algo falla
async function conBoton(boton, tarea) {
  const texto = boton.textContent;
  boton.disabled = true;
  boton.textContent = "Procesando…";
  try { await tarea(); }
  catch (e) { toast(e.message, "error"); }
  finally { boton.disabled = false; boton.textContent = texto; }
}

function montarCabecera(u) {
  document.body.dataset.rol = u.rol;
  $("nombreUsuario").textContent = u.usuario;
  $("rolUsuario").textContent = ETIQUETA_ROL[u.rol] || u.rol;
  $("btnSalir").addEventListener("click", () => Sesion.salir());
}

function llenarSelect(select, items, campoValor, campoTexto, placeholder) {
  select.innerHTML =
    `<option value="">${esc(placeholder)}</option>` +
    items.map((i) => `<option value="${esc(i[campoValor])}">${esc(i[campoTexto])}</option>`).join("");
}

// Barra de stock: la marca roja indica el mínimo
function medidorStock(stock, minimo) {
  const tope = Math.max(stock, minimo * 2, 1);
  const pct = Math.round((stock / tope) * 100);
  const marca = Math.round((minimo / tope) * 100);
  return `<div class="stock${stock <= minimo ? " bajo" : ""}" title="Mínimo: ${minimo}">
    <b>${stock} ud.</b>
    <div class="medidor" role="img" aria-label="${stock} unidades, mínimo ${minimo}">
      <span style="width:${pct}%"></span><i style="left:${marca}%"></i>
    </div>
  </div>`;
}

function pintarAlertas(contenedor, alertas) {
  if (!alertas.length) {
    contenedor.innerHTML = `<div class="cinta limpia"><div class="cinta-cuerpo">Todos los productos están por encima de su stock mínimo.</div></div>`;
    return;
  }
  contenedor.innerHTML = `<div class="cinta"><div class="cinta-cuerpo">
    <strong>${alertas.length === 1 ? "1 producto con stock bajo" : alertas.length + " productos con stock bajo"}</strong>
    <ul>${alertas.map((a) => `<li><b>${esc(a.nombre)}</b>: quedan ${a.stock_actual}, el mínimo es ${a.stock_minimo}</li>`).join("")}</ul>
  </div></div>`;
}
