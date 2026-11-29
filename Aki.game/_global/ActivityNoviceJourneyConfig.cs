using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;

[Config(0)]
public class ActivityNoviceJourneyConfig : ConfigBase
{
	private static ActivityNoviceJourneyConfig? _Instance;

	public static ActivityNoviceJourneyConfig Instance => _Instance;

	public NewbieCourse[]? GetNoticeJourneyConfigList()
	{
		return NoLinq.ToArray<NewbieCourse>((IEnumerable<NewbieCourse>)ConfigNewbieCourseAll.GetConfigList(true));
	}

	public IItemData[] GetRewardList(int dropId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(dropId);
		object obj;
		if (!dropPackage.HasValue)
		{
			obj = null;
		}
		else
		{
			DropPackage valueOrDefault = dropPackage.GetValueOrDefault();
			obj = valueOrDefault.DropPreview();
		}
		Dictionary<int, int> dictionary = (Dictionary<int, int>)obj;
		List<IItemData> list = new List<IItemData>();
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, int> item2 in dictionary)
			{
				ItemData item = new ItemData
				{
					ItemId = item2.Key,
					Count = item2.Value
				};
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public static ActivityNoviceJourneyConfig GetOrCreateInstance()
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
		_Instance = new ActivityNoviceJourneyConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityNoviceJourneyConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
