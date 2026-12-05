using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUILangTextureData")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 72)]
public class ULGUILangTextureData : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUILangTextureData";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultLanguage;

	public unsafe EUILanguageType DefaultLanguage
	{
		get
		{
			return *(EUILanguageType*)(NativePtr + __PropertyOffset_DefaultLanguage);
		}
		set
		{
			*(EUILanguageType*)(NativePtr + __PropertyOffset_DefaultLanguage) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUILangTextureData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUILangTextureData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULGUILangTextureData()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUILangTextureData");
	}

	protected ULGUILangTextureData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
