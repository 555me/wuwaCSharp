namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public interface IMowingBuffGridGroupData
{
	string GroupNameTextId { get; set; }

	bool ShowUnlockText { get; set; }

	IMowingBuffGridItemData[] BuffItemList { get; set; }
}
