using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;

[Model(0)]
public class ActivityPreWarmModel : ModelBase
{
	private Dictionary<int, ActivityPreWarmCollectItemData> CollectItemDataMap = new Dictionary<int, ActivityPreWarmCollectItemData>();

	private static ActivityPreWarmModel? _Instance;

	public static ActivityPreWarmModel Instance => _Instance;

	public void CreateCollectItemData(int activityId)
	{
		for (int i = 1; i <= 7; i++)
		{
			ActivityPreWarmCollectItemData activityPreWarmCollectItemData = new ActivityPreWarmCollectItemData(activityId);
			activityPreWarmCollectItemData.SetId(i);
			CollectItemDataMap[i] = activityPreWarmCollectItemData;
		}
	}

	public ActivityPreWarmCollectItemData? GetCollectItemDataById(int id)
	{
		return CollectItemDataMap.GetValueOrDefault(id);
	}

	public int GetDefaultId()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Invalid comparison between Unknown and I4
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Invalid comparison between Unknown and I4
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Invalid comparison between Unknown and I4
		int num = 1;
		int num2 = 1;
		bool flag = false;
		bool flag2 = false;
		foreach (KeyValuePair<int, ActivityPreWarmCollectItemData> item in CollectItemDataMap)
		{
			int key = item.Key;
			Nullable questState = item.Value.GetQuestState();
			num = Math.Min(num, key);
			num2 = Math.Max(num2, key);
			if ((int)questState.GetValueOrDefault() == 2)
			{
				return key;
			}
			if ((int)questState.GetValueOrDefault() != 3)
			{
				flag = true;
			}
			if (questState != (Nullable)0 && (int)questState.GetValueOrDefault() != 1)
			{
				flag2 = true;
			}
		}
		if (!flag)
		{
			return num2;
		}
		return num;
	}

	public int GetLastFinishedId()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		int result = 1;
		foreach (KeyValuePair<int, ActivityPreWarmCollectItemData> item in CollectItemDataMap)
		{
			int key = item.Key;
			if ((int)item.Value.GetQuestState().GetValueOrDefault() == 3)
			{
				result = key;
				continue;
			}
			break;
		}
		return result;
	}

	public int? GetProgressId()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Invalid comparison between Unknown and I4
		int? result = null;
		foreach (KeyValuePair<int, ActivityPreWarmCollectItemData> item in CollectItemDataMap)
		{
			int key = item.Key;
			if ((int)item.Value.GetQuestState().GetValueOrDefault() == 2)
			{
				result = key;
				return result;
			}
		}
		return result;
	}

	public Dictionary<int, ActivityPreWarmCollectItemData> GetAllCollectItemData()
	{
		return CollectItemDataMap;
	}

	public bool IsHasQuest(int questId)
	{
		foreach (ActivityPreWarmCollectItemData value in CollectItemDataMap.Values)
		{
			if (value.GetQuestId() == questId)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAllFinish()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		foreach (ActivityPreWarmCollectItemData value in CollectItemDataMap.Values)
		{
			if ((int)value.GetQuestState().GetValueOrDefault() != 3)
			{
				return false;
			}
		}
		return true;
	}

	protected override bool OnClear()
	{
		CollectItemDataMap.Clear();
		return true;
	}

	public static ActivityPreWarmModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ActivityPreWarmModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityPreWarmModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
