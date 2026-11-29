namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareFishingBoatStateT
{
	public ECondition Type { get; set; }

	public bool IsStop { get; set; }

	public int FishingPort { get; set; }

	public byte NullMask { get; set; }

	public ICompareFishingBoatStateT()
	{
		Type = ECondition.CompareVar;
		IsStop = false;
		FishingPort = 0;
		NullMask = 0;
	}
}
