# Roles y Permisos en AgenciesHub (futuro)

| Actor real | Rol on-chain | Contrato | Acciones |
|------------|--------------|----------|----------|
| **Aave / prestamistas** | `LENDER_ROLE` (SmartMaster) + lenders en DexRegistry/ChainRegistry | `SmartMaster.registerLender` | Proveer flash loans; cobran el premium (0.05% Aave / tier pool V3) ellos, no la red. |
| **Vos (publicista)** | `ADVERTISER_ROLE` (SmartMaster) + owner/admin del fondo | `SmartMaster.fundTreasuryREYNA/fundGas`; `ConvertibilityFund` | Fondear tesorería con ingresos de ads; cashback de anunciantes (10% del fee). |
| **Agencias ejecutivas** | `EXECUTOR_ROLE` (SmartMaster) + `MANAGER_ROLE` (fondo) + ATTESTOR (ChainRegistry) | `startArbMultiDex*`; `ConvertibilityFund.swapToStable`; `attestSignal` | Ejecutar arbitraje, gestionar swaps del fondo, anclar señales. |
| **Inversionistas** | Tenedores de AIT (InvestorPool), sin rol privilegiado | `deposit/withdraw/claimDividends` | Depositar, retirar, reclamar dividendos en REYNA. |
| **Admin** | `ADMIN_ROLE` (multisig ideal) | `grantRole`, `setParams`, `setDexRegistry` | Administrar roles y parámetros. |

Regla: los roles se otorgan solo con `grantRole` por admin; en modo sostenibilidad `withdraw`/`withdrawBNB` revierten (0% fees a bolsillos privados).
