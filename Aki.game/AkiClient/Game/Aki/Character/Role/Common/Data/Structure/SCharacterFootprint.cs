using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Role.Common.Data.Structure;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/Role/Common/Data/Structure/SCharacterFootprint.SCharacterFootprint")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SCharacterFootprint : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/Role/Common/Data/Structure/SCharacterFootprint.SCharacterFootprint";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Tag;

	internal static int __PropertyOffset_SortID;

	internal static int __PropertyOffset_OverrideGlobalFootEffect;

	internal static int __PropertyOffset_OverrideOtherCharacterFootEffect;

	internal static int __PropertyOffset_Effect;

	public unsafe FGameplayTag Tag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tag), value);
		}
	}

	public unsafe int SortID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SortID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_SortID) = value;
		}
	}

	public unsafe int OverrideGlobalFootEffect
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideGlobalFootEffect);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideGlobalFootEffect) = value;
		}
	}

	public unsafe int OverrideOtherCharacterFootEffect
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideOtherCharacterFootEffect);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_OverrideOtherCharacterFootEffect) = value;
		}
	}

	public TSoftObjectPtr<UEffectModelBase> Effect
	{
		get
		{
			return new TSoftObjectPtr<UEffectModelBase>(((UnrealObject)this).NativePtr + __PropertyOffset_Effect, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_Effect, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/Role/Common/Data/Structure/SCharacterFootprint.SCharacterFootprint", ref _ScriptStructPtr));
	}

	public SCharacterFootprint()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SCharacterFootprint(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SCharacterFootprint(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SCharacterFootprint(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SCharacterFootprint(Pointer, MemoryOwner);
	}
}
