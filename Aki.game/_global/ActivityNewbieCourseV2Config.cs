using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;

[Config(0)]
public class ActivityNewbieCourseV2Config : ConfigBase
{
	private static ActivityNewbieCourseV2Config? _Instance;

	public static ActivityNewbieCourseV2Config Instance => _Instance;

	public IReadOnlyList<NewbieCourseV2> GetConfigList(int activityId = 0)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewbieCourseV2> readOnlyList = ConfigNewbieCourseV2All.GetConfigList(true) ?? Array.Empty<NewbieCourseV2>();
		if (activityId > 0)
		{
			List<NewbieCourseV2> list = new List<NewbieCourseV2>();
			foreach (NewbieCourseV2 item in readOnlyList)
			{
				NewbieCourseV2 current = item;
				if (current.ActivityId == activityId)
				{
					list.Add(current);
				}
			}
			IReadOnlyList<NewbieCourseV2> readOnlyList2;
			if (list.Count <= 0)
			{
				readOnlyList2 = readOnlyList;
			}
			else
			{
				IReadOnlyList<NewbieCourseV2> readOnlyList3 = list;
				readOnlyList2 = readOnlyList3;
			}
			readOnlyList = readOnlyList2;
		}
		return NoLinq.OrderByThenByToList<NewbieCourseV2, int, int>((IEnumerable<NewbieCourseV2>)readOnlyList, (Func<NewbieCourseV2, int>)((NewbieCourseV2 config) => config.TargetLevel), (Func<NewbieCourseV2, int>)((NewbieCourseV2 config) => config.Id));
	}

	public ItemData[] GetRewardList(int dropId)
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
		List<ItemData> list = new List<ItemData>();
		if (dictionary == null)
		{
			return list.ToArray();
		}
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			ItemData item = new ItemData
			{
				ItemId = item2.Key,
				Count = item2.Value
			};
			list.Add(item);
		}
		return list.ToArray();
	}

	public int[] GetWeaponPreviewIdsForActivity(int activityId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (NewbieCourseV2 config in GetConfigList(activityId))
		{
			NewbieCourseV2 current = config;
			list.AddRange(current.GetWeaponPreviewListBytes());
		}
		return list.ToArray();
	}

	public static ActivityNewbieCourseV2Config GetOrCreateInstance()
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
		_Instance = new ActivityNewbieCourseV2Config();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityNewbieCourseV2Config()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
