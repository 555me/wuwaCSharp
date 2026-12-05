using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.QuickTimeAction;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/SQtaInputDistribute.SQtaInputDistribute")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SQtaInputDistribute : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/QuickTimeAction/SQtaInputDistribute.SQtaInputDistribute";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FightInputRoot;

	internal static int __PropertyOffset_FightActionInput;

	internal static int __PropertyOffset_FightAxisInput;

	internal static int __PropertyOffset_InteractionRoot;

	internal static int __PropertyOffset_UiInputRoot;

	public unsafe bool FightInputRoot
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FightInputRoot);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FightInputRoot) = value;
		}
	}

	public unsafe bool FightActionInput
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FightActionInput);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FightActionInput) = value;
		}
	}

	public unsafe bool FightAxisInput
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FightAxisInput);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FightAxisInput) = value;
		}
	}

	public unsafe bool InteractionRoot
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionRoot);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InteractionRoot) = value;
		}
	}

	public unsafe bool UiInputRoot
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UiInputRoot);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UiInputRoot) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/QuickTimeAction/SQtaInputDistribute.SQtaInputDistribute", ref _ScriptStructPtr));
	}

	public SQtaInputDistribute()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SQtaInputDistribute(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SQtaInputDistribute(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaInputDistribute(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaInputDistribute(Pointer, MemoryOwner);
	}
}
