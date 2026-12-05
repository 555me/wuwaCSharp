using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

public class AbyssPluginItemInfo : AttributeItemData
{
	private int RoleId;

	public AbyssPluginItemInfo(AbyssPluginItemInfo data)
		: base(data.ItemId, data.IncrId, data.FuncValue, InventoryDefine.EItemDataType.DangoAbyssItem)
	{
		Count = data.Count;
	}

	public void SetRoleId(int roleId)
	{
		RoleId = roleId;
	}

	public int GetRoleId()
	{
		return RoleId;
	}

	public int GetItemId()
	{
		return ConfigId;
	}

	public override TItemConfig GetConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return DangoAbyssConfig.Instance.GetDangoItemById(ConfigId).Value;
	}

	public override InventoryDefine.EItemMainTypeId? GetMainType()
	{
		return null;
	}

	public override InventoryDefine.EItemType? GetType()
	{
		return InventoryDefine.EItemType.AbyssItem;
	}

	public override int GetSortIndex()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable itemTypeConfig = GetItemTypeConfig();
		if (!itemTypeConfig.HasValue)
		{
			return 0;
		}
		TypeInfo value = itemTypeConfig.Value;
		return value.SortIndex;
	}

	public override Span<int> GetItemAccess()
	{
		return default;
	}

	public override int GetMaxStackCount()
	{
		return 1;
	}

	public override int GetUseCountLimit()
	{
		return 1;
	}

	public override InventoryDefine.ERedDotDisableRule GetRedDotDisableRule()
	{
		return InventoryDefine.ERedDotDisableRule.AfterSelect;
	}

	public override bool IsValid()
	{
		return true;
	}

	public override bool HasRedDot()
	{
		return false;
	}

	public override int GetQuality()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AbyssItem value = GetConfig().As<AbyssItem>().Value;
		return value.QualityId;
	}

	public ConfigPropValue[] GetProp()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AbyssItem value = GetConfig().As<AbyssItem>().Value;
		return value.Prop();
	}

	public int GetBelongRole()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AbyssItem value = GetConfig().As<AbyssItem>().Value;
		return value.BelongLittleRole;
	}

	public bool GetCanRecovery()
	{
		if (RoleId <= 0)
		{
			return !GetIsLock();
		}
		return false;
	}

	public string GetFormationCoreBgPath()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable abyssQualityById = DangoAbyssConfig.Instance.GetAbyssQualityById(GetQuality());
		object obj;
		if (!abyssQualityById.HasValue)
		{
			obj = null;
		}
		else
		{
			AbyssQuality valueOrDefault = abyssQualityById.GetValueOrDefault();
			obj = valueOrDefault.AbyssCoreItemFormationBg;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetFormationBgPath()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable abyssQualityById = DangoAbyssConfig.Instance.GetAbyssQualityById(GetQuality());
		object obj;
		if (!abyssQualityById.HasValue)
		{
			obj = null;
		}
		else
		{
			AbyssQuality valueOrDefault = abyssQualityById.GetValueOrDefault();
			obj = valueOrDefault.AbyssItemFormationBg;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetFormationBgColor()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable abyssQualityById = DangoAbyssConfig.Instance.GetAbyssQualityById(GetQuality());
		object obj;
		if (!abyssQualityById.HasValue)
		{
			obj = null;
		}
		else
		{
			AbyssQuality valueOrDefault = abyssQualityById.GetValueOrDefault();
			obj = valueOrDefault.AbyssItemFormationBgColor;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public string GetPassiveSkillDesc()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AbyssItem value = GetConfig().As<AbyssItem>().Value;
		string passiveBuffShowDesc = value.PassiveBuffShowDesc;
		if (passiveBuffShowDesc == "")
		{
			return "";
		}
		string[] passiveSkillDescAdd = GetPassiveSkillDescAdd();
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(passiveBuffShowDesc, (string)null), passiveSkillDescAdd);
	}

	public string GetBgDesc()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AbyssItem value = GetConfig().As<AbyssItem>().Value;
		string bgDescription = value.BgDescription;
		if (bgDescription == "")
		{
			return "";
		}
		string[] passiveSkillDescAdd = GetPassiveSkillDescAdd();
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(bgDescription, (string)null), passiveSkillDescAdd);
	}

	private string[] GetPassiveSkillDescAdd()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		AbyssItem value = GetConfig().As<AbyssItem>().Value;
		if (value.LevelDescStrArray().Length > 0)
		{
			int num = 0;
			Nullable val = value.LevelDescStrArray(num);
			if (val.HasValue)
			{
				StringArray value2 = val.Value;
				int arrayStringLength = value2.ArrayStringLength;
				string[] array = new string[arrayStringLength];
				for (int i = 0; i < arrayStringLength; i++)
				{
					array[i] = value2.ArrayString(i);
				}
				return array;
			}
		}
		return Array.Empty<string>();
	}

	public override InventoryDefine.IItemViewDataInfo? GetItemViewDataInfo(ItemViewDefine.EItemOperationMode viewMode)
	{
		return null;
	}
}
