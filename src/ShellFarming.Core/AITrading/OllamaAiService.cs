using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace ShellFarming.Core.AITrading;

/// Cliente de Ollama (IA local, gratis, privada: los datos no salen de la máquina).
/// Config por variables de entorno (nunca hardcodeadas):
///   OLLAMA_ENDPOINT  (default http://localhost:11434)
///   OLLAMA_MODEL     (default llama3.2)
/// Si Ollama no está corriendo, AskSignalAsync devuelve null y se usa la señal local.
/// Ver docs/OLLAMA.md.
public class OllamaAiService
{
    private readonly HttpClient _http;
    private readonly string _endpoint;
    private readonly string _model;

    public OllamaAiService(HttpClient? http = null)
    {
        _http = http ?? new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        _endpoint = (Environment.GetEnvironmentVariable("OLLAMA_ENDPOINT") ?? "http://localhost:11434").TrimEnd('/');
        _model = Environment.GetEnvironmentVariable("OLLAMA_MODEL") ?? "llama3.2";
    }

    public string Model => _model;
    public string Endpoint => _endpoint;

    /// Pide una señal a la grulla vía Ollama local. NUNCA autoejecuta nada.
    public async Task<string?> AskSignalAsync(string symbol, string context)
    {
        try
        {
            var payload = new
            {
                model = _model,
                stream = false,
                messages = new object[]
                {
                    new { role = "system", content = "Sos la IA de trading (la grulla) de Shell Farming App, corriendo local con Ollama. Solo recomendás sobre fondos de tesorería en BSC testnet 97. Nunca autoejecutás (autoExecute = false), tope 20% de tesorería por corrida. Respondé en español, en una sola línea, sin asesoría financiera para usuarios." },
                    new { role = "user", content = $"Símbolo: {symbol}. Contexto: {context}. Señal breve (aguantar/comprar/vender) con la razón en pocas palabras." }
                }
            };
            var json = JsonSerializer.Serialize(payload);
            using var resp = await _http.PostAsync(_endpoint + "/api/chat",
                new StringContent(json, Encoding.UTF8, "application/json"));
            if (!resp.IsSuccessStatusCode) return null;
            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            return doc.RootElement.GetProperty("message").GetProperty("content").GetString();
        }
        catch
        {
            return null; // Ollama apagado o sin modelo: fallback a la señal local
        }
    }
}
