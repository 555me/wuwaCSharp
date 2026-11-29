#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CurveVector")]
[UnrealStructLayout(488, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 488)]
public class UCurveVector : UCurveBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.CurveVector";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FloatCurves;

	private TFixedArray<FRichCurve>? _FloatCurves;

	public TFixedArray<FRichCurve> FloatCurves
	{
		get
		{
			FastCheckIsValid();
			return _FloatCurves ?? (_FloatCurves = new TFixedArray<FRichCurve>(NativePtr + __PropertyOffset_FloatCurves, 3, this));
		}
		set
		{
			FloatCurves.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCurveVector()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCurveVector(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public FVector GetVectorValue(float InTime)
	{
		return __GetVectorValue_Internal(NativePtr, InTime);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetVectorValue_Internal(nint @this, float InTime);

	static UCurveVector()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CurveVector");
	}

	protected UCurveVector(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
