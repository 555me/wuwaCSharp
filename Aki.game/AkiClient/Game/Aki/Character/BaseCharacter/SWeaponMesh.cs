using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SWeaponMesh.SWeaponMesh")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SWeaponMesh : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SWeaponMesh.SWeaponMesh";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SocketName;

	internal static int __PropertyOffset_MeshSoftPtr;

	internal static int __PropertyOffset_AnimInstanceSoftPtr;

	public unsafe FName SocketName
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FName>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SocketName));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SocketName), value);
		}
	}

	public TSoftObjectPtr<USkeletalMesh> MeshSoftPtr
	{
		get
		{
			return new TSoftObjectPtr<USkeletalMesh>(((UnrealObject)this).NativePtr + __PropertyOffset_MeshSoftPtr, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_MeshSoftPtr, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public TSoftClassPtr<UAnimInstance> AnimInstanceSoftPtr
	{
		get
		{
			return new TSoftClassPtr<UAnimInstance>(((UnrealObject)this).NativePtr + __PropertyOffset_AnimInstanceSoftPtr, (UnrealObject)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this)));
		}
		set
		{
			FSoftObjectPtr.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_AnimInstanceSoftPtr, (value != null) ? ((UnrealObject)value).NativePtr : IntPtr.Zero, 1);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SWeaponMesh.SWeaponMesh", ref _ScriptStructPtr));
	}

	public SWeaponMesh()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SWeaponMesh(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SWeaponMesh(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SWeaponMesh(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SWeaponMesh(Pointer, MemoryOwner);
	}
}
