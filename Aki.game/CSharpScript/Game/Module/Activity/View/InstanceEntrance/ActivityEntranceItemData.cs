using System;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.View.InstanceEntrance;

public class ActivityEntranceItemData
{
	public ActivityEntranceSelectItemBaseData? MainData;

	public ActivityEntranceSelectItemSubData? SubData;

	public int GetSelectDataIndex()
	{
		return ((MainData != null) ? MainData : SubData)?.GetDataIndex() ?? 0;
	}

	public int GetSelectUiLogicIndex()
	{
		return ((MainData != null) ? MainData : SubData)?.GetUiLogicIndex() ?? 0;
	}

	public bool GetLockState()
	{
		return ((MainData != null) ? MainData : SubData)?.GetLockState() ?? false;
	}

	public string GetUnLockDesc()
	{
		ActivityEntranceSelectItemBaseData activityEntranceSelectItemBaseData = ((MainData != null) ? MainData : SubData);
		if (activityEntranceSelectItemBaseData != null)
		{
			return activityEntranceSelectItemBaseData.GetUnlockDesc();
		}
		return string.Empty;
	}

	public int GetStyle()
	{
		if (MainData != null)
		{
			return 0;
		}
		return 1;
	}

	public bool GetSelectState()
	{
		return ((MainData != null) ? MainData : SubData)?.GetSelectState() ?? false;
	}

	public bool GetFinishState()
	{
		return ((MainData != null) ? MainData : SubData)?.GetFinishState() ?? false;
	}

	public int GetInstanceDungeonId()
	{
		return ((MainData != null) ? MainData : SubData)?.GetInstanceDungeonId() ?? 0;
	}

	public string GetDesc()
	{
		ActivityEntranceSelectItemBaseData activityEntranceSelectItemBaseData = ((MainData != null) ? MainData : SubData);
		if (activityEntranceSelectItemBaseData != null)
		{
			return activityEntranceSelectItemBaseData.GetDesc();
		}
		return string.Empty;
	}

	public bool HaveChildData()
	{
		if (MainData != null)
		{
			ActivityEntranceSelectItemSubData[] subDataList = MainData.GetSubDataList();
			if (subDataList == null)
			{
				return false;
			}
			return subDataList.Length != 0;
		}
		return false;
	}

	public Nullable GetInstanceConfig()
	{
		int instanceDungeonId = GetInstanceDungeonId();
		if (instanceDungeonId == 0)
		{
			return null;
		}
		return InstanceDungeonConfig.Instance.GetConfig(instanceDungeonId);
	}

	public string GetInstanceDifficultIconPath()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceConfig = GetInstanceConfig();
		object obj;
		if (!instanceConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = instanceConfig.GetValueOrDefault();
			obj = valueOrDefault.DifficultyIcon;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	public string GetInstanceName()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceConfig = GetInstanceConfig();
		object obj;
		if (!instanceConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = instanceConfig.GetValueOrDefault();
			obj = valueOrDefault.MapName;
		}
		string text = (string)obj;
		if (!string.IsNullOrEmpty(text))
		{
			return ConfigMultiTextLang.GetLocalTextNew(text, (string)null);
		}
		return string.Empty;
	}

	public Action<int>? GetSelectCallBack()
	{
		return ((MainData != null) ? MainData : SubData)?.GetClickCallBack();
	}

	public bool GetRedDotState()
	{
		return ((MainData != null) ? MainData : SubData)?.GetRedDotState() ?? false;
	}

	public int GetRecommendLevel()
	{
		return ((MainData != null) ? MainData : SubData)?.GetRecommendLevel() ?? 0;
	}

	public string GetSubTitle()
	{
		ActivityEntranceSelectItemBaseData activityEntranceSelectItemBaseData = ((MainData != null) ? MainData : SubData);
		if (activityEntranceSelectItemBaseData != null)
		{
			return activityEntranceSelectItemBaseData.GetSubTitle();
		}
		return string.Empty;
	}

	public int GetDefaultDifficultIndex()
	{
		return ((MainData != null) ? MainData : SubData)?.GetDefaultDifficultIndex() ?? 0;
	}

	public string GetBgPath()
	{
		ActivityEntranceSelectItemBaseData activityEntranceSelectItemBaseData = ((MainData != null) ? MainData : SubData);
		if (activityEntranceSelectItemBaseData != null)
		{
			return activityEntranceSelectItemBaseData.GetBgPath();
		}
		return string.Empty;
	}
}
