using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Shape2D_DamageEffect")]
[UnrealStructLayout(20, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 20)]
public class FKSC_Shape2D_DamageEffect : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Shape2D_DamageEffect";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_IsRecordedCombo;

	internal static int __PropertyOffset_RecoverSkillEnergy;

	internal static int __PropertyOffset_RecoverSprintEnergy;

	internal static int __PropertyOffset_RecoverFeverEnergy;

	internal static int __PropertyOffset_IsRecoverTeamSkillEnergy;

	public unsafe bool IsRecordedCombo
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsRecordedCombo);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsRecordedCombo) = value;
		}
	}

	public unsafe float RecoverSkillEnergy
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RecoverSkillEnergy);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RecoverSkillEnergy) = value;
		}
	}

	public unsafe float RecoverSprintEnergy
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RecoverSprintEnergy);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RecoverSprintEnergy) = value;
		}
	}

	public unsafe float RecoverFeverEnergy
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RecoverFeverEnergy);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RecoverFeverEnergy) = value;
		}
	}

	public unsafe bool IsRecoverTeamSkillEnergy
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsRecoverTeamSkillEnergy);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsRecoverTeamSkillEnergy) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSimpleCombat.KSC_Shape2D_DamageEffect", ref _ScriptStructPtr);
	}

	public FKSC_Shape2D_DamageEffect()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKSC_Shape2D_DamageEffect(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKSC_Shape2D_DamageEffect(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKSC_Shape2D_DamageEffect(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKSC_Shape2D_DamageEffect(Pointer, MemoryOwner);
	}
}
