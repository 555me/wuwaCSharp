#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroBulletCore.KuroBulletEmitterConfig")]
[UnrealStructLayout(288, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 288)]
public class UKuroBulletEmitterConfig : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroBulletCore.KuroBulletEmitterConfig";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CommonSettings;

	private FEmitterCommonSettings? _CommonSettings;

	public FEmitterCommonSettings CommonSettings
	{
		get
		{
			FastCheckIsValid();
			return _CommonSettings ?? (_CommonSettings = new FEmitterCommonSettings(NativePtr + __PropertyOffset_CommonSettings, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FEmitterCommonSettings.StaticStruct(), NativePtr + __PropertyOffset_CommonSettings, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroBulletEmitterConfig()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroBulletEmitterConfig(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroBulletEmitterConfig()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroBulletCore.KuroBulletEmitterConfig");
	}

	protected UKuroBulletEmitterConfig(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
