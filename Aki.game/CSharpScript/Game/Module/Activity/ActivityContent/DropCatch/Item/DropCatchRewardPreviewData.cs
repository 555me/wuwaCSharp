namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;

public class DropCatchRewardPreviewData : IDropCatchRewardPreviewData
{
	public int CfgId { get; set; }

	public EDropCatchLevelState? State { get; set; }

	public bool IsLast { get; set; }
}
