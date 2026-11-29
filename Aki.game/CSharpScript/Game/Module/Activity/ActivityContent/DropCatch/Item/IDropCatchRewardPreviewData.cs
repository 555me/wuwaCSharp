namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;

public interface IDropCatchRewardPreviewData
{
	int CfgId { get; set; }

	EDropCatchLevelState? State { get; set; }

	bool IsLast { get; set; }
}
