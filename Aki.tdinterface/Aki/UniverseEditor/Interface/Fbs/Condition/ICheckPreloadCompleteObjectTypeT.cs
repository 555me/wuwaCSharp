namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPreloadCompleteObjectTypeT
{
	public ECheckPreloadCompleteObjectType Type { get; set; }

	public ICheckPreloadCompleteObjectTypeT()
	{
		Type = ECheckPreloadCompleteObjectType.PreloadLinkResource;
	}
}
