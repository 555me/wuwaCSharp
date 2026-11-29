using System.Runtime.CompilerServices;

namespace CSharpScript.Typing;

public static class SharpherealNativeWrapper
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool IsEnabled_Internal();

	public static bool IsEnabled()
	{
		return IsEnabled_Internal();
	}
}
