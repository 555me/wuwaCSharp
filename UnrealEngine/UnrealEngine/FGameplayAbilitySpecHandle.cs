using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/GameplayAbilities.GameplayAbilitySpecHandle")]
[UnrealStructLayout(4, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 4)]
public class FGameplayAbilitySpecHandle : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/GameplayAbilities.GameplayAbilitySpecHandle";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Handle;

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

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/GameplayAbilities.GameplayAbilitySpecHandle", ref _ScriptStructPtr);
	}

	public FGameplayAbilitySpecHandle()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FGameplayAbilitySpecHandle(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGameplayAbilitySpecHandle(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FGameplayAbilitySpecHandle(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FGameplayAbilitySpecHandle(Pointer, MemoryOwner);
	}
}
