namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public interface IFishingReward
{
	int Id { get; set; }

	int Current { get; set; }

	int Target { get; set; }

	bool IsFinished { get; set; }

	bool IsTaken { get; set; }
}
