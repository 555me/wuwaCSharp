using System;

namespace CSharpScript.Game.Utils.Priority;

internal interface ICustomPriorityConfigWrapper<T> where T : struct, Enum
{
	bool Enable { get; set; }

	T Enum { get; set; }

	int Priority { get; set; }

	Func<ICustomPriorityCallbackParam, bool>? EnterCallback { get; set; }

	bool? EnterReentrant { get; set; }

	bool? ForceEnterCallback { get; set; }

	bool? CheckEnterValid { get; set; }

	Func<ICustomPriorityCallbackParam, bool>? ExitCallback { get; set; }

	bool? ForceExitCallback { get; set; }

	bool? CheckExitValid { get; set; }

	Func<bool, bool, string, bool> EnterWrapper { get; set; }

	Func<bool, string, bool> ExitWrapper { get; set; }
}
