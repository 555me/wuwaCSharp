namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPreloadCompleteLinkResourceT
{
	public ECheckPreloadCompleteObjectType Type { get; set; }

	public int LinkResourceId { get; set; }

	public ICheckPreloadCompleteLinkResourceT()
	{
		Type = ECheckPreloadCompleteObjectType.PreloadLinkResource;
		LinkResourceId = 0;
	}
}
