using CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

namespace CSharpScript.Game.Module.WuwaGo;

public class MovableFloorMoveRequest : IMovableFloorMoveRequest
{
	public required MovableFloorController Controller { get; init; }

	public required IWuWaGoGridRelocationRequest RelocationRequest { get; init; }
}
