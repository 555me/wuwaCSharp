namespace CSharpScript.Game.NewWorld.SceneItem.Elevator;

public class ElevatorContext
{
	public BaseActorComponent ActorComp;

	public int CurFloor = 1;

	public float? DelayMoveTime;

	public Entity Entity;

	public int? EntityConfigId;

	public bool IsAnnular;

	public float? MaxSpeed;

	public EGamePlayElevatorState State;

	public int TargetFloor;

	public bool? UniformMovement;
}
