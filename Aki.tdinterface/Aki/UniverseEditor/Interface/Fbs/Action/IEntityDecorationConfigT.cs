namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEntityDecorationConfigT
{
	public EEntityDecorationType Type { get; set; }

	public IEntityDecorationConfigT()
	{
		Type = EEntityDecorationType.Add;
	}
}
