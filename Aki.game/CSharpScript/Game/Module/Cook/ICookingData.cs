namespace CSharpScript.Game.Module.Cook;

public interface ICookingData : ICookItemData
{
	ESubCookDataType SubType { get; set; }

	int UniqueId { get; set; }

	int CookCount { get; set; }

	int? LastRoleId { get; set; }

	int IsCook { get; set; }

	int EffectType { get; set; }

	int DataId { get; set; }

	int LimitTotalCount { get; set; }

	int LimitedCount { get; set; }

	double ExistStartTime { get; set; }

	double ExistEndTime { get; set; }
}
