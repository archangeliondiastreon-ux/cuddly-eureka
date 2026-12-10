namespace DefiArbApp.Core.Models;

public enum VipTier { Free = 0, Pro = 1, Vip = 2, Premium = 3, Prime = 4, Deluxe = 5, Elite = 6 }

/// <summary>Planes de membresia. Los beneficios son del propio servicio
/// (fees reducidos, alertas, soporte), NUNCA promesas de ganancia.</summary>
public class VipPlan
{
    public VipTier Tier { get; set; }
    public string Name { get; set; } = "";
    public decimal MonthlyPriceUsd { get; set; }
    public List<string> Benefits { get; set; } = new();

    public static List<VipPlan> DefaultPlans() => new()
    {
        new VipPlan
        {
            Tier = VipTier.Free, Name = "Free", MonthlyPriceUsd = 0,
            Benefits = new() { "Escaneo de oportunidades basico", "1 par monitoreado", "Con anuncios" }
        },
        new VipPlan
        {
            Tier = VipTier.Pro, Name = "Pro", MonthlyPriceUsd = 9.99m,
            Benefits = new() { "Sin anuncios", "Hasta 10 pares", "Alertas prioritarias", "Estadisticas avanzadas", "Noticias VIP: digest + feeds extra", "Foro de riesgos: lectura prioritaria" }
        },
        new VipPlan
        {
            Tier = VipTier.Premium, Name = "Premium", MonthlyPriceUsd = 4.99m,
            Benefits = new() { "Escaneo ampliado", "Hasta 3 pares", "Noticias VIP: digest + feeds extra", "Mathematic Mastery: poderes basicos (ver docs/mathematic-mastery-wiki.md)" }
        },
        new VipPlan
        {
            Tier = VipTier.Prime, Name = "Prime", MonthlyPriceUsd = 14.99m,
            Benefits = new() { "Sin anuncios", "Hasta 20 pares", "Alertas rapidas", "Noticias VIP: digest + feeds extra", "Foro de riesgos: moderacion prioritaria", "Mathematic Mastery: poderes Prime (nivel intermedio)" }
        },
        new VipPlan
        {
            Tier = VipTier.Deluxe, Name = "Deluxe", MonthlyPriceUsd = 19.99m,
            Benefits = new() { "Sin anuncios", "Pares ilimitados", "Alertas en tiempo real", "Noticias VIP: digest + feeds extra", "Foro de riesgos: moderacion prioritaria", "Mathematic Mastery: poderes Deluxe (nivel avanzado)" }
        },
        new VipPlan
        {
            Tier = VipTier.Vip, Name = "VIP", MonthlyPriceUsd = 29.99m,
            Benefits = new() { "Sin anuncios", "Pares ilimitados", "Alertas en tiempo real", "Soporte 24/7", "Fees del bot reducidos", "Acceso anticipado a nuevas funciones", "Noticias VIP: digest + feeds extra", "Foro de riesgos: moderacion prioritaria", "Mathematic Mastery: TODOS los poderes (nivel Pro/VIP)" }
        },
        new VipPlan
        {
            Tier = VipTier.Elite, Name = "Elite", MonthlyPriceUsd = 49.99m,
            Benefits = new() { "TODO lo de Deluxe + VIP", "Insignia Elite dorada en la app y en el foro de riesgos", "Cashback extra +30% sobre ingresos de ads", "Soporte prioritario 24/7 con respuesta < 1h", "Onboarding 1:1 con el equipo", "Acceso anticipado a funciones beta", "Noticias VIP: digest ampliado + feeds extra", "Foro de riesgos: moderacion prioritaria + insignia de moderador verificado", "Mathematic Mastery: TODOS los poderes (nivel Elite)", "Early access a drops del ecosistema (SANT/REYNA)" }
        }
    };
}
