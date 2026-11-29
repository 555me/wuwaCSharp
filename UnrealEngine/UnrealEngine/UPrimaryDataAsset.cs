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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public virtual void OnPreSave()
	{
		__OnPreSave_Internal(NativePtr);
	}

	protected virtual void OnPreSave_Implementation()
	{
		__OnPreSave_Implementation_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPreSave_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnPreSave_Implementation_Internal(nint @this);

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
