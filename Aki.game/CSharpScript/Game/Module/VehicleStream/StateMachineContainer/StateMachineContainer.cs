namespace CSharpScript.Game.Module.VehicleStream.StateMachineContainer;

public abstract class StateMachineContainer
{
	public abstract EStateContainerType Type { get; }

	public abstract int Id { get; }
}
