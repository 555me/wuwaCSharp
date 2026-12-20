#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.AutopilotRoute")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 80)]
public class UAutopilotRoute : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.AutopilotRoute";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RoadSpline;

	internal static int __PropertyOffset_RoadSegmentInfos;

	private TArray<FRoadSegmentInfo>? _RoadSegmentInfos;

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

	public UKuroRoadway? GetRoadSegmentInfoByKey(float Key)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroRoadway>(__GetRoadSegmentInfoByKey_Internal(NativePtr, Key));
	}

	public UKuroRoadway? GetRoadSegmentInfoByAlongDistance(float Distance)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroRoadway>(__GetRoadSegmentInfoByAlongDistance_Internal(NativePtr, Distance));
	}

	public UKuroRoadway? D_GetRoadSegmentInfoByWorldPosition(FVectorDouble Position)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroRoadway>(__D_GetRoadSegmentInfoByWorldPosition_Internal(NativePtr, Position));
	}

	public void Clear()
	{
		__Clear_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRoadSegmentInfoByKey_Internal(nint @this, float Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetRoadSegmentInfoByAlongDistance_Internal(nint @this, float Distance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_GetRoadSegmentInfoByWorldPosition_Internal(nint @this, FVectorDouble Position);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Clear_Internal(nint @this);

	static UAutopilotRoute()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.AutopilotRoute");
	}

	protected UAutopilotRoute(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
