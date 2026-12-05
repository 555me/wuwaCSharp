using System;

namespace CSharpScript.Game.Module.WuwaGo;

public interface IWuWaGoWorldMoveHooks
{
	Action? OnStart { get; set; }

	Action<Vector>? OnRunning { get; set; }

	Action? OnEnterSettle { get; set; }

	Action? OnFinish { get; set; }
}
