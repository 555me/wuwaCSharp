namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public interface IMowingRiskInstanceDetailLockItemData
{
	bool IsUnlock { get; set; }

	string LockDescriptionTextId { get; set; }

	string[] LockDescriptionTextArgs { get; set; }
}
