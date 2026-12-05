namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemoveEntityDecorationT
{
	public EEntityDecorationType Type { get; set; }

	public IRemoveEntityDecorationT()
	{
		Type = EEntityDecorationType.Add;
	}
}
