namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyEntityDecorationT
{
	public int EntityId { get; set; }

	public TEntityDecorationConfigUnion Config { get; set; }

	public IModifyEntityDecorationT()
	{
		EntityId = 0;
		Config = null;
	}
}
