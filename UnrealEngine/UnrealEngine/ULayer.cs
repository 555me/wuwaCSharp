using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Layer")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class ULayer : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.Layer";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LayerName;

	internal static int __PropertyOffset_bIsVisible;

	internal static byte __PropertyMask_bIsVisible;

	public unsafe FName LayerName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_LayerName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_LayerName) = value;
		}
	}

	public unsafe bool bIsVisible
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsVisible) & __PropertyMask_bIsVisible) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsVisible) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsVisible) & ~__PropertyMask_bIsVisible) | (value ? __PropertyMask_bIsVisible : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULayer()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULayer(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULayer()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Layer");
	}

	protected ULayer(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
