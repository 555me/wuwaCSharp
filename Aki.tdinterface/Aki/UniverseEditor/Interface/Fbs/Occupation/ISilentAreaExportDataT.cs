namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class ISilentAreaExportDataT
{
	public string Id { get; set; }

	public string NameStringKey { get; set; }

	public string Name { get; set; }

	public ISilentAreaOccupationDataT Data { get; set; }

	public ISilentAreaExportDataT()
	{
		Id = null;
		NameStringKey = null;
		Name = null;
		Data = null;
	}
}
