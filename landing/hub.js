// Hub del ecosistema: mismas secciones clave, atajo a la landing principal.
const $ = (id) => document.getElementById(id);
const entries = {
  resumen: "Saldo self-custody SIN KYC, retiros privados y ledger verificable.",
  ads: "Ads solo si la red lo permite; 100% del ingreso al usuario (TikTok 0.020/0.020/0.030, Meta 0.025/0.025/0.035).",
  token: "SHELL ERC20, supply fijo 1,000,000, ref 0.50 USD; compra solo con ganancias propias; VIP Bronze>=100/Silver>=500/Gold>=2000/VIP>=10000.",
  pools: "8 pools: ads-pool, compute-pool, ai-trading-pool, arb-bar, stake-pool, referral-pool, challenge-pool, hub-pool.",
  ledger: "Hash-chain SHA-256 encadenado (PrevHash/Hash), verificación VerifyChain(), montos a 6 decimales.",
  retiro: "Retiro privado SIN KYC: USDT-TRC20/BEP20/ERC20 o P2P; mín 5 USD; fee 2% (mín 0.10 USD) a tesorería; resto 100% usuario.",
  hold: "Holdear BTC/ETH/USDT/SHELL en self-custody, sin KYC.",
  enviar: "Envíos internos P2P SIN COSTO (fee 0) entre usuarios de la app.",
  usdt: "USDT = stablecoin 1:1 USD; oscila 0.999-1.001; riesgo emisor bajo; el negocio no depende de ella (ver docs/USDT.md).",
};
document.addEventListener("DOMContentLoaded", () => {
  for (const [id, text] of Object.entries(entries)) {
    const el = $(id);
    if (el) el.querySelector(".body").textContent = text;
  }
});
