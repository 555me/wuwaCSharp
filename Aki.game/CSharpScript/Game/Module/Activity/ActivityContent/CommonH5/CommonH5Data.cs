using System;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CommonH5;

public class CommonH5Data : ActivityBaseData
{
	public string? GmUrl;

	private bool RedDotInternal;

	private bool CurrentLoginClickState;

	private bool RewardClaimState;

	private const int CLICKKEY = 1;

	protected override void PhraseEx(ActivityData data)
	{
		H5ViewActivityData h5ViewActivityData = data.H5ViewActivityData;
		if (h5ViewActivityData != null)
		{
			ChangeServerRedDotState(h5ViewActivityData.RedDot);
			RewardClaimState = h5ViewActivityData.AllRewardClaimed;
		}
	}

	public string GetBgPrefabPath()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigH5JumpActivityById.GetConfig(Id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			H5JumpActivity valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.BgPath;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public void ChangeServerRedDotState(bool state)
	{
		RedDotInternal = state;
	}

	public bool GetRewardClaimState()
	{
		return RewardClaimState;
	}

	public bool GetClickRedDotState()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, 0, 0) == 0;
	}

	public void SetCurrentLoginClickState(bool state)
	{
		CurrentLoginClickState = state;
	}

	public void SaveClickRedDotState()
	{
		ActivityModel.Instance.SaveActivityData(Id, 1, 0, 0, 1);
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!GetClickRedDotState())
		{
			if (RedDotInternal)
			{
				return !CurrentLoginClickState;
			}
			return false;
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		return RewardClaimState;
	}

	public string? GetRootUrl()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		if (GmUrl != null && GmUrl != "")
		{
			return GmUrl;
		}
		Nullable config = ConfigH5JumpActivityById.GetConfig(Id, true);
		H5JumpActivity valueOrDefault;
		if (!KuroSdkController.Instance.GetIfGlobalSdk())
		{
			if (!config.HasValue)
			{
				return null;
			}
			valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.CNRootUrl;
		}
		if (!config.HasValue)
		{
			return null;
		}
		valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.OverseaRootUrl;
	}
}
