namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public interface IMowingRiskInstanceDetailData
{
	string TitleTextId { get; set; }

	string ContentTextId { get; set; }

	IMowingRiskInstanceDetailAttributeItemData[] AttributeList { get; set; }

	IMowingRiskInstanceDetailLockItemData LockData { get; set; }
}
