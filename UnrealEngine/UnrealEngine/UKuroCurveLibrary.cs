using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCurve.KuroCurveLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroCurveLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroCurve.KuroCurveLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCurveLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCurveLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static bool UseCurve_Vector(in FKuroCurveVector? CurveVector)
	{
		return __UseCurve_Vector_Internal((CurveVector ?? new FKuroCurveVector()).NativePtr);
	}

	public static bool UseCurve_LinearColor(in FKuroCurveLinearColor? CurveLinearColor)
	{
		return __UseCurve_LinearColor_Internal((CurveLinearColor ?? new FKuroCurveLinearColor()).NativePtr);
	}

	public static bool UseCurve_Float(in FKuroCurveFloat? CurveFloat)
	{
		return __UseCurve_Float_Internal((CurveFloat ?? new FKuroCurveFloat()).NativePtr);
	}

	public static FVector GetValue_Vector(in FKuroCurveVector? CurveVector, float Time)
	{
		return __GetValue_Vector_Internal((CurveVector ?? new FKuroCurveVector()).NativePtr, Time);
	}

	public static FLinearColor GetValue_LinearColor(in FKuroCurveLinearColor? CurveLinearColor, float Time)
	{
		return __GetValue_LinearColor_Internal((CurveLinearColor ?? new FKuroCurveLinearColor()).NativePtr, Time);
	}

	public static float GetValue_Float(in FKuroCurveFloat? CurveFloat, float Time)
	{
		return __GetValue_Float_Internal((CurveFloat ?? new FKuroCurveFloat()).NativePtr, Time);
	}

	public static FKuroCurveFloat CreateCurveFloat(bool bUseCurve, float Constant, TArray<FVector2D>? KeyValues)
	{
		return new FKuroCurveFloat(__CreateCurveFloat_Internal(bUseCurve, Constant, (KeyValues ?? new TArray<FVector2D>()).NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UseCurve_Vector_Internal(nint CurveVector);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UseCurve_LinearColor_Internal(nint CurveLinearColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __UseCurve_Float_Internal(nint CurveFloat);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetValue_Vector_Internal(nint CurveVector, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor __GetValue_LinearColor_Internal(nint CurveLinearColor, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetValue_Float_Internal(nint CurveFloat, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateCurveFloat_Internal(bool bUseCurve, float Constant, nint KeyValues);

	static UKuroCurveLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCurve.KuroCurveLibrary");
	}

	protected UKuroCurveLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
