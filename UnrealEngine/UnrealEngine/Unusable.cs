using System.Diagnostics;
using System.Text;
using UnrealEngine.Utils;

namespace UnrealEngine;

public class Unusable
{
	public static void DoNothing()
	{
	}

	public static void DoNothingButError(string msg)
	{
		StringBuilder stringBuilder = new StringBuilder().Append("Unusable.DoNothingButError() called.");
		stringBuilder.AppendLine();
		stringBuilder.Append("Msg=").Append(msg);
		stringBuilder.AppendLine();
		stringBuilder.Append("C# StackTrace=").Append(new StackTrace(1, fNeedFileInfo: true));
		UnrealLogger.Error(stringBuilder.ToString());
	}
}
