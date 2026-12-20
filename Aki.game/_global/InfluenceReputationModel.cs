using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;

[Model(0)]
public class InfluenceReputationModel : ModelBase
{
	private readonly Dictionary<int, InfluenceInstance> InfluenceInstanceMap = new Dictionary<int, InfluenceInstance>();

	private readonly HashSet<int> CountrySet = new HashSet<int>();

	private static InfluenceReputationModel? _Instance;

	public static InfluenceReputationModel Instance => _Instance;

	public void SetInfluenceInfoList(IReadOnlyList<OneInfluenceInfo> infoList)
	{
		foreach (OneInfluenceInfo info in infoList)
		{
			if (InfluenceInstanceMap.TryGetValue(info.InfluenceId, out InfluenceInstance value))
			{
				value.SetRelation((EInfluenceRelation)info.Relation);
				value.SetReceiveReward(info.RewardIndex);
			}
			else
			{
				InfluenceInstanceMap.Add(info.InfluenceId, new InfluenceInstance(info.InfluenceId, info.RewardIndex, info.Relation));
			}
			EventSystem.Instance.Emit(EEventName.RedDotInfluence, info.InfluenceId);
		}
	}

	public bool UpdateInfluenceRewardIndex(int id, int rewardIndex)
	{
		if (!InfluenceInstanceMap.TryGetValue(id, out InfluenceInstance value))
		{
			Log.Instance.Error((ELogModule)172, (ELogAuthor)10, "奖励获取有问题,当前客户端没有该势力数据", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
			return false;
		}
		value.SetReceiveReward(rewardIndex);
		return true;
	}

	public InfluenceInstance? GetInfluenceInstance(int id)
	{
		if (InfluenceInstanceMap.TryGetValue(id, out InfluenceInstance value))
		{
			return value;
		}
		return null;
	}

	public (bool IsAllReceived, IntPair Reward)? GetCanReceiveReward(int influenceId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (influenceId == 0)
		{
			return null;
		}
		Nullable influenceConfig = InfluenceConfig.Instance.GetInfluenceConfig(influenceId);
		InfluenceInstance influenceInstance = GetInfluenceInstance(influenceId);
		if (influenceInstance == null || !influenceConfig.HasValue)
		{
			return null;
		}
		Influence value = influenceConfig.Value;
		IntPair[] array = value.ReputationReward();
		int rewardIndex = influenceInstance.RewardIndex;
		int num = rewardIndex + 1;
		if (num >= 0 && num < array.Length)
		{
			return (false, array[num]);
		}
		if (num == array.Length && rewardIndex >= 0)
		{
			return (true, array[rewardIndex]);
		}
		return null;
	}

	public List<(int, int)> GetRewardList(int dropId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(dropId);
		List<(int, int)> list = new List<(int, int)>();
		if (dropPackage.HasValue)
		{
			DropPackage value = dropPackage.Value;
			foreach (KeyValuePair<int, int> item in value.DropPreview())
			{
				list.Add((item.Key, item.Value));
			}
		}
		return list;
	}

	public (int Current, int Max) GetReputationProgress(int influenceId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		Nullable influenceConfig = InfluenceConfig.Instance.GetInfluenceConfig(influenceId);
		if (influenceConfig.HasValue)
		{
			Influence value = influenceConfig.Value;
			IntPair[] array = value.ReputationItem();
			for (int i = 0; i < array.Length; i++)
			{
				IntPair val = array[i];
				num += val.Item2;
				int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(val.Item1);
				num2 += MathUtils.Instance.Clamp(itemCountByConfigId, 0, val.Item2);
			}
		}
		return (Current: num2, Max: num);
	}

	public void SetUnLockCountry(int[] unlockCountryList)
	{
		int i = 0;
		for (int num = unlockCountryList.Length; i < num; i++)
		{
			CountrySet.Add(unlockCountryList[i]);
		}
	}

	public int[] GetUnLockCountry()
	{
		int[] array = new int[CountrySet.Count];
		CountrySet.CopyTo(array);
		return array;
	}

	public bool IsCountryUnLock(int countryId)
	{
		return CountrySet.Contains(countryId);
	}

	public List<int> FilterUnLockInfluence(int[] influenceList, string filterText)
	{
		List<int> list = new List<int>();
		int i = 0;
		for (int num = influenceList.Length; i < num; i++)
		{
			int num2 = influenceList[i];
			if (num2 != 0 && InfluenceInstanceMap.ContainsKey(num2))
			{
				string influenceTitle = InfluenceConfig.Instance.GetInfluenceTitle(num2);
				if (new Regex(filterText, RegexOptions.IgnoreCase).Match(influenceTitle).Index >= 0)
				{
					list.Add(num2);
				}
			}
		}
		return list;
	}

	public InfluenceSearchData FilterUnLockInfluenceList(int[] countryIdList, string filterText)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		InfluenceSearchData result = new InfluenceSearchData
		{
			HasResult = false,
			InfluenceList = new List<(int, List<int>)>()
		};
		foreach (int num in countryIdList)
		{
			if (num != 0)
			{
				Nullable countryConfig = InfluenceConfig.Instance.GetCountryConfig(num);
				if (countryConfig.HasValue)
				{
					Country value = countryConfig.Value;
					List<int> list = FilterUnLockInfluence(value.Influences(), filterText);
					result.InfluenceList.Add((num, list));
					result.HasResult = result.HasResult || list.Count > 0;
				}
			}
		}
		return result;
	}

	public bool RedDotInfluenceRewardCondition(int influenceId)
	{
		(bool, IntPair)? canReceiveReward = GetCanReceiveReward(influenceId);
		if (!canReceiveReward.HasValue)
		{
			return false;
		}
		if (canReceiveReward.Value.Item1)
		{
			return false;
		}
		int item = GetReputationProgress(influenceId).Current;
		(bool, IntPair) value = canReceiveReward.Value;
		return item >= value.Item2.Item1;
	}

	public bool HasRedDotExcludeCurrentCountry(int currentCountryId)
	{
		foreach (int item in CountrySet)
		{
			if (item != currentCountryId && HasRedDotInCurrentCountry(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasRedDotInCurrentCountry(int countryId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable countryConfig = InfluenceConfig.Instance.GetCountryConfig(countryId);
		if (countryConfig.HasValue)
		{
			Country value = countryConfig.Value;
			int[] array = value.Influences();
			foreach (int influenceId in array)
			{
				if (RedDotInfluenceRewardCondition(influenceId))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static InfluenceReputationModel GetOrCreateInstance()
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
		_Instance = new InfluenceReputationModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InfluenceReputationModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
