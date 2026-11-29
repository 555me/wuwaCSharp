using System.Collections.Generic;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

namespace CSharpScript.Game.Module;

public class TimerNode : ChildQuestNodeBase
{
	public ITimerUiConfig? TimerUiConfig;

	public int? TimerTotalSeconds;

	protected override List<int>? CorrelativeEntities => null;

	public TimerNode(int nodeId)
		: base(nodeId)
	{
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Invalid comparison between Unknown and I4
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
		if ((int)condition.Type != 9)
		{
			return false;
		}
		ITimerQuestCondition val2 = (ITimerQuestCondition)(object)((condition is ITimerQuestCondition) ? condition : null);
		TimerUiConfig = val2.UiConfig;
		TimerTotalSeconds = val2.Time;
		return true;
	}
}
