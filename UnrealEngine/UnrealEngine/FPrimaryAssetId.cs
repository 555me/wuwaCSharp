#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[HasGetTypeHash]
[UnrealObjectPath("/Script/CoreUObject.PrimaryAssetId")]
[UnrealStructLayout(24, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FPrimaryAssetId : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.PrimaryAssetId";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_PrimaryAssetType;

	private FPrimaryAssetType? _PrimaryAssetType;

	internal static int __PropertyOffset_PrimaryAssetName;

	public FPrimaryAssetType PrimaryAssetType
	{
		get
		{
			FastCheckIsValid();
			return _PrimaryAssetType ?? (_PrimaryAssetType = new FPrimaryAssetType(NativePtr + __PropertyOffset_PrimaryAssetType, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FPrimaryAssetType.StaticStruct(), NativePtr + __PropertyOffset_PrimaryAssetType, value.NativePtr);
		}
	}

	public unsafe FName PrimaryAssetName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_PrimaryAssetName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_PrimaryAssetName) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.PrimaryAssetId", ref _ScriptStructPtr);
	}

	public FPrimaryAssetId()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FPrimaryAssetId(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FPrimaryAssetId(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FPrimaryAssetId(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FPrimaryAssetId(Pointer, MemoryOwner);
	}
}
