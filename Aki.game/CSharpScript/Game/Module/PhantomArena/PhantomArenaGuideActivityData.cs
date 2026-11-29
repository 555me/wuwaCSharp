using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.PhantomArena;

public class PhantomArenaGuideActivityData : ActivityBaseData
{
	private int QuestId;

	private int DropId;

	private int TargetNum;

	private bool IsReceiveReward;

	private int PhantomArenaActivityId;

	protected override bool GetExDataFinishShowState()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Invalid comparison between Unknown and I4
		PhantomArenaModel instance = PhantomArenaModel.Instance;
		foreach (ActivityTask value in instance.GetPhantomArenaActivityData(PhantomArenaActivityId).GetTaskMap().Values)
		{
			if ((int)value.Status != 2)
			{
				return false;
			}
		}
		PhantomArenaActivityData phantomArenaActivityData = instance.GetPhantomArenaActivityData(PhantomArenaActivityId);
		foreach (int cardRewardConfig in instance.GetCardRewardConfigList(PhantomArenaActivityId))
		{
			if (!phantomArenaActivityData.GetCardRewardInfoById(cardRewardConfig).IsRewarded)
			{
				return false;
			}
		}
		return true;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!ActivityModel.Instance.IsActivityOpen(PhantomArenaActivityId))
		{
			return false;
		}
		return PhantomArenaModel.Instance.GetPermanentPhantomArenaActivityRedDot(PhantomArenaActivityId);
	}

	protected override void PhraseEx(ActivityData data)
	{
		PhantomBattleGuideActivity phantomBattleGuideActivity = data.PhantomBattleGuideActivity;
		if (phantomBattleGuideActivity != null)
		{
			QuestId = phantomBattleGuideActivity.QuestId;
			DropId = phantomBattleGuideActivity.DropId;
			TargetNum = phantomBattleGuideActivity.RewardTotalNum;
			IsReceiveReward = phantomBattleGuideActivity.SendReward;
			PhantomArenaActivityId = phantomBattleGuideActivity.RecordActId;
		}
	}

	public void UpdateReceiveState(bool isReceive)
	{
		IsReceiveReward = isReceive;
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public int GetQuestId()
	{
		return QuestId;
	}

	public int GetDropId()
	{
		return DropId;
	}

	public int GetTargetNum()
	{
		return TargetNum;
	}

	public bool GetIsReceiveReward()
	{
		return IsReceiveReward;
	}

	public int GetPhantomArenaActivityId()
	{
		return PhantomArenaActivityId;
	}
}
