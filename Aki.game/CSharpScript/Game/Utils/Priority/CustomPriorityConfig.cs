using System;

namespace CSharpScript.Game.Utils.Priority;

public class CustomPriorityConfig<T> : ICustomPriorityConfig<T> where T : struct, Enum
{
	public bool Enable { get; set; }

	public T? Enum { get; set; }

	public int? Priority { get; set; }

	public Func<ICustomPriorityCallbackParam, bool>? EnterCallback { get; set; }

	public bool? EnterReentrant { get; set; }

	public bool? ForceEnterCallback { get; set; }

	public bool? CheckEnterValid { get; set; }

	public Func<ICustomPriorityCallbackParam, bool>? ExitCallback { get; set; }

	public bool? ForceExitCallback { get; set; }

	public bool? CheckExitValid { get; set; }
}
