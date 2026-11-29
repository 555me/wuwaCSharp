namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;

public class DropCatchLevelItemData : IDropCatchLevelItemData
{
	public int CfgId { get; set; }

	public EDropCatchLevelState? State { get; set; }

	public bool HasRedPoint { get; set; }
}
