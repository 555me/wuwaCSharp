namespace CSharpScript.Game.Module.Plot.Sequence.NpcPerformState;

public class AssistedWalkSeqRelation : NpcRelation
{
	public string Key = "";

	public int LeaderEntityId;

	public int FollowerEntityId;

	public override ENpcRelationType RelationType => ENpcRelationType.AssistedWalk;
}
