#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CurveFloat")]
[UnrealStructLayout(240, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 240)]
public class UCurveFloat : UCurveBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.CurveFloat";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FloatCurve;

	private FRichCurve? _FloatCurve;

	internal static int __PropertyOffset_bIsEventCurve;

	public FRichCurve FloatCurve
	{
		get
		{
			FastCheckIsValid();
			return _FloatCurve ?? (_FloatCurve = new FRichCurve(NativePtr + __PropertyOffset_FloatCurve, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FRichCurve.StaticStruct(), NativePtr + __PropertyOffset_FloatCurve, value.NativePtr);
		}
	}

	public unsafe bool bIsEventCurve
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIsEventCurve);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIsEventCurve) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCurveFloat()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCurveFloat(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public float GetFloatValue(float InTime)
	{
		return __GetFloatValue_Internal(NativePtr, InTime);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFloatValue_Internal(nint @this, float InTime);

	static UCurveFloat()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CurveFloat");
	}

	protected UCurveFloat(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
