using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Camera.DynamicCamera;

[UnrealObjectPath("/Game/Aki/Data/Camera/DynamicCamera/BP_DynamicCameraRoute.BP_DynamicCameraRoute_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_DynamicCameraRoute_C : AActor, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/DynamicCamera/BP_DynamicCameraRoute.BP_DynamicCameraRoute_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Spline;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_Last;

	private TArray<BP_DynamicCameraRoute_C>? _Last;

	internal static int __PropertyOffset_Next;

	private TArray<BP_DynamicCameraRoute_C>? _Next;

	internal static int __PropertyOffset_CameraFollowConfig;

	internal static int __PropertyOffset_CameraConfig;

	internal static int __PropertyOffset_CameraShot;

	internal static int __PropertyOffset_ArrivalRatio;

	internal static int __PropertyOffset_BoundaryHysteresis;

	public unsafe USplineComponent? Spline
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Spline));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Spline), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public TArray<BP_DynamicCameraRoute_C> Last
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Last ?? (_Last = new TArray<BP_DynamicCameraRoute_C>(((UnrealObject)this).NativePtr + __PropertyOffset_Last, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<BP_DynamicCameraRoute_C>(Last, value);
		}
	}

	public TArray<BP_DynamicCameraRoute_C> Next
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Next ?? (_Next = new TArray<BP_DynamicCameraRoute_C>(((UnrealObject)this).NativePtr + __PropertyOffset_Next, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<BP_DynamicCameraRoute_C>(Next, value);
		}
	}

	public unsafe BP_DynamicCameraFollowConfig_C? CameraFollowConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_DynamicCameraFollowConfig_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraFollowConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraFollowConfig), (IUnrealUObject)(object)value);
		}
	}

	public unsafe BP_DynamicCameraConfig_C? CameraConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_DynamicCameraConfig_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraConfig), (IUnrealUObject)(object)value);
		}
	}

	public unsafe BP_DynamicCameraShot_C? CameraShot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_DynamicCameraShot_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraShot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float ArrivalRatio
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArrivalRatio);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArrivalRatio) = value;
		}
	}

	public unsafe float BoundaryHysteresis
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoundaryHysteresis);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoundaryHysteresis) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Camera/DynamicCamera/BP_DynamicCameraRoute.BP_DynamicCameraRoute_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_DynamicCameraRoute_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_DynamicCameraRoute_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_DynamicCameraRoute_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
