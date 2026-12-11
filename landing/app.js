// Shell Farming App - landing. Nada de popups: el banner se autocierra a los 5s o con X.
const $ = (id) => document.getElementById(id);
const autoExecute = false; // bots/IA: solo tesorería, BSC testnet 97, sin autoejecución
// mobile: feedback táctil y llevar el estado a la vista
const buzz = () => { try { if (navigator.vibrate) navigator.vibrate(10); } catch (e) { /* sin vibración */ } };
const showStatus = (id) => { const el = $(id); if (el) el.scrollIntoView({ behavior: "smooth", block: "nearest" }); };

const state = {
  user: "web-user",
  balanceUsd: 0,
  treasuryUsd: 0,
  withdrawals: [],
  holdings: {},
  transfers: [],
  ledger: [],
  adsGranted: 0,
};

const METHODS = ["USDT-TRC20", "USDT-BEP20", "USDT-ERC20", "P2P"];
const ASSETS = ["BTC", "ETH", "USDT", "SHELL"];
const MIN_WITHDRAW = 5, FEE_SHARE = 0.02, MIN_FEE = 0.10;
const AD_NETWORKS = { TikTokAds: [0.020, 0.020, 0.030], MetaAds: [0.025, 0.025, 0.035] };

function hashNote(s) {
  // hash encadenado simple (demo local SHA-256 via crypto.subtle es async; aquí, cadena determinista)
  let h = 2166136261;
  for (let i = 0; i < s.length; i++) { h ^= s.charCodeAt(i); h = Math.imul(h, 16777619); }
  return ("00000000" + (h >>> 0).toString(16)).slice(-8);
}

function ledgerAppend(type, amount, note) {
  const prev = state.ledger.length ? state.ledger[state.ledger.length - 1].hash : "GENESIS";
  const entry = { type, amount, note, prev, hash: hashNote(prev + type + amount + note) };
  state.ledger.push(entry);
  return entry;
}

function renderResumen() {
  $("resumen").querySelector(".body").innerHTML =
    `<p>Saldo: <b>${state.balanceUsd.toFixed(6)} USD</b> (self-custody, sin KYC)</p>
     <p>Tesorería: ${state.treasuryUsd.toFixed(6)} USD</p>
     <p>Retiros: ${state.withdrawals.length} | Holdings: ${Object.keys(state.holdings).length} | Envíos sin costo: ${state.transfers.length}</p>
     <p>Ledger verificable: <b>${verifyChain()}</b></p>`;
}

function verifyChain() {
  for (let i = 0; i < state.ledger.length; i++) {
    const e = state.ledger[i];
    const prev = i === 0 ? "GENESIS" : state.ledger[i - 1].hash;
    if (e.prev !== prev || e.hash !== hashNote(prev + e.type + e.amount + e.note)) return "ROTO";
  }
  return "OK (" + state.ledger.length + " entradas)";
}

function renderAds() {
  const rows = Object.entries(AD_NETWORKS)
    .map(([n, v]) => `<tr><td>${n}</td><td>${v[0].toFixed(3)}</td><td>${v[1].toFixed(3)}</td><td>${v[2].toFixed(3)}</td></tr>`)
    .join("");
  $("ads").querySelector(".body").innerHTML =
    `<p>Ads solo si la red lo permite. 100% del ingreso es tuyo.</p>
     <table><tr><th>Red</th><th>Low</th><th>Medium</th><th>High</th></tr>${rows}</table>
     <button id="btnAdDemo">Ver ad demo (Meta, medium)</button>
     <p class="status" id="adStatus">Ads otorgados: ${state.adsGranted}</p>`;
  $("btnAdDemo").onclick = () => {
    const usd = AD_NETWORKS.MetaAds[1];
    state.balanceUsd += usd;
    state.adsGranted++;
    ledgerAppend("ad", usd, "MetaAds medium -> 100% usuario");
    $("adStatus").textContent = `+${usd.toFixed(3)} USD (100% tuyo). Ads otorgados: ${state.adsGranted}`;
    renderResumen();
  };
}

function renderFirma() {
  $("firma").querySelector(".body").innerHTML =
    `<p>Declaración gente seria v1.0: escribí <b>SERIO</b> para adherir.</p>
     <input id="firmaInput" type="text" placeholder="SERIO">
     <button id="btnFirma">Declarar</button>
     <p class="status" id="firmaStatus"></p>`;
  $("btnFirma").onclick = () => {
    $("firmaStatus").textContent = $("firmaInput").value.trim() === "SERIO"
      ? "Declaración gente seria v1.0 OK" : "Falta escribir SERIO";
  };
}

function renderUsdt() {
  $("usdt").querySelector(".body").innerHTML =
    `<p><b>USDT (Tether)</b> es una stablecoin 1:1 con el dólar: por diseño vale ~1.00 USD y su precio oscila apenas alrededor (0.999-1.001). No es una inversión que se multiplica: es <i>dinero estable</i> para mover valor.</p>
     <p>Redes: TRC20 (Tron, fee casi cero), BEP20 (BSC), ERC20 (Ethereum, fee más alto).</p>
     <p>El riesgo de que el emisor falle es bajo pero no cero; por eso el negocio no depende de USDT: tus ganancias son 100% tuyas, el retiro es privado sin KYC y todo queda asentado en un ledger verificable. Llueva o truene, el modelo sigue en pie.</p>`;
}

function renderArbBar() {
  $("arbbar").querySelector(".body").innerHTML =
    `<p>Arb Bar: oportunidades entre par SHELL/USDT y SHELL/BTC (solo tesorería, autoExecute = ${autoExecute}).</p><ul><li>SHELL/USDT ↔ SHELL/BTC: spread demo</li><li>Señal cada 5 min, sin ejecución automática</li></ul>`;
}

function renderChart() {
  const pts = Array.from({ length: 12 }, (_, i) => 100 + Math.sin(i / 2) * 3 + (i % 3));
  const velas = pts.map((c, i) => (c >= (i === 0 ? c : pts[i - 1]) ? "🟢" : "🔴") + c.toFixed(2));
  const chg = pts[0] > 0 ? (pts[pts.length - 1] - pts[0]) / pts[0] : 0;
  const fear = Math.max(0, Math.min(100, Math.round(50 + chg * 1000)));
  const zona = fear <= 25 ? "miedo extremo (rojo): zona de COMPRA (solo tesorería)" : fear >= 75 ? "codicia extrema (verde): zona de VENTA" : "neutral";
  $("chart").querySelector(".body").innerHTML =
    `<p>Velas SHELL/USDT (12 períodos, 🟢 verde / 🔴 rojo):</p>
     <p style="font-family:monospace">${velas.join(" ")}</p>
     <p>Medidor de miedo: <b>${fear}/100</b> — ${zona}</p>
     <p>Regla del bot: si hay rojo y el precio cerca del soporte, señal de compra; vender después hacia la resistencia. Siempre con confirmación manual (autoExecute = ${autoExecute}, solo tesorería, BSC testnet 97).</p>`;
}

function renderMotor() {
  $("motor").querySelector(".body").innerHTML =
    `<p>Motor de automatización por agencia (solo fondos de tesorería):</p><ul>
     <li>Micro: tope 10 unidades / 10% por corrida</li>
     <li>Pyme: tope 100 unidades / 20% por corrida</li>
     <li>Enterprise: tope 500 unidades / 20% por corrida</li></ul>`;
}

function renderAi() {
  $("ai").querySelector(".body").innerHTML =
    `<p>IA de trading (la grulla): skills de tendencia, rango, momentum, reversión y gestión de riesgo. Opera SOLO con tesorería en BSC testnet 97, <code>autoExecute = ${autoExecute}</code>, tope 20% de tesorería por corrida.</p>`;
}

function renderToken() {
  $("token").querySelector(".body").innerHTML =
    `<p><b>SHELL</b>: ERC20, supply fijo <b>1,000,000</b>, referencia 0.50 USD. Se compra solo con ganancias propias.</p>
     <p>VIP: Bronze ≥100, Silver ≥500, Gold ≥2000, VIP ≥10000 SHELL. Deals VIP requieren Silver+ y los paga la tesorería.</p>`;
}

function renderPools() {
  const pools = ["ads-pool", "compute-pool", "ai-trading-pool", "arb-bar", "stake-pool", "referral-pool", "challenge-pool", "hub-pool"];
  $("pools").querySelector(".body").innerHTML = `<ul>${pools.map(p => `<li>${p}</li>`).join("")}</ul>`;
}

function renderDesafios() {
  $("desafios").querySelector(".body").innerHTML =
    `<p>Desafío semanal: 7 días de ads consistentes. Recompensa: puntos (10 por cada USD ganado), 100% tuyo.</p>`;
}

function renderHub() {
  $("hub").querySelector(".body").innerHTML =
    `<p>Entradas del ecosistema: ads, compute, ai-trading-pool, arb-bar, stake, referidos, desafíos, <b>withdraw-nokyc</b>, <b>send-free</b>, <b>hold-crypto</b>, usdt. <a href="hub.html">Abrir Hub</a></p>`;
}

function renderLedger() {
  $("ledger").querySelector(".body").innerHTML =
    `<p>Hash-chain (demo local): <b>${verifyChain()}</b></p>
     <ol>${state.ledger.slice(-8).map(e => `<li>${e.type} ${e.amount} USD — ${e.note} <code>${e.hash}</code></li>`).join("")}</ol>`;
}

function renderInstall() {
  $("install").querySelector(".body").innerHTML =
    `<p>Prioridad: PC (Desktop Avalonia + Trader CLI) &gt; móvil (Android, 48dp) &gt; tablet (sw600dp, 56dp) &gt; esta landing.</p>
     <p>Instalación: ver <code>scripts/install.sh</code> (Linux/macOS) o <code>scripts/install.ps1</code> (Windows).</p>`;
}

function onWithdraw() {
  const gross = parseFloat($("wdAmount").value || "0");
  const method = $("wdMethod").value;
  const addr = $("wdAddress").value.trim();
  if (!METHODS.includes(method)) return ($("wdStatus").textContent = "Método inválido");
  if (!addr) return ($("wdStatus").textContent = "Pon tu dirección destino (self-custody, sin KYC)");
  if (gross < MIN_WITHDRAW) return ($("wdStatus").textContent = `Mínimo ${MIN_WITHDRAW} USD`);
  if (gross > state.balanceUsd) return ($("wdStatus").textContent = "Saldo insuficiente");
  const fee = Math.max(gross * FEE_SHARE, MIN_FEE);
  const net = gross - fee;
  state.balanceUsd -= gross;
  state.treasuryUsd += fee;
  state.withdrawals.push({ gross, fee, net, method, addr });
  ledgerAppend("withdraw-nokyc", gross, `${method} -> ${addr.slice(0, 10)}... fee ${fee.toFixed(6)} a tesorería, ${net.toFixed(6)} (100%) usuario`);
  $("wdStatus").textContent = `OK: retirabas ${net.toFixed(6)} ${method} a tu wallet (sin KYC). Fee ${fee.toFixed(6)} USD a tesorería. Hash ${state.ledger[state.ledger.length - 1].hash}`;
  buzz(); showStatus("wdStatus");
  renderResumen(); renderLedger();
}

function onHold() {
  const asset = $("holdAsset").value;
  const amount = parseFloat($("holdAmount").value || "0");
  if (!ASSETS.includes(asset)) return ($("holdStatus").textContent = "Asset inválido");
  if (!(amount > 0)) return ($("holdStatus").textContent = "Monto inválido");
  state.holdings[asset] = (state.holdings[asset] || 0) + amount;
  ledgerAppend("hold", amount, `hold ${asset} self-custody sin KYC`);
  $("holdStatus").textContent = `Holdeando ${amount} ${asset} en self-custody (sin KYC). Total ${asset}: ${state.holdings[asset]}`;
  buzz(); showStatus("holdStatus");
  renderResumen();
}

function onSendFree() {
  const to = $("sendTo").value.trim();
  const asset = $("sendAsset").value;
  const amount = parseFloat($("sendAmount").value || "0");
  if (!to) return ($("sendStatus").textContent = "Indicá el usuario destino");
  if (!(amount > 0)) return ($("sendStatus").textContent = "Monto inválido");
  state.transfers.push({ to, asset, amount });
  ledgerAppend("send-free", amount, `envío SIN COSTO (fee 0) a ${to} en ${asset}`);
  $("sendStatus").textContent = `Enviaste ${amount} ${asset} a ${to} SIN COSTO (fee 0, P2P interno)`;
  buzz(); showStatus("sendStatus");
  renderResumen();
}

function init() {
  ledgerAppend("system", 0, "genesis - honestidad primero");
  // demo: saldo inicial de ganancias propias
  state.balanceUsd = 12.5;
  ledgerAppend("earn", 12.5, "ganancias propias demo (100% usuario)");
  $("btnWithdraw").onclick = () => { buzz(); onWithdraw(); };
  $("btnHold").onclick = () => { buzz(); onHold(); };
  $("btnSendFree").onclick = () => { buzz(); onSendFree(); };
  renderResumen(); renderAds(); renderFirma(); renderUsdt(); renderArbBar();
  renderChart(); renderMotor(); renderAi(); renderToken(); renderPools();
  renderDesafios(); renderHub(); renderLedger(); renderInstall();
  // banner: siempre se autocierra a los 5s o con la X, nunca popups
  const banner = $("banner");
  const close = () => banner.classList.add("hidden");
  $("bannerClose").onclick = close;
  setTimeout(close, 5000);
}

document.addEventListener("DOMContentLoaded", init);
