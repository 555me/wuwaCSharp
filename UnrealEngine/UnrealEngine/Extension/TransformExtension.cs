using System.Runtime.CompilerServices;

namespace UnrealEngine.Extension;

public static class TransformExtension
{
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void SetRotation(this ref FTransform transform, FQuat Rotation)
	{
		transform.Rotation = Rotation;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static FQuat GetRotation(this ref FTransform transform)
	{
		return transform.Rotation;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void SetTranslation(this ref FTransform transform, FVector Translation)
	{
		transform.Translation = Translation;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static FVector GetTranslation(this ref FTransform transform)
	{
		return transform.Translation;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void SetScale3D(this ref FTransform transform, FVector Scale3D)
	{
		transform.Scale3D = Scale3D;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static FVector GetScale3D(this ref FTransform transform)
	{
		return transform.Scale3D;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void SetRotation(this ref FTransformDouble transform, FQuat Rotation)
	{
		transform.Rotation = Rotation;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static FQuat GetRotation(this ref FTransformDouble transform)
	{
		return transform.Rotation;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void SetTranslation(this ref FTransformDouble transform, FVectorDouble Translation)
	{
		transform.Translation = Translation;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static FVectorDouble GetTranslation(this ref FTransformDouble transform)
	{
		return transform.Translation;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static void SetScale3D(this ref FTransformDouble transform, FVector Scale3D)
	{
		transform.Scale3D = Scale3D;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static FVector GetScale3D(this ref FTransformDouble transform)
	{
		return transform.Scale3D;
	}
}
