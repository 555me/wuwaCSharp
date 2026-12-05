internal class AddMoveParams
{
	public float NowTime;

	public float CurrentSpeed;

	public readonly Vector InputDirectCache = Vector.Create();

	public float AccumulativeSpeedUpTime;

	public CharacterSkillComponent? CharSkillComp;

	public BaseMoveComponent? MoveComp;

	public CharacterActorComponent? CharActorComp;
}
