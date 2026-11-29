using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SCaughtTriggerInfo.SCaughtTriggerInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCaughtTriggerInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SCaughtTriggerInfo.SCaughtTriggerInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BulletId;

	internal static int __PropertyOffset_CaughtMxNumber;

	internal static int __PropertyOffset_CaughtLevel;

	internal static int __PropertyOffset_CaughtAimTarget;

	internal static int __PropertyOffset_CaughtTargetTag;

	private TArray<FGameplayTag>? _CaughtTargetTag;

	public unsafe string BulletId
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletId));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletId), value);
		}
	}

	public unsafe int CaughtMxNumber
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtMxNumber);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtMxNumber) = value;
		}
	}

	public unsafe int CaughtLevel
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtLevel);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtLevel) = value;
		}
	}

	public unsafe bool CaughtAimTarget
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtAimTarget);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtAimTarget) = value;
		}
	}

	public TArray<FGameplayTag> CaughtTargetTag
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CaughtTargetTag ?? (_CaughtTargetTag = new TArray<FGameplayTag>(((UnrealObject)this).NativePtr + __PropertyOffset_CaughtTargetTag, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<FGameplayTag>(CaughtTargetTag, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SCaughtTriggerInfo.SCaughtTriggerInfo", ref _ScriptStructPtr));
	}

	public SCaughtTriggerInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCaughtTriggerInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCaughtTriggerInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCaughtTriggerInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCaughtTriggerInfo(Pointer, MemoryOwner);
	}
}
