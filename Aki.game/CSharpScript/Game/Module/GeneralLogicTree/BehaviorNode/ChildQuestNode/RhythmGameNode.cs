using System;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class RhythmGameNode : ChildQuestNodeBase
{
	public RhythmGameNode(int nodeId)
		: base(nodeId)
	{
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		if (!base.OnCreate(nodeConfig))
		{
			return false;
		}
		if ((int)val.Condition.Type != 54)
		{
			return false;
		}
		EventSystem.Instance.Add(EEventName.OnRhythmGameFinish, (Action)OnRhythmGameFinish);
		return true;
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		if (EventSystem.Instance.Has(EEventName.OnRhythmGameFinish, OnRhythmGameFinish))
		{
			EventSystem.Instance.Remove(EEventName.OnRhythmGameFinish, (Action)OnRhythmGameFinish);
		}
	}

	private void OnRhythmGameFinish()
	{
		SubmitNode();
	}

	protected override void OnAfterSubmit(bool submitSuccess)
	{
		base.OnAfterSubmit(submitSuccess);
		if (submitSuccess && EventSystem.Instance.Has(EEventName.OnRhythmGameFinish, OnRhythmGameFinish))
		{
			EventSystem.Instance.Remove(EEventName.OnRhythmGameFinish, (Action)OnRhythmGameFinish);
		}
	}
}
