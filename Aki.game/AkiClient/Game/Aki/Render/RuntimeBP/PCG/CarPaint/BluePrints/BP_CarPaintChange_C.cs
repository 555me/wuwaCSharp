using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.PCG.CarPaint.BluePrints;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/PCG/CarPaint/BluePrints/BP_CarPaintChange.BP_CarPaintChange_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_CarPaintChange_C : AKuroEditorTickActor, IUnrealUObject, IUnrealObject, IBPI_CarPaintChange_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	protected ref struct __SetDMIListScalar_FunctionParams
	{
		[FieldOffset(0)]
		public byte NewParam;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetDMI_FunctionParams
	{
		[FieldOffset(0)]
		public nint NewParam;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetColorChange_FunctionParams
	{
		[FieldOffset(0)]
		public float TargetColorSet;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetColorFunctionByBPI_FunctionParams
	{
		[FieldOffset(0)]
		public bool _bool;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/PCG/CarPaint/BluePrints/BP_CarPaintChange.BP_CarPaintChange_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PlaneDissolve;

	internal static int __PropertyOffset_Sphere;

	internal static int __PropertyOffset_SM_Vehicle;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_CurrentColorSet;

	internal static int __PropertyOffset_TargetColorSet;

	internal static int __PropertyOffset_ColorChangeSpeed;

	internal static int __PropertyOffset_ShouldUpdateChange;

	internal static int __PropertyOffset_CarPaintDMI;

	internal static int __PropertyOffset_CarPaintDMI1;

	internal static int __PropertyOffset_CarPaintDMI2;

	internal static int __PropertyOffset_CarPaintDMIList;

	private TArray<UMaterialInstanceDynamic>? _CarPaintDMIList;

	internal static int __PropertyOffset_ColorSetID;

	internal static int __PropertyOffset_PlayPlaneDissolve;

	internal static int __PropertyOffset_DirEdgeWidth;

	internal static int __PropertyOffset_PlaneDisEdgeColor;

	internal static int __PropertyOffset_SMVehicle;

	internal static int __PropertyOffset_EditorDebug;

	internal static int __PropertyOffset_ChangeRange;

	internal static int __PropertyOffset_ChangeEdgeWidth;

	internal static int __PropertyOffset_ChangeEdgeColor;

	internal static int __PropertyOffset_UseBPTex;

	internal static int __PropertyOffset_BaseTex2;

	internal static int __PropertyOffset_BaseTex3;

	private static nint __RecoverMat_NativeFunctionPtr;

	private static nint __Initialize_NativeFunctionPtr;

	private static nint __SetDMIListScalar_NativeFunctionPtr;

	private static nint __SetDMI_NativeFunctionPtr;

	private static nint __SetColorFunction_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __SetColorChange_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __SetColorFunctionByBPI_NativeFunctionPtr;

	public unsafe UStaticMeshComponent? PlaneDissolve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PlaneDissolve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PlaneDissolve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USphereComponent? Sphere
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USphereComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Sphere));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Sphere), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_Vehicle
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Vehicle));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Vehicle), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float CurrentColorSet
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentColorSet);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentColorSet) = value;
		}
	}

	public unsafe float TargetColorSet
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetColorSet);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TargetColorSet) = value;
		}
	}

	public unsafe float ColorChangeSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorChangeSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorChangeSpeed) = value;
		}
	}

	public unsafe bool ShouldUpdateChange
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShouldUpdateChange);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShouldUpdateChange) = value;
		}
	}

	public unsafe UMaterialInstanceDynamic? CarPaintDMI
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CarPaintDMI));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CarPaintDMI), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? CarPaintDMI1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CarPaintDMI1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CarPaintDMI1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? CarPaintDMI2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CarPaintDMI2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CarPaintDMI2), (IUnrealUObject)(object)value);
		}
	}

	public TArray<UMaterialInstanceDynamic> CarPaintDMIList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _CarPaintDMIList ?? (_CarPaintDMIList = new TArray<UMaterialInstanceDynamic>(((UnrealObject)this).NativePtr + __PropertyOffset_CarPaintDMIList, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UMaterialInstanceDynamic>(CarPaintDMIList, value);
		}
	}

	public unsafe int ColorSetID
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorSetID);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_ColorSetID) = value;
		}
	}

	public unsafe bool PlayPlaneDissolve
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayPlaneDissolve);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayPlaneDissolve) = value;
		}
	}

	public unsafe float DirEdgeWidth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DirEdgeWidth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DirEdgeWidth) = value;
		}
	}

	public unsafe FLinearColor PlaneDisEdgeColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlaneDisEdgeColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlaneDisEdgeColor), value);
		}
	}

	public unsafe UStaticMesh? SMVehicle
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMesh>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SMVehicle));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SMVehicle), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool EditorDebug
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EditorDebug);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EditorDebug) = value;
		}
	}

	public unsafe float ChangeRange
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeRange);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeRange) = value;
		}
	}

	public unsafe float ChangeEdgeWidth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeEdgeWidth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeEdgeWidth) = value;
		}
	}

	public unsafe FLinearColor ChangeEdgeColor
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeEdgeColor));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ChangeEdgeColor), value);
		}
	}

	public unsafe bool UseBPTex
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseBPTex);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseBPTex) = value;
		}
	}

	public unsafe UTexture2D? BaseTex2
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BaseTex2));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BaseTex2), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTexture2D? BaseTex3
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTexture2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BaseTex3));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BaseTex3), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/PCG/CarPaint/BluePrints/BP_CarPaintChange.BP_CarPaintChange_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_CarPaintChange_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_CarPaintChange_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void RecoverMat()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RecoverMat_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Initialize()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Initialize_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetDMIListScalar(ref TArray<UMaterialInstanceDynamic>? NewParam)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		__SetDMIListScalar_FunctionParams* ptr = (__SetDMIListScalar_FunctionParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetDMIListScalar_NativeFunctionPtr), (void*)ptr, 1);
		TArray<UMaterialInstanceDynamic>? obj = NewParam;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<UMaterialInstanceDynamic>(obj, (nint)(&ptr->NewParam));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetDMIListScalar_NativeFunctionPtr, (void*)ptr);
		TArray<UMaterialInstanceDynamic>? obj2 = NewParam;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->NewParam));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetDMIListScalar_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetDMI(UMaterialInstanceDynamic? NewParam)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetDMI_FunctionParams* ptr = (__SetDMI_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetDMI_NativeFunctionPtr), (void*)ptr, 1);
		ptr->NewParam = ((NewParam != null) ? ((UnrealObject)NewParam).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetDMI_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetColorFunction()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetColorFunction_NativeFunctionPtr, (void*)null);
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

	[SkipLocalsInit]
	public unsafe virtual void SetColorChange(float TargetColorSet)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetColorChange_FunctionParams* ptr = (__SetColorChange_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetColorChange_NativeFunctionPtr), (void*)ptr, 1);
		ptr->TargetColorSet = TargetColorSet;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetColorChange_NativeFunctionPtr, (void*)ptr);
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
	public unsafe virtual void SetColorFunctionByBPI(bool _bool)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetColorFunctionByBPI_FunctionParams* ptr = (__SetColorFunctionByBPI_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetColorFunctionByBPI_NativeFunctionPtr), (void*)ptr, 1);
		ptr->_bool = _bool;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetColorFunctionByBPI_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_CarPaintChange_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
