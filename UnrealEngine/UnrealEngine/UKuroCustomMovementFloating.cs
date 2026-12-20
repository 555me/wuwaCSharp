using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroCustomMovementFloating")]
[UnrealStructLayout(160, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 160)]
public class UKuroCustomMovementFloating : UKuroCustomMovementExtension, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMovement.KuroCustomMovementFloating";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FloatingMovementConfig;

	internal static int __PropertyOffset_FloatingConfigHelper;

	public unsafe UDataAsset? FloatingMovementConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDataAsset>((void**)(NativePtr + __PropertyOffset_FloatingMovementConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FloatingMovementConfig), value);
		}
	}

	public unsafe UKuroConfigHelperNew? FloatingConfigHelper
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroConfigHelperNew>((void**)(NativePtr + __PropertyOffset_FloatingConfigHelper));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_FloatingConfigHelper), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCustomMovementFloating()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCustomMovementFloating(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroCustomMovementFloating()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMovement.KuroCustomMovementFloating");
	}

	protected UKuroCustomMovementFloating(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
