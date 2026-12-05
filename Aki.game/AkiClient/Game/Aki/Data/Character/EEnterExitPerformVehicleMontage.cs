using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Data.Character;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Data/Character/EEnterExitPerformVehicleMontage.EEnterExitPerformVehicleMontage")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class EEnterExitPerformVehicleMontage : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Data/Character/EEnterExitPerformVehicleMontage.EEnterExitPerformVehicleMontage";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_IsEnter;

	internal static int __PropertyOffset_Gender;

	internal static int __PropertyOffset_Direction;

	internal static int __PropertyOffset_Montage;

	internal static int __PropertyOffset_AdditiveMontage;

	public unsafe bool IsEnter
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEnter);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEnter) = value;
		}
	}

	public unsafe TEnumAsByte<EEnterExitPerformVehicle_Gender> Gender
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EEnterExitPerformVehicle_Gender>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Gender));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Gender), value);
		}
	}

	public unsafe TEnumAsByte<EEnterExitPerformVehicle_Direction> Direction
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EEnterExitPerformVehicle_Direction>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Direction));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Direction), value);
		}
	}

	public TSoftObjectPtr<UAnimMontage> Montage
	{
		get
		{
			return new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_Montage, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_Montage, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftObjectPtr<UAnimMontage> AdditiveMontage
	{
		get
		{
			return new TSoftObjectPtr<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_AdditiveMontage, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_AdditiveMontage, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Data/Character/EEnterExitPerformVehicleMontage.EEnterExitPerformVehicleMontage", ref _ScriptStructPtr));
	}

	public EEnterExitPerformVehicleMontage()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public EEnterExitPerformVehicleMontage(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public EEnterExitPerformVehicleMontage(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new EEnterExitPerformVehicleMontage(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new EEnterExitPerformVehicleMontage(Pointer, MemoryOwner);
	}
}
