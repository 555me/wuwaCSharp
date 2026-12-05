using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.QuickTimeAction;

[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/SQtaCondition.SQtaCondition")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SQtaCondition : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/QuickTimeAction/SQtaCondition.SQtaCondition";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Formula;

	internal static int __PropertyOffset_Contents;

	private TArray<SQtaCondition_Content>? _Contents;

	public unsafe string Formula
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Formula));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Formula), value);
		}
	}

	public TArray<SQtaCondition_Content> Contents
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Contents ?? (_Contents = new TArray<SQtaCondition_Content>(((UnrealObject)this).NativePtr + __PropertyOffset_Contents, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SQtaCondition_Content>(Contents, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/QuickTimeAction/SQtaCondition.SQtaCondition", ref _ScriptStructPtr));
	}

	public SQtaCondition()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SQtaCondition(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SQtaCondition(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaCondition(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaCondition(Pointer, MemoryOwner);
	}
}
