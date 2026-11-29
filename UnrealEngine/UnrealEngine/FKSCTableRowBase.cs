using System;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSCTableRowBase")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 64)]
public class FKSCTableRowBase : FTableRowBase, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSCTableRowBase";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Id;

	internal static int __PropertyOffset_RuntimeDA;

	public unsafe int Id
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Id);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Id) = value;
		}
	}

	public TSoftObjectPtr<UDataAsset> RuntimeDA
	{
		get
		{
			return new TSoftObjectPtr<UDataAsset>(NativePtr + __PropertyOffset_RuntimeDA, MemoryOwner ?? this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_RuntimeDA, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroSimpleCombat.KSCTableRowBase", ref _ScriptStructPtr);
	}

	public FKSCTableRowBase()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKSCTableRowBase(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKSCTableRowBase(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKSCTableRowBase(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKSCTableRowBase(Pointer, MemoryOwner);
	}
}
