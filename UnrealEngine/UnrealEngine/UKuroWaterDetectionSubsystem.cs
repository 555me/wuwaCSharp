using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroWaterDetection.KuroWaterDetectionSubsystem")]
[UnrealStructLayout(240, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 240)]
public class UKuroWaterDetectionSubsystem : UWorldSubsystem, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroWaterDetection.KuroWaterDetectionSubsystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroWaterDetectionSubsystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroWaterDetectionSubsystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnregisterWaterVolumeById(int VolumeId)
	{
		__UnregisterWaterVolumeById_Internal(NativePtr, VolumeId);
	}

	public unsafe EKuroWaterVolumePolarity ResolvePointVolumePolarity(in FVectorDouble Point, ref double OutDistanceToUpper, ref double OutDistanceToLower)
	{
		fixed (double* ptr = &OutDistanceToUpper)
		{
			void* ptr2 = ptr;
			fixed (double* ptr3 = &OutDistanceToLower)
			{
				void* ptr4 = ptr3;
				return __ResolvePointVolumePolarity_Internal(NativePtr, in Point, ref OutDistanceToUpper, ref OutDistanceToLower);
			}
		}
	}

	public int RegisterCutSphereWaterVolume(in FVectorDouble Center, double Radius, in FVector CutPlaneOffset, EKuroWaterVolumePolarity Polarity = EKuroWaterVolumePolarity.Water)
	{
		return __RegisterCutSphereWaterVolume_Internal(NativePtr, in Center, Radius, in CutPlaneOffset, Polarity);
	}

	public unsafe bool IsPointInWaterVolumeDepth(in FVectorDouble Point, EKuroWaterVolumePolarity Polarity, ref double OutDistanceToUpper, ref double OutDistanceToLower)
	{
		fixed (double* ptr = &OutDistanceToUpper)
		{
			void* ptr2 = ptr;
			fixed (double* ptr3 = &OutDistanceToLower)
			{
				void* ptr4 = ptr3;
				return __IsPointInWaterVolumeDepth_Internal(NativePtr, in Point, Polarity, ref OutDistanceToUpper, ref OutDistanceToLower);
			}
		}
	}

	public bool IsPointInAirVolume(in FVectorDouble Point)
	{
		return __IsPointInAirVolume_Internal(NativePtr, in Point);
	}

	public static UKuroWaterDetectionSubsystem? Get(UObject? WorldContextObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroWaterDetectionSubsystem>(__Get_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterWaterVolumeById_Internal(nint @this, int VolumeId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EKuroWaterVolumePolarity __ResolvePointVolumePolarity_Internal(nint @this, in FVectorDouble Point, ref double OutDistanceToUpper, ref double OutDistanceToLower);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __RegisterCutSphereWaterVolume_Internal(nint @this, in FVectorDouble Center, double Radius, in FVector CutPlaneOffset, EKuroWaterVolumePolarity Polarity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPointInWaterVolumeDepth_Internal(nint @this, in FVectorDouble Point, EKuroWaterVolumePolarity Polarity, ref double OutDistanceToUpper, ref double OutDistanceToLower);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPointInAirVolume_Internal(nint @this, in FVectorDouble Point);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Get_Internal(nint WorldContextObject);

	static UKuroWaterDetectionSubsystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroWaterDetection.KuroWaterDetectionSubsystem");
	}

	protected UKuroWaterDetectionSubsystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
