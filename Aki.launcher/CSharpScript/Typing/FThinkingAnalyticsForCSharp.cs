using System.Runtime.CompilerServices;

namespace CSharpScript.Typing;

public static class FThinkingAnalyticsForCSharp
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool Track_Internal(string eventName, string properties, int index = 0);

	public static bool Track(string eventName, string properties, int index = 0)
	{
		return Track_Internal(eventName, properties, index);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void Flush_Internal(int index = 0);

	public static void Flush(int index = 0)
	{
		Flush_Internal(index);
	}
}
