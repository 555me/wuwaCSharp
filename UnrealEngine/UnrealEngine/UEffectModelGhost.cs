#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelGhost")]
[UnrealStructLayout(496, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 496)]
public class UEffectModelGhost : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelGhost";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MaterialRef;

	internal static int __PropertyOffset_CustomComponentNames;

	private TArray<FName>? _CustomComponentNames;

	internal static int __PropertyOffset_AlphaCurve;

	private FKuroCurveFloat? _AlphaCurve;

	internal static int __PropertyOffset_FloatParameters;

	private TMap<FName, FKuroCurveFloat>? _FloatParameters;

	internal static int __PropertyOffset_ColorParameters;

	private TMap<FName, FKuroCurveLinearColor>? _ColorParameters;

	public unsafe UMaterialInstance? MaterialRef
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstance>((void**)(NativePtr + __PropertyOffset_MaterialRef));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaterialRef), value);
		}
	}

	public TArray<FName> CustomComponentNames
	{
		get
		{
			FastCheckIsValid();
			return _CustomComponentNames ?? (_CustomComponentNames = new TArray<FName>(NativePtr + __PropertyOffset_CustomComponentNames, this));
		}
		set
		{
			CustomComponentNames.CopyAssign(value);
		}
	}

	public FKuroCurveFloat AlphaCurve
	{
		get
		{
			FastCheckIsValid();
			return _AlphaCurve ?? (_AlphaCurve = new FKuroCurveFloat(NativePtr + __PropertyOffset_AlphaCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_AlphaCurve, value.NativePtr);
		}
	}

	public TMap<FName, FKuroCurveFloat> FloatParameters
	{
		get
		{
			FastCheckIsValid();
			return _FloatParameters ?? (_FloatParameters = new TMap<FName, FKuroCurveFloat>(NativePtr + __PropertyOffset_FloatParameters, this));
		}
		set
		{
			FloatParameters.CopyAssign(value);
		}
	}

	public TMap<FName, FKuroCurveLinearColor> ColorParameters
	{
		get
		{
			FastCheckIsValid();
			return _ColorParameters ?? (_ColorParameters = new TMap<FName, FKuroCurveLinearColor>(NativePtr + __PropertyOffset_ColorParameters, this));
		}
		set
		{
			ColorParameters.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelGhost()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelGhost(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelGhost()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelGhost");
	}

	protected UEffectModelGhost(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
