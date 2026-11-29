#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.EffectModelGpuParticle")]
[UnrealStructLayout(1592, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1592)]
public class UEffectModelGpuParticle : UEffectModelBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.EffectModelGpuParticle";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Location;

	private FKuroCurveVector? _Location;

	internal static int __PropertyOffset_Rotation;

	private FKuroCurveVector? _Rotation;

	internal static int __PropertyOffset_Scale;

	private FKuroCurveVector? _Scale;

	internal static int __PropertyOffset_TimeScaler;

	private FKuroCurveFloat? _TimeScaler;

	internal static int __PropertyOffset_Loop;

	internal static int __PropertyOffset_EnablePingPong;

	internal static int __PropertyOffset_PingPongTime;

	internal static int __PropertyOffset_ReversePlay;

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

	public FKuroCurveFloat TimeScaler
	{
		get
		{
			FastCheckIsValid();
			return _TimeScaler ?? (_TimeScaler = new FKuroCurveFloat(NativePtr + __PropertyOffset_TimeScaler, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_TimeScaler, value.NativePtr);
		}
	}

	public unsafe bool Loop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_Loop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_Loop) = value;
		}
	}

	public unsafe bool EnablePingPong
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_EnablePingPong);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_EnablePingPong) = value;
		}
	}

	public unsafe float PingPongTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PingPongTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PingPongTime) = value;
		}
	}

	public unsafe bool ReversePlay
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ReversePlay);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ReversePlay) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UEffectModelGpuParticle()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UEffectModelGpuParticle(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UEffectModelGpuParticle()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.EffectModelGpuParticle");
	}

	protected UEffectModelGpuParticle(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
