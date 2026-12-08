namespace TkSenderismo.Shared.Enums;

public enum RolSenderista
{
    /// <summary>
    /// Nivel 1: Senderista estándar (solo lectura de rutas, consultas y eventos)
    /// </summary>
    S,

    /// <summary>
    /// Nivel 2: Guía de ruta
    /// </summary>
    G,

    /// <summary>
    /// Nivel 3: Administrador de agrupación
    /// </summary>
    A,

    /// <summary>
    /// Nivel 4: Dueño / Superadmin del ecosistema
    /// </summary>
    O
}
