# Cliente de escritorio en Python (Tkinter, solo stdlib)

App de escritorio en **otro lenguaje, sin Avalonia**: Python + Tkinter usando
únicamente la librería estándar (nada que instalar con pip).

Habla con el back end `ShellFarming.Api` por HTTP (`http://localhost:5000`).

## Uso

```bash
# 1) back end (en otra terminal)
dotnet run --project src/ShellFarming.Api

# 2) cliente de escritorio
python desktop/shellfarming_desktop.py
```

Requiere Python 3.10+ (el que trae Windows/macOS/Linux ya alcanza; Tkinter viene
incluido salvo en algunas instalaciones mínimas de Linux: `sudo apt install python3-tk`).

## Qué incluye

Resumen, ad demo (100% usuario), retiro privado sin KYC (mín 5 USD, fee 2% a
tesorería), holdear crypto self-custody, envíos sin costo (fee 0), declaración
SERIO y verificación del ledger hash-chain. Todo con manejo de errores: si la
API está apagada, el cliente lo avisa y no se rompe.

## Reglas de oro (igual que en todos lados)

100% de las ganancias tuyas; retiro sin KYC a tu wallet; envíos internos sin
costo; bots/IA solo tesorería con `autoExecute = False`; sin divisa propia
(ver `docs/LEGAL.md`).
