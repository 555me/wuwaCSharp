using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.Input.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.AnimNotifyState;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/AnimNotifyState/SAnimNotifyInteractInfo.SAnimNotifyInteractInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SAnimNotifyInteractInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/AnimNotifyState/SAnimNotifyInteractInfo.SAnimNotifyInteractInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_IsShowInteractUi;

	internal static int __PropertyOffset_InteractText;

	internal static int __PropertyOffset_InteractIconType;

	internal static int __PropertyOffset_InputAction;

	public unsafe bool IsShowInteractUi
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShowInteractUi);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsShowInteractUi) = value;
		}
	}

	public unsafe string InteractText
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractText));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractText), value);
		}
	}

	public unsafe TEnumAsByte<EExternalInteractIcon> InteractIconType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EExternalInteractIcon>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractIconType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractIconType), value);
		}
	}

	public unsafe TEnumAsByte<EInputAction> InputAction
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EInputAction>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputAction));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_InputAction), value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/AnimNotifyState/SAnimNotifyInteractInfo.SAnimNotifyInteractInfo", ref _ScriptStructPtr));
	}

	public SAnimNotifyInteractInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SAnimNotifyInteractInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SAnimNotifyInteractInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SAnimNotifyInteractInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SAnimNotifyInteractInfo(Pointer, MemoryOwner);
	}
}
