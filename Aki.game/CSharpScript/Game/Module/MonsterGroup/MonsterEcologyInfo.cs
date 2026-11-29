namespace CSharpScript.Game.Module.MonsterGroup;

public class MonsterEcologyInfo
{
	private const float TARGET_END_DISTANCE = 30f;

	public readonly int PbDataId;

	public readonly int EntityId;

	public CharacterActorComponent? ActorComp;

	public BaseMoveComponent? MoveComp;

	public BaseGroupAiComponent? GroupAiComp;

	public MonsterGroupEcologyInfo? Group;

	public bool IsCaptain;

	public Vector TargetLocation = Vector.Create();

	public Rotator TargetRotator = Rotator.Create();

	private EGroupEcologyState GroupEcologyStateInternal;

	public EGroupEcologyState GroupEcologyState
	{
		get
		{
			return GroupEcologyStateInternal;
		}
		set
		{
			EGroupEcologyState groupEcologyStateInternal = GroupEcologyStateInternal;
			if (value != groupEcologyStateInternal)
			{
				GroupEcologyStateInternal = value;
				if (groupEcologyStateInternal == EGroupEcologyState.Ecology)
				{
					GroupAiComp?.StopEcologyAction();
				}
			}
		}
	}

	public MonsterEcologyInfo(int id, CharacterActorComponent actorComp, MonsterGroupEcologyInfo group, bool isCaptain)
	{
		PbDataId = id;
		EntityId = ((ObjectBase)((EntityComponent)actorComp).Entity).Id;
		ActorComp = actorComp;
		MoveComp = ((EntityComponent)ActorComp).Entity.GetComponent<BaseMoveComponent>();
		GroupAiComp = ((EntityComponent)ActorComp).Entity.GetComponent<BaseGroupAiComponent>();
		Group = group;
		IsCaptain = isCaptain;
	}

	public static string StateToString(EGroupEcologyState state)
	{
		return state switch
		{
			EGroupEcologyState.None => "None", 
			EGroupEcologyState.Ready => "Ready", 
			EGroupEcologyState.Ecology => "Ecology", 
			_ => $"Unknown({state})", 
		};
	}
}
