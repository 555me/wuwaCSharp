using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUISpriteData_BaseObject")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public abstract class ULGUISpriteData_BaseObject : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUISpriteData_BaseObject";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public bool IsIndividual()
	{
		return __IsIndividual_Internal(NativePtr);
	}

	public FLGUISpriteInfo GetSpriteInfo()
	{
		return new FLGUISpriteInfo(__GetSpriteInfo_Internal(NativePtr), null);
	}

	public UTexture2D? GetAtlasTexture()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture2D>(__GetAtlasTexture_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsIndividual_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSpriteInfo_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAtlasTexture_Internal(nint @this);

	static ULGUISpriteData_BaseObject()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUISpriteData_BaseObject");
	}

	protected ULGUISpriteData_BaseObject()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ULGUISpriteData_BaseObject(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
