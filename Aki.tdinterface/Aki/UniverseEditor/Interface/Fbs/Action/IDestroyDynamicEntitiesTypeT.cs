namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDestroyDynamicEntitiesTypeT
{
	public EDynamicEntityType Type { get; set; }

	public IDestroyDynamicEntitiesTypeT()
	{
		Type = EDynamicEntityType.VisionDisplay;
	}
}
