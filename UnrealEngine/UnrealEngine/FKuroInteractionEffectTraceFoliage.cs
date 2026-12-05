using System;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroInteractionEffect.KuroInteractionEffectTraceFoliage")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 104)]
public class FKuroInteractionEffectTraceFoliage : FKuroInteractionEffectNDCConfigBase, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroInteractionEffect.KuroInteractionEffectTraceFoliage";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FoliageMesh;

	public TSoftObjectPtr<UFoliageType_InstancedStaticMesh> FoliageMesh
	{
		get
		{
			return new TSoftObjectPtr<UFoliageType_InstancedStaticMesh>(NativePtr + __PropertyOffset_FoliageMesh, MemoryOwner ?? this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_FoliageMesh, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroInteractionEffect.KuroInteractionEffectTraceFoliage", ref _ScriptStructPtr);
	}

	public FKuroInteractionEffectTraceFoliage()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroInteractionEffectTraceFoliage(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroInteractionEffectTraceFoliage(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroInteractionEffectTraceFoliage(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroInteractionEffectTraceFoliage(Pointer, MemoryOwner);
	}
}
