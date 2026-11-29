using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Google.Protobuf.Collections;

public class ActivityNewbieCourseV2Data : ActivityBaseData
{
	private readonly HashSet<int> ReceivedSet = new HashSet<int>();

	private long ProtocolBeginOpenTime;

	protected override void OnInit(ActivityData data)
	{
		UpdateProtocolBeginOpenTime(data);
	}

	protected override void PhraseEx(ActivityData data)
	{
		UpdateProtocolBeginOpenTime(data);
		ReceivedSet.Clear();
		NewbieCourseV2ActivityPb newbieCourseV2ActivityPb = data.NewbieCourseV2ActivityPb;
		RepeatedField<int> val = ((newbieCourseV2ActivityPb != null) ? newbieCourseV2ActivityPb.HadTakeReward : null);
		SetReceiveData((val == null) ? new List<int>() : new List<int>((IEnumerable<int>)val));
	}

	private void UpdateProtocolBeginOpenTime(ActivityData data)
	{
		NewbieCourseV2ActivityPb newbieCourseV2ActivityPb = data.NewbieCourseV2ActivityPb;
		if (newbieCourseV2ActivityPb != null)
		{
			ProtocolBeginOpenTime = MathUtils.Instance.LongToBigInt(newbieCourseV2ActivityPb.BeginOpenTime);
		}
		else if (data.BeginOpenTime != 0L)
		{
			ProtocolBeginOpenTime = MathUtils.Instance.LongToBigInt(data.BeginOpenTime);
		}
		else
		{
			ProtocolBeginOpenTime = 0L;
		}
	}

	public override long GetProtocolBeginOpenTime()
	{
		return ProtocolBeginOpenTime;
	}

	public override bool GetExDataRedPointShowState()
	{
		return CheckHasCanReceive();
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewbieCourseV2> configList = ActivityNewbieCourseV2Config.Instance.GetConfigList(Id);
		if (configList.Count <= 0)
		{
			return false;
		}
		foreach (NewbieCourseV2 item in configList)
		{
			NewbieCourseV2 current = item;
			if (GetRewardState(current.TargetLevel) != ENewbieCourseV2ItemState.HasReceived)
			{
				return false;
			}
		}
		return true;
	}

	public void SetReceiveData(IReadOnlyList<int> receivedList)
	{
		ReceivedSet.Clear();
		foreach (int received in receivedList)
		{
			ReceivedSet.Add(received);
		}
	}

	public void AddReceivedData(int level)
	{
		ReceivedSet.Add(level);
	}

	public ENewbieCourseV2ItemState GetRewardState(int targetLevel)
	{
		if (PlayerInfoModel.Instance.GetPlayerLevel() < targetLevel)
		{
			return ENewbieCourseV2ItemState.Unaccomplished;
		}
		if (ReceivedSet.Contains(targetLevel))
		{
			return ENewbieCourseV2ItemState.HasReceived;
		}
		return ENewbieCourseV2ItemState.CanReceive;
	}

	private bool CheckHasCanReceive()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		foreach (NewbieCourseV2 config in ActivityNewbieCourseV2Config.Instance.GetConfigList(Id))
		{
			NewbieCourseV2 current = config;
			if (GetRewardState(current.TargetLevel) == ENewbieCourseV2ItemState.CanReceive)
			{
				return true;
			}
		}
		return false;
	}
}
