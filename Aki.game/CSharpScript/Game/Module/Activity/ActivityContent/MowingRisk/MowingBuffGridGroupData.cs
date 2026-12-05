namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingBuffGridGroupData : IMowingBuffGridGroupData
{
	public string GroupNameTextId { get; set; }

	public bool ShowUnlockText { get; set; }

	public IMowingBuffGridItemData[] BuffItemList { get; set; }
}
