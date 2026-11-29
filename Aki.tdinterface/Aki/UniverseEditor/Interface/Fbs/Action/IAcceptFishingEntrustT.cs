namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAcceptFishingEntrustT
{
	public int EntrustId { get; set; }

	public bool IsAutoTracking { get; set; }

	public byte NullMask { get; set; }

	public IAcceptFishingEntrustT()
	{
		EntrustId = 0;
		IsAutoTracking = false;
		NullMask = 0;
	}
}
