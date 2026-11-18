namespace Control.Models.Settings
{
    /// <summary>
    /// Configuración de ingreso de Valijas AB.
    /// Históricamente no unificaba los bilaterales del Anexo, por eso el valor
    /// por defecto de <see cref="Base_Settings.UnifyItems"/> es false en esta línea.
    /// El default va en el constructor porque XmlSerializer crea una instancia nueva
    /// al deserializar el nodo, descartando cualquier valor asignado desde SettingsModel.
    /// </summary>
    public class ValijasABSettings : Base_Settings
    {
        public ValijasABSettings()
        {
            UnifyItems = false;
        }
    }
}
