using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelMPC")]
[UnrealStructLayout(200, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 200)]
public class UEffectModelMPC : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelMPC";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Collection;

	internal static int __PropertyOffset_bResetToDefaultOnStop;

	internal static int __PropertyOffset_bResetToDefaultOnHidden;

	public unsafe UMaterialParameterCollection? Collection
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(NativePtr + __PropertyOffset_Collection));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Collection), value);
		}
	}

	public unsafe bool bResetToDefaultOnStop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bResetToDefaultOnStop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bResetToDefaultOnStop) = value;
		}
	}

	public unsafe bool bResetToDefaultOnHidden
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bResetToDefaultOnHidden);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bResetToDefaultOnHidden) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelMPC()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelMPC(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public TArray<FName> GetVectorParameterNames()
	{
		return new TArray<FName>(__GetVectorParameterNames_Internal(NativePtr), null);
	}

	public TArray<FName> GetScalarParameterNames()
	{
		return new TArray<FName>(__GetScalarParameterNames_Internal(NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetVectorParameterNames_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetScalarParameterNames_Internal(nint @this);

	static UEffectModelMPC()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelMPC");
	}

	protected UEffectModelMPC(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
