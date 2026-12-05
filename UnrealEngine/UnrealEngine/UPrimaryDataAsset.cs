using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PrimaryDataAsset")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public abstract class UPrimaryDataAsset : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.PrimaryDataAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __OnPreSave_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	[SkipLocalsInit]
	public unsafe virtual void OnPreSave()
	{
		UnrealReflectionUtils.CallVirtualUFunction(NativePtr, __OnPreSave_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnPreSave_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnPreSave_NativeFunctionPtr, null);
	}

	static UPrimaryDataAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PrimaryDataAsset");
	}

	protected UPrimaryDataAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UPrimaryDataAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
