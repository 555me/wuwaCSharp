namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IAreaExportDataT
{
	public string Id { get; set; }

	public string NameStringKey { get; set; }

	public string Name { get; set; }

	public IAreaOccupationDataT Data { get; set; }

	public IAreaExportDataT()
	{
		Id = null;
		NameStringKey = null;
		Name = null;
		Data = null;
	}
}
