using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class ReadMailBehaviorNode : ChildQuestNodeBase
{
	private bool SubmitFinished;

	private int MailId;

	public ReadMailBehaviorNode(int nodeId)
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
		IReadMailCondition val2 = (IReadMailCondition)(object)((condition is IReadMailCondition) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		MailId = val2.MailId;
		return true;
	}

	protected void OnStart()
	{
		SubmitFinished = false;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		MailId = 0;
	}

	protected override void AddEventsOnChildQuestStart()
	{
		base.AddEventsOnChildQuestStart();
		EventSystem.Instance.Add<string, int>(EEventName.SelectedMail, OnReadMail);
	}

	protected override void RemoveEventsOnChildQuestEnd()
	{
		EventSystem.Instance.Remove<string, int>(EEventName.SelectedMail, OnReadMail);
		base.RemoveEventsOnChildQuestEnd();
	}

	private void OnReadMail(string mailId, int configId)
	{
		if (!Submitting && !SubmitFinished && configId == MailId)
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
