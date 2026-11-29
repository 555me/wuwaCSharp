namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingReward : IFishingReward
{
	public int Id { get; set; }

	public int Current { get; set; }

	public int Target { get; set; }

	public bool IsFinished { get; set; }

	public bool IsTaken { get; set; }
}
