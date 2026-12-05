using AkiClient.Game.Aki.Character.NPC.Animal;

public class AnimalPerformStateBase : StateBase<Entity, EAnimalPerformState>
{
	protected IBPI_AnimalEcological_C? EcologicalInterface;

	protected float ActionTime;

	public IBPI_AnimalEcological_C? AnimalEcologicalInterface
	{
		get
		{
			return EcologicalInterface;
		}
		set
		{
			EcologicalInterface = value;
		}
	}

	public AnimalPerformStateBase(Entity owner, EAnimalPerformState state, StateMachine<Entity, EAnimalPerformState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnCreate(IEntityArgs? args = null)
	{
		EcologicalInterface = args.GetP1<IBPI_AnimalEcological_C>();
	}

	protected override void OnDestroy()
	{
		AnimalEcologicalInterface = null;
		base.StateMachine = null;
	}

	public float GetActionTime()
	{
		return ActionTime;
	}
}
