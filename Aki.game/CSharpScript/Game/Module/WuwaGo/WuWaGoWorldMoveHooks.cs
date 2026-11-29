using System;

namespace CSharpScript.Game.Module.WuwaGo;

public class WuWaGoWorldMoveHooks : IWuWaGoWorldMoveHooks
{
	public Action? OnStart { get; set; }

	public Action<Vector>? OnRunning { get; set; }

	public Action? OnEnterSettle { get; set; }

	public Action? OnFinish { get; set; }
}
