namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Item;

public interface IDropCatchLevelItemData
{
	int CfgId { get; set; }

	EDropCatchLevelState? State { get; set; }

	bool HasRedPoint { get; set; }
}
