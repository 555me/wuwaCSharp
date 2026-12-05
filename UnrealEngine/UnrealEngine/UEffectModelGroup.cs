#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelGroup")]
[UnrealStructLayout(1480, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1480)]
public class UEffectModelGroup : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelGroup";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Location;

	private FKuroCurveVector? _Location;

	internal static int __PropertyOffset_Rotation;

	private FKuroCurveVector? _Rotation;

	internal static int __PropertyOffset_Scale;

	private FKuroCurveVector? _Scale;

	internal static int __PropertyOffset_EffectData;

	private TMap<UEffectModelBase, float>? _EffectData;

	public FKuroCurveVector Location
	{
		get
		{
			FastCheckIsValid();
			return _Location ?? (_Location = new FKuroCurveVector(NativePtr + __PropertyOffset_Location, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveVector.StaticStruct(), NativePtr + __PropertyOffset_Location, value.NativePtr);
		}
	}

	public FKuroCurveVector Rotation
	{
		get
		{
			FastCheckIsValid();
			return _Rotation ?? (_Rotation = new FKuroCurveVector(NativePtr + __PropertyOffset_Rotation, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveVector.StaticStruct(), NativePtr + __PropertyOffset_Rotation, value.NativePtr);
		}
	}

	public FKuroCurveVector Scale
	{
		get
		{
			FastCheckIsValid();
			return _Scale ?? (_Scale = new FKuroCurveVector(NativePtr + __PropertyOffset_Scale, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveVector.StaticStruct(), NativePtr + __PropertyOffset_Scale, value.NativePtr);
		}
	}

	public TMap<UEffectModelBase, float> EffectData
	{
		get
		{
			FastCheckIsValid();
			return _EffectData ?? (_EffectData = new TMap<UEffectModelBase, float>(NativePtr + __PropertyOffset_EffectData, this));
		}
		set
		{
			EffectData.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelGroup()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelGroup(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelGroup()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelGroup");
	}

	protected UEffectModelGroup(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
