using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Data.Fight.AssestStruct;

[UnrealObjectPath("/Game/Aki/Data/Fight/AssestStruct/BP_SplineMoveConfig.BP_SplineMoveConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SplineMoveConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/AssestStruct/BP_SplineMoveConfig.BP_SplineMoveConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TurnRate;

	internal static int __PropertyOffset_AirControl;

	internal static int __PropertyOffset_JumpHeightRate;

	internal static int __PropertyOffset_JumpTimeScale;

	internal static int __PropertyOffset_MaxFlySpeed;

	internal static int __PropertyOffset_AnsAccel;

	public unsafe float TurnRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnRate) = value;
		}
	}

	public unsafe float AirControl
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AirControl);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AirControl) = value;
		}
	}

	public unsafe float JumpHeightRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_JumpHeightRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_JumpHeightRate) = value;
		}
	}

	public unsafe float JumpTimeScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_JumpTimeScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_JumpTimeScale) = value;
		}
	}

	public unsafe float MaxFlySpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxFlySpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxFlySpeed) = value;
		}
	}

	public unsafe float AnsAccel
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnsAccel);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AnsAccel) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Data/Fight/AssestStruct/BP_SplineMoveConfig.BP_SplineMoveConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SplineMoveConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SplineMoveConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SplineMoveConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
