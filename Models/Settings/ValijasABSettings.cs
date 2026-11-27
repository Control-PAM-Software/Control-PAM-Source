namespace Control.Models.Settings
{
    /// <summary>
    /// Configuración de ingreso de Valijas AB.
    /// Históricamente no unificaba los bilaterales ni en el Anexo ni en la Valija,
    /// por eso los defaults de <see cref="Base_Settings.UnifyItems"/> y
    /// <see cref="Base_Settings.UnifyReceivedItems"/> son false en esta línea.
    /// El default va en el constructor porque XmlSerializer crea una instancia nueva
    /// al deserializar el nodo, descartando cualquier valor asignado desde SettingsModel.
    /// </summary>
    public class ValijasABSettings : Base_Settings
    {
        public ValijasABSettings()
        {
            UnifyItems = false;
            UnifyReceivedItems = false;
        }
    }
}
