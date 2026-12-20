#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroRoadway")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public class UKuroRoadway : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroRoadway";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RoadSpline;

	internal static int __PropertyOffset_Id;

	internal static int __PropertyOffset_OpposingId;

	internal static int __PropertyOffset_Width;

	internal static int __PropertyOffset_Length;

	internal static int __PropertyOffset_Nexts;

	private TArray<int>? _Nexts;

	internal static int __PropertyOffset_Lasts;

	private TArray<int>? _Lasts;

	internal static int __PropertyOffset_bEnable;

	internal static int __PropertyOffset_bAffectTerrain;

	internal static int __PropertyOffset_PavedRoadConfig;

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

	public unsafe int Id
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Id);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Id) = value;
		}
	}

	public unsafe int OpposingId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_OpposingId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_OpposingId) = value;
		}
	}

	public unsafe int Width
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Width);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Width) = value;
		}
	}

	public unsafe int Length
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Length);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Length) = value;
		}
	}

	public TArray<int> Nexts
	{
		get
		{
			FastCheckIsValid();
			return _Nexts ?? (_Nexts = new TArray<int>(NativePtr + __PropertyOffset_Nexts, this));
		}
		set
		{
			Nexts.CopyAssign(value);
		}
	}

	public TArray<int> Lasts
	{
		get
		{
			FastCheckIsValid();
			return _Lasts ?? (_Lasts = new TArray<int>(NativePtr + __PropertyOffset_Lasts, this));
		}
		set
		{
			Lasts.CopyAssign(value);
		}
	}

	public unsafe bool bEnable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnable) = value;
		}
	}

	public unsafe bool bAffectTerrain
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAffectTerrain);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAffectTerrain) = value;
		}
	}

	public unsafe int PavedRoadConfig
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_PavedRoadConfig);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_PavedRoadConfig) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroRoadway()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroRoadway(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void DebugDraw(FLinearColor Color, float LifeTime, int StartPointIndex, int EndPointIndex = -1)
	{
		__DebugDraw_Internal(NativePtr, Color, LifeTime, StartPointIndex, EndPointIndex);
	}

	public FVectorDouble D_GetStartPosition()
	{
		return __D_GetStartPosition_Internal(NativePtr);
	}

	public unsafe void D_GetNearestPointToPosition(FVectorDouble WorldPosition, ref FVectorDouble OutputNearestPoint, ref float OutputNearestPointKey, ref float OutputDistance)
	{
		fixed (FVectorDouble* ptr = &OutputNearestPoint)
		{
			void* ptr2 = ptr;
			fixed (float* ptr3 = &OutputNearestPointKey)
			{
				void* ptr4 = ptr3;
				fixed (float* ptr5 = &OutputDistance)
				{
					void* ptr6 = ptr5;
					__D_GetNearestPointToPosition_Internal(NativePtr, WorldPosition, ref OutputNearestPoint, ref OutputNearestPointKey, ref OutputDistance);
				}
			}
		}
	}

	public FVectorDouble D_GetEndPosition()
	{
		return __D_GetEndPosition_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DebugDraw_Internal(nint @this, FLinearColor Color, float LifeTime, int StartPointIndex, int EndPointIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetStartPosition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_GetNearestPointToPosition_Internal(nint @this, FVectorDouble WorldPosition, ref FVectorDouble OutputNearestPoint, ref float OutputNearestPointKey, ref float OutputDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetEndPosition_Internal(nint @this);

	static UKuroRoadway()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroRoadway");
	}

	protected UKuroRoadway(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
