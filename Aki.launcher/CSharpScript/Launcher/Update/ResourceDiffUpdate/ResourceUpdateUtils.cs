using System.Collections.Generic;

namespace CSharpScript.Launcher.Update.ResourceDiffUpdate;

public class ResourceUpdateUtils
{
	internal static string FormatLogList<T>(IEnumerable<T>? values)
	{
		if (values != null)
		{
			return "[" + string.Join(",", values) + "]";
		}
		return "null";
	}

	public static HashSet<int> ParseMp4FinishQuestFlagToSet(List<uint>? flags)
	{
		HashSet<int> hashSet = new HashSet<int>();
		if (flags == null || flags.Count == 0)
		{
			return hashSet;
		}
		for (int i = 0; i < flags.Count; i++)
		{
			uint num = flags[i];
			if (num == 0)
			{
				continue;
			}
			for (int j = 0; j < 32; j++)
			{
				if (((num >> j) & 1) == 1)
				{
					int item = i * 32 + j + 1;
					hashSet.Add(item);
				}
			}
		}
		return hashSet;
	}
}
