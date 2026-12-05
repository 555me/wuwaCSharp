namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine;

public class DollDeliveryInfo
{
	public int ItemId;

	public int LightIndex;

	public bool IsComplete;

	public bool IsLast;

	public DollDeliveryInfo(int itemId, int lightIndex, bool isComplete, bool isLast)
	{
		ItemId = itemId;
		LightIndex = lightIndex;
		IsComplete = isComplete;
		IsLast = isLast;
	}
}
