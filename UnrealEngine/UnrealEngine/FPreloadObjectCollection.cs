#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.PreloadObjectCollection")]
[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 16)]
public class FPreloadObjectCollection : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroUtility.PreloadObjectCollection";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Assets;

	private TArray<UObject>? _Assets;

	public TArray<UObject> Assets
	{
		get
		{
			FastCheckIsValid();
			return _Assets ?? (_Assets = new TArray<UObject>(NativePtr + __PropertyOffset_Assets, MemoryOwner ?? this));
		}
		set
		{
			Assets.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroUtility.PreloadObjectCollection", ref _ScriptStructPtr);
	}

	public FPreloadObjectCollection()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FPreloadObjectCollection(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FPreloadObjectCollection(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FPreloadObjectCollection(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FPreloadObjectCollection(Pointer, MemoryOwner);
	}
}
