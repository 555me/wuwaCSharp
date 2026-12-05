using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Qte;

[UnrealObjectPath("/Game/Aki/Data/Qte/SBattleQte.SBattleQte")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SBattleQte : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Qte/SBattleQte.SBattleQte";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_QteId;

	internal static int __PropertyOffset_Desc;

	internal static int __PropertyOffset_SuccessActions;

	private TArray<SBattleQteAction>? _SuccessActions;

	internal static int __PropertyOffset_FailActions;

	private TArray<SBattleQteAction>? _FailActions;

	public unsafe int QteId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_QteId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_QteId) = value;
		}
	}

	public unsafe string Desc
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Desc));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Desc), value);
		}
	}

	public TArray<SBattleQteAction> SuccessActions
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SuccessActions ?? (_SuccessActions = new TArray<SBattleQteAction>(((UnrealObject)this).NativePtr + __PropertyOffset_SuccessActions, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SBattleQteAction>(SuccessActions, value);
		}
	}

	public TArray<SBattleQteAction> FailActions
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FailActions ?? (_FailActions = new TArray<SBattleQteAction>(((UnrealObject)this).NativePtr + __PropertyOffset_FailActions, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SBattleQteAction>(FailActions, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Qte/SBattleQte.SBattleQte", ref _ScriptStructPtr));
	}

	public SBattleQte()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SBattleQte(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SBattleQte(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SBattleQte(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SBattleQte(Pointer, MemoryOwner);
	}
}
