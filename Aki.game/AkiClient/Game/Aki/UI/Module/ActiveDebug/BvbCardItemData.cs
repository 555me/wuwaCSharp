using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.UI.Module.ActiveDebug;

[UnrealObjectPath("/Game/Aki/UI/Module/ActiveDebug/BvbCardItemData.BvbCardItemData")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BvbCardItemData : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/UI/Module/ActiveDebug/BvbCardItemData.BvbCardItemData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_CardName;

	internal static int __PropertyOffset_Cost;

	internal static int __PropertyOffset_Element;

	internal static int __PropertyOffset_Power;

	internal static int __PropertyOffset_CardDesc;

	internal static int __PropertyOffset_EffectList;

	private TArray<BvbEffectItemData>? _EffectList;

	public unsafe string CardName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CardName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CardName), value);
		}
	}

	public unsafe string Cost
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Cost));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Cost), value);
		}
	}

	public unsafe string Element
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Element));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Element), value);
		}
	}

	public unsafe string Power
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Power));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Power), value);
		}
	}

	public unsafe string CardDesc
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CardDesc));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CardDesc), value);
		}
	}

	public TArray<BvbEffectItemData> EffectList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EffectList ?? (_EffectList = new TArray<BvbEffectItemData>(((UnrealObject)this).NativePtr + __PropertyOffset_EffectList, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<BvbEffectItemData>(EffectList, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/UI/Module/ActiveDebug/BvbCardItemData.BvbCardItemData", ref _ScriptStructPtr));
	}

	public BvbCardItemData()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public BvbCardItemData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public BvbCardItemData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new BvbCardItemData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new BvbCardItemData(Pointer, MemoryOwner);
	}
}
