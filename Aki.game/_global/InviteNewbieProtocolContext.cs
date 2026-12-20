using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class InviteNewbieProtocolContext : ActivityBaseData
{
	private const int CLICKKEY = 1;

	private string? InviteCodeInternal;

	private bool RedDotInternal;

	private bool CurrentLoginClickState;

	public bool RewardClaimState;

	public int Score;

	protected readonly InviteNewbieModel? AttachedModel;

	public string? InviteCode
	{
		get
		{
			return InviteCodeInternal;
		}
		set
		{
			InviteCodeInternal = value;
			EventSystem.Instance.Emit(EEventName.InviteNewbieInviteCodeChanged, value);
			Log.Instance.Info((ELogModule)241, (ELogAuthor)65, "邀请码变更", new ReadOnlySpan<(string, object)>(("InviteCode", (object)value)));
		}
	}

	public string? BgPath
	{
		get
		{
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = ConfigH5CircumUrlById.GetConfig(Id, true);
			if (!config.HasValue)
			{
				return null;
			}
			H5CircumUrl valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.BgPath;
		}
	}

	public InviteNewbieProtocolContext(InviteNewbieModel model)
	{
		AttachedModel = model;
	}

	public void Dispose()
	{
	}

	protected override bool GetExDataFinishShowState()
	{
		return RewardClaimState;
	}

	protected override void PhraseEx(ActivityData data)
	{
		H5CircumFluenceActivityData h5CircumFluenceData = data.H5CircumFluenceData;
		if (h5CircumFluenceData != null)
		{
			InviteCode = h5CircumFluenceData.InviteCode;
			Score = h5CircumFluenceData.Score;
			RewardClaimState = h5CircumFluenceData.AllRewardClaimed;
			ChangeServerRedDotState(h5CircumFluenceData.RedDot);
		}
	}

	public void SetCurrentLoginClickState(bool state)
	{
		CurrentLoginClickState = state;
	}

	public bool GetClickRedDotState()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, 0, 0) == 0;
	}

	public void SaveClickRedDotState()
	{
		ActivityModel.Instance.SaveActivityData(Id, 1, 0, 0, 1);
	}

	public void ChangeServerRedDotState(bool state)
	{
		RedDotInternal = state;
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
}
