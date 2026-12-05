namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPreloadActionT
{
	public TPreloadObjectTypeConfigUnion PreloadObjectType { get; set; }

	public IPreloadActionT()
	{
		PreloadObjectType = null;
	}
}
