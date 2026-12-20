using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/GameplayAbilities.GameplayAbilityLocalAnimMontage")]
[UnrealStructLayout(40, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 40)]
public class FGameplayAbilityLocalAnimMontage : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/GameplayAbilities.GameplayAbilityLocalAnimMontage";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_AnimMontage;

	internal static int __PropertyOffset_PlayBit;

	internal static int __PropertyOffset_AnimatingAbility;

	public unsafe UAnimMontage? AnimMontage
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAnimMontage>((void**)(NativePtr + __PropertyOffset_AnimMontage));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AnimMontage), value);
		}
	}

	public unsafe bool PlayBit
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_PlayBit);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_PlayBit) = value;
		}
	}

	public unsafe UGameplayAbility? AnimatingAbility
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UGameplayAbility>((void**)(NativePtr + __PropertyOffset_AnimatingAbility));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AnimatingAbility), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/GameplayAbilities.GameplayAbilityLocalAnimMontage", ref _ScriptStructPtr);
	}

	public FGameplayAbilityLocalAnimMontage()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FGameplayAbilityLocalAnimMontage(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGameplayAbilityLocalAnimMontage(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FGameplayAbilityLocalAnimMontage(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FGameplayAbilityLocalAnimMontage(Pointer, MemoryOwner);
	}
}
