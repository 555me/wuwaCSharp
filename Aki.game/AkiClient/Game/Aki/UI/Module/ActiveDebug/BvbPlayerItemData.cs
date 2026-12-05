using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.UI.Module.ActiveDebug;

[UnrealObjectPath("/Game/Aki/UI/Module/ActiveDebug/BvbPlayerItemData.BvbPlayerItemData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BvbPlayerItemData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/UI/Module/ActiveDebug/BvbPlayerItemData.BvbPlayerItemData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CardsOnField;

	private TArray<BvbCardItemData>? _CardsOnField;

	internal static int __PropertyOffset_CardsOnHand;

	private TArray<BvbCardItemData>? _CardsOnHand;

	internal static int __PropertyOffset_CardsInLibrary;

	private TArray<BvbCardItemData>? _CardsInLibrary;

	public TArray<BvbCardItemData> CardsOnField
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CardsOnField ?? (_CardsOnField = new TArray<BvbCardItemData>(((UnrealObject)this).NativePtr + __PropertyOffset_CardsOnField, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<BvbCardItemData>(CardsOnField, value);
		}
	}

	public TArray<BvbCardItemData> CardsOnHand
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CardsOnHand ?? (_CardsOnHand = new TArray<BvbCardItemData>(((UnrealObject)this).NativePtr + __PropertyOffset_CardsOnHand, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<BvbCardItemData>(CardsOnHand, value);
		}
	}

	public TArray<BvbCardItemData> CardsInLibrary
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CardsInLibrary ?? (_CardsInLibrary = new TArray<BvbCardItemData>(((UnrealObject)this).NativePtr + __PropertyOffset_CardsInLibrary, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<BvbCardItemData>(CardsInLibrary, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/UI/Module/ActiveDebug/BvbPlayerItemData.BvbPlayerItemData", ref _ScriptStructPtr));
	}

	public BvbPlayerItemData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public BvbPlayerItemData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public BvbPlayerItemData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new BvbPlayerItemData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new BvbPlayerItemData(Pointer, MemoryOwner);
	}
}
