using System.Runtime.CompilerServices;

namespace CSharpScript.Typing;

public class KuroTime
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double GetCycles64();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern ulong GetCycles64BigInt();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double GetMicroseconds64();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double GetMilliseconds64();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern double GetSecondsPerCycle();
}
