using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSettings")]
[UnrealStructLayout(48, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 48)]
public class FKuroNiagaraFishSettings : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MinSpeed;

	internal static int __PropertyOffset_MaxSpeed;

	internal static int __PropertyOffset_PerceptionRadius;

	internal static int __PropertyOffset_AvoidanceRadius;

	internal static int __PropertyOffset_MaxSteerForce;

	internal static int __PropertyOffset_AlignWeight;

	internal static int __PropertyOffset_CohesionWeight;

	internal static int __PropertyOffset_SeparateWeight;

	internal static int __PropertyOffset_TargetWeight;

	internal static int __PropertyOffset_FleeWeight;

	internal static int __PropertyOffset_FleeSpeedBoost;

	internal static int __PropertyOffset_FleeSpeedRecoverRate;

	public unsafe float MinSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinSpeed) = value;
		}
	}

	public unsafe float MaxSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSpeed) = value;
		}
	}

	public unsafe float PerceptionRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PerceptionRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PerceptionRadius) = value;
		}
	}

	public unsafe float AvoidanceRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AvoidanceRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AvoidanceRadius) = value;
		}
	}

	public unsafe float MaxSteerForce
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSteerForce);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSteerForce) = value;
		}
	}

	public unsafe float AlignWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AlignWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AlignWeight) = value;
		}
	}

	public unsafe float CohesionWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CohesionWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CohesionWeight) = value;
		}
	}

	public unsafe float SeparateWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SeparateWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SeparateWeight) = value;
		}
	}

	public unsafe float TargetWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TargetWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TargetWeight) = value;
		}
	}

	public unsafe float FleeWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FleeWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FleeWeight) = value;
		}
	}

	public unsafe float FleeSpeedBoost
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FleeSpeedBoost);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FleeSpeedBoost) = value;
		}
	}

	public unsafe float FleeSpeedRecoverRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FleeSpeedRecoverRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FleeSpeedRecoverRate) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSettings", ref _ScriptStructPtr);
	}

	public FKuroNiagaraFishSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroNiagaraFishSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroNiagaraFishSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroNiagaraFishSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroNiagaraFishSettings(Pointer, MemoryOwner);
	}
}
