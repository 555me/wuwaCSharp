using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelMultiEffect")]
[UnrealStructLayout(152, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 152)]
public class UEffectModelMultiEffect : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelMultiEffect";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_EffectData;

	internal static int __PropertyOffset_BaseNum;

	internal static int __PropertyOffset_SpinSpeed;

	internal static int __PropertyOffset_Radius;

	public unsafe UEffectModelBase? EffectData
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_EffectData));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_EffectData), value);
		}
	}

	public unsafe int BaseNum
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BaseNum);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BaseNum) = value;
		}
	}

	public unsafe float SpinSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpinSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpinSpeed) = value;
		}
	}

	public unsafe float Radius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Radius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Radius) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelMultiEffect()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelMultiEffect(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelMultiEffect()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelMultiEffect");
	}

	protected UEffectModelMultiEffect(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
