using System;

namespace Aki.Common.Proxy;

public class StaticVariableRegister
{
	public static void RegisterAndExecute(Action initAction, Action resetAction)
	{
		StaticVariableRegister.RegisterAndExecute(initAction, resetAction);
	}
}
