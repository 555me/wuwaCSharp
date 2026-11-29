using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using Aki.Common.Proxy;

public class Stat : IStat
{
	public const bool Enable = false;

	[StaticVariableRuleIgnore]
	public static bool EnableCreateWithStack;

	[StaticVariableRuleIgnore]
	private static readonly Stat EmptyStat = new Stat();

	public static Stat Create(string name, string desc = "", string group = "")
	{
		return EmptyStat;
	}

	public static Stat CreateNoFlameGraph(string name, string desc = "", string group = "")
	{
		return EmptyStat;
	}

	[Conditional("STATS")]
	public static void CreateInstantStat(string name, string desc = "", string group = "")
	{
	}

	public static Stat CreateWithStack(string namePrefix, int skipStackIndex = 0, int maxStackCount = 5)
	{
		return EmptyStat;
	}

	[Conditional("STATS")]
	public static void Create(string name, [NotNull] ref Stat? stat, string desc = "", string group = "")
	{
		stat = EmptyStat;
	}

	[Conditional("STATS")]
	public static void CreateNoFlameGraph(string name, [NotNull] ref Stat? stat, string desc = "", string group = "")
	{
		stat = EmptyStat;
	}

	[Conditional("STATS")]
	public static void CreateWithStack(string namePrefix, [NotNull] ref Stat? stat, int skipStackIndex = 0, int maxStackCount = 5)
	{
		stat = EmptyStat;
	}

	public static string GetStack(string namePrefix, int firstStackIndex = 0, int stackNumberNeeded = 5)
	{
		return string.Empty;
	}

	[Conditional("STATS")]
	public void Start()
	{
	}

	[Conditional("STATS")]
	public void Stop()
	{
	}

	void IStat.Start()
	{
	}

	void IStat.Stop()
	{
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
	}
}
