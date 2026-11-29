using System;
using CSharpScript.Game.Module.Inventory;

public class SelectablePropDataUtil : IStaticVariableResetter
{
	private static int? TickMaxTimeInternal;

	private static int? TickMinTimeInternal;

	private static int? TickIntervalTimeInternal;

	public static int TickMaxTime
	{
		get
		{
			if (!TickMaxTimeInternal.HasValue)
			{
				TickMaxTimeInternal = CommonConfig.Instance.GetSelectablePropItemTickMaxTime();
			}
			return TickMaxTimeInternal.Value;
		}
	}

	public static int TickMinTime
	{
		get
		{
			if (!TickMinTimeInternal.HasValue)
			{
				TickMinTimeInternal = CommonConfig.Instance.GetSelectablePropItemTickMinTime();
			}
			return TickMinTimeInternal.Value;
		}
	}

	public static int TickInternalTime
	{
		get
		{
			if (!TickIntervalTimeInternal.HasValue)
			{
				TickIntervalTimeInternal = CommonConfig.Instance.GetSelectablePropItemTickIntervalTime();
			}
			return TickIntervalTimeInternal.Value;
		}
	}

	static SelectablePropDataUtil()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		TickIntervalTimeInternal = null;
		TickMaxTimeInternal = null;
		TickMinTimeInternal = null;
	}

	public static void ResetStaticDefaultValue()
	{
		TickIntervalTimeInternal = null;
		TickMaxTimeInternal = null;
		TickMinTimeInternal = null;
	}

	public static SelectablePropData? GetSelectablePropData(ItemDataBase itemData)
	{
		return itemData.GetItemDataType() switch
		{
			InventoryDefine.EItemDataType.WeaponItem => WeaponPropData(itemData.GetUniqueId()), 
			InventoryDefine.EItemDataType.PhantomItem => PhantomPropData(itemData.GetUniqueId(), itemData.GetCount()), 
			InventoryDefine.EItemDataType.DangoAbyssItem => DangoAbyssItemPropData(itemData), 
			_ => MaterialPropData(itemData.GetConfigId(), itemData.GetCount()), 
		};
	}

	protected static SelectablePropData WeaponPropData(int incId)
	{
		SelectablePropData selectablePropData = new SelectablePropData();
		WeaponInstance weaponDataByIncId = WeaponModel.Instance.GetWeaponDataByIncId(incId);
		if (weaponDataByIncId == null)
		{
			return selectablePropData;
		}
		selectablePropData.IncId = incId;
		selectablePropData.ItemId = weaponDataByIncId.GetItemId();
		selectablePropData.ItemDataType = InventoryDefine.EItemDataType.WeaponItem;
		selectablePropData.ResonanceLevel = weaponDataByIncId.GetResonanceLevel();
		selectablePropData.LevelText = TextConfig.Instance.GetTextById("LevelShow").Replace("{0}", weaponDataByIncId.GetLevel().ToString());
		selectablePropData.RoleId = weaponDataByIncId.GetRoleId();
		return selectablePropData;
	}

	protected static SelectablePropData? PhantomPropData(int incId, int count)
	{
		PhantomBattleData phantomBattleData = PhantomBattleModel.Instance.GetPhantomBattleData(incId);
		if (phantomBattleData == null)
		{
			return null;
		}
		return new SelectablePropData
		{
			IncId = incId,
			ItemId = phantomBattleData.GetConfigId(),
			ItemDataType = InventoryDefine.EItemDataType.PhantomItem,
			LevelText = TextConfig.Instance.GetTextById("LevelShow").Replace("{0}", phantomBattleData.GetPhantomLevel().ToString()),
			Count = count
		};
	}

	protected static SelectablePropData? DangoAbyssItemPropData(ItemDataBase itemData)
	{
		AbyssPluginItemInfo pluginItemInfoById = DangoAbyssModel.Instance.GetPluginItemInfoById(itemData.GetUniqueId());
		if (pluginItemInfoById == null)
		{
			return null;
		}
		return new SelectablePropData
		{
			IncId = itemData.GetUniqueId(),
			ItemId = itemData.GetConfigId(),
			ItemDataType = itemData.GetItemDataType(),
			RoleId = pluginItemInfoById.GetRoleId()
		};
	}

	protected static SelectablePropData MaterialPropData(int configId, int count)
	{
		return new SelectablePropData
		{
			IncId = 0,
			LevelText = count.ToString(),
			ItemDataType = InventoryDefine.EItemDataType.CommonItem,
			ItemId = configId,
			Count = count
		};
	}
}
