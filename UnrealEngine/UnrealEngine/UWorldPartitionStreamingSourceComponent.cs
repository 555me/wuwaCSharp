#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.WorldPartitionStreamingSourceComponent")]
[UnrealStructLayout(256, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 256)]
public class UWorldPartitionStreamingSourceComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __IsStreamingSourceEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.WorldPartitionStreamingSourceComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TargetBehavior;

	internal static int __PropertyOffset_DisableBehavior;

	internal static int __PropertyOffset_TargetGrids;

	private TArray<FName>? _TargetGrids;

	internal static int __PropertyOffset_Shapes;

	private TArray<FStreamingSourceShape>? _Shapes;

	internal static int __PropertyOffset_Priority;

	internal static int __PropertyOffset_bStreamingSourceShouldBlockOnSlowStreaming;

	internal static int __PropertyOffset_bStreamingSourceEnabled;

	private static nint __IsStreamingSourceEnabled_NativeFunctionPtr;

	private static nint __EnableStreamingSource_NativeFunctionPtr;

	private static nint __DisableStreamingSource_NativeFunctionPtr;

	public unsafe EStreamingSourceTargetBehavior TargetBehavior
	{
		get
		{
			return *(EStreamingSourceTargetBehavior*)(NativePtr + __PropertyOffset_TargetBehavior);
		}
		set
		{
			*(EStreamingSourceTargetBehavior*)(NativePtr + __PropertyOffset_TargetBehavior) = value;
		}
	}

	public unsafe EStreamingSourceDisableBehavior DisableBehavior
	{
		get
		{
			return *(EStreamingSourceDisableBehavior*)(NativePtr + __PropertyOffset_DisableBehavior);
		}
		set
		{
			*(EStreamingSourceDisableBehavior*)(NativePtr + __PropertyOffset_DisableBehavior) = value;
		}
	}

	public TArray<FName> TargetGrids
	{
		get
		{
			FastCheckIsValid();
			return _TargetGrids ?? (_TargetGrids = new TArray<FName>(NativePtr + __PropertyOffset_TargetGrids, this));
		}
		set
		{
			TargetGrids.CopyAssign(value);
		}
	}

	public TArray<FStreamingSourceShape> Shapes
	{
		get
		{
			FastCheckIsValid();
			return _Shapes ?? (_Shapes = new TArray<FStreamingSourceShape>(NativePtr + __PropertyOffset_Shapes, this));
		}
		set
		{
			Shapes.CopyAssign(value);
		}
	}

	public unsafe EStreamingSourcePriority Priority
	{
		get
		{
			return *(EStreamingSourcePriority*)(NativePtr + __PropertyOffset_Priority);
		}
		set
		{
			*(EStreamingSourcePriority*)(NativePtr + __PropertyOffset_Priority) = value;
		}
	}

	public unsafe bool bStreamingSourceShouldBlockOnSlowStreaming
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStreamingSourceShouldBlockOnSlowStreaming);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStreamingSourceShouldBlockOnSlowStreaming) = value;
		}
	}

	public unsafe bool bStreamingSourceEnabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStreamingSourceEnabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStreamingSourceEnabled) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UWorldPartitionStreamingSourceComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UWorldPartitionStreamingSourceComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void LogStreamingStuckInfo2(TArray<FName>? InDataLayerLabels, bool bUseGridLoadingRange, float Radius, bool bRequirePhysicsReady)
	{
		__LogStreamingStuckInfo2_Internal(NativePtr, (InDataLayerLabels ?? new TArray<FName>()).NativePtr, bUseGridLoadingRange, Radius, bRequirePhysicsReady);
	}

	[SkipLocalsInit]
	public unsafe bool IsStreamingSourceEnabled()
	{
		__IsStreamingSourceEnabled_FunctionParams* ptr = (__IsStreamingSourceEnabled_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__IsStreamingSourceEnabled_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __IsStreamingSourceEnabled_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	public unsafe bool IsStreamingCompletedForLayers2(TArray<FName>? InDataLayerLabels, bool bUseGridLoadingRange, float Radius, bool bNeedProgress, ref float OutProgress, bool bRequirePhysicsReady)
	{
		fixed (float* ptr = &OutProgress)
		{
			void* ptr2 = ptr;
			return __IsStreamingCompletedForLayers2_Internal(NativePtr, (InDataLayerLabels ?? new TArray<FName>()).NativePtr, bUseGridLoadingRange, Radius, bNeedProgress, ref OutProgress, bRequirePhysicsReady);
		}
	}

	[SkipLocalsInit]
	public unsafe void EnableStreamingSource()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __EnableStreamingSource_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void DisableStreamingSource()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __DisableStreamingSource_NativeFunctionPtr, null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LogStreamingStuckInfo2_Internal(nint @this, nint InDataLayerLabels, bool bUseGridLoadingRange, float Radius, bool bRequirePhysicsReady);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStreamingCompletedForLayers2_Internal(nint @this, nint InDataLayerLabels, bool bUseGridLoadingRange, float Radius, bool bNeedProgress, ref float OutProgress, bool bRequirePhysicsReady);

	static UWorldPartitionStreamingSourceComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.WorldPartitionStreamingSourceComponent");
	}

	protected UWorldPartitionStreamingSourceComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
