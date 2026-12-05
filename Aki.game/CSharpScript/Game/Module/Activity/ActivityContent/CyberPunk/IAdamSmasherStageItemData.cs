namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public interface IAdamSmasherStageItemData
{
	int StageId { get; }

	string IndexText { get; }

	string Name { get; }

	bool IsUnlocked { get; }

	bool IsHard { get; }
}
