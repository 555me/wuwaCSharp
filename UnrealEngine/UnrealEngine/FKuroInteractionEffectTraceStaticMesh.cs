using System;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroInteractionEffect.KuroInteractionEffectTraceStaticMesh")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 104)]
public class FKuroInteractionEffectTraceStaticMesh : FKuroInteractionEffectNDCConfigBase, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroInteractionEffect.KuroInteractionEffectTraceStaticMesh";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_StaticMesh;

	public TSoftObjectPtr<UStaticMesh> StaticMesh
	{
		get
		{
			return new TSoftObjectPtr<UStaticMesh>(NativePtr + __PropertyOffset_StaticMesh, MemoryOwner ?? this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_StaticMesh, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroInteractionEffect.KuroInteractionEffectTraceStaticMesh", ref _ScriptStructPtr);
	}

	public FKuroInteractionEffectTraceStaticMesh()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroInteractionEffectTraceStaticMesh(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroInteractionEffectTraceStaticMesh(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroInteractionEffectTraceStaticMesh(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroInteractionEffectTraceStaticMesh(Pointer, MemoryOwner);
	}
}
