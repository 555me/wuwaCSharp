using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.QuickTimeAction.Customization;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/Customization/SQtaCustomizationParam_Event.SQtaCustomizationParam_Event")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SQtaCustomizationParam_Event : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/QuickTimeAction/Customization/SQtaCustomizationParam_Event.SQtaCustomizationParam_Event";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_EventTag;

	internal static int __PropertyOffset_Param1;

	internal static int __PropertyOffset_Param2;

	public unsafe FGameplayTag EventTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EventTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EventTag), value);
		}
	}

	public unsafe float Param1
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Param1);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Param1) = value;
		}
	}

	public unsafe float Param2
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Param2);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Param2) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/QuickTimeAction/Customization/SQtaCustomizationParam_Event.SQtaCustomizationParam_Event", ref _ScriptStructPtr));
	}

	public SQtaCustomizationParam_Event()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SQtaCustomizationParam_Event(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SQtaCustomizationParam_Event(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaCustomizationParam_Event(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaCustomizationParam_Event(Pointer, MemoryOwner);
	}
}
