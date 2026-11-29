namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemovePreloadResourceActionT
{
	public TRemovePreloadResourceConfigUnion RemovePreloadResourceObjectType { get; set; }

	public IRemovePreloadResourceActionT()
	{
		RemovePreloadResourceObjectType = null;
	}
}
