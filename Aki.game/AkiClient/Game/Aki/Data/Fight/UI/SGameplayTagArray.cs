using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Fight.UI;

[UnrealObjectPath("/Game/Aki/Data/Fight/UI/SGameplayTagArray.SGameplayTagArray")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SGameplayTagArray : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Fight/UI/SGameplayTagArray.SGameplayTagArray";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Value;

	private TArray<FGameplayTag>? _Value;

	public TArray<FGameplayTag> Value
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Value ?? (_Value = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_Value, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(Value, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Fight/UI/SGameplayTagArray.SGameplayTagArray", ref _ScriptStructPtr));
	}

	public SGameplayTagArray()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SGameplayTagArray(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SGameplayTagArray(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SGameplayTagArray(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SGameplayTagArray(Pointer, MemoryOwner);
	}
}
