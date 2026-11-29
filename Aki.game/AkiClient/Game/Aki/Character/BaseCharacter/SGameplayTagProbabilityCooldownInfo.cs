using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SGameplayTagProbabilityCooldownInfo.SGameplayTagProbabilityCooldownInfo")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SGameplayTagProbabilityCooldownInfo : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SGameplayTagProbabilityCooldownInfo.SGameplayTagProbabilityCooldownInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_GameplayTag;

	internal static int __PropertyOffset_Probability;

	internal static int __PropertyOffset_CooldownTime;

	public unsafe FGameplayTag GameplayTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GameplayTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_GameplayTag), value);
		}
	}

	public unsafe float Probability
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Probability);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Probability) = value;
		}
	}

	public unsafe int CooldownTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CooldownTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CooldownTime) = value;
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SGameplayTagProbabilityCooldownInfo.SGameplayTagProbabilityCooldownInfo", ref _ScriptStructPtr));
	}

	public SGameplayTagProbabilityCooldownInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SGameplayTagProbabilityCooldownInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SGameplayTagProbabilityCooldownInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SGameplayTagProbabilityCooldownInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SGameplayTagProbabilityCooldownInfo(Pointer, MemoryOwner);
	}
}
