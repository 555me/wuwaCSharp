using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.KuroCameraShake")]
[UnrealStructLayout(464, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 464)]
public class UKuroCameraShake : UMatineeCameraShake, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroAnim.KuroCameraShake";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BlendInCustomCurve;

	internal static int __PropertyOffset_BlendOutCustomCurve;

	internal static int __PropertyOffset_bIsUseCurveVector;

	internal static byte __PropertyMask_bIsUseCurveVector;

	internal static int __PropertyOffset_BlendCurveVector;

	public unsafe UCurveFloat? BlendInCustomCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_BlendInCustomCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BlendInCustomCurve), value);
		}
	}

	public unsafe UCurveFloat? BlendOutCustomCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_BlendOutCustomCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BlendOutCustomCurve), value);
		}
	}

	public unsafe bool bIsUseCurveVector
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsUseCurveVector) & __PropertyMask_bIsUseCurveVector) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsUseCurveVector) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsUseCurveVector) & ~__PropertyMask_bIsUseCurveVector) | (value ? __PropertyMask_bIsUseCurveVector : 0));
		}
	}

	public unsafe UCurveVector? BlendCurveVector
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveVector>((void**)(NativePtr + __PropertyOffset_BlendCurveVector));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BlendCurveVector), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCameraShake()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCameraShake(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroCameraShake()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroAnim.KuroCameraShake");
	}

	protected UKuroCameraShake(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
