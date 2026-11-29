using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;

public class ActivityDirectTrainData : ActivityBaseData
{
	public bool IsFinished;

	private bool? HaveDisplayedGotoRedDotInner;

	public bool HaveDisplayedGotoRedDot
	{
		get
		{
			if (!HaveDisplayedGotoRedDotInner.HasValue)
			{
				HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.DirectTrainGotoRedDotHaveDisplayedByActId) ?? new HashSet<int>();
				HaveDisplayedGotoRedDotInner = hashSet.Contains(Id);
			}
			return HaveDisplayedGotoRedDotInner.Value;
		}
		set
		{
			if (HaveDisplayedGotoRedDotInner != value)
			{
				if (IsUnLock() || ActivityDirectTrainHelper.IsProOpen)
				{
					HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.DirectTrainGotoRedDotHaveDisplayedByActId) ?? new HashSet<int>();
					if (value)
					{
						hashSet.Add(Id);
					}
					else
					{
						hashSet.Remove(Id);
					}
					LocalStorage.SetPlayer(ELocalStoragePlayerKey.DirectTrainGotoRedDotHaveDisplayedByActId, hashSet);
				}
				EventSystem.Instance.Emit(EEventName.ActivityDirectTrainRedDotUpdate, Id);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
			}
			HaveDisplayedGotoRedDotInner = value;
		}
	}

	public override bool RedPointShowState => false;

	protected override void PhraseEx(ActivityData data)
	{
		ThroughTrainActivityData throughTrainActivityData = data.ThroughTrainActivityData;
		if (throughTrainActivityData != null)
		{
			IsFinished = throughTrainActivityData.IsFinish;
		}
		EventSystem.Instance.Emit(EEventName.ActivityDirectTrainDataUpdate);
		EventSystem.Instance.Emit(EEventName.ActivityDirectTrainRedDotUpdate, Id);
	}

	protected override bool GetExDataFinishShowState()
	{
		return IsFinished;
	}
}
