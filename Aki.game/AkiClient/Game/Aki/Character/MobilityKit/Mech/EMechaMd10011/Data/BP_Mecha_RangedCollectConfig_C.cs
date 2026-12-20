using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.MobilityKit.Mech.EMechaMd10011.Data;

[UnrealObjectPath("/Game/Aki/Character/MobilityKit/Mech/EMechaMd10011/Data/BP_Mecha_RangedCollectConfig.BP_Mecha_RangedCollectConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_Mecha_RangedCollectConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/MobilityKit/Mech/EMechaMd10011/Data/BP_Mecha_RangedCollectConfig.BP_Mecha_RangedCollectConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SkillId;

	internal static int __PropertyOffset_DefaultEffectBuffId;

	internal static int __PropertyOffset_BatchRangedCollectRadius;

	internal static int __PropertyOffset_BatchRangedCollectMaxCount;

	internal static int __PropertyOffset_CollectBulletRowName;

	internal static int __PropertyOffset_RangedCollectOutboundInitialSpeed;

	internal static int __PropertyOffset_RangedCollectOutboundAcceleration;

	internal static int __PropertyOffset_RangedCollectOutboundMaxSpeed;

	internal static int __PropertyOffset_RangedCollectOutboundCaptureDistance;

	internal static int __PropertyOffset_RangedCollectReturnInitialSpeed;

	internal static int __PropertyOffset_RangedCollectReturnAcceleration;

	internal static int __PropertyOffset_RangedCollectReturnMaxSpeed;

	internal static int __PropertyOffset_RangedCollectReturnCaptureDistance;

	internal static int __PropertyOffset_RangedCollectReturnDistanceLimit;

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

	public unsafe long DefaultEffectBuffId
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultEffectBuffId);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultEffectBuffId) = value;
		}
	}

	public unsafe float BatchRangedCollectRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BatchRangedCollectRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BatchRangedCollectRadius) = value;
		}
	}

	public unsafe int BatchRangedCollectMaxCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BatchRangedCollectMaxCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BatchRangedCollectMaxCount) = value;
		}
	}

	public unsafe string CollectBulletRowName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollectBulletRowName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollectBulletRowName), value);
		}
	}

	public unsafe float RangedCollectOutboundInitialSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectOutboundInitialSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectOutboundInitialSpeed) = value;
		}
	}

	public unsafe float RangedCollectOutboundAcceleration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectOutboundAcceleration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectOutboundAcceleration) = value;
		}
	}

	public unsafe float RangedCollectOutboundMaxSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectOutboundMaxSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectOutboundMaxSpeed) = value;
		}
	}

	public unsafe float RangedCollectOutboundCaptureDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectOutboundCaptureDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectOutboundCaptureDistance) = value;
		}
	}

	public unsafe float RangedCollectReturnInitialSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectReturnInitialSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectReturnInitialSpeed) = value;
		}
	}

	public unsafe float RangedCollectReturnAcceleration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectReturnAcceleration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectReturnAcceleration) = value;
		}
	}

	public unsafe float RangedCollectReturnMaxSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectReturnMaxSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectReturnMaxSpeed) = value;
		}
	}

	public unsafe float RangedCollectReturnCaptureDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectReturnCaptureDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectReturnCaptureDistance) = value;
		}
	}

	public unsafe float RangedCollectReturnDistanceLimit
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectReturnDistanceLimit);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RangedCollectReturnDistanceLimit) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/MobilityKit/Mech/EMechaMd10011/Data/BP_Mecha_RangedCollectConfig.BP_Mecha_RangedCollectConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_Mecha_RangedCollectConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_Mecha_RangedCollectConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_Mecha_RangedCollectConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
