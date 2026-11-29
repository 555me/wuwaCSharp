using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.PCG.RoadSpline;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/PCG/RoadSpline/BP_SplineScatter.BP_SplineScatter_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SplineScatter_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __IsEditor_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsEditor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/PCG/RoadSpline/BP_SplineScatter.BP_SplineScatter_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Spline;

	internal static int __PropertyOffset_自动生成;

	internal static int __PropertyOffset_向下吸附表面;

	internal static int __PropertyOffset_生成宽度;

	internal static int __PropertyOffset_生成密度;

	internal static int __PropertyOffset_缩放;

	internal static int __PropertyOffset_CustomTime;

	internal static int __PropertyOffset_ScatterCount;

	internal static int __PropertyOffset_ScatterAssetsComponent;

	private TMap<UStaticMesh, UInstancedStaticMeshComponent>? _ScatterAssetsComponent;

	internal static int __PropertyOffset_Tick;

	internal static int __PropertyOffset_ScatterPerTick;

	internal static int __PropertyOffset_SplineLength;

	internal static int __PropertyOffset_ScatterLocation;

	internal static int __PropertyOffset_RandomTime;

	internal static int __PropertyOffset_TickStart;

	internal static int __PropertyOffset_InstanceCount;

	private TMap<int, int>? _InstanceCount;

	internal static int __PropertyOffset_CustomDataInfo;

	private TMap<string, FVector>? _CustomDataInfo;

	internal static int __PropertyOffset_AssetCount;

	internal static int __PropertyOffset_RandomID;

	internal static int __PropertyOffset_CustomDataID;

	private TArray<string>? _CustomDataID;

	internal static int __PropertyOffset_LastGrowthTime;

	internal static int __PropertyOffset_RandomAngle;

	internal static int __PropertyOffset_RandomWidth;

	internal static int __PropertyOffset_启用流淌;

	internal static int __PropertyOffset_路径Texture;

	internal static int __PropertyOffset_路径RT;

	internal static int __PropertyOffset_基于RT撒点;

	internal static int __PropertyOffset_运行时生成;

	internal static int __PropertyOffset_ScatterAssets;

	private TArray<UStaticMesh>? _ScatterAssets;

	internal static int __PropertyOffset_MIDAssets;

	private TArray<UMaterialInstanceDynamic>? _MIDAssets;

	internal static int __PropertyOffset_RTData;

	private TArray<FLinearColor>? _RTData;

	internal static int __PropertyOffset_FirstLocation;

	internal static int __PropertyOffset_FirstRight;

	internal static int __PropertyOffset_Size;

	internal static int __PropertyOffset_Preview;

	private static nint __花路预览_NativeFunctionPtr;

	private static nint __生成动态材质_NativeFunctionPtr;

	private static nint __生成路径RT_NativeFunctionPtr;

	private static nint __生成撒点_NativeFunctionPtr;

	private static nint __IsEditor_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	public unsafe USplineComponent? Spline
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Spline));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Spline), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool 自动生成
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动生成);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_自动生成) = value;
		}
	}

	public unsafe bool 向下吸附表面
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_向下吸附表面);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_向下吸附表面) = value;
		}
	}

	public unsafe float 生成宽度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_生成宽度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_生成宽度) = value;
		}
	}

	public unsafe float 生成密度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_生成密度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_生成密度) = value;
		}
	}

	public unsafe float 缩放
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_缩放);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_缩放) = value;
		}
	}

	public unsafe float CustomTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomTime) = value;
		}
	}

	public unsafe int ScatterCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterCount) = value;
		}
	}

	public TMap<UStaticMesh, UInstancedStaticMeshComponent> ScatterAssetsComponent
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ScatterAssetsComponent ?? (_ScatterAssetsComponent = new TMap<UStaticMesh, UInstancedStaticMeshComponent>(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterAssetsComponent, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<UStaticMesh, UInstancedStaticMeshComponent>(ScatterAssetsComponent, value);
		}
	}

	public unsafe bool Tick
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tick);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tick) = value;
		}
	}

	public unsafe int ScatterPerTick
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterPerTick);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterPerTick) = value;
		}
	}

	public unsafe float SplineLength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SplineLength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SplineLength) = value;
		}
	}

	public unsafe FVectorDouble ScatterLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterLocation), value);
		}
	}

	public unsafe float RandomTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomTime) = value;
		}
	}

	public unsafe int TickStart
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TickStart);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_TickStart) = value;
		}
	}

	public TMap<int, int> InstanceCount
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _InstanceCount ?? (_InstanceCount = new TMap<int, int>(((UnrealObject)this).NativePtr + __PropertyOffset_InstanceCount, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, int>(InstanceCount, value);
		}
	}

	public TMap<string, FVector> CustomDataInfo
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomDataInfo ?? (_CustomDataInfo = new TMap<string, FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomDataInfo, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<string, FVector>(CustomDataInfo, value);
		}
	}

	public unsafe int AssetCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_AssetCount) = value;
		}
	}

	public unsafe int RandomID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomID) = value;
		}
	}

	public TArray<string> CustomDataID
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CustomDataID ?? (_CustomDataID = new TArray<string>(((UnrealObject)this).NativePtr + __PropertyOffset_CustomDataID, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<string>(CustomDataID, value);
		}
	}

	public unsafe float LastGrowthTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastGrowthTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastGrowthTime) = value;
		}
	}

	public unsafe float RandomAngle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomAngle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomAngle) = value;
		}
	}

	public unsafe float RandomWidth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomWidth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomWidth) = value;
		}
	}

	public unsafe bool 启用流淌
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用流淌);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_启用流淌) = value;
		}
	}

	public unsafe UTexture2D? 路径Texture
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_路径Texture));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_路径Texture), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTextureRenderTarget2D? 路径RT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_路径RT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_路径RT), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool 基于RT撒点
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_基于RT撒点);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_基于RT撒点) = value;
		}
	}

	public unsafe bool 运行时生成
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_运行时生成);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_运行时生成) = value;
		}
	}

	public TArray<UStaticMesh> ScatterAssets
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ScatterAssets ?? (_ScatterAssets = new TArray<UStaticMesh>(((UnrealObject)this).NativePtr + __PropertyOffset_ScatterAssets, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UStaticMesh>(ScatterAssets, value);
		}
	}

	public TArray<UMaterialInstanceDynamic> MIDAssets
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _MIDAssets ?? (_MIDAssets = new TArray<UMaterialInstanceDynamic>(((UnrealObject)this).NativePtr + __PropertyOffset_MIDAssets, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UMaterialInstanceDynamic>(MIDAssets, value);
		}
	}

	public TArray<FLinearColor> RTData
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RTData ?? (_RTData = new TArray<FLinearColor>(((UnrealObject)this).NativePtr + __PropertyOffset_RTData, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FLinearColor>(RTData, value);
		}
	}

	public unsafe FVectorDouble FirstLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FirstLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FirstLocation), value);
		}
	}

	public unsafe FVectorDouble FirstRight
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FirstRight));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FirstRight), value);
		}
	}

	public unsafe int Size
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Size);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Size) = value;
		}
	}

	public unsafe bool Preview
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Preview);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Preview) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/PCG/RoadSpline/BP_SplineScatter.BP_SplineScatter_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SplineScatter_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SplineScatter_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void 花路预览()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __花路预览_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 生成动态材质()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __生成动态材质_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 生成路径RT()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __生成路径RT_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 生成撒点()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __生成撒点_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void IsEditor(ref bool IsEditor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__IsEditor_FunctionParams* ptr = (__IsEditor_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__IsEditor_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsEditor = IsEditor;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IsEditor_NativeFunctionPtr, (void*)ptr);
		IsEditor = ptr->IsEditor;
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void EditorTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_SplineScatter_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
