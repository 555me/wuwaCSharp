using System;

namespace CSharpScript.Game.Module.Morale;

public class MoraleTickPromiseParams
{
	public Action? StartCallback;

	public Action<float>? TickCallback;

	public Action? EndCallback;
}
