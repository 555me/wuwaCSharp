using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSCSkillTableRow")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 104)]
public class FKSCSkillTableRow : FKSCTableRowBase, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSCSkillTableRow";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_OperateType;

	internal static int __PropertyOffset_PressTime;

	internal static int __PropertyOffset_PsFeedbackId;

	internal static int __PropertyOffset_ChargeCueId;

	internal static int __PropertyOffset_ChargeFullCueId;

	internal static int __PropertyOffset_SkillId;

	public unsafe EKSC_OperateType OperateType
	{
		get
		{
			return *(EKSC_OperateType*)(NativePtr + __PropertyOffset_OperateType);
		}
		set
		{
			*(EKSC_OperateType*)(NativePtr + __PropertyOffset_OperateType) = value;
		}
	}

	public unsafe float PressTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PressTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PressTime) = value;
		}
	}

	public unsafe string PsFeedbackId
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_PsFeedbackId));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_PsFeedbackId), value);
		}
	}

	public unsafe int ChargeCueId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ChargeCueId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ChargeCueId) = value;
		}
	}

	public unsafe int ChargeFullCueId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ChargeFullCueId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ChargeFullCueId) = value;
		}
	}

	public unsafe int SkillId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SkillId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SkillId) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSimpleCombat.KSCSkillTableRow", ref _ScriptStructPtr);
	}

	public FKSCSkillTableRow()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKSCSkillTableRow(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKSCSkillTableRow(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKSCSkillTableRow(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKSCSkillTableRow(Pointer, MemoryOwner);
	}
}
