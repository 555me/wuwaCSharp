using System.Runtime.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Typing;

public static class KuroScreen
{
	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double ComputePhysicalScreenDensity_Internal();

	public static double ComputePhysicalScreenDensity()
	{
		return ComputePhysicalScreenDensity_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double GetPhysicalScreenDensityDPI_Internal();

	public static double GetPhysicalScreenDensityDPI()
	{
		return GetPhysicalScreenDensityDPI_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D GetDisplayScreenResolution_Internal();

	public static FVector2D GetDisplayScreenResolution()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GetDisplayScreenResolution_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D GetPhysicalScreenResolution_Internal();

	public static FVector2D GetPhysicalScreenResolution()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GetPhysicalScreenResolution_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector2D GetPhysicalScreenResolutionV2_Internal();

	public static FVector2D GetPhysicalScreenResolutionV2()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return GetPhysicalScreenResolutionV2_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double GetScreenLogicalDensity_Internal();

	public static double GetScreenLogicalDensity()
	{
		return GetScreenLogicalDensity_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double GetScreenScaledDensity_Internal();

	public static double GetScreenScaledDensity()
	{
		return GetScreenScaledDensity_Internal();
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double GetScreenDensityDPI_Internal();

	public static double GetScreenDensityDPI()
	{
		return GetScreenDensityDPI_Internal();
	}
}
