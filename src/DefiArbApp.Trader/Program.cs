// trader - CLI del motor de trading local, estilo Ollama.
// Ejemplos:
//   trader list
//   trader pull arbitrage
//   trader run arbitrage --paper
//   trader ps
//   trader stop all
using DefiArbApp.Trader;

return await TraderCli.RunAsync(args);
