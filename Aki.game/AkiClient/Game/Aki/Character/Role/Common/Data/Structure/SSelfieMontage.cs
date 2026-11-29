using System;
using System.Runtime.CompilerServices;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.Role.Common.Data.Structure;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/Role/Common/Data/Structure/SSelfieMontage.SSelfieMontage")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SSelfieMontage : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/Role/Common/Data/Structure/SSelfieMontage.SSelfieMontage";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ConfigId;

	internal static int __PropertyOffset_MontageType;

	internal static int __PropertyOffset_MontageRef;

	public unsafe int ConfigId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfigId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfigId) = value;
		}
	}

	public unsafe TEnumAsByte<ESelfieMontageType> MontageType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<ESelfieMontageType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontageType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontageType), value);
		}
	}

	public TSoftObjectPtr<UAnimMontage> MontageRef
	{
		get
		{
			return new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_MontageRef, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MontageRef, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/Role/Common/Data/Structure/SSelfieMontage.SSelfieMontage", ref _ScriptStructPtr));
	}

	public SSelfieMontage()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SSelfieMontage(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SSelfieMontage(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SSelfieMontage(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SSelfieMontage(Pointer, MemoryOwner);
	}
}
