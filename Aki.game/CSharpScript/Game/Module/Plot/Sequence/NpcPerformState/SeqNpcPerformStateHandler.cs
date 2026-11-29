using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.Module.Plot.Sequence.NpcPerformState;

public abstract class SeqNpcPerformStateHandler
{
	public abstract ENpcGroupPerformType PerformType { get; }

	public abstract ENpcRelationType RelationType { get; }

	public abstract NpcRelation? Capture(string key);

	public abstract void Restore(NpcRelation relation, string reason);

	public virtual void OnBattleCharacterHidden(NpcRelation relation, string reason)
	{
	}
}
