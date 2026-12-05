using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroVoxelRuntime.KuroVoxelSystem")]
[UnrealStructLayout(304, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 304)]
public class UKuroVoxelSystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroVoxelRuntime.KuroVoxelSystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroVoxelSystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroVoxelSystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static bool TryGetVoxelInfoAtPos(UWorld? World, FVector UEPos, ref FKuroVoxelInfo? OutVoxelInfo, ref int ErrorCode, float SearchStep = -1f)
	{
		fixed (int* ptr = &ErrorCode)
		{
			void* ptr2 = ptr;
			return __TryGetVoxelInfoAtPos_Internal(World?.NativePtr ?? IntPtr.Zero, UEPos, (OutVoxelInfo ?? new FKuroVoxelInfo()).NativePtr, ref ErrorCode, SearchStep);
		}
	}

	public static bool IsVoxelSystemInitialized(UWorld? World)
	{
		return __IsVoxelSystemInitialized_Internal(World?.NativePtr ?? IntPtr.Zero);
	}

	public static bool IsCavernAtPos(UWorld? World, FVector UEPos)
	{
		return __IsCavernAtPos_Internal(World?.NativePtr ?? IntPtr.Zero, UEPos);
	}

	public unsafe static FKuroVoxelInfo GetVoxelInfoAtPos(UWorld? World, FVector UEPos, ref int ErrorCode, float SearchStep = -1f)
	{
		fixed (int* ptr = &ErrorCode)
		{
			void* ptr2 = ptr;
			return new FKuroVoxelInfo(__GetVoxelInfoAtPos_Internal(World?.NativePtr ?? IntPtr.Zero, UEPos, ref ErrorCode, SearchStep), null);
		}
	}

	public unsafe static string GetMtlNameByID(byte MtlID)
	{
		return FString.ToStringAndDeleteNativePtr(__GetMtlNameByID_Internal(MtlID));
	}

	public static byte GetMaterialIDAtPos(UWorld? World, FVector UEPos)
	{
		return __GetMaterialIDAtPos_Internal(World?.NativePtr ?? IntPtr.Zero, UEPos);
	}

	public unsafe static bool D_TryGetVoxelInfoAtPos(UWorld? World, FVectorDouble UEPos, ref FKuroVoxelInfo? OutVoxelInfo, ref int ErrorCode, double SearchStep = -1.0)
	{
		fixed (int* ptr = &ErrorCode)
		{
			void* ptr2 = ptr;
			return __D_TryGetVoxelInfoAtPos_Internal(World?.NativePtr ?? IntPtr.Zero, UEPos, (OutVoxelInfo ?? new FKuroVoxelInfo()).NativePtr, ref ErrorCode, SearchStep);
		}
	}

	public static bool D_IsCavernAtPos(UWorld? World, FVectorDouble UEPos)
	{
		return __D_IsCavernAtPos_Internal(World?.NativePtr ?? IntPtr.Zero, UEPos);
	}

	public unsafe static FKuroVoxelInfo D_GetVoxelInfoAtPos(UWorld? World, FVectorDouble UEPos, ref int ErrorCode, double SearchStep = -1.0)
	{
		fixed (int* ptr = &ErrorCode)
		{
			void* ptr2 = ptr;
			return new FKuroVoxelInfo(__D_GetVoxelInfoAtPos_Internal(World?.NativePtr ?? IntPtr.Zero, UEPos, ref ErrorCode, SearchStep), null);
		}
	}

	public static byte D_GetMaterialIDAtPos(UWorld? World, FVectorDouble UEPos)
	{
		return __D_GetMaterialIDAtPos_Internal(World?.NativePtr ?? IntPtr.Zero, UEPos);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __TryGetVoxelInfoAtPos_Internal(nint World, FVector UEPos, nint OutVoxelInfo, ref int ErrorCode, float SearchStep);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsVoxelSystemInitialized_Internal(nint World);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsCavernAtPos_Internal(nint World, FVector UEPos);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetVoxelInfoAtPos_Internal(nint World, FVector UEPos, ref int ErrorCode, float SearchStep);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetMtlNameByID_Internal(byte MtlID);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern byte __GetMaterialIDAtPos_Internal(nint World, FVector UEPos);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_TryGetVoxelInfoAtPos_Internal(nint World, FVectorDouble UEPos, nint OutVoxelInfo, ref int ErrorCode, double SearchStep);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __D_IsCavernAtPos_Internal(nint World, FVectorDouble UEPos);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_GetVoxelInfoAtPos_Internal(nint World, FVectorDouble UEPos, ref int ErrorCode, double SearchStep);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern byte __D_GetMaterialIDAtPos_Internal(nint World, FVectorDouble UEPos);

	static UKuroVoxelSystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroVoxelRuntime.KuroVoxelSystem");
	}

	protected UKuroVoxelSystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
