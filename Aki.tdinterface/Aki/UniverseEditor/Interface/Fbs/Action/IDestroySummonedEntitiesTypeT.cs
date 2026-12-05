namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDestroySummonedEntitiesTypeT
{
	public ESummonEntityType Type { get; set; }

	public string TemplateId { get; set; }

	public IDestroySummonedEntitiesTypeT()
	{
		Type = ESummonEntityType.Vehicle;
		TemplateId = null;
	}
}
