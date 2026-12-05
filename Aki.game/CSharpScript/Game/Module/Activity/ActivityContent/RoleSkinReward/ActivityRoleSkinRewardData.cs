using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RoleSkinReward;

public class ActivityRoleSkinRewardData : ActivityBaseData
{
	private readonly Dictionary<int, SkinRewardActivityRewardState> SkinRewardData = new Dictionary<int, SkinRewardActivityRewardState>();

	protected override void PhraseEx(ActivityData data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		SkinRewardActivityData skinRewardActivityData = data.SkinRewardActivityData;
		foreach (SkinRewardActivityRewardInfo item in (skinRewardActivityData != null) ? skinRewardActivityData.RewardInfos : null)
		{
			SkinRewardData[item.ConfigId] = item.State;
		}
	}

	public void UpdateSkinRewardState(int configId, SkinRewardActivityRewardState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SkinRewardData[configId] = state;
	}

	public Nullable GetSkinRewardState(int configId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (SkinRewardData.TryGetValue(configId, out var value))
		{
			return value;
		}
		return null;
	}

	public bool CheckTransitionCondition(int configId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		if (SkinRewardData.TryGetValue(configId, out var value))
		{
			return (int)value == 0;
		}
		return false;
	}

	public bool CheckRewarded(int configId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		if (SkinRewardData.TryGetValue(configId, out var value))
		{
			return (int)value == 2;
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		int activityId = ActivityRoleSkinRewardController.Instance.ActivityId;
		Nullable activityConfig = ActivityRoleSkinRewardConfig.Instance.GetActivityConfig(activityId);
		Dictionary<int, SkinRewardActivityRewardState> skinRewardData = SkinRewardData;
		SkinRewardActivityReward value = activityConfig.Value;
		if (skinRewardData.TryGetValue(value.Id, out var value2))
		{
			return (int)value2 == 2;
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		int activityId = ActivityRoleSkinRewardController.Instance.ActivityId;
		Nullable activityConfig = ActivityRoleSkinRewardConfig.Instance.GetActivityConfig(activityId);
		Dictionary<int, SkinRewardActivityRewardState> skinRewardData = SkinRewardData;
		SkinRewardActivityReward value = activityConfig.Value;
		if (skinRewardData.TryGetValue(value.Id, out var value2))
		{
			return (int)value2 == 1;
		}
		return false;
	}
}
