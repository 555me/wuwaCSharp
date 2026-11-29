using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Role.FemaleXL.Jiabeilina_FP.Data;

[UnrealObjectPath("/Game/Aki/Character/Role/FemaleXL/Jiabeilina_FP/Data/BP_FlyingFeatherConfig.BP_FlyingFeatherConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_FlyingFeatherConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/Role/FemaleXL/Jiabeilina_FP/Data/BP_FlyingFeatherConfig.BP_FlyingFeatherConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BulletDelayTime;

	internal static int __PropertyOffset_SkillId;

	internal static int __PropertyOffset_BulletId;

	internal static int __PropertyOffset_FeatherTarget;

	internal static int __PropertyOffset_MaxSpeed;

	internal static int __PropertyOffset_Acceleration;

	internal static int __PropertyOffset_MaxChangeStateTime;

	internal static int __PropertyOffset_ArriveDistance;

	public unsafe int BulletDelayTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletDelayTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletDelayTime) = value;
		}
	}

	public unsafe int SkillId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SkillId) = value;
		}
	}

	public unsafe string BulletId
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletId));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletId), value);
		}
	}

	public unsafe string FeatherTarget
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FeatherTarget));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FeatherTarget), value);
		}
	}

	public unsafe double MaxSpeed
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSpeed);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxSpeed) = value;
		}
	}

	public unsafe double Acceleration
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Acceleration);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Acceleration) = value;
		}
	}

	public unsafe int MaxChangeStateTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxChangeStateTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxChangeStateTime) = value;
		}
	}

	public unsafe int ArriveDistance
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArriveDistance);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArriveDistance) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Role/FemaleXL/Jiabeilina_FP/Data/BP_FlyingFeatherConfig.BP_FlyingFeatherConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_FlyingFeatherConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_FlyingFeatherConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_FlyingFeatherConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
