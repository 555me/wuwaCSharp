using System;

namespace CSharpScript.Game.Utils.Priority;

internal class CustomPriorityConfigWrapper<T> : ICustomPriorityConfigWrapper<T> where T : struct, Enum
{
	public bool Enable { get; set; }

	public required T Enum { get; set; }

	public required int Priority { get; set; }

	public Func<ICustomPriorityCallbackParam, bool>? EnterCallback { get; set; }

	public bool? EnterReentrant { get; set; }

	public bool? ForceEnterCallback { get; set; }

	public bool? CheckEnterValid { get; set; }

	public Func<ICustomPriorityCallbackParam, bool>? ExitCallback { get; set; }

	public bool? ForceExitCallback { get; set; }

	public bool? CheckExitValid { get; set; }

	public required Func<bool, bool, string, bool> EnterWrapper { get; set; }

	public required Func<bool, string, bool> ExitWrapper { get; set; }
}
