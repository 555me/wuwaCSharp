using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.GamePlay.ElementalCasket;

[UnrealObjectPath("/Game/Aki/GamePlay/ElementalCasket/SPlayerElementalFieldConfig.SPlayerElementalFieldConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SPlayerElementalFieldConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/GamePlay/ElementalCasket/SPlayerElementalFieldConfig.SPlayerElementalFieldConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_UnopenedGameplayCueList;

	private TArray<long>? _UnopenedGameplayCueList;

	internal static int __PropertyOffset_OpenedFieldGameplayCueList;

	private TArray<long>? _OpenedFieldGameplayCueList;

	public TArray<long> UnopenedGameplayCueList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _UnopenedGameplayCueList ?? (_UnopenedGameplayCueList = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_UnopenedGameplayCueList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(UnopenedGameplayCueList, value);
		}
	}

	public TArray<long> OpenedFieldGameplayCueList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OpenedFieldGameplayCueList ?? (_OpenedFieldGameplayCueList = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_OpenedFieldGameplayCueList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(OpenedFieldGameplayCueList, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/GamePlay/ElementalCasket/SPlayerElementalFieldConfig.SPlayerElementalFieldConfig", ref _ScriptStructPtr));
	}

	public SPlayerElementalFieldConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SPlayerElementalFieldConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SPlayerElementalFieldConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SPlayerElementalFieldConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SPlayerElementalFieldConfig(Pointer, MemoryOwner);
	}
}
