namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingRiskInstanceDetailLockItemData : IMowingRiskInstanceDetailLockItemData
{
	public bool IsUnlock { get; set; }

	public string LockDescriptionTextId { get; set; }

	public string[] LockDescriptionTextArgs { get; set; }
}
