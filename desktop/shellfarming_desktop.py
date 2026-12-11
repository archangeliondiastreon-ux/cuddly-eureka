#!/usr/bin/env python3
# -*- coding: utf-8 -*-
"""
Shell Farming App - cliente de escritorio en Python (Tkinter, solo stdlib).
No usa Avalonia ni ningun framework fragil: habla con el back end
ShellFarming.Api por HTTP (http://localhost:5000).

Reglas de oro: 100% de las ganancias tuyas; retiro privado SIN KYC;
envios internos SIN COSTO; holdear crypto self-custody; ledger verificable;
bots/IA solo tesoreria, autoExecute = False.

Uso:
  1) dotnet run --project src/ShellFarming.Api     (en otra terminal)
  2) python shellfarming_desktop.py
"""
import json
import tkinter as tk
import urllib.request

API = "http://localhost:5000/api"
USER_DEFAULT = "py-user"


def api_get(path):
    try:
        with urllib.request.urlopen(API + path, timeout=5) as r:
            return json.load(r)
    except Exception as e:
        return {"error": str(e)}


def api_post(path, body):
    try:
        data = json.dumps(body).encode("utf-8")
        req = urllib.request.Request(
            API + path, data=data, headers={"Content-Type": "application/json"}, method="POST"
        )
        with urllib.request.urlopen(req, timeout=5) as r:
            return json.load(r)
    except Exception as e:
        return {"error": str(e)}


class App(tk.Tk):
    def __init__(self):
        super().__init__()
        self.title("Shell Farming App - Desktop (Python/Tkinter)")
        self.geometry("720x520")

        top = tk.Frame(self)
        top.pack(fill="x", padx=8, pady=6)
        tk.Label(top, text="Usuario:").pack(side="left")
        self.user = tk.Entry(top, width=14)
        self.user.insert(0, USER_DEFAULT)
        self.user.pack(side="left", padx=4)
        for text, cmd in [
            ("Resumen", self.on_resumen),
            ("Ad demo (+100% usuario)", self.on_ad),
            ("Verificar ledger", self.on_verify),
        ]:
            tk.Button(top, text=text, command=cmd).pack(side="left", padx=4)

        mid = tk.Frame(self)
        mid.pack(fill="x", padx=8, pady=6)
        tk.Label(mid, text="Monto USD:").pack(side="left")
        self.amount = tk.Entry(mid, width=10)
        self.amount.pack(side="left", padx=4)
        tk.Label(mid, text="Método:").pack(side="left")
        self.method = tk.StringVar(value="USDT-BEP20")
        tk.OptionMenu(mid, self.method, "USDT-TRC20", "USDT-BEP20", "USDT-ERC20", "P2P").pack(side="left", padx=4)
        tk.Label(mid, text="Dirección destino (sin KYC):").pack(side="left")
        self.address = tk.Entry(mid, width=28)
        self.address.pack(side="left", padx=4)
        tk.Button(mid, text="RETIRAR (min 5 USD, fee 2% a tesorería)", command=self.on_withdraw).pack(side="left", padx=4)

        mid2 = tk.Frame(self)
        mid2.pack(fill="x", padx=8, pady=6)
        tk.Label(mid2, text="Asset:").pack(side="left")
        self.asset = tk.StringVar(value="USDT")
        tk.OptionMenu(mid2, self.asset, "BTC", "ETH", "USDT", "SHELL").pack(side="left", padx=4)
        tk.Button(mid2, text="HOLDEAR (self-custody)", command=self.on_hold).pack(side="left", padx=4)
        tk.Label(mid2, text="Enviar a:").pack(side="left")
        self.to = tk.Entry(mid2, width=12)
        self.to.pack(side="left", padx=4)
        tk.Button(mid2, text="ENVIAR SIN COSTO (fee 0)", command=self.on_send).pack(side="left", padx=4)
        tk.Label(mid2, text="Firma:").pack(side="left")
        self.firma = tk.Entry(mid2, width=10)
        self.firma.pack(side="left", padx=4)
        tk.Button(mid2, text="Declarar SERIO", command=self.on_firma).pack(side="left", padx=4)

        self.out = tk.Text(self, height=18, font=("Consolas", 9))
        self.out.pack(fill="both", expand=True, padx=8, pady=6)
        self.log("Listo. Levantá la API (dotnet run --project src/ShellFarming.Api) y apretá Resumen.")
        self.on_resumen()

    def log(self, s):
        self.out.insert("end", str(s) + "\n")
        self.out.see("end")

    def u(self):
        return self.user.get().strip() or USER_DEFAULT

    def amt(self):
        try:
            return float(self.amount.get() or "0")
        except ValueError:
            return 0.0

    def on_resumen(self):
        r = api_get("/resumen/" + self.u())
        if "error" in r:
            self.log("API apagada? error: " + r["error"])
            return
        self.log(r.get("resumen", ""))
        self.log("Saldo: %s USD | Tesorería: %s USD | ledgerOk: %s" % (
            r.get("saldoUsd"), r.get("tesoreriaUsd"), r.get("ledgerOk")))

    def on_ad(self):
        r = api_post("/ad/grant", {"userId": self.u(), "network": "meta", "quality": "medium"})
        self.log("Ad demo: %s USD (100%% tuyo) -> %s" % (r.get("usd", 0), r.get("error", "ok")))
        self.on_resumen()

    def on_withdraw(self):
        r = api_post("/withdraw", {
            "userId": self.u(), "amountUsd": self.amt(),
            "method": self.method.get(), "address": self.address.get().strip()})
        self.log(r.get("msg") or r.get("error", "retiro procesado"))
        self.on_resumen()

    def on_hold(self):
        r = api_post("/hold", {"userId": self.u(), "asset": self.asset.get(), "amount": self.amt()})
        self.log(r.get("msg") or r.get("error", "hold procesado"))
        self.on_resumen()

    def on_send(self):
        r = api_post("/send", {"from": self.u(), "to": self.to.get().strip(),
                               "asset": self.asset.get(), "amount": self.amt()})
        self.log(r.get("msg") or r.get("error", "envío procesado"))

    def on_firma(self):
        r = api_post("/firma", {"userId": self.u(), "text": self.firma.get().strip()})
        self.log("Firma SERIO: %s" % ("OK" if r.get("ok") else "falta escribir SERIO"))

    def on_verify(self):
        r = api_get("/ledger")
        self.log("Ledger VerifyChain: %s (%s entradas)" % (r.get("ok"), r.get("count")))


if __name__ == "__main__":
    App().mainloop()
