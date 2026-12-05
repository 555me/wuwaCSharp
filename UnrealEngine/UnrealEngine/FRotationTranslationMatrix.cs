using System.Runtime.CompilerServices;

namespace UnrealEngine;

public static class FRotationTranslationMatrix
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_Make(in FRotator a, in FVector b);

	public unsafe static FMatrix Make(in FRotator rot, in FVector origin)
	{
		fixed (FRotator* ptr = &rot)
		{
			fixed (FVector* ptr2 = &origin)
			{
				return Internal_Make(in rot, in origin);
			}
		}
	}
}
