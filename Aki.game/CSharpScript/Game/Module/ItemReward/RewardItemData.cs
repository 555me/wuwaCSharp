using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardItemData
{
	public readonly int ConfigId;

	public readonly int UniqueId;

	public readonly bool IsDailyActivityReward;

	public int Count;

	private readonly ItemConfig? Config;

	private readonly Nullable TypeConfig;

	private readonly int TypeSortIndex;

	private readonly int QualityId;

	private readonly EDropItemType DropItemType;

	private ERoleDevelopStateTagType? RoleDevelopStateTagTypeValue;

	private bool ShowTimeFlagValue;

	public RewardItemData(int configId, int count, int? uniqueId = null, EDropItemType dropItemType = EDropItemType.Normal, bool isDailyActivityReward = false)
	{
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		ConfigId = configId;
		Count = count;
		UniqueId = uniqueId.GetValueOrDefault();
		DropItemType = dropItemType;
		IsDailyActivityReward = isDailyActivityReward;
		InventoryConfig instance = InventoryConfig.Instance;
		Config = instance.GetItemConfigData(configId);
		if (Config == null)
		{
			Log.Instance.Error((ELogModule)64, (ELogAuthor)38, "生成奖励物品数据时，没有在d.道具中找到", new ReadOnlySpan<(string, object)>(("configId", (object)configId)));
			return;
		}
		TypeConfig = (Config.ItemType.HasValue ? instance.GetItemTypeConfig((int)Config.ItemType.Value) : ((Nullable)null));
		ref readonly Nullable typeConfig = ref TypeConfig;
		int typeSortIndex;
		if (!typeConfig.HasValue)
		{
			typeSortIndex = 0;
		}
		else
		{
			TypeInfo valueOrDefault = typeConfig.GetValueOrDefault();
			typeSortIndex = valueOrDefault.SortIndex;
		}
		TypeSortIndex = typeSortIndex;
		QualityId = Config.QualityId;
	}

	public ItemConfig GetConfig()
	{
		return Config;
	}

	public int GetTypeSortIndex()
	{
		return TypeSortIndex;
	}

	public int GetQualityId()
	{
		return QualityId;
	}

	public EDropItemType GetDropItemType()
	{
		return DropItemType;
	}

	public ERoleDevelopStateTagType? GetRoleDevelopStateTagType()
	{
		return RoleDevelopStateTagTypeValue;
	}

	public void SetRoleDevelopStateTagType(ERoleDevelopStateTagType? value)
	{
		RoleDevelopStateTagTypeValue = value;
	}

	public void SetShowTimeFlag(bool value)
	{
		ShowTimeFlagValue = value;
	}

	public bool GetShowTimeFlag()
	{
		return ShowTimeFlagValue;
	}
}
