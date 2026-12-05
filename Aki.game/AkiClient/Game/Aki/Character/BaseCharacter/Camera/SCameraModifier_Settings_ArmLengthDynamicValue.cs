using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Camera;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_Settings_ArmLengthDynamicValue.SCameraModifier_Settings_ArmLengthDynamicValue")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCameraModifier_Settings_ArmLengthDynamicValue : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_Settings_ArmLengthDynamicValue.SCameraModifier_Settings_ArmLengthDynamicValue";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ArmLengthDynamicValueType;

	internal static int __PropertyOffset_SkillId;

	internal static int __PropertyOffset_ArmLength;

	public unsafe TEnumAsByte<ECameraModifier_Settings_ArmLengthDynamicValueType> ArmLengthDynamicValueType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ECameraModifier_Settings_ArmLengthDynamicValueType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthDynamicValueType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLengthDynamicValueType), value);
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

	public unsafe int ArmLength
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLength);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ArmLength) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/Camera/SCameraModifier_Settings_ArmLengthDynamicValue.SCameraModifier_Settings_ArmLengthDynamicValue", ref _ScriptStructPtr));
	}

	public SCameraModifier_Settings_ArmLengthDynamicValue()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCameraModifier_Settings_ArmLengthDynamicValue(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCameraModifier_Settings_ArmLengthDynamicValue(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraModifier_Settings_ArmLengthDynamicValue(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCameraModifier_Settings_ArmLengthDynamicValue(Pointer, MemoryOwner);
	}
}
