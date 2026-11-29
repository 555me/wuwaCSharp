using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Data.Qte;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.QuickTimeAction;

[UnrealObjectPath("/Game/Aki/Data/QuickTimeAction/SQtaResultAction.SQtaResultAction")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SQtaResultAction : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/QuickTimeAction/SQtaResultAction.SQtaResultAction";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ResultType;

	internal static int __PropertyOffset_Actions;

	private TArray<SBattleQteAction>? _Actions;

	public unsafe TEnumAsByte<EQtaResultType> ResultType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EQtaResultType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResultType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ResultType), value);
		}
	}

	public TArray<SBattleQteAction> Actions
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Actions ?? (_Actions = new TArray<SBattleQteAction>(((UnrealObject)this).NativePtr + __PropertyOffset_Actions, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SBattleQteAction>(Actions, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/QuickTimeAction/SQtaResultAction.SQtaResultAction", ref _ScriptStructPtr));
	}

	public SQtaResultAction()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SQtaResultAction(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SQtaResultAction(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaResultAction(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SQtaResultAction(Pointer, MemoryOwner);
	}
}
