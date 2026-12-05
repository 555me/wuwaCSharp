#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UILangToPrefabComp")]
[UnrealStructLayout(296, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 296)]
public class UUILangToPrefabComp : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UILangToPrefabComp";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CultureToPrefabAssets;

	private TMap<EUILanguageType, FSoftObjectPath>? _CultureToPrefabAssets;

	internal static int __PropertyOffset_bCopyComponentsRegistry;

	internal static int __PropertyOffset_RootItem;

	public TMap<EUILanguageType, FSoftObjectPath> CultureToPrefabAssets
	{
		get
		{
			FastCheckIsValid();
			return _CultureToPrefabAssets ?? (_CultureToPrefabAssets = new TMap<EUILanguageType, FSoftObjectPath>(NativePtr + __PropertyOffset_CultureToPrefabAssets, this));
		}
		set
		{
			CultureToPrefabAssets.CopyAssign(value);
		}
	}

	public unsafe bool bCopyComponentsRegistry
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCopyComponentsRegistry);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCopyComponentsRegistry) = value;
		}
	}

	public unsafe UUIItem? RootItem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUIItem>((void**)(NativePtr + __PropertyOffset_RootItem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RootItem), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUILangToPrefabComp()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUILangToPrefabComp(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public UUIItem? GetRootItem()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIItem>(__GetRootItem_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRootItem_Internal(nint @this);

	static UUILangToPrefabComp()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UILangToPrefabComp");
	}

	protected UUILangToPrefabComp(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
