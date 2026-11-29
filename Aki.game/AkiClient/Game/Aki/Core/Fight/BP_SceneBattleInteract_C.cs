using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Core.Fight;

[UnrealObjectPath("/Game/Aki/Core/Fight/BP_SceneBattleInteract.BP_SceneBattleInteract_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SceneBattleInteract_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Core/Fight/BP_SceneBattleInteract.BP_SceneBattleInteract_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ShapeType;

	internal static int __PropertyOffset_WeaponType;

	internal static int __PropertyOffset_EffectRadius;

	internal static int __PropertyOffset_CollisionRadius;

	internal static int __PropertyOffset_CollisionHalfHeight;

	internal static int __PropertyOffset_CollisionOffset;

	internal static int __PropertyOffset_Interval;

	internal static int __PropertyOffset_RippleRadius;

	internal static int __PropertyOffset_RippleIntensity;

	internal static int __PropertyOffset_RippleType;

	internal static int __PropertyOffset_RippleDensity;

	internal static int __PropertyOffset_EntityType;

	internal static int __PropertyOffset_BreakEvent;

	internal static int __PropertyOffset_BreakIntensity;

	internal static int __PropertyOffset_BreakRadius;

	internal static int __PropertyOffset_RippleMinConnectDistance;

	internal static int __PropertyOffset_RippleMaxConnectDistance;

	internal static int __PropertyOffset_SendWeaponEvent;

	internal static int __PropertyOffset_ForceFieldRadius;

	internal static int __PropertyOffset_RotationalForceField;

	internal static int __PropertyOffset_CentripetalForceField;

	internal static int __PropertyOffset_DirectionalForceField;

	internal static int __PropertyOffset_NoiseForceField;

	internal static int __PropertyOffset_WeaponRadius;

	internal static int __PropertyOffset_WeaponOffset;

	internal static int __PropertyOffset_SampleIntensity;

	public unsafe int ShapeType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShapeType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShapeType) = value;
		}
	}

	public unsafe int WeaponType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponType) = value;
		}
	}

	public unsafe float EffectRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectRadius) = value;
		}
	}

	public unsafe float CollisionRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionRadius) = value;
		}
	}

	public unsafe float CollisionHalfHeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionHalfHeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionHalfHeight) = value;
		}
	}

	public unsafe FVectorDouble CollisionOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionOffset), value);
		}
	}

	public unsafe int Interval
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Interval);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Interval) = value;
		}
	}

	public unsafe float RippleRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleRadius) = value;
		}
	}

	public unsafe float RippleIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleIntensity) = value;
		}
	}

	public unsafe int RippleType
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleType);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleType) = value;
		}
	}

	public unsafe float RippleDensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleDensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleDensity) = value;
		}
	}

	public unsafe TEnumAsByte<ESceneBattleInteractEntityType> EntityType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESceneBattleInteractEntityType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EntityType), value);
		}
	}

	public unsafe bool BreakEvent
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreakEvent);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreakEvent) = value;
		}
	}

	public unsafe float BreakIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreakIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreakIntensity) = value;
		}
	}

	public unsafe float BreakRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreakRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BreakRadius) = value;
		}
	}

	public unsafe float RippleMinConnectDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleMinConnectDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleMinConnectDistance) = value;
		}
	}

	public unsafe float RippleMaxConnectDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleMaxConnectDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleMaxConnectDistance) = value;
		}
	}

	public unsafe bool SendWeaponEvent
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SendWeaponEvent);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_SendWeaponEvent) = value;
		}
	}

	public unsafe float ForceFieldRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceFieldRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceFieldRadius) = value;
		}
	}

	public unsafe float RotationalForceField
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationalForceField);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationalForceField) = value;
		}
	}

	public unsafe float CentripetalForceField
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CentripetalForceField);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CentripetalForceField) = value;
		}
	}

	public unsafe FVector DirectionalForceField
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DirectionalForceField));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DirectionalForceField), value);
		}
	}

	public unsafe float NoiseForceField
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoiseForceField);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NoiseForceField) = value;
		}
	}

	public unsafe float WeaponRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponRadius) = value;
		}
	}

	public unsafe FVector WeaponOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_WeaponOffset), value);
		}
	}

	public unsafe float SampleIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SampleIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SampleIntensity) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Core/Fight/BP_SceneBattleInteract.BP_SceneBattleInteract_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SceneBattleInteract_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SceneBattleInteract_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SceneBattleInteract_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
