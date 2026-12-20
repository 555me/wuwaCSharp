#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SkelMeshSkinWeightInfo")]
[UnrealStructLayout(60, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 60)]
public class FSkelMeshSkinWeightInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.SkelMeshSkinWeightInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Bones;

	private TFixedArray<int>? _Bones;

	internal static int __PropertyOffset_Weights;

	private TFixedArray<byte>? _Weights;

	public TFixedArray<int> Bones
	{
		get
		{
			FastCheckIsValid();
			return _Bones ?? (_Bones = new TFixedArray<int>(NativePtr + __PropertyOffset_Bones, 12, MemoryOwner ?? this));
		}
		set
		{
			Bones.CopyAssign(value);
		}
	}

	public TFixedArray<byte> Weights
	{
		get
		{
			FastCheckIsValid();
			return _Weights ?? (_Weights = new TFixedArray<byte>(NativePtr + __PropertyOffset_Weights, 12, MemoryOwner ?? this));
		}
		set
		{
			Weights.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.SkelMeshSkinWeightInfo", ref _ScriptStructPtr);
	}

	public FSkelMeshSkinWeightInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FSkelMeshSkinWeightInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSkelMeshSkinWeightInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FSkelMeshSkinWeightInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FSkelMeshSkinWeightInfo(Pointer, MemoryOwner);
	}
}
