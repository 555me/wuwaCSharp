using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ActivityNoviceJourneyData : ActivityBaseData
{
	private readonly HashSet<int> ReceivedSet = new HashSet<int>();

	public override bool GetExDataRedPointShowState()
	{
		return CheckHasCanReceive();
	}

	protected override void PhraseEx(ActivityData data)
	{
		NewBieCourseActivity newBieCourseActivity = data.NewBieCourseActivity;
		SetReceiveData((IReadOnlyList<int>)newBieCourseActivity.HadTakeReward);
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		NewbieCourse[] noticeJourneyConfigList = ActivityNoviceJourneyConfig.Instance.GetNoticeJourneyConfigList();
		for (int i = 0; i < noticeJourneyConfigList.Length; i++)
		{
			NewbieCourse val = noticeJourneyConfigList[i];
			if (GetRewardStateByLevel(val.Id) != NoviceJourneyDefine.EItemState.HasReceived)
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckHasCanReceive()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		NewbieCourse[] noticeJourneyConfigList = ActivityNoviceJourneyConfig.Instance.GetNoticeJourneyConfigList();
		for (int i = 0; i < noticeJourneyConfigList.Length; i++)
		{
			NewbieCourse val = noticeJourneyConfigList[i];
			if (GetRewardStateByLevel(val.Id) == NoviceJourneyDefine.EItemState.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	public void SetReceiveData(IReadOnlyList<int> receivedList)
	{
		foreach (int received in receivedList)
		{
			ReceivedSet.Add(received);
		}
	}

	public void AddReceivedData(int level)
	{
		ReceivedSet.Add(level);
		EventSystem.Instance.Emit(EEventName.NoticeJourneyReceive, level);
	}

	public bool CheckRewardReceived(int level)
	{
		return ReceivedSet.Contains(level);
	}

	public NoviceJourneyDefine.EItemState GetRewardStateByLevel(int level)
	{
		if (PlayerInfoModel.Instance.GetPlayerLevel() < level)
		{
			return NoviceJourneyDefine.EItemState.Unaccomplished;
		}
		if (!CheckRewardReceived(level))
		{
			return NoviceJourneyDefine.EItemState.CanReceive;
		}
		return NoviceJourneyDefine.EItemState.HasReceived;
	}
}
