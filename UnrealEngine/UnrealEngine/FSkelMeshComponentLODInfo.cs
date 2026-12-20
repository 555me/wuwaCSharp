#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SkelMeshComponentLODInfo")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 88)]
public class FSkelMeshComponentLODInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.SkelMeshComponentLODInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_HiddenMaterials;

	private TArray<bool>? _HiddenMaterials;

	public TArray<bool> HiddenMaterials
	{
		get
		{
			FastCheckIsValid();
			return _HiddenMaterials ?? (_HiddenMaterials = new TArray<bool>(NativePtr + __PropertyOffset_HiddenMaterials, MemoryOwner ?? this));
		}
		set
		{
			HiddenMaterials.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.SkelMeshComponentLODInfo", ref _ScriptStructPtr);
	}

	public FSkelMeshComponentLODInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSkelMeshComponentLODInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSkelMeshComponentLODInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSkelMeshComponentLODInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSkelMeshComponentLODInfo(Pointer, MemoryOwner);
	}
}
