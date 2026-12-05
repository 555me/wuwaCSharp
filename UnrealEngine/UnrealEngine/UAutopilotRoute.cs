#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.AutopilotRoute")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UAutopilotRoute : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetRoadSegmentInfoByKey_FunctionParams
	{
		[FieldOffset(0)]
		public float Key;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetRoadSegmentInfoByAlongDistance_FunctionParams
	{
		[FieldOffset(0)]
		public float Distance;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __D_GetRoadSegmentInfoByWorldPosition_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble Position;

		[FieldOffset(24)]
		public nint __Result;
	}

	public new const string __ObjectPath = "/Script/KuroGameplay.AutopilotRoute";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RoadSpline;

	internal static int __PropertyOffset_RoadSegmentInfos;

	private TArray<FRoadSegmentInfo>? _RoadSegmentInfos;

	private static nint __GetRoadSegmentInfoByKey_NativeFunctionPtr;

	private static nint __GetRoadSegmentInfoByAlongDistance_NativeFunctionPtr;

	private static nint __D_GetRoadSegmentInfoByWorldPosition_NativeFunctionPtr;

	private static nint __Clear_NativeFunctionPtr;

	public unsafe USplineComponent? RoadSpline
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(NativePtr + __PropertyOffset_RoadSpline));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RoadSpline), value);
		}
	}

	public TArray<FRoadSegmentInfo> RoadSegmentInfos
	{
		get
		{
			FastCheckIsValid();
			return _RoadSegmentInfos ?? (_RoadSegmentInfos = new TArray<FRoadSegmentInfo>(NativePtr + __PropertyOffset_RoadSegmentInfos, this));
		}
		set
		{
			RoadSegmentInfos.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAutopilotRoute()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAutopilotRoute(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe UKuroRoadway? GetRoadSegmentInfoByKey(float Key)
	{
		__GetRoadSegmentInfoByKey_FunctionParams* ptr = (__GetRoadSegmentInfoByKey_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetRoadSegmentInfoByKey_NativeFunctionPtr, ptr);
		ptr->Key = Key;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetRoadSegmentInfoByKey_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroRoadway>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe UKuroRoadway? GetRoadSegmentInfoByAlongDistance(float Distance)
	{
		__GetRoadSegmentInfoByAlongDistance_FunctionParams* ptr = (__GetRoadSegmentInfoByAlongDistance_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetRoadSegmentInfoByAlongDistance_NativeFunctionPtr, ptr);
		ptr->Distance = Distance;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetRoadSegmentInfoByAlongDistance_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroRoadway>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe UKuroRoadway? D_GetRoadSegmentInfoByWorldPosition(FVectorDouble Position)
	{
		__D_GetRoadSegmentInfoByWorldPosition_FunctionParams* ptr = (__D_GetRoadSegmentInfoByWorldPosition_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__D_GetRoadSegmentInfoByWorldPosition_NativeFunctionPtr, ptr);
		ptr->Position = Position;
		UnrealReflectionUtils.CallUFunction(NativePtr, __D_GetRoadSegmentInfoByWorldPosition_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroRoadway>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe void Clear()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __Clear_NativeFunctionPtr, null);
	}

	static UAutopilotRoute()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.AutopilotRoute");
	}

	protected UAutopilotRoute(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
