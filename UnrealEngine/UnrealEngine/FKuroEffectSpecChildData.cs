#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroEffectSpecChildData")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FKuroEffectSpecChildData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroGameplay.KuroEffectSpecChildData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Id;

	internal static int __PropertyOffset_Children;

	private TArray<int>? _Children;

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

	public TArray<int> Children
	{
		get
		{
			FastCheckIsValid();
			return _Children ?? (_Children = new TArray<int>(NativePtr + __PropertyOffset_Children, MemoryOwner ?? this));
		}
		set
		{
			Children.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroGameplay.KuroEffectSpecChildData", ref _ScriptStructPtr);
	}

	public FKuroEffectSpecChildData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroEffectSpecChildData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroEffectSpecChildData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroEffectSpecChildData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroEffectSpecChildData(Pointer, MemoryOwner);
	}
}
