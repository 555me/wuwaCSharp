namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IInstEntityDataT
{
	public int InstId { get; set; }

	public int EntityConfigId { get; set; }

	public IInstEntityDataT()
	{
		InstId = 0;
		EntityConfigId = 0;
	}
}
