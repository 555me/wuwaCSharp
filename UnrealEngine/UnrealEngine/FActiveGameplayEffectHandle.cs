using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/GameplayAbilities.ActiveGameplayEffectHandle")]
[UnrealStructLayout(8, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 8)]
public class FActiveGameplayEffectHandle : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/GameplayAbilities.ActiveGameplayEffectHandle";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Handle;

	internal static int __PropertyOffset_bPassedFiltersAndWasExecuted;

	public unsafe int Handle
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Handle);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Handle) = value;
		}
	}

	public unsafe bool bPassedFiltersAndWasExecuted
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPassedFiltersAndWasExecuted);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPassedFiltersAndWasExecuted) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/GameplayAbilities.ActiveGameplayEffectHandle", ref _ScriptStructPtr);
	}

	public FActiveGameplayEffectHandle()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FActiveGameplayEffectHandle(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FActiveGameplayEffectHandle(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FActiveGameplayEffectHandle(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FActiveGameplayEffectHandle(Pointer, MemoryOwner);
	}
}
