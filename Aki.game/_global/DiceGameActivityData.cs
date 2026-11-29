using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class DiceGameActivityData : ActivityBaseData
{
	private DiceGameViewData? ViewData;

	internal int StorageSlot { get; private set; }

	protected override void OnInit(ActivityData data)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable activity = DiceGameConfig.Instance.GetActivity(Id);
		int storageSlot;
		if (!activity.HasValue)
		{
			storageSlot = 0;
		}
		else
		{
			DiceGameActivity valueOrDefault = activity.GetValueOrDefault();
			storageSlot = valueOrDefault.UniqueId;
		}
		StorageSlot = storageSlot;
		ReplaceViewData(data);
	}

	protected override void PhraseEx(ActivityData data)
	{
		ReplaceViewData(data);
	}

	private void ReplaceViewData(ActivityData data)
	{
		DiceGameActivityData diceGameActivityData = data.DiceGameActivityData;
		ApplyActivityInfo(diceGameActivityData);
	}

	internal void ApplyActivityInfo(DiceGameActivityData? activityInfo)
	{
		if (activityInfo != null)
		{
			ActivityModel.Instance.SetBpData(Id, activityInfo.BpInfo, (IEnumerable<ConditionTask>?)activityInfo.Tasks);
			SetViewData(new DiceGameViewData(activityInfo));
		}
	}

	public DiceGameViewData? GetViewData()
	{
		return ViewData;
	}

	internal void SetViewData(DiceGameViewData? viewData)
	{
		if (ViewData != viewData)
		{
			ViewData = viewData;
			DiceGameModel.Instance.NotifyViewDataChanged(Id, viewData);
		}
	}

	public void ClearViewData()
	{
		SetViewData(null);
	}

	public override bool GetExDataRedPointShowState()
	{
		return DiceGameModel.Instance.HasRedDot(Id);
	}

	public override bool GetExternalButtonRedPointState()
	{
		return DiceGameModel.Instance.HasRedDot(Id);
	}
}
