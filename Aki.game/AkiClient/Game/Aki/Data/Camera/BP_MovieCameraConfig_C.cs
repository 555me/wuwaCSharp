using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Camera;

[UnrealObjectPath("/Game/Aki/Data/Camera/BP_MovieCameraConfig.BP_MovieCameraConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_MovieCameraConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Camera/BP_MovieCameraConfig.BP_MovieCameraConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ZSmoothFactor;

	internal static int __PropertyOffset_ZSmoothDelta;

	public unsafe float ZSmoothFactor
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ZSmoothFactor);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ZSmoothFactor) = value;
		}
	}

	public unsafe float ZSmoothDelta
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ZSmoothDelta);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ZSmoothDelta) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Camera/BP_MovieCameraConfig.BP_MovieCameraConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_MovieCameraConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_MovieCameraConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_MovieCameraConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
