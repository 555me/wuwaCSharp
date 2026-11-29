using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolRewardCenter : Singleton
{
	private static SolarSchoolRewardCenter? _instance;

	private static SolarSchoolGamePlayModel Model => SolarSchoolGamePlayModel.Instance;

	public static SolarSchoolRewardCenter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SolarSchoolRewardCenter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public bool TryGiveReward(int rewardGroupId)
	{
		if (TryGiveReward(rewardGroupId, out string error))
		{
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("rewardGroupId", rewardGroupId);
		buffer[1] = ("error", error);
		instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 发奖失败", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	public bool TryGiveReward(int rewardGroupId, out string error)
	{
		return TryGiveReward(rewardGroupId, 0, out error);
	}

	public bool TryGiveReward(int rewardGroupId, int valueBonus, out string error)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!TryGetGroupRewards(rewardGroupId, out List<SolarSchoolReward> rewards, out error))
		{
			return false;
		}
		List<SolarSchoolRewardValue> list = new List<SolarSchoolRewardValue>();
		foreach (SolarSchoolReward item in rewards)
		{
			SolarSchoolRewardValue solarSchoolRewardValue = ToValue(item);
			List<SolarSchoolRewardValue> list2 = list;
			list2.Add(solarSchoolRewardValue with
			{
				Value = solarSchoolRewardValue.RewardType switch
				{
					ESolarSchoolRewardType.Buff => solarSchoolRewardValue.Value, 
					ESolarSchoolRewardType.PlayerAttr => solarSchoolRewardValue.Value + valueBonus, 
					ESolarSchoolRewardType.RoleFavor => solarSchoolRewardValue.Value + valueBonus, 
					ESolarSchoolRewardType.Item => solarSchoolRewardValue.Value + valueBonus, 
					_ => solarSchoolRewardValue.Value, 
				}
			});
		}
		return TryGiveReward(list, out error);
	}

	public bool TryGiveReward(IReadOnlyList<SolarSchoolReward> rewards, out string error)
	{
		return TryGiveReward(ToValueList(rewards), out error);
	}

	private bool TryGiveReward(IReadOnlyList<SolarSchoolRewardValue> rewards, out string error)
	{
		if (!CanGiveReward(rewards, out error))
		{
			return false;
		}
		foreach (SolarSchoolRewardValue reward in rewards)
		{
			if (!Apply(reward))
			{
				error = $"奖励应用失败：{reward.Id}";
				return false;
			}
		}
		return true;
	}

	public bool TryGiveWeeklyReward(int rewardGroupId, out string error)
	{
		if (!TryGetGroupRewards(rewardGroupId, out List<SolarSchoolReward> rewards, out error))
		{
			return false;
		}
		List<SolarSchoolRewardValue> list = ToValueList(rewards);
		foreach (SolarSchoolRewardValue item in list)
		{
			if (item.RewardType != ESolarSchoolRewardType.PlayerAttr)
			{
				error = "周奖励组只允许 PlayerAttr";
				return false;
			}
		}
		return TryGiveReward(list, out error);
	}

	public bool CanGiveReward(int rewardGroupId, out string error)
	{
		if (TryGetGroupRewards(rewardGroupId, out List<SolarSchoolReward> rewards, out error))
		{
			return CanGiveReward(rewards, out error);
		}
		return false;
	}

	public bool CanGiveReward(IReadOnlyList<SolarSchoolReward> rewards, out string error)
	{
		if (rewards == null)
		{
			return CanGiveReward(Array.Empty<SolarSchoolRewardValue>(), out error);
		}
		return CanGiveReward(ToValueList(rewards), out error);
	}

	private bool CanGiveReward(IReadOnlyList<SolarSchoolRewardValue> rewards, out string error)
	{
		if (!Model.IsInGamePlay)
		{
			error = "当前不在第二索拉学院局内";
			return false;
		}
		if (rewards == null || rewards.Count == 0)
		{
			error = "奖励明细为空";
			return false;
		}
		foreach (SolarSchoolRewardValue reward in rewards)
		{
			if (!IsValid(reward))
			{
				error = $"奖励明细校验失败：{reward.Id}";
				return false;
			}
		}
		error = "";
		return true;
	}

	public List<SolarSchoolReward> GetRewardPreview(int rewardGroupId)
	{
		TryGetGroupRewards(rewardGroupId, out List<SolarSchoolReward> rewards, out string _);
		return rewards;
	}

	public bool TryGetPermanentBuffRewardIds(int rewardGroupId, out List<int> buffIds, out string error)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		buffIds = new List<int>();
		if (!TryGetGroupRewards(rewardGroupId, out List<SolarSchoolReward> rewards, out error) || !CanGiveReward(rewards, out error))
		{
			return false;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (SolarSchoolReward item in rewards)
		{
			SolarSchoolReward current = item;
			if (current.RewardType != 4)
			{
				continue;
			}
			Nullable buff = SolarSchoolConfig.Instance.GetBuff(current.TargetId);
			if (buff.HasValue)
			{
				SolarSchoolBuff value = buff.Value;
				if (value.DurationDays == -1)
				{
					hashSet.Add(current.TargetId);
				}
			}
		}
		buffIds.AddRange(hashSet);
		buffIds.Sort();
		error = string.Empty;
		return true;
	}

	private bool TryGetGroupRewards(int rewardGroupId, out List<SolarSchoolReward> rewards, out string error)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		rewards = new List<SolarSchoolReward>();
		if (rewardGroupId <= 0)
		{
			error = "奖励组 Id 必须大于 0";
			return false;
		}
		Nullable rewards2 = SolarSchoolConfig.Instance.GetRewards(rewardGroupId);
		if (!rewards2.HasValue)
		{
			error = $"未找到奖励组配置：{rewardGroupId}";
			return false;
		}
		SolarSchoolRewards value = rewards2.Value;
		int[] rewardIdsArray = value.GetRewardIdsArray();
		if (rewardIdsArray == null || rewardIdsArray.Length == 0)
		{
			error = $"奖励组未配置奖励明细：{rewardGroupId}";
			return false;
		}
		int[] array = rewardIdsArray;
		foreach (int num in array)
		{
			Nullable reward = SolarSchoolConfig.Instance.GetReward(num);
			if (!reward.HasValue)
			{
				rewards.Clear();
				error = $"奖励组引用了不存在的奖励明细：{num}";
				return false;
			}
			rewards.Add(reward.Value);
		}
		error = "";
		return true;
	}

	private List<SolarSchoolRewardValue> ToValueList(IReadOnlyList<SolarSchoolReward> rewards)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolRewardValue> list = new List<SolarSchoolRewardValue>();
		foreach (SolarSchoolReward reward in rewards)
		{
			list.Add(ToValue(reward));
		}
		return list;
	}

	private SolarSchoolRewardValue ToValue(SolarSchoolReward reward)
	{
		return new SolarSchoolRewardValue(reward.Id, (ESolarSchoolRewardType)reward.RewardType, reward.TargetId, reward.Value);
	}

	private bool IsValid(SolarSchoolRewardValue reward)
	{
		if (reward.TargetId <= 0)
		{
			return false;
		}
		ESolarSchoolSecondAttr attr;
		return reward.RewardType switch
		{
			ESolarSchoolRewardType.PlayerAttr => TryGetAttr(reward.TargetId, out attr), 
			ESolarSchoolRewardType.RoleFavor => IsRoleValid(reward.TargetId), 
			ESolarSchoolRewardType.Item => reward.Value > 0 && IsItemValid(reward.TargetId), 
			ESolarSchoolRewardType.Buff => IsBuffRewardValid(reward), 
			_ => false, 
		};
	}

	private bool TryGetAttr(int attrConfigId, out ESolarSchoolSecondAttr attr)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		attr = ESolarSchoolSecondAttr.None;
		Nullable attr2 = SolarSchoolConfig.Instance.GetAttr(attrConfigId);
		if (attr2.HasValue)
		{
			SolarSchoolAttr value = attr2.Value;
			if (value.ActivityId == Model.ActivityId)
			{
				value = attr2.Value;
				attr = (ESolarSchoolSecondAttr)value.AttrType;
				if (attr != ESolarSchoolSecondAttr.None)
				{
					return Enum.IsDefined(attr);
				}
				return false;
			}
		}
		return false;
	}

	private bool IsRoleValid(int roleId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable role = SolarSchoolConfig.Instance.GetRole(roleId);
		if (role.HasValue)
		{
			SolarSchoolRole value = role.Value;
			if (value.ActivityId == Model.ActivityId)
			{
				return Model.FriendData.IsRoleUnlocked(roleId);
			}
		}
		return false;
	}

	private bool IsItemValid(int itemId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Nullable item = SolarSchoolConfig.Instance.GetItem(itemId);
		if (item.HasValue)
		{
			SolarSchoolItem value = item.Value;
			if (value.ActivityId == Model.ActivityId)
			{
				value = item.Value;
				return value.StackLimit > 0;
			}
		}
		return false;
	}

	private bool IsBuffRewardValid(SolarSchoolRewardValue reward)
	{
		string error;
		return Model.CanAddBuff(reward.TargetId, out error);
	}

	private bool Apply(SolarSchoolRewardValue reward)
	{
		switch (reward.RewardType)
		{
		case ESolarSchoolRewardType.PlayerAttr:
			return ApplyPlayerAttr(reward);
		case ESolarSchoolRewardType.RoleFavor:
			if (!IsRoleValid(reward.TargetId))
			{
				return false;
			}
			Model.AddFavor(reward.TargetId, reward.Value);
			return true;
		case ESolarSchoolRewardType.Item:
			if (reward.Value <= 0 || !IsItemValid(reward.TargetId))
			{
				return false;
			}
			Model.AddItem(reward.TargetId, reward.Value);
			return true;
		case ESolarSchoolRewardType.Buff:
			return Model.AddBuff(reward.TargetId);
		default:
			return false;
		}
	}

	private bool ApplyPlayerAttr(SolarSchoolRewardValue reward)
	{
		if (!TryGetAttr(reward.TargetId, out var attr))
		{
			return false;
		}
		Model.PlayerData.SetAttr(attr, Model.PlayerData.GetBaseAttr(attr) + reward.Value);
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SolarSchoolRewardCenter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static SolarSchoolRewardCenter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
