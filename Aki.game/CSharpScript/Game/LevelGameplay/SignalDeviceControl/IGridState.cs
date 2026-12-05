using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.SignalDeviceControl;

public interface IGridState
{
	bool IsFinished { get; set; }

	EPieceColorType Color { get; set; }
}
