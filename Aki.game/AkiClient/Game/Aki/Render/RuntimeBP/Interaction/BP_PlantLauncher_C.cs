using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Interaction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Interaction/BP_PlantLauncher.BP_PlantLauncher_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_PlantLauncher_C : AKuroGameBudgetBlueprintActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 128)]
	protected ref struct __AddPlantsToISM_FunctionParams
	{
		[FieldOffset(0)]
		public byte TargetPositions;

		[FieldOffset(16)]
		public nint TargetISM;
	}

	[StructLayout(LayoutKind.Explicit, Size = 104)]
	protected ref struct __GenerateRandomTarget_FunctionParams
	{
		[FieldOffset(0)]
		public int count;

		[FieldOffset(4)]
		public float Radius;

		[FieldOffset(8)]
		public byte finalOffsetArray;
	}

	[StructLayout(LayoutKind.Explicit, Size = 40)]
	protected ref struct __RequestLaunch_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EPlantType> LauncherType;

		[FieldOffset(4)]
		public float Radius;

		[FieldOffset(8)]
		public int Count;

		[FieldOffset(16)]
		public byte InputTargetPositions;

		[FieldOffset(32)]
		public float FlyDuring;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __LaunchNiagaraWithTargets_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EPlantType> LaunchType;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SpawnPlantsByType_FunctionParams
	{
		[FieldOffset(0)]
		public byte TargetPositions;

		[FieldOffset(16)]
		public TEnumAsByte<EPlantType> LauncherType;

		[FieldOffset(17)]
		public bool bPlayAppearFX;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __RestorePlants_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EPlantType> Launcher_Type;

		[FieldOffset(4)]
		public float Radius;

		[FieldOffset(8)]
		public int Count;

		[FieldOffset(16)]
		public byte input_Target_Positions;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Interaction/BP_PlantLauncher.BP_PlantLauncher_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __RequestEntityPlant__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_ISM_Vegetation;

	internal static int __PropertyOffset_ISM_Reed;

	internal static int __PropertyOffset_ISM_Flower;

	internal static int __PropertyOffset_ISM_Grass;

	internal static int __PropertyOffset_ActivatingEffect;

	internal static int __PropertyOffset_projectileniagara;

	internal static int __PropertyOffset_launchpoint;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_FinalTargetPositions;

	private TArray<FVector>? _FinalTargetPositions;

	internal static int __PropertyOffset_currentlaunchertype;

	internal static int __PropertyOffset_testinput;

	private TArray<FVector>? _testinput;

	internal static int __PropertyOffset_InLauncherType;

	internal static int __PropertyOffset_FlyDuring;

	internal static int __PropertyOffset_RequestEntityPlant;

	private RequestEntityPlant? _RequestEntityPlant;

	internal static int __PropertyOffset_AppearNS_Big;

	internal static int __PropertyOffset_AppearNS_Medium;

	internal static int __PropertyOffset_AppearNS_Small;

	private static nint __AddPlantsToISM_NativeFunctionPtr;

	private static nint __GenerateRandomTarget_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __RequestLaunch_NativeFunctionPtr;

	private static nint __LaunchNiagaraWithTargets_NativeFunctionPtr;

	private static nint __SpawnPlantsByType_NativeFunctionPtr;

	private static nint __RestorePlants_NativeFunctionPtr;

	public unsafe UInstancedStaticMeshComponent? ISM_Vegetation
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UInstancedStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ISM_Vegetation));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ISM_Vegetation), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UInstancedStaticMeshComponent? ISM_Reed
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UInstancedStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ISM_Reed));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ISM_Reed), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UInstancedStaticMeshComponent? ISM_Flower
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UInstancedStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ISM_Flower));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ISM_Flower), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UInstancedStaticMeshComponent? ISM_Grass
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UInstancedStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ISM_Grass));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ISM_Grass), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraComponent? ActivatingEffect
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivatingEffect));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ActivatingEffect), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraComponent? projectileniagara
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_projectileniagara));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_projectileniagara), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? launchpoint
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_launchpoint));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_launchpoint), (IUnrealUObject)(object)value);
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

	public TArray<FVector> FinalTargetPositions
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FinalTargetPositions ?? (_FinalTargetPositions = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_FinalTargetPositions, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector>(FinalTargetPositions, value);
		}
	}

	public unsafe TEnumAsByte<EPlantType> currentlaunchertype
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EPlantType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_currentlaunchertype));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_currentlaunchertype), value);
		}
	}

	public TArray<FVector> testinput
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _testinput ?? (_testinput = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_testinput, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector>(testinput, value);
		}
	}

	public unsafe long InLauncherType
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_InLauncherType);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_InLauncherType) = value;
		}
	}

	public unsafe float FlyDuring
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyDuring);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyDuring) = value;
		}
	}

	public RequestEntityPlant RequestEntityPlant
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _RequestEntityPlant ?? (_RequestEntityPlant = new RequestEntityPlant(((UnrealObject)this).NativePtr + __PropertyOffset_RequestEntityPlant, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_RequestEntityPlant, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public unsafe UNiagaraSystem? AppearNS_Big
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraSystem>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AppearNS_Big));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AppearNS_Big), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraSystem? AppearNS_Medium
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraSystem>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AppearNS_Medium));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AppearNS_Medium), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UNiagaraSystem? AppearNS_Small
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UNiagaraSystem>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AppearNS_Small));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AppearNS_Small), (IUnrealUObject)(object)value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Interaction/BP_PlantLauncher.BP_PlantLauncher_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_PlantLauncher_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_PlantLauncher_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void AddPlantsToISM(ref TArray<FVector>? TargetPositions, UInstancedStaticMeshComponent? TargetISM)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		__AddPlantsToISM_FunctionParams* ptr = (__AddPlantsToISM_FunctionParams*)(((long)stackalloc byte[143] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddPlantsToISM_NativeFunctionPtr), (void*)ptr, 1);
		TArray<FVector>? obj = TargetPositions;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FVector>(obj, (nint)(&ptr->TargetPositions));
		}
		ptr->TargetISM = ((TargetISM != null) ? ((UnrealObject)TargetISM).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AddPlantsToISM_NativeFunctionPtr, (void*)ptr);
		TArray<FVector>? obj2 = TargetPositions;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->TargetPositions));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__AddPlantsToISM_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void GenerateRandomTarget(int count, float Radius, ref TArray<FVector>? finalOffsetArray)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		__GenerateRandomTarget_FunctionParams* ptr = (__GenerateRandomTarget_FunctionParams*)(((long)stackalloc byte[119] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GenerateRandomTarget_NativeFunctionPtr), (void*)ptr, 1);
		ptr->count = count;
		ptr->Radius = Radius;
		TArray<FVector>? obj = finalOffsetArray;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FVector>(obj, (nint)(&ptr->finalOffsetArray));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GenerateRandomTarget_NativeFunctionPtr, (void*)ptr);
		TArray<FVector>? obj2 = finalOffsetArray;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->finalOffsetArray));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GenerateRandomTarget_NativeFunctionPtr), (void*)ptr, 1);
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
	public unsafe virtual void RequestLaunch(EPlantType LauncherType, float Radius, int Count, in TArray<FVector>? InputTargetPositions, float FlyDuring)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		__RequestLaunch_FunctionParams* ptr = (__RequestLaunch_FunctionParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RequestLaunch_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->LauncherType, TEnumAsByte<EPlantType>.op_Implicit(LauncherType));
		ptr->Radius = Radius;
		ptr->Count = Count;
		TArray<FVector>? obj = InputTargetPositions;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FVector>(obj, (nint)(&ptr->InputTargetPositions));
		}
		ptr->FlyDuring = FlyDuring;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RequestLaunch_NativeFunctionPtr, (void*)ptr);
		TArray<FVector>? obj2 = InputTargetPositions;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->InputTargetPositions));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__RequestLaunch_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void LaunchNiagaraWithTargets(EPlantType LaunchType)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__LaunchNiagaraWithTargets_FunctionParams* ptr = (__LaunchNiagaraWithTargets_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__LaunchNiagaraWithTargets_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->LaunchType, TEnumAsByte<EPlantType>.op_Implicit(LaunchType));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __LaunchNiagaraWithTargets_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SpawnPlantsByType(in TArray<FVector>? TargetPositions, EPlantType LauncherType, bool bPlayAppearFX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		__SpawnPlantsByType_FunctionParams* ptr = (__SpawnPlantsByType_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SpawnPlantsByType_NativeFunctionPtr), (void*)ptr, 1);
		TArray<FVector>? obj = TargetPositions;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FVector>(obj, (nint)(&ptr->TargetPositions));
		}
		Unsafe.Write(&ptr->LauncherType, TEnumAsByte<EPlantType>.op_Implicit(LauncherType));
		ptr->bPlayAppearFX = bPlayAppearFX;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SpawnPlantsByType_NativeFunctionPtr, (void*)ptr);
		TArray<FVector>? obj2 = TargetPositions;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->TargetPositions));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__SpawnPlantsByType_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void RestorePlants(EPlantType Launcher_Type, float Radius, int Count, in TArray<FVector>? input_Target_Positions)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		__RestorePlants_FunctionParams* ptr = (__RestorePlants_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__RestorePlants_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Launcher_Type, TEnumAsByte<EPlantType>.op_Implicit(Launcher_Type));
		ptr->Radius = Radius;
		ptr->Count = Count;
		TArray<FVector>? obj = input_Target_Positions;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FVector>(obj, (nint)(&ptr->input_Target_Positions));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RestorePlants_NativeFunctionPtr, (void*)ptr);
		TArray<FVector>? obj2 = input_Target_Positions;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->input_Target_Positions));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__RestorePlants_NativeFunctionPtr), (void*)ptr, 1);
	}

	protected BP_PlantLauncher_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
