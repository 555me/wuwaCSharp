using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/GameplayAbilities.GameplayAttributeData")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FGameplayAttributeData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/GameplayAbilities.GameplayAttributeData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BaseValue;

	internal static int __PropertyOffset_CurrentValue;

	internal static int __PropertyOffset_AttributeType;

	public unsafe float BaseValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BaseValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BaseValue) = value;
		}
	}

	public unsafe float CurrentValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CurrentValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CurrentValue) = value;
		}
	}

	public unsafe int AttributeType
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AttributeType);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AttributeType) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/GameplayAbilities.GameplayAttributeData", ref _ScriptStructPtr);
	}

	public FGameplayAttributeData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FGameplayAttributeData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGameplayAttributeData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FGameplayAttributeData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FGameplayAttributeData(Pointer, MemoryOwner);
	}
}
