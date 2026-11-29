using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SAudioEventProbabilityCooldownInfo.SAudioEventProbabilityCooldownInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SAudioEventProbabilityCooldownInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SAudioEventProbabilityCooldownInfo.SAudioEventProbabilityCooldownInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_DefaultProbability;

	internal static int __PropertyOffset_DefaultCooldownTime;

	internal static int __PropertyOffset_TagProbability;

	private TArray<SGameplayTagProbabilityCooldownInfo>? _TagProbability;

	public unsafe float DefaultProbability
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultProbability);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultProbability) = value;
		}
	}

	public unsafe int DefaultCooldownTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultCooldownTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultCooldownTime) = value;
		}
	}

	public TArray<SGameplayTagProbabilityCooldownInfo> TagProbability
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _TagProbability ?? (_TagProbability = new TArray<SGameplayTagProbabilityCooldownInfo>(((UnrealObject)this).NativePtr + __PropertyOffset_TagProbability, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			TArrayExtensions.CopyAssign<SGameplayTagProbabilityCooldownInfo>(TagProbability, value);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SAudioEventProbabilityCooldownInfo.SAudioEventProbabilityCooldownInfo", ref _ScriptStructPtr));
	}

	public SAudioEventProbabilityCooldownInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SAudioEventProbabilityCooldownInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SAudioEventProbabilityCooldownInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SAudioEventProbabilityCooldownInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SAudioEventProbabilityCooldownInfo(Pointer, MemoryOwner);
	}
}
