using System.Xml.Serialization;
using Control.Models.Settings;

namespace Control.Tests.Settings;

public class UnifyItemsSettingsTests
{
    [Fact]
    public void Defaults_AccessoriesUnifies_ValijasDoesNot()
    {
        var model = new SettingsModel();

        Assert.True(model.AccessoriesAB.UnifyItems);
        Assert.True(model.IngresoAtos.UnifyItems);
        Assert.True(model.IngresoOticom.UnifyItems);
        Assert.False(model.ValijasAB.UnifyItems);
    }

    [Fact]
    public void RoundTrip_SerializationPreservesValues()
    {
        var model = new SettingsModel();
        model.AccessoriesAB.UnifyItems = false;
        model.ValijasAB.UnifyItems = true;

        var back = Deserialize(Serialize(model));

        Assert.False(back.AccessoriesAB.UnifyItems);
        Assert.True(back.ValijasAB.UnifyItems);
    }

    [Fact]
    public void OldXml_WithoutUnifyItems_KeepsDefaults()
    {
        const string oldXml = @"<?xml version=""1.0"" encoding=""utf-8""?>
<SettingsModel xmlns:xsi=""http://www.w3.org/2001/XMLSchema-instance"" xmlns:xsd=""http://www.w3.org/2001/XMLSchema"">
  <ColorDifferences>#ABCDEF</ColorDifferences>
  <ValijasAB>
    <ColumnCode>Artículo</ColumnCode>
  </ValijasAB>
  <AccessoriesAB>
    <ColumnCode>Modelo</ColumnCode>
  </AccessoriesAB>
</SettingsModel>";

        var model = Deserialize(oldXml);

        Assert.Equal("#ABCDEF", model.ColorDifferences);
        Assert.Equal("Artículo", model.ValijasAB.ColumnCode);
        Assert.Equal("Modelo", model.AccessoriesAB.ColumnCode);
        Assert.False(model.ValijasAB.UnifyItems);
        Assert.True(model.AccessoriesAB.UnifyItems);
    }

    private static string Serialize(SettingsModel model)
    {
        var serializer = new XmlSerializer(typeof(SettingsModel));
        using var sw = new StringWriter();
        serializer.Serialize(sw, model);
        return sw.ToString();
    }

    private static SettingsModel Deserialize(string xml)
    {
        var serializer = new XmlSerializer(typeof(SettingsModel));
        using var reader = new StringReader(xml);
        return (SettingsModel)serializer.Deserialize(reader)!;
    }
}
