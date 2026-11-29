using Aki.TDConfigMgr.Quest;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class PlayFlowBehaviorNode : ChildQuestNodeBase
{
	public PlayFlowBehaviorNode(int nodeId)
		: base(nodeId)
	{
	}

	protected override bool OnCreate(IBtNode nodeConfig)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		IChildQuestBtNode val = (IChildQuestBtNode)(object)((nodeConfig is IChildQuestBtNode) ? nodeConfig : null);
		if (val == null)
		{
			return false;
		}
		if (!base.OnCreate(nodeConfig))
		{
			return false;
		}
		if ((int)val.Condition.Type != 6)
		{
			return false;
		}
		return true;
	}
}
