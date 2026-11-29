using System;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class GuideFinishBehaviorNode : ChildQuestNodeBase
{
	private int GuideGroupId;

	public GuideFinishBehaviorNode(int nodeId)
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
		IGuideCondition val2 = (IGuideCondition)(object)((condition is IGuideCondition) ? condition : null);
		if (val2 == null)
		{
			return false;
		}
		GuideGroupId = val2.GuideGroupId;
		return true;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		GuideGroupId = 0;
	}

	protected override void AddEventsOnChildQuestStart()
	{
		base.AddEventsOnChildQuestStart();
		EventSystem.Instance.Add(EEventName.GuideGroupFinished, (Delegate)new Action<int>(OnGuideGroupFinish));
		EventSystem.Instance.Add(EEventName.ComboTeachingFinish, (Action)OnGuideGroupFinishByComboTeaching);
		if (GuideModel.Instance.IsGroupFinished(GuideGroupId) == true)
		{
			SubmitNode();
		}
	}

	protected override void RemoveEventsOnChildQuestEnd()
	{
		if (EventSystem.Instance.Has<int>(EEventName.GuideGroupFinished, OnGuideGroupFinish))
		{
			EventSystem.Instance.Remove<int>(EEventName.GuideGroupFinished, OnGuideGroupFinish);
		}
		if (EventSystem.Instance.Has(EEventName.ComboTeachingFinish, OnGuideGroupFinishByComboTeaching))
		{
			EventSystem.Instance.Remove(EEventName.ComboTeachingFinish, (Action)OnGuideGroupFinishByComboTeaching);
		}
		base.RemoveEventsOnChildQuestEnd();
	}

	private void OnGuideGroupFinish(int guideGroupId)
	{
		if (!Submitting && guideGroupId == GuideGroupId)
		{
			SubmitNode();
		}
	}

	private void OnGuideGroupFinishByComboTeaching()
	{
		if (!Submitting)
		{
			SubmitNode();
		}
	}
}
