using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.UI.Module.ActiveDebug;

[UnrealObjectPath("/Game/Aki/UI/Module/ActiveDebug/BvbEffectItemData.BvbEffectItemData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BvbEffectItemData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/UI/Module/ActiveDebug/BvbEffectItemData.BvbEffectItemData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Title;

	internal static int __PropertyOffset_Desc;

	internal static int __PropertyOffset_ChildTitleList;

	private TArray<string>? _ChildTitleList;

	internal static int __PropertyOffset_ChildDescList;

	private TArray<string>? _ChildDescList;

	public unsafe string Title
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Title));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Title), value);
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

	public TArray<string> ChildTitleList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ChildTitleList ?? (_ChildTitleList = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_ChildTitleList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(ChildTitleList, value);
		}
	}

	public TArray<string> ChildDescList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ChildDescList ?? (_ChildDescList = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_ChildDescList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(ChildDescList, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/UI/Module/ActiveDebug/BvbEffectItemData.BvbEffectItemData", ref _ScriptStructPtr));
	}

	public BvbEffectItemData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public BvbEffectItemData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public BvbEffectItemData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new BvbEffectItemData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new BvbEffectItemData(Pointer, MemoryOwner);
	}
}
