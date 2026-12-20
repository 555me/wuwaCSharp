#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CoreUObject.AssetBundleEntry")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 56)]
public class FAssetBundleEntry : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CoreUObject.AssetBundleEntry";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BundleScope;

	private FPrimaryAssetId? _BundleScope;

	internal static int __PropertyOffset_BundleName;

	internal static int __PropertyOffset_BundleAssets;

	private TArray<FSoftObjectPath>? _BundleAssets;

	public FPrimaryAssetId BundleScope
	{
		get
		{
			FastCheckIsValid();
			return _BundleScope ?? (_BundleScope = new FPrimaryAssetId(NativePtr + __PropertyOffset_BundleScope, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FPrimaryAssetId.StaticStruct(), NativePtr + __PropertyOffset_BundleScope, value.NativePtr);
		}
	}

	public unsafe FName BundleName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_BundleName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_BundleName) = value;
		}
	}

	public TArray<FSoftObjectPath> BundleAssets
	{
		get
		{
			FastCheckIsValid();
			return _BundleAssets ?? (_BundleAssets = new TArray<FSoftObjectPath>(NativePtr + __PropertyOffset_BundleAssets, MemoryOwner ?? this));
		}
		set
		{
			BundleAssets.CopyAssign(value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CoreUObject.AssetBundleEntry", ref _ScriptStructPtr);
	}

	public FAssetBundleEntry()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAssetBundleEntry(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAssetBundleEntry(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAssetBundleEntry(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAssetBundleEntry(Pointer, MemoryOwner);
	}
}
