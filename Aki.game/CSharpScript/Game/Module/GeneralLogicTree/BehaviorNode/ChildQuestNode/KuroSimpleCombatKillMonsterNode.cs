using Aki.Protocol;
using Aki.TDConfigMgr.Quest;

namespace CSharpScript.Game.Module.GeneralLogicTree.BehaviorNode.ChildQuestNode;

public class KuroSimpleCombatKillMonsterNode : ChildQuestNodeBase
{
	private int CurrentKillNum;

	public KuroSimpleCombatKillMonsterNode(int nodeId)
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
		if ((int)val.Condition.Type != 61)
		{
			return false;
		}
		CurrentKillNum = 0;
		TrackTextRuleInner = ENodeTrackTextRule.Progress;
		return true;
	}

	protected override bool OnUpdateProgress(ChildQuestNodeProgress progress)
	{
		if (progress.GpuMonster == null)
		{
			return false;
		}
		CurrentKillNum = progress.GpuMonster.CurKillNum;
		return true;
	}

	public override string GetProgress()
	{
		return CurrentKillNum.ToString();
	}

	public override string GetProgressMax()
	{
		return "";
	}
}
