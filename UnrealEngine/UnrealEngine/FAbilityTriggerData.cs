using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/GameplayAbilities.AbilityTriggerData")]
[UnrealStructLayout(16, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FAbilityTriggerData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/GameplayAbilities.AbilityTriggerData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_TriggerTag;

	internal static int __PropertyOffset_TriggerSource;

	public unsafe FGameplayTag TriggerTag
	{
		get
		{
			return *(FGameplayTag*)(NativePtr + __PropertyOffset_TriggerTag);
		}
		set
		{
			*(FGameplayTag*)(NativePtr + __PropertyOffset_TriggerTag) = value;
		}
	}

	public unsafe TEnumAsByte<EGameplayAbilityTriggerSource> TriggerSource
	{
		get
		{
			return *(TEnumAsByte<EGameplayAbilityTriggerSource>*)(NativePtr + __PropertyOffset_TriggerSource);
		}
		set
		{
			*(TEnumAsByte<EGameplayAbilityTriggerSource>*)(NativePtr + __PropertyOffset_TriggerSource) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/GameplayAbilities.AbilityTriggerData", ref _ScriptStructPtr);
	}

	public FAbilityTriggerData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAbilityTriggerData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAbilityTriggerData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAbilityTriggerData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAbilityTriggerData(Pointer, MemoryOwner);
	}
}
