using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.QuickTimeAction.Customization;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/Customization/SQtaCustomizationParam_Progress.SQtaCustomizationParam_Progress")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SQtaCustomizationParam_Progress : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/QuickTimeAction/Customization/SQtaCustomizationParam_Progress.SQtaCustomizationParam_Progress";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_InitProgress;

	internal static int __PropertyOffset_MaxProgress;

	internal static int __PropertyOffset_AutoSpeed;

	internal static int __PropertyOffset_AdditionSpeed;

	public unsafe float InitProgress
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitProgress);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_InitProgress) = value;
		}
	}

	public unsafe float MaxProgress
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxProgress);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxProgress) = value;
		}
	}

	public unsafe float AutoSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AutoSpeed) = value;
		}
	}

	public unsafe float AdditionSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdditionSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AdditionSpeed) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/QuickTimeAction/Customization/SQtaCustomizationParam_Progress.SQtaCustomizationParam_Progress", ref _ScriptStructPtr));
	}

	public SQtaCustomizationParam_Progress()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SQtaCustomizationParam_Progress(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SQtaCustomizationParam_Progress(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaCustomizationParam_Progress(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaCustomizationParam_Progress(Pointer, MemoryOwner);
	}
}
