#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroRoadway")]
[UnrealStructLayout(136, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 136)]
public class UKuroRoadway : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 28)]
	protected ref struct __DebugDraw_FunctionParams
	{
		[FieldOffset(0)]
		public FLinearColor Color;

		[FieldOffset(16)]
		public float LifeTime;

		[FieldOffset(20)]
		public int StartPointIndex;

		[FieldOffset(24)]
		public int EndPointIndex;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __D_GetStartPosition_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __D_GetNearestPointToPosition_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble WorldPosition;

		[FieldOffset(24)]
		public FVectorDouble OutputNearestPoint;

		[FieldOffset(48)]
		public float OutputNearestPointKey;

		[FieldOffset(52)]
		public float OutputDistance;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __D_GetEndPosition_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble __Result;
	}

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

	private static nint __DebugDraw_NativeFunctionPtr;

	private static nint __D_GetStartPosition_NativeFunctionPtr;

	private static nint __D_GetNearestPointToPosition_NativeFunctionPtr;

	private static nint __D_GetEndPosition_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe void DebugDraw(FLinearColor Color, float LifeTime, int StartPointIndex, int EndPointIndex = -1)
	{
		__DebugDraw_FunctionParams* ptr = (__DebugDraw_FunctionParams*)(((long)stackalloc byte[43] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__DebugDraw_NativeFunctionPtr, ptr);
		ptr->Color = Color;
		ptr->LifeTime = LifeTime;
		ptr->StartPointIndex = StartPointIndex;
		ptr->EndPointIndex = EndPointIndex;
		UnrealReflectionUtils.CallUFunction(NativePtr, __DebugDraw_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe FVectorDouble D_GetStartPosition()
	{
		__D_GetStartPosition_FunctionParams* ptr = (__D_GetStartPosition_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__D_GetStartPosition_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __D_GetStartPosition_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void D_GetNearestPointToPosition(FVectorDouble WorldPosition, ref FVectorDouble OutputNearestPoint, ref float OutputNearestPointKey, ref float OutputDistance)
	{
		__D_GetNearestPointToPosition_FunctionParams* ptr = (__D_GetNearestPointToPosition_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__D_GetNearestPointToPosition_NativeFunctionPtr, ptr);
		ptr->WorldPosition = WorldPosition;
		ptr->OutputNearestPoint = OutputNearestPoint;
		ptr->OutputNearestPointKey = OutputNearestPointKey;
		ptr->OutputDistance = OutputDistance;
		UnrealReflectionUtils.CallUFunction(NativePtr, __D_GetNearestPointToPosition_NativeFunctionPtr, ptr);
		OutputNearestPoint = ptr->OutputNearestPoint;
		OutputNearestPointKey = ptr->OutputNearestPointKey;
		OutputDistance = ptr->OutputDistance;
	}

	[SkipLocalsInit]
	public unsafe FVectorDouble D_GetEndPosition()
	{
		__D_GetEndPosition_FunctionParams* ptr = (__D_GetEndPosition_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__D_GetEndPosition_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __D_GetEndPosition_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UKuroRoadway()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroRoadway");
	}

	protected UKuroRoadway(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
