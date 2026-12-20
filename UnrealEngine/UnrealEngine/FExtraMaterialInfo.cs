#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.ExtraMaterialInfo")]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FExtraMaterialInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.ExtraMaterialInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MaterialIndexs;

	private TArray<int>? _MaterialIndexs;

	public TArray<int> MaterialIndexs
	{
		get
		{
			FastCheckIsValid();
			return _MaterialIndexs ?? (_MaterialIndexs = new TArray<int>(NativePtr + __PropertyOffset_MaterialIndexs, MemoryOwner ?? this));
		}
		set
		{
			MaterialIndexs.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.ExtraMaterialInfo", ref _ScriptStructPtr);
	}

	public FExtraMaterialInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FExtraMaterialInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FExtraMaterialInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FExtraMaterialInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FExtraMaterialInfo(Pointer, MemoryOwner);
	}
}
