namespace CSharpScript.Game.Module.Cook;

public class CookingData : ICookingData, ICookItemData
{
	public ECookListType MainType { get; set; }

	public int ItemId { get; set; }

	public bool IsNew { get; set; }

	public int Quality { get; set; }

	public bool IsUnLock { get; set; }

	public ESubCookDataType SubType { get; set; }

	public int UniqueId { get; set; }

	public int CookCount { get; set; }

	public int? LastRoleId { get; set; }

	public int IsCook { get; set; }

	public int EffectType { get; set; }

	public int DataId { get; set; }

	public int LimitTotalCount { get; set; }

	public int LimitedCount { get; set; }

	public double ExistStartTime { get; set; }

	public double ExistEndTime { get; set; }
}
