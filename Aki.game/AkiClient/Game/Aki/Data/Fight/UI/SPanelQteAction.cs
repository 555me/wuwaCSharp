using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.UI;

[UnrealObjectPath("/Game/Aki/Data/Fight/UI/SPanelQteAction.SPanelQteAction")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SPanelQteAction : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/UI/SPanelQteAction.SPanelQteAction";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Target;

	internal static int __PropertyOffset_AddTags;

	private TArray<FGameplayTag>? _AddTags;

	internal static int __PropertyOffset_RemoveTags;

	private TArray<FGameplayTag>? _RemoveTags;

	internal static int __PropertyOffset_AddBuffs;

	private TArray<long>? _AddBuffs;

	internal static int __PropertyOffset_CustomActions;

	private TArray<TEnumAsByte<EPanelQteCustomAction>>? _CustomActions;

	public unsafe int Target
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Target) = value;
		}
	}

	public TArray<FGameplayTag> AddTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AddTags ?? (_AddTags = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_AddTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(AddTags, value);
		}
	}

	public TArray<FGameplayTag> RemoveTags
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RemoveTags ?? (_RemoveTags = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_RemoveTags, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(RemoveTags, value);
		}
	}

	public TArray<long> AddBuffs
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AddBuffs ?? (_AddBuffs = new TArray<long>(((UnrealObject)this).NativePtr + __PropertyOffset_AddBuffs, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<long>(AddBuffs, value);
		}
	}

	public TArray<TEnumAsByte<EPanelQteCustomAction>> CustomActions
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomActions ?? (_CustomActions = new TArray<TEnumAsByte<EPanelQteCustomAction>>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomActions, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EPanelQteCustomAction>>(CustomActions, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/UI/SPanelQteAction.SPanelQteAction", ref _ScriptStructPtr));
	}

	public SPanelQteAction()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SPanelQteAction(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SPanelQteAction(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SPanelQteAction(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SPanelQteAction(Pointer, MemoryOwner);
	}
}
