using System;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Skin;

public class FlySkinGridData
{
	public readonly int SkinId;

	public readonly int RoleDataId;

	public readonly EFlySkinType SkinType;

	public readonly Nullable SkinConfig;

	public bool IsEmptyData => SkinId == 0;

	public FlySkinGridData(int skinId, int roleDataId, EFlySkinType skinType, Nullable skinConfig = null)
	{
		SkinId = skinId;
		RoleDataId = roleDataId;
		SkinType = skinType;
		SkinConfig = skinConfig;
	}

	public bool GetIsLock()
	{
		if (IsEmptyData)
		{
			return false;
		}
		return InventoryModel.Instance.GetItemCountByConfigId(SkinId) <= 0;
	}

	public bool IsCurrentEquipSkinId()
	{
		return FlySkinModel.Instance.GetRoleEquipFlySkinId(RoleDataId, SkinType) == SkinId;
	}

	public string GetName()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (IsEmptyData)
		{
			return CSharpScript.Game.Module.Skin.SkinConfig.Instance.GetDefaultFlySkinName(SkinType);
		}
		FlySkinConfig value = SkinConfig.Value;
		return value.Name;
	}

	public string GetTypeDescription()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (IsEmptyData)
		{
			return CSharpScript.Game.Module.Skin.SkinConfig.Instance.GetDefaultFlySkinTypeDescription(SkinType);
		}
		FlySkinConfig value = SkinConfig.Value;
		return value.TypeDescription;
	}

	public string GetDescription()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (IsEmptyData)
		{
			return CSharpScript.Game.Module.Skin.SkinConfig.Instance.GetDefaultFlySkinDescription(SkinType);
		}
		FlySkinConfig value = SkinConfig.Value;
		return value.BgDescription;
	}

	public int GetModelId()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (IsEmptyData)
		{
			return CSharpScript.Game.Module.Skin.SkinConfig.Instance.GetDefaultFlySkinModelId(SkinType);
		}
		FlySkinConfig value = SkinConfig.Value;
		return value.ModelId;
	}

	public string GetStandAnimPath()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (IsEmptyData)
		{
			return CSharpScript.Game.Module.Skin.SkinConfig.Instance.GetDefaultFlySkinStandAnimPath(SkinType);
		}
		FlySkinConfig value = SkinConfig.Value;
		return value.StandAnim;
	}

	public bool GetIsNew()
	{
		if (IsEmptyData)
		{
			return false;
		}
		return NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.FlySkinRedDot, SkinId);
	}
}
