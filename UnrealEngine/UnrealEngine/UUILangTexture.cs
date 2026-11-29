using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UILangTexture")]
[UnrealStructLayout(312, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 312)]
public class UUILangTexture : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UILangTexture";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LangTextureData;

	internal static int __PropertyOffset_bSetSizeFromTexture;

	internal static int __PropertyOffset_TextureComp;

	public unsafe ULGUILangTextureData? LangTextureData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUILangTextureData>((void**)(NativePtr + __PropertyOffset_LangTextureData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LangTextureData), value);
		}
	}

	public unsafe bool bSetSizeFromTexture
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSetSizeFromTexture);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSetSizeFromTexture) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUITexture> TextureComp
	{
		get
		{
			return *(TWeakObjectPtr<UUITexture>*)(NativePtr + __PropertyOffset_TextureComp);
		}
		set
		{
			*(TWeakObjectPtr<UUITexture>*)(NativePtr + __PropertyOffset_TextureComp) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUILangTexture()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUILangTexture(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetLangTextureData(ULGUILangTextureData? NewData)
	{
		__SetLangTextureData_Internal(NativePtr, NewData?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void NotifyLanguageChange(EUILanguageType NewLang);

	public ULGUILangTextureData? GetLangTextureData()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUILangTextureData>(__GetLangTextureData_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLangTextureData_Internal(nint @this, nint NewData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLangTextureData_Internal(nint @this);

	static UUILangTexture()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UILangTexture");
	}

	protected UUILangTexture(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
