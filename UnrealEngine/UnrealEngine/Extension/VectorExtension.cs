using System.Runtime.CompilerServices;

namespace UnrealEngine.Extension;

public static class VectorExtension
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Set(this ref FVector vector, float x, float y, float z)
	{
		vector.X = x;
		vector.Y = y;
		vector.Z = z;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Set(this ref FVector vector, double x, double y, double z)
	{
		vector.X = (float)x;
		vector.Y = (float)y;
		vector.Z = (float)z;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Set(this ref FVectorDouble vector, double x, double y, double z)
	{
		vector.X = x;
		vector.Y = y;
		vector.Z = z;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void Set(this ref FVectorDouble vector, float x, float y, float z)
	{
		vector.X = x;
		vector.Y = y;
		vector.Z = z;
	}
}
