using System.Runtime.CompilerServices;

namespace UnrealEngine;

public static class FRotationMatrix
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_Make_FRotator(in FRotator rotator);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_Make_FQuat(in FQuat quat);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_MakeFromX(in FVector xAxis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_MakeFromY(in FVector yAxis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_MakeFromZ(in FVector zAxis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_MakeFromXY(in FVector xAxis, in FVector yAxis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_MakeFromXZ(in FVector xAxis, in FVector zAxis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_MakeFromYX(in FVector yAxis, in FVector xAxis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_MakeFromYZ(in FVector yAxis, in FVector zAxis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_MakeFromZX(in FVector zAxis, in FVector xAxis);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FMatrix Internal_MakeFromZY(in FVector zAxis, in FVector yAxis);

	public unsafe static FMatrix Make(in FRotator rot)
	{
		fixed (FRotator* ptr = &rot)
		{
			return Internal_Make_FRotator(in rot);
		}
	}

	public unsafe static FMatrix Make(in FQuat q)
	{
		fixed (FQuat* ptr = &q)
		{
			return Internal_Make_FQuat(in q);
		}
	}

	public unsafe static FMatrix MakeFromX(in FVector xAxis)
	{
		fixed (FVector* ptr = &xAxis)
		{
			return Internal_MakeFromX(in xAxis);
		}
	}

	public unsafe static FMatrix MakeFromY(in FVector yAxis)
	{
		fixed (FVector* ptr = &yAxis)
		{
			return Internal_MakeFromY(in yAxis);
		}
	}

	public unsafe static FMatrix MakeFromZ(in FVector zAxis)
	{
		fixed (FVector* ptr = &zAxis)
		{
			return Internal_MakeFromZ(in zAxis);
		}
	}

	public unsafe static FMatrix MakeFromXY(in FVector xAxis, in FVector yAxis)
	{
		fixed (FVector* ptr = &xAxis)
		{
			fixed (FVector* ptr2 = &yAxis)
			{
				return Internal_MakeFromXY(in xAxis, in yAxis);
			}
		}
	}

	public unsafe static FMatrix MakeFromXZ(in FVector xAxis, in FVector zAxis)
	{
		fixed (FVector* ptr = &xAxis)
		{
			fixed (FVector* ptr2 = &zAxis)
			{
				return Internal_MakeFromXZ(in xAxis, in zAxis);
			}
		}
	}

	public unsafe static FMatrix MakeFromYX(in FVector yAxis, in FVector xAxis)
	{
		fixed (FVector* ptr = &yAxis)
		{
			fixed (FVector* ptr2 = &xAxis)
			{
				return Internal_MakeFromYX(in yAxis, in xAxis);
			}
		}
	}

	public unsafe static FMatrix MakeFromYZ(in FVector yAxis, in FVector zAxis)
	{
		fixed (FVector* ptr = &yAxis)
		{
			fixed (FVector* ptr2 = &zAxis)
			{
				return Internal_MakeFromYZ(in yAxis, in zAxis);
			}
		}
	}

	public unsafe static FMatrix MakeFromZX(in FVector zAxis, in FVector xAxis)
	{
		fixed (FVector* ptr = &zAxis)
		{
			fixed (FVector* ptr2 = &xAxis)
			{
				return Internal_MakeFromZX(in zAxis, in xAxis);
			}
		}
	}

	public unsafe static FMatrix MakeFromZY(in FVector zAxis, in FVector yAxis)
	{
		fixed (FVector* ptr = &zAxis)
		{
			fixed (FVector* ptr2 = &yAxis)
			{
				return Internal_MakeFromZY(in zAxis, in yAxis);
			}
		}
	}
}
