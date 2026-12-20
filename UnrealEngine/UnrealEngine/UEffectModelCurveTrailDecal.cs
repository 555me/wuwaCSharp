using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelCurveTrailDecal")]
[UnrealStructLayout(160, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 160)]
public class UEffectModelCurveTrailDecal : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelCurveTrailDecal";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelCurveTrailDecal()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelCurveTrailDecal(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelCurveTrailDecal()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelCurveTrailDecal");
	}

	protected UEffectModelCurveTrailDecal(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
