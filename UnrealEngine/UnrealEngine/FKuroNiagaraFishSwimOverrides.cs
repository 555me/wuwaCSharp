using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSwimOverrides")]
[UnrealStructLayout(72, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 72)]
public class FKuroNiagaraFishSwimOverrides : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSwimOverrides";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bOverride_MinSpeed;

	internal static int __PropertyOffset_MinSpeed;

	internal static int __PropertyOffset_bOverride_MaxSpeed;

	internal static int __PropertyOffset_MaxSpeed;

	internal static int __PropertyOffset_bOverride_MaxTurnRate;

	internal static int __PropertyOffset_MaxTurnRate;

	internal static int __PropertyOffset_bOverride_AlignWeight;

	internal static int __PropertyOffset_AlignWeight;

	internal static int __PropertyOffset_bOverride_CohesionWeight;

	internal static int __PropertyOffset_CohesionWeight;

	internal static int __PropertyOffset_bOverride_SeparateWeight;

	internal static int __PropertyOffset_SeparateWeight;

	internal static int __PropertyOffset_bOverride_SeparationRadius;

	internal static int __PropertyOffset_SeparationRadius;

	internal static int __PropertyOffset_bOverride_SpeedVariation;

	internal static int __PropertyOffset_SpeedVariation;

	internal static int __PropertyOffset_bOverride_SlotWander;

	internal static int __PropertyOffset_SlotWander;

	public unsafe bool bOverride_MinSpeed
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_MinSpeed);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_MinSpeed) = value;
		}
	}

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

	public unsafe bool bOverride_MaxSpeed
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_MaxSpeed);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_MaxSpeed) = value;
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

	public unsafe bool bOverride_MaxTurnRate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_MaxTurnRate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_MaxTurnRate) = value;
		}
	}

	public unsafe float MaxTurnRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxTurnRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxTurnRate) = value;
		}
	}

	public unsafe bool bOverride_AlignWeight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_AlignWeight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_AlignWeight) = value;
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

	public unsafe bool bOverride_CohesionWeight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_CohesionWeight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_CohesionWeight) = value;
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

	public unsafe bool bOverride_SeparateWeight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_SeparateWeight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_SeparateWeight) = value;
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

	public unsafe bool bOverride_SeparationRadius
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_SeparationRadius);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_SeparationRadius) = value;
		}
	}

	public unsafe float SeparationRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SeparationRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SeparationRadius) = value;
		}
	}

	public unsafe bool bOverride_SpeedVariation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_SpeedVariation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_SpeedVariation) = value;
		}
	}

	public unsafe float SpeedVariation
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpeedVariation);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpeedVariation) = value;
		}
	}

	public unsafe bool bOverride_SlotWander
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bOverride_SlotWander);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bOverride_SlotWander) = value;
		}
	}

	public unsafe float SlotWander
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SlotWander);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SlotWander) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroRenderingRuntimeBPPlugin.KuroNiagaraFishSwimOverrides", ref _ScriptStructPtr);
	}

	public FKuroNiagaraFishSwimOverrides()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroNiagaraFishSwimOverrides(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroNiagaraFishSwimOverrides(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroNiagaraFishSwimOverrides(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroNiagaraFishSwimOverrides(Pointer, MemoryOwner);
	}
}
