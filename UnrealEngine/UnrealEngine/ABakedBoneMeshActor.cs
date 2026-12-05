#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BakedBoneMeshActor")]
[UnrealStructLayout(1280, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1280)]
public class ABakedBoneMeshActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.BakedBoneMeshActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_InstanceScale;

	internal static int __PropertyOffset_NumInstances;

	internal static int __PropertyOffset_InstanceTransforms;

	private TArray<FTransform>? _InstanceTransforms;

	internal static int __PropertyOffset_bAllowTick;

	public unsafe float InstanceScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InstanceScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InstanceScale) = value;
		}
	}

	public unsafe int NumInstances
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumInstances);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumInstances) = value;
		}
	}

	public TArray<FTransform> InstanceTransforms
	{
		get
		{
			FastCheckIsValid();
			return _InstanceTransforms ?? (_InstanceTransforms = new TArray<FTransform>(NativePtr + __PropertyOffset_InstanceTransforms, this));
		}
		set
		{
			InstanceTransforms.CopyAssign(value);
		}
	}

	public unsafe bool bAllowTick
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllowTick);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllowTick) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ABakedBoneMeshActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ABakedBoneMeshActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateDebugDrawState()
	{
		__UpdateDebugDrawState_Internal(NativePtr);
	}

	public void SetLogicallyVisible(bool bVisible)
	{
		__SetLogicallyVisible_Internal(NativePtr, bVisible);
	}

	public bool IsLogicallyVisible()
	{
		return __IsLogicallyVisible_Internal(NativePtr);
	}

	public UBakedBoneMeshComponent? GetBakedBoneMeshComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UBakedBoneMeshComponent>(__GetBakedBoneMeshComponent_Internal(NativePtr));
	}

	public TArray<FTransform> GenerateInstanceTransformsByAreaType()
	{
		return new TArray<FTransform>(__GenerateInstanceTransformsByAreaType_Internal(NativePtr), null);
	}

	public virtual void CreateRenderData()
	{
		__CreateRenderData_Internal(NativePtr);
	}

	public FBoxSphereBounds CalcBoundsByAreaType()
	{
		return __CalcBoundsByAreaType_Internal(NativePtr);
	}

	public void AddInstanceIndexInfo(int InTotalInstIndex, int InGroupIndex, int InSubInstIndex)
	{
		__AddInstanceIndexInfo_Internal(NativePtr, InTotalInstIndex, InGroupIndex, InSubInstIndex);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateDebugDrawState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLogicallyVisible_Internal(nint @this, bool bVisible);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLogicallyVisible_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBakedBoneMeshComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GenerateInstanceTransformsByAreaType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CreateRenderData_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBoxSphereBounds __CalcBoundsByAreaType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddInstanceIndexInfo_Internal(nint @this, int InTotalInstIndex, int InGroupIndex, int InSubInstIndex);

	static ABakedBoneMeshActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.BakedBoneMeshActor");
	}

	protected ABakedBoneMeshActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
