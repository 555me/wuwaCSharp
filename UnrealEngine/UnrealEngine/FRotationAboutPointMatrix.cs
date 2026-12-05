using System.Runtime.CompilerServices;

namespace UnrealEngine;

public static class FRotationAboutPointMatrix
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_Make_FQuat_FVector(in FQuat a, in FVector b);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_Make_FRotator_FVector(in FRotator a, in FVector b);

	public unsafe static FMatrix Make(in FQuat q, in FVector origin)
	{
		fixed (FQuat* ptr = &q)
		{
			fixed (FVector* ptr2 = &origin)
			{
				return Internal_Make_FQuat_FVector(in q, in origin);
			}
		}
	}

	public unsafe static FMatrix Make(in FRotator rot, in FVector origin)
	{
		fixed (FRotator* ptr = &rot)
		{
			fixed (FVector* ptr2 = &origin)
			{
				return Internal_Make_FRotator_FVector(in rot, in origin);
			}
		}
	}
}
