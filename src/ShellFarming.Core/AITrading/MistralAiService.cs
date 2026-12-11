using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ShellFarming.Core.AITrading;

/// Cliente de la API de Mistral (La Plateforme, api.mistral.ai).
/// La API key SOLO se lee de la variable de entorno MISTRAL_API_KEY:
/// nunca va hardcodeada en el código ni en el repo, y nunca se loguea.
/// Ver docs/MISTRAL.md para cómo obtenerla y configurarla.
public class MistralAiService
{
    private const string Endpoint = "https://api.mistral.ai/v1/chat/completions";
    private readonly HttpClient _http;
    private readonly string? _apiKey;

    public MistralAiService(HttpClient? http = null)
    {
        _http = http ?? new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
        _apiKey = Environment.GetEnvironmentVariable("MISTRAL_API_KEY");
    }

    /// true si hay API key configurada (sin exponerla).
    public bool IsConfigured => !string.IsNullOrWhiteSpace(_apiKey);

    /// Pide una señal a la grulla vía Mistral. Devuelve null si no hay key o falla:
    /// el llamador hace fallback a la señal local. NUNCA autoejecuta nada.
    public async Task<string?> AskSignalAsync(string symbol, string context)
    {
        try
        {
            if (!IsConfigured) return null;
            using var req = new HttpRequestMessage(HttpMethod.Post, Endpoint);
            req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
            var payload = new
            {
                model = "mistral-small-latest",
                messages = new object[]
                {
                    new { role = "system", content = "Sos la IA de trading (la grulla) de Shell Farming App. Solo recomendás sobre fondos de tesorería en BSC testnet 97. Nunca autoejecutás (autoExecute = false), tope 20% de tesorería por corrida. Respondé en español, en una sola línea, sin asesoría financiera para usuarios." },
                    new { role = "user", content = $"Símbolo: {symbol}. Contexto: {context}. Señal breve (aguantar/comprar/vender) con la razón en pocas palabras." }
                },
                temperature = 0.3,
                max_tokens = 120
            };
            var json = JsonSerializer.Serialize(payload);
            req.Content = new StringContent(json, Encoding.UTF8, "application/json");
            using var resp = await _http.SendAsync(req);
            if (!resp.IsSuccessStatusCode) return null;
            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStringAsync());
            return doc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
        }
        catch
        {
            return null; // sin key, sin red o error: se usa la señal local
        }
    }
}
