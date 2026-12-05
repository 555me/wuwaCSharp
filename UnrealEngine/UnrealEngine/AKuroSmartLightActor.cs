using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroSmartLightActor")]
[UnrealStructLayout(1216, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1216)]
public class AKuroSmartLightActor : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __OnUpdateLightOn_FunctionParams
	{
		[FieldOffset(0)]
		public float Time;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __OnUpdateLightOff_FunctionParams
	{
		[FieldOffset(0)]
		public float Time;
	}

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroSmartLightActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DetectCenter;

	internal static int __PropertyOffset_DetectExtent;

	internal static int __PropertyOffset_DetectRadius;

	internal static int __PropertyOffset_Enabled;

	internal static int __PropertyOffset_LightIntensity;

	internal static int __PropertyOffset_LightUpTime;

	internal static int __PropertyOffset_LightUpDelay;

	internal static int __PropertyOffset_LightOffTime;

	internal static int __PropertyOffset_LightOffDelay;

	internal static int __PropertyOffset_LightUpdateExtraTime;

	internal static int __PropertyOffset_SceneRoot;

	public unsafe FVector DetectCenter
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_DetectCenter);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_DetectCenter) = value;
		}
	}

	public unsafe FVector DetectExtent
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_DetectExtent);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_DetectExtent) = value;
		}
	}

	public unsafe float DetectRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DetectRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DetectRadius) = value;
		}
	}

	public unsafe bool Enabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Enabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Enabled) = value;
		}
	}

	public unsafe float LightIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LightIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LightIntensity) = value;
		}
	}

	public unsafe float LightUpTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LightUpTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LightUpTime) = value;
		}
	}

	public unsafe float LightUpDelay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LightUpDelay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LightUpDelay) = value;
		}
	}

	public unsafe float LightOffTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LightOffTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LightOffTime) = value;
		}
	}

	public unsafe float LightOffDelay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LightOffDelay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LightOffDelay) = value;
		}
	}

	public unsafe float LightUpdateExtraTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LightUpdateExtraTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LightUpdateExtraTime) = value;
		}
	}

	public unsafe USceneComponent? SceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_SceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SceneRoot), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroSmartLightActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroSmartLightActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void TriggerLightOnEditorOnly()
	{
		__TriggerLightOnEditorOnly_Internal(NativePtr);
	}

	public void TriggerLightOffEditorOnly()
	{
		__TriggerLightOffEditorOnly_Internal(NativePtr);
	}

	public virtual void OnUpdateLightOn(float Time)
	{
		__OnUpdateLightOn_Internal(NativePtr, Time);
	}

	protected virtual void OnUpdateLightOn_Implementation(float Time)
	{
		__OnUpdateLightOn_Implementation_Internal(NativePtr, Time);
	}

	public virtual void OnUpdateLightOff(float Time)
	{
		__OnUpdateLightOff_Internal(NativePtr, Time);
	}

	protected virtual void OnUpdateLightOff_Implementation(float Time)
	{
		__OnUpdateLightOff_Implementation_Internal(NativePtr, Time);
	}

	public void ApplyLightParametersToStaticMeshComponent(UStaticMeshComponent? Component)
	{
		__ApplyLightParametersToStaticMeshComponent_Internal(NativePtr, Component?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TriggerLightOnEditorOnly_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TriggerLightOffEditorOnly_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnUpdateLightOn_Internal(nint @this, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnUpdateLightOn_Implementation_Internal(nint @this, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnUpdateLightOff_Internal(nint @this, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnUpdateLightOff_Implementation_Internal(nint @this, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyLightParametersToStaticMeshComponent_Internal(nint @this, nint Component);

	static AKuroSmartLightActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroSmartLightActor");
	}

	protected AKuroSmartLightActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
