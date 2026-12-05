using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplayInterface.KuroWaterDetectedInterface")]
public interface IKuroWaterDetectedInterface : IUnrealNativeInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __BroadcastWaterDetectedTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;

		[FieldOffset(4)]
		public float WaterSurface;

		[FieldOffset(8)]
		public FVectorDouble Location;
	}

	const string __ObjectPath = "/Script/KuroGameplayInterface.KuroWaterDetectedInterface";

	int InterfaceOffset();

	[SkipLocalsInit]
	unsafe void BroadcastWaterDetectedTick(float DeltaTime, float WaterSurface, in FVectorDouble Location)
	{
		__BroadcastWaterDetectedTick_FunctionParams* ptr = (__BroadcastWaterDetectedTick_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IKuroWaterDetectedInterface_ReflectionImplementationFields.__BroadcastWaterDetectedTick_NativeFunctionPtr, ptr);
		ptr->DeltaTime = DeltaTime;
		ptr->WaterSurface = WaterSurface;
		ptr->Location = Location;
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, IKuroWaterDetectedInterface_ReflectionImplementationFields.__BroadcastWaterDetectedTick_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	protected unsafe void BroadcastWaterDetectedTick_Implementation(float DeltaTime, float WaterSurface, in FVectorDouble Location)
	{
		__BroadcastWaterDetectedTick_FunctionParams* ptr = (__BroadcastWaterDetectedTick_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(IKuroWaterDetectedInterface_ReflectionImplementationFields.__BroadcastWaterDetectedTick_NativeFunctionPtr, ptr);
		ptr->DeltaTime = DeltaTime;
		ptr->WaterSurface = WaterSurface;
		ptr->Location = Location;
		UnrealReflectionUtils.CallUFunction(NativePtr, IKuroWaterDetectedInterface_ReflectionImplementationFields.__BroadcastWaterDetectedTick_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	unsafe void BroadcastWaterDetectedStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, IKuroWaterDetectedInterface_ReflectionImplementationFields.__BroadcastWaterDetectedStart_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	protected unsafe void BroadcastWaterDetectedStart_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, IKuroWaterDetectedInterface_ReflectionImplementationFields.__BroadcastWaterDetectedStart_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	unsafe void BroadcastWaterDetectedEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, IKuroWaterDetectedInterface_ReflectionImplementationFields.__BroadcastWaterDetectedEnd_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	protected unsafe void BroadcastWaterDetectedEnd_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, IKuroWaterDetectedInterface_ReflectionImplementationFields.__BroadcastWaterDetectedEnd_NativeFunctionPtr, null);
	}
}
