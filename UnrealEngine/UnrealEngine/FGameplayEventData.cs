#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/GameplayAbilities.GameplayEventData")]
[UnrealStructLayout(184, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 184)]
public class FGameplayEventData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/GameplayAbilities.GameplayEventData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_EventTag;

	internal static int __PropertyOffset_Instigator;

	internal static int __PropertyOffset_Target;

	internal static int __PropertyOffset_OptionalObject;

	internal static int __PropertyOffset_OptionalObject2;

	internal static int __PropertyOffset_InstigatorTags;

	private FGameplayTagContainer? _InstigatorTags;

	internal static int __PropertyOffset_TargetTags;

	private FGameplayTagContainer? _TargetTags;

	internal static int __PropertyOffset_EventMagnitude;

	public unsafe FGameplayTag EventTag
	{
		get
		{
			return *(FGameplayTag*)(NativePtr + __PropertyOffset_EventTag);
		}
		set
		{
			*(FGameplayTag*)(NativePtr + __PropertyOffset_EventTag) = value;
		}
	}

	public unsafe AActor? Instigator
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_Instigator));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Instigator), value);
		}
	}

	public unsafe AActor? Target
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(NativePtr + __PropertyOffset_Target));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Target), value);
		}
	}

	public unsafe UObject? OptionalObject
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_OptionalObject));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OptionalObject), value);
		}
	}

	public unsafe UObject? OptionalObject2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UObject>((void**)(NativePtr + __PropertyOffset_OptionalObject2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_OptionalObject2), value);
		}
	}

	public FGameplayTagContainer InstigatorTags
	{
		get
		{
			FastCheckIsValid();
			return _InstigatorTags ?? (_InstigatorTags = new FGameplayTagContainer(NativePtr + __PropertyOffset_InstigatorTags, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), NativePtr + __PropertyOffset_InstigatorTags, value.NativePtr);
		}
	}

	public FGameplayTagContainer TargetTags
	{
		get
		{
			FastCheckIsValid();
			return _TargetTags ?? (_TargetTags = new FGameplayTagContainer(NativePtr + __PropertyOffset_TargetTags, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), NativePtr + __PropertyOffset_TargetTags, value.NativePtr);
		}
	}

	public unsafe float EventMagnitude
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EventMagnitude);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EventMagnitude) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/GameplayAbilities.GameplayEventData", ref _ScriptStructPtr);
	}

	public FGameplayEventData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FGameplayEventData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGameplayEventData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FGameplayEventData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FGameplayEventData(Pointer, MemoryOwner);
	}
}
