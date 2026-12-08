namespace TkSenderismo.Shared.Models;

public sealed class NivelSenderismoGuia
{
    public string Codigo { get; init; } = string.Empty;
    public string Slug { get; init; } = string.Empty;
    public string Nombre { get; init; } = string.Empty;
    public string NombreCorto { get; init; } = string.Empty;
    public string Icono { get; init; } = "🟢";
    public string ColorHex { get; init; } = "#15803D";
    public string RangoDistancia { get; init; } = string.Empty;
    public string RangoDesnivel { get; init; } = string.Empty;
    public string CaracteristicasTerreno { get; init; } = string.Empty;
    public string FraseTagline { get; init; } = string.Empty;
    public IReadOnlyList<string> CalzadoYVestimenta { get; init; } = Array.Empty<string>();
    public string Hidratacion { get; init; } = string.Empty;
    public string ComidaMarchaLabel { get; init; } = "Comida de marcha";
    public string ComidaMarcha { get; init; } = string.Empty;
    public string ComidaIntermediaLabel { get; init; } = "Lunch / Descanso";
    public string ComidaIntermedia { get; init; } = string.Empty;
    public string TituloEquipo { get; init; } = "Avituallamiento y Seguridad";
    public IReadOnlyList<string> EquipoYSeguridad { get; init; } = Array.Empty<string>();
}

public static class NivelSenderismoCatalogo
{
    public static readonly IReadOnlyList<NivelSenderismoGuia> Todos = new[]
    {
        new NivelSenderismoGuia
        {
            Codigo = "PRINCIPIANTE",
            Slug = "principiante",
            Nombre = "Principiante / Iniciación",
            NombreCorto = "Principiante",
            Icono = "🟢",
            ColorHex = "#22C55E",
            RangoDistancia = "< 5 km",
            RangoDesnivel = "< 150 m",
            CaracteristicasTerreno = "Senderos bien marcados, caminatas cortas, terreno plano o con poco desnivel (terracería suave y parques naturales).",
            FraseTagline = "Es fácil, hasta mi abuelita en pantuflas lo haría.",
            CalzadoYVestimenta = new[]
            {
                "Tenis deportivos con buena suela (no lisa) o tenis/botas de senderismo amoldados.",
                "Ropa cómoda y transpirable (evitar mezclilla).",
                "Gorra o sombrero para protección solar."
            },
            Hidratacion = "1.5 a 2 litros de agua o electrolitos.",
            ComidaMarchaLabel = "En marcha (durante el camino)",
            ComidaMarcha = "Frutos secos, barras de cereal, fruta fresca (plátano, manzana) o deshidratada.",
            ComidaIntermediaLabel = "Lunch (descanso principal)",
            ComidaIntermedia = "Sándwich, lonche ligero, wrap o ensalada fría fácil de transportar.",
            TituloEquipo = "Avituallamiento y Seguridad Básica",
            EquipoYSeguridad = new[]
            {
                "Mochila ligera de dos tirantes (para mantener las manos libres).",
                "Bloqueador solar y lentes de sol.",
                "Bolsa para basura personal (Principio de No Dejar Rastro).",
                "Identificación oficial y dinero en efectivo."
            }
        },
        new NivelSenderismoGuia
        {
            Codigo = "INTERMEDIO",
            Slug = "intermedio",
            Nombre = "Intermedio / Moderado",
            NombreCorto = "Intermedio",
            Icono = "🟡",
            ColorHex = "#F59E0B",
            RangoDistancia = "5 – 12 km",
            RangoDesnivel = "150 – 500 m",
            CaracteristicasTerreno = "Senderos con desnivel pronunciado, terrenos rocosos, cruce de arroyos o caminatas de mayor kilometraje.",
            FraseTagline = "Tienes que entrenar, mi chavo, para poder terminarla.",
            CalzadoYVestimenta = new[]
            {
                "Botas o tenis de trail running con excelente tracción y soporte.",
                "Sistema de capas: playera sintética transpirable + sudadera/rompevientos + chamarra ligera.",
                "Calcetines de repuesto (por si hay humedad o agua en el camino).",
                "Gorra o sombrero y lentes de sol."
            },
            Hidratacion = "Mínimo 2.5 a 3 litros de agua y/o suero oral.",
            ComidaMarchaLabel = "En marcha (durante el camino)",
            ComidaMarcha = "Gomitas de glucosa, frutos secos, barras energéticas, chocolates o fruta seca.",
            ComidaIntermediaLabel = "Lunch (descanso principal)",
            ComidaIntermedia = "Comida sustanciosa pero ligera: baguette de carnes frías, ensalada de atún con pasta o torta bien empacada.",
            TituloEquipo = "Avituallamiento y Seguridad",
            EquipoYSeguridad = new[]
            {
                "Mochila de senderismo (20 a 30 litros).",
                "Bastones de senderismo (muy recomendados para proteger rodillas).",
                "Bloqueador solar y repelente de insectos.",
                "Lámpara frontal o de mano con baterías cargadas (por prevención).",
                "Botiquín básico de primeros auxilios.",
                "Bolsa para basura personal."
            }
        },
        new NivelSenderismoGuia
        {
            Codigo = "EXPERTO",
            Slug = "experto",
            Nombre = "Experto / Avanzado",
            NombreCorto = "Experto",
            Icono = "🔴",
            ColorHex = "#EF4444",
            RangoDistancia = "12 – 25 km",
            RangoDesnivel = "500 – 1,200 m",
            CaracteristicasTerreno = "Rutas largas, alta montaña, terreno técnico, acarreos, pendientes pronunciadas o zonas sin señalización.",
            FraseTagline = "Lleva suficiente agua y despídete de tus rodillas por una semana.",
            CalzadoYVestimenta = new[]
            {
                "Botas técnicas de montaña/senderismo, previamente amoldadas y con buen agarre.",
                "Ropa técnica por capas: térmica, capa aislante e impermeable de alta resistencia.",
                "Ropa seca de cambio guardada en bolsa hermética.",
                "Guantes ligeros y cuello multifuncional (buff)."
            },
            Hidratacion = "Mínimo 3.5 a 4 litros (o sistema de filtración / pastillas purificadoras si hay fuentes de agua).",
            ComidaMarchaLabel = "En marcha (alta densidad calórica)",
            ComidaMarcha = "Geles energéticos, frutos secos con semillas, chocolates y semillas saladas (para reponer sodio).",
            ComidaIntermediaLabel = "Lunch (descanso principal)",
            ComidaIntermedia = "Rica en carbohidratos complejos y proteína: pasta preparada, arroz con vegetales/pollo o burritos.",
            TituloEquipo = "Avituallamiento y Seguridad Obligatoria",
            EquipoYSeguridad = new[]
            {
                "Mochila técnica de montaña con soporte lumbar.",
                "Bastones de senderismo técnicos.",
                "Lámpara frontal potente + baterías o batería externa de repuesto.",
                "Manta térmica de emergencia y silbato.",
                "Botiquín personal completo + medicamentos específicos.",
                "Mapa offline descargado en GPS/App móvil + Powerbank.",
                "Bolsa para basura personal."
            }
        },
        new NivelSenderismoGuia
        {
            Codigo = "NIVEL_DIOS",
            Slug = "dios",
            Nombre = "Nivel Dios / Expedición",
            NombreCorto = "Nivel Dios",
            Icono = "🟣",
            ColorHex = "#A855F7",
            RangoDistancia = "> 25 km",
            RangoDesnivel = "> 1,200 m",
            CaracteristicasTerreno = "Travesías extremas de alta montaña, gran desnivel acumulado, terreno técnico expuesto y clima exigente.",
            FraseTagline = "Sólo para cabritos monteses y semidioses del Olimpo. ¡Buena suerte!",
            CalzadoYVestimenta = new[]
            {
                "Botas técnicas de montaña de caña alta, impermeables y suela de alto agarre.",
                "Capas profesionales: térmica merino, aislamiento plumón/sintético e impermeable de alta resistencia.",
                "Ropa de repuesto completa en bolsa estanca.",
                "Guantes térmicos + cortaviento, buff de lana y gorro térmico."
            },
            Hidratacion = "Mínimo 4 a 5 litros (obligatorio sistema de filtración rápida o pastillas purificadoras).",
            ComidaMarchaLabel = "Ración de marcha extrema",
            ComidaMarcha = "Alta densidad calórica para esfuerzo prolongado: geles, gomitas, barras energéticas premium, frutos secos salados y electrolitos.",
            ComidaIntermediaLabel = "Comida fuerte de expedición",
            ComidaIntermedia = "Comida deshidratada o de preparación rápida con alto aporte calórico y proteico.",
            TituloEquipo = "Avituallamiento Crítico y Supervivencia",
            EquipoYSeguridad = new[]
            {
                "Mochila de expedición técnica con ajuste ergonómico avanzado.",
                "Dispositivo de comunicación satelital o radio VHF.",
                "Bastones de senderismo técnicos.",
                "Lámpara frontal (+300 lm) + baterías de repuesto + linterna secundaria.",
                "Manta térmica aluminizada pesada o vivac (bivy bag).",
                "Silbato de rescate de alto decibelio.",
                "Botiquín de trauma completo (vendajes, gasas hemostáticas, analgésicos).",
                "GPS de montaña con mapas offline + Powerbank (+20,000 mAh).",
                "Navaja multiusos, encendedor/pedernal y manta reflectante.",
                "Bolsa para basura personal (No Dejar Rastro)."
            }
        }
    };

    public static NivelSenderismoGuia GetByNivel(string? nivel)
    {
        if (string.IsNullOrWhiteSpace(nivel))
            return Todos[0];

        var norm = nivel.Trim().ToUpperInvariant();

        if (norm.Contains("DIOS"))
            return Todos[3];
        if (norm.Contains("EXPERT") || norm.Contains("AVANZ"))
            return Todos[2];
        if (norm.Contains("INTERMED") || norm.Contains("MEDIA") || norm.Contains("MODER"))
            return Todos[1];

        return Todos[0];
    }
}
