using System;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRopeEffect.ArcRopeDataAsset")]
[UnrealStructLayout(224, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 224)]
public class UArcRopeDataAsset : UPrimaryDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRopeEffect.ArcRopeDataAsset";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NiagaraEffect;

	public TSoftObjectPtr<UNiagaraSystem> NiagaraEffect
	{
		get
		{
			return new TSoftObjectPtr<UNiagaraSystem>(NativePtr + __PropertyOffset_NiagaraEffect, this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_NiagaraEffect, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UArcRopeDataAsset()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UArcRopeDataAsset(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UArcRopeDataAsset()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRopeEffect.ArcRopeDataAsset");
	}

	protected UArcRopeDataAsset(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
