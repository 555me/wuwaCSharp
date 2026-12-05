using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMath.KuroPolygonListLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroPolygonListLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMath.KuroPolygonListLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroPolygonListLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroPolygonListLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static FKuroGeometryGeneralPolygonList PolygonsUnion(FKuroGeometryGeneralPolygonList? PolygonList, bool bCopyInputOnFailure = true)
	{
		return new FKuroGeometryGeneralPolygonList(__PolygonsUnion_Internal((PolygonList ?? new FKuroGeometryGeneralPolygonList()).NativePtr, bCopyInputOnFailure), null);
	}

	public static FKuroGeometryGeneralPolygonList PolygonsOpenPathsDifference(FKuroGeometryGeneralPolygonList? PolygonList, FKuroGeometryGeneralPolygonList? PolygonsToSubtract, double StrokeWidth, EJoinType JoinType, EEndType EndType)
	{
		return new FKuroGeometryGeneralPolygonList(__PolygonsOpenPathsDifference_Internal((PolygonList ?? new FKuroGeometryGeneralPolygonList()).NativePtr, (PolygonsToSubtract ?? new FKuroGeometryGeneralPolygonList()).NativePtr, StrokeWidth, JoinType, EndType), null);
	}

	public static FKuroGeometryGeneralPolygonList PolygonsIntersection(FKuroGeometryGeneralPolygonList? PolygonList, FKuroGeometryGeneralPolygonList? PolygonsToIntersect)
	{
		return new FKuroGeometryGeneralPolygonList(__PolygonsIntersection_Internal((PolygonList ?? new FKuroGeometryGeneralPolygonList()).NativePtr, (PolygonsToIntersect ?? new FKuroGeometryGeneralPolygonList()).NativePtr), null);
	}

	public static FKuroGeometryGeneralPolygonList PolygonsExclusiveOr(FKuroGeometryGeneralPolygonList? PolygonList, FKuroGeometryGeneralPolygonList? PolygonsToExclusiveOr)
	{
		return new FKuroGeometryGeneralPolygonList(__PolygonsExclusiveOr_Internal((PolygonList ?? new FKuroGeometryGeneralPolygonList()).NativePtr, (PolygonsToExclusiveOr ?? new FKuroGeometryGeneralPolygonList()).NativePtr), null);
	}

	public static FKuroGeometryGeneralPolygonList PolygonsDifference(FKuroGeometryGeneralPolygonList? PolygonList, FKuroGeometryGeneralPolygonList? PolygonsToSubtract)
	{
		return new FKuroGeometryGeneralPolygonList(__PolygonsDifference_Internal((PolygonList ?? new FKuroGeometryGeneralPolygonList()).NativePtr, (PolygonsToSubtract ?? new FKuroGeometryGeneralPolygonList()).NativePtr), null);
	}

	public unsafe static FKuroGeometrySimplePolygon GetSimplePolygon(FKuroGeometryGeneralPolygonList? PolygonList, ref bool bValidIndices, int PolygonIndex, int HoleIndex = -1)
	{
		fixed (bool* ptr = &bValidIndices)
		{
			void* ptr2 = ptr;
			return new FKuroGeometrySimplePolygon(__GetSimplePolygon_Internal((PolygonList ?? new FKuroGeometryGeneralPolygonList()).NativePtr, ref bValidIndices, PolygonIndex, HoleIndex), null);
		}
	}

	public static int GetPolygonCount(FKuroGeometryGeneralPolygonList? PolygonList)
	{
		return __GetPolygonCount_Internal((PolygonList ?? new FKuroGeometryGeneralPolygonList()).NativePtr);
	}

	public static FKuroGeometryGeneralPolygonList CreatePolygonListFromSinglePolygon(FKuroGeometrySimplePolygon? OuterPolygon, in TArray<FKuroGeometrySimplePolygon>? HolePolygons, bool bFixHoleOrientations = true)
	{
		return new FKuroGeometryGeneralPolygonList(__CreatePolygonListFromSinglePolygon_Internal((OuterPolygon ?? new FKuroGeometrySimplePolygon()).NativePtr, (HolePolygons ?? new TArray<FKuroGeometrySimplePolygon>()).NativePtr, bFixHoleOrientations), null);
	}

	public static FKuroGeometryGeneralPolygonList CreatePolygonListFromSimplePolygons(in TArray<FKuroGeometrySimplePolygon>? OuterPolygons)
	{
		return new FKuroGeometryGeneralPolygonList(__CreatePolygonListFromSimplePolygons_Internal((OuterPolygons ?? new TArray<FKuroGeometrySimplePolygon>()).NativePtr), null);
	}

	public static void AppendPolygonList(ref FKuroGeometryGeneralPolygonList? PolygonList, FKuroGeometryGeneralPolygonList? PolygonsToAppend)
	{
		__AppendPolygonList_Internal((PolygonList ?? new FKuroGeometryGeneralPolygonList()).NativePtr, (PolygonsToAppend ?? new FKuroGeometryGeneralPolygonList()).NativePtr);
	}

	public static int AddPolygonToList(ref FKuroGeometryGeneralPolygonList? PolygonList, FKuroGeometrySimplePolygon? OuterPolygon, in TArray<FKuroGeometrySimplePolygon>? HolePolygons, bool bFixHoleOrientations = true)
	{
		return __AddPolygonToList_Internal((PolygonList ?? new FKuroGeometryGeneralPolygonList()).NativePtr, (OuterPolygon ?? new FKuroGeometrySimplePolygon()).NativePtr, (HolePolygons ?? new TArray<FKuroGeometrySimplePolygon>()).NativePtr, bFixHoleOrientations);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __PolygonsUnion_Internal(nint PolygonList, bool bCopyInputOnFailure);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __PolygonsOpenPathsDifference_Internal(nint PolygonList, nint PolygonsToSubtract, double StrokeWidth, EJoinType JoinType, EEndType EndType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __PolygonsIntersection_Internal(nint PolygonList, nint PolygonsToIntersect);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __PolygonsExclusiveOr_Internal(nint PolygonList, nint PolygonsToExclusiveOr);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __PolygonsDifference_Internal(nint PolygonList, nint PolygonsToSubtract);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSimplePolygon_Internal(nint PolygonList, ref bool bValidIndices, int PolygonIndex, int HoleIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetPolygonCount_Internal(nint PolygonList);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreatePolygonListFromSinglePolygon_Internal(nint OuterPolygon, nint HolePolygons, bool bFixHoleOrientations);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreatePolygonListFromSimplePolygons_Internal(nint OuterPolygons);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AppendPolygonList_Internal(nint PolygonList, nint PolygonsToAppend);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __AddPolygonToList_Internal(nint PolygonList, nint OuterPolygon, nint HolePolygons, bool bFixHoleOrientations);

	static UKuroPolygonListLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMath.KuroPolygonListLibrary");
	}

	protected UKuroPolygonListLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
