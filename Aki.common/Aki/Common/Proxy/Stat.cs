using System;

namespace Aki.Common.Proxy;

public class Stat
{
	public static Func<string, string, string, IStat>? CreateNoFlameGraphFunc;

	public static IStat CreateNoFlameGraph(string name, string desc = "", string group = "")
	{
		return CreateNoFlameGraphFunc?.Invoke(name, desc, group);
	}
}
