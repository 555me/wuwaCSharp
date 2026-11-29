using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Role.Common.Data.Structure;

[UnrealObjectPath("/Game/Aki/Character/Role/Common/Data/Structure/BP_OverShoulderModeConfig.BP_OverShoulderModeConfig_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_OverShoulderModeConfig_C : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/Role/Common/Data/Structure/BP_OverShoulderModeConfig.BP_OverShoulderModeConfig_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MinTurnSpeed;

	internal static int __PropertyOffset_MaxTurnSpeed;

	internal static int __PropertyOffset_LerpBeginDeg;

	internal static int __PropertyOffset_LerpCurve;

	internal static int __PropertyOffset_LerpPow;

	internal static int __PropertyOffset_SprintExitInputDegAbs;

	internal static int __PropertyOffset_TagList;

	private FGameplayTagContainer? _TagList;

	public unsafe float MinTurnSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinTurnSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinTurnSpeed) = value;
		}
	}

	public unsafe float MaxTurnSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxTurnSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxTurnSpeed) = value;
		}
	}

	public unsafe float LerpBeginDeg
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpBeginDeg);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpBeginDeg) = value;
		}
	}

	public unsafe UCurveFloat? LerpCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float LerpPow
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpPow);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LerpPow) = value;
		}
	}

	public unsafe float SprintExitInputDegAbs
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintExitInputDegAbs);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintExitInputDegAbs) = value;
		}
	}

	public FGameplayTagContainer TagList
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _TagList;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_TagList, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_TagList = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_TagList, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Role/Common/Data/Structure/BP_OverShoulderModeConfig.BP_OverShoulderModeConfig_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_OverShoulderModeConfig_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_OverShoulderModeConfig_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_OverShoulderModeConfig_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
