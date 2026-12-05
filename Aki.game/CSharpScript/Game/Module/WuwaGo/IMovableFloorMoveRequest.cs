using CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;

namespace CSharpScript.Game.Module.WuwaGo;

public interface IMovableFloorMoveRequest
{
	MovableFloorController Controller { get; }

	IWuWaGoGridRelocationRequest RelocationRequest { get; }
}
