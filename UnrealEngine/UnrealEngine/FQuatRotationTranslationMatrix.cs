using System.Runtime.CompilerServices;

namespace UnrealEngine;

public static class FQuatRotationTranslationMatrix
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_Make(in FQuat a, in FVector b);

	public unsafe static FMatrix Make(in FQuat q, in FVector origin)
	{
		fixed (FQuat* ptr = &q)
		{
			fixed (FVector* ptr2 = &origin)
			{
				return Internal_Make(in q, in origin);
			}
		}
	}
}
