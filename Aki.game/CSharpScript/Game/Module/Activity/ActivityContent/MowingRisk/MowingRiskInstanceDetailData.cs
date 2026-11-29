namespace CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;

public class MowingRiskInstanceDetailData : IMowingRiskInstanceDetailData
{
	public string TitleTextId { get; set; }

	public string ContentTextId { get; set; }

	public IMowingRiskInstanceDetailAttributeItemData[] AttributeList { get; set; }

	public IMowingRiskInstanceDetailLockItemData LockData { get; set; }
}
