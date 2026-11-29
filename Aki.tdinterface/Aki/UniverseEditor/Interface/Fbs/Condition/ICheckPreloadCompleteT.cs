namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckPreloadCompleteT
{
	public ECondition Type { get; set; }

	public ICheckPreloadCompleteLinkResourceT PreloadObjectType { get; set; }

	public ICheckPreloadCompleteT()
	{
		Type = ECondition.CompareVar;
		PreloadObjectType = null;
	}
}
