using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class ReadPhoneMessageBehaviorNode : ChildQuestNodeBase
{
	private bool SubmitFinished;

	private int ShortMessageId;

	public ReadPhoneMessageBehaviorNode(int nodeId)
		: base(nodeId)
	{
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		if (!base.OnCreate(nodeConfig))
		{
			return false;
		}
		IQuestCondition condition = val.Condition;
		IReadPhoneMessageQuestCondition val2 = (IReadPhoneMessageQuestCondition)(object)((condition is IReadPhoneMessageQuestCondition) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		int valueOrDefault = val2.PhoneMessageId.GetValueOrDefault();
		if (valueOrDefault == 0)
		{
			return false;
		}
		ShortMessageId = valueOrDefault;
		return true;
	}

	protected void OnStart()
	{
		SubmitFinished = false;
		if (PhoneMsgModel.Instance.IsShortMsgRead(ShortMessageId))
		{
			SubmitNode();
		}
	}

	protected override void AddEventsOnChildQuestStart()
	{
		base.AddEventsOnChildQuestStart();
		EventSystem.Instance.Add<int, int, bool>(EEventName.OnPhoneMsgReadProgressUpdate, OnPhoneMsgReadProgressUpdate);
	}

	protected override void RemoveEventsOnChildQuestEnd()
	{
		base.RemoveEventsOnChildQuestEnd();
		EventSystem.Instance.Remove<int, int, bool>(EEventName.OnPhoneMsgReadProgressUpdate, OnPhoneMsgReadProgressUpdate);
	}

	private void OnPhoneMsgReadProgressUpdate(int shortMsgId, int newProgress, bool isFinish)
	{
		if (shortMsgId == ShortMessageId && !Submitting && !SubmitFinished && isFinish)
		{
			SubmitNode();
		}
	}

	protected override void OnAfterSubmit(bool submitSuccess)
	{
		base.OnAfterSubmit(submitSuccess);
		if (submitSuccess)
		{
			SubmitFinished = true;
		}
	}
}
