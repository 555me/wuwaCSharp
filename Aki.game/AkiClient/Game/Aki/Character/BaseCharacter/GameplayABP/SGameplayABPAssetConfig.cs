using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter.GameplayABP;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/GameplayABP/SGameplayABPAssetConfig.SGameplayABPAssetConfig")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SGameplayABPAssetConfig : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/GameplayABP/SGameplayABPAssetConfig.SGameplayABPAssetConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Type;

	internal static int __PropertyOffset_AnimInstance;

	public unsafe TEnumAsByte<EGameplayABPType> Type
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EGameplayABPType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Type), value);
		}
	}

	public TSoftClassPtr<UKuroAnimInstance> AnimInstance
	{
		get
		{
			return new TSoftClassPtr<UKuroAnimInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_AnimInstance, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_AnimInstance, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/GameplayABP/SGameplayABPAssetConfig.SGameplayABPAssetConfig", ref _ScriptStructPtr));
	}

	public SGameplayABPAssetConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SGameplayABPAssetConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SGameplayABPAssetConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SGameplayABPAssetConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SGameplayABPAssetConfig(Pointer, MemoryOwner);
	}
}
