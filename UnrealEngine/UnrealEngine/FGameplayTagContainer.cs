#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/GameplayTags.GameplayTagContainer")]
[UnrealStructLayout(32, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 32)]
public class FGameplayTagContainer : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/GameplayTags.GameplayTagContainer";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_GameplayTags;

	private TArray<FGameplayTag>? _GameplayTags;

	internal static int __PropertyOffset_ParentTags;

	private TArray<FGameplayTag>? _ParentTags;

	public TArray<FGameplayTag> GameplayTags
	{
		get
		{
			FastCheckIsValid();
			return _GameplayTags ?? (_GameplayTags = new TArray<FGameplayTag>(NativePtr + __PropertyOffset_GameplayTags, MemoryOwner ?? this));
		}
		set
		{
			GameplayTags.CopyAssign(value);
		}
	}

	public TArray<FGameplayTag> ParentTags
	{
		get
		{
			FastCheckIsValid();
			return _ParentTags ?? (_ParentTags = new TArray<FGameplayTag>(NativePtr + __PropertyOffset_ParentTags, MemoryOwner ?? this));
		}
		set
		{
			ParentTags.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/GameplayTags.GameplayTagContainer", ref _ScriptStructPtr);
	}

	public FGameplayTagContainer()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FGameplayTagContainer(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGameplayTagContainer(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FGameplayTagContainer(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FGameplayTagContainer(Pointer, MemoryOwner);
	}
}
