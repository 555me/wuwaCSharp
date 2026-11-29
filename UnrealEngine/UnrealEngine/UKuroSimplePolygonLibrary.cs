using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMath.KuroSimplePolygonLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroSimplePolygonLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMath.KuroSimplePolygonLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSimplePolygonLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSimplePolygonLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void SampleSplineToPolygon(USplineComponent? Spline, ref FKuroGeometrySimplePolygon? Polygon, FKuroSplineSamplingOptions? SamplingOptions)
	{
		__SampleSplineToPolygon_Internal(Spline?.NativePtr ?? IntPtr.Zero, (Polygon ?? new FKuroGeometrySimplePolygon()).NativePtr, (SamplingOptions ?? new FKuroSplineSamplingOptions()).NativePtr);
	}

	public static TArray<FVectorDouble> Conv_KuroGeometrySimplePolygonToArray(in FKuroGeometrySimplePolygon? Polygon)
	{
		return new TArray<FVectorDouble>(__Conv_KuroGeometrySimplePolygonToArray_Internal((Polygon ?? new FKuroGeometrySimplePolygon()).NativePtr), null);
	}

	public static FKuroGeometrySimplePolygon Conv_ArrayToKuroGeometrySimplePolygon(in TArray<FVectorDouble>? PathVertices)
	{
		return new FKuroGeometrySimplePolygon(__Conv_ArrayToKuroGeometrySimplePolygon_Internal((PathVertices ?? new TArray<FVectorDouble>()).NativePtr), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SampleSplineToPolygon_Internal(nint Spline, nint Polygon, nint SamplingOptions);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Conv_KuroGeometrySimplePolygonToArray_Internal(nint Polygon);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Conv_ArrayToKuroGeometrySimplePolygon_Internal(nint PathVertices);

	static UKuroSimplePolygonLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMath.KuroSimplePolygonLibrary");
	}

	protected UKuroSimplePolygonLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
