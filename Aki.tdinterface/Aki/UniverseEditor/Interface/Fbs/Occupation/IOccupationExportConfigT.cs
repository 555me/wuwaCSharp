namespace Aki.UniverseEditor.Interface.Fbs.Occupation;

public class IOccupationExportConfigT
{
	public string Id { get; set; }

	public string NameStringKey { get; set; }

	public string Name { get; set; }

	public IOccupationExportConfigT()
	{
		Id = null;
		NameStringKey = null;
		Name = null;
	}
}
