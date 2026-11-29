using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Data.Effect.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect.Data;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Effect;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Effect/BP_EffectActor.BP_EffectActor_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_EffectActor_C : AKuroSceneEffectActor, IUnrealUObject, IUnrealObject, IBPI_EffectInterface_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __CacheGroupFade_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int Handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __AfterSpawnEffect_FunctionParams
	{
		[FieldOffset(0)]
		public int EffectHandle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 192)]
	protected ref struct __GetStreamingBoundsEx_FunctionParams
	{
		[FieldOffset(0)]
		public FBox __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __Play_FunctionParams
	{
		[FieldOffset(0)]
		public FString Reason;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __Stop_FunctionParams
	{
		[FieldOffset(0)]
		public FString Reason;

		[FieldOffset(16)]
		public bool Immediately;

		[FieldOffset(17)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __IsEditor_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsEditor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int Handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __DoHiddenInGame_FunctionParams
	{
		[FieldOffset(0)]
		public bool bValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __UpdateGroupFade_FunctionParams
	{
		[FieldOffset(0)]
		public float Weight;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Effect/BP_EffectActor.BP_EffectActor_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_EffectData;

	private FSoftObjectPath? _EffectData;

	internal static int __PropertyOffset_DebugPrintOnConstruction;

	internal static int __PropertyOffset_EditorTickWithoutSelected;

	internal static int __PropertyOffset_EffectComponent;

	internal static int __PropertyOffset_PlayType;

	internal static int __PropertyOffset_EffectType;

	internal static int __PropertyOffset_FirstTick;

	internal static int __PropertyOffset_使用特效参数;

	internal static int __PropertyOffset_环境光影响强度覆盖;

	internal static int __PropertyOffset_用户参数Float;

	private TArray<SEffectFloatParameter>? _用户参数Float;

	internal static int __PropertyOffset_用户参数Color;

	private TArray<SEffectColorParameter>? _用户参数Color;

	internal static int __PropertyOffset_用户参数Vector;

	private TArray<SEffectVectorParameter>? _用户参数Vector;

	internal static int __PropertyOffset_材质参数Float;

	private TArray<SEffectFloatParameter>? _材质参数Float;

	internal static int __PropertyOffset_材质参数Color;

	private TArray<SEffectColorParameter>? _材质参数Color;

	internal static int __PropertyOffset_材质参数Float_Temp;

	private TArray<SEffectFloatParameter>? _材质参数Float_Temp;

	internal static int __PropertyOffset_UsedInBossFight;

	internal static int __PropertyOffset_ShouldBePlaying;

	internal static int __PropertyOffset_OpenVisibilityOptimize;

	internal static int __PropertyOffset_ForceStoppingTime;

	internal static int __PropertyOffset_IgnoreStoppingTime;

	internal static int __PropertyOffset_MobileOnly;

	internal static int __PropertyOffset_CustomProcess;

	internal static int __PropertyOffset_IsSimulateFromSequence;

	internal static int __PropertyOffset_IsPublicToSequence;

	internal static int __PropertyOffset_FloatParameter0;

	internal static int __PropertyOffset_FloatParameter1;

	internal static int __PropertyOffset_FloatParameter2;

	internal static int __PropertyOffset_FloatParameterName0;

	internal static int __PropertyOffset_FloatParameterName1;

	internal static int __PropertyOffset_FloatParameterName2;

	internal static int __PropertyOffset_EditorPlayType;

	internal static int __PropertyOffset_VisibleInRaytracing;

	internal static int __PropertyOffset_InUIScene;

	internal static int __PropertyOffset_GroupFadeTriggerThreshold;

	internal static int __PropertyOffset_bGroupFadeInitialized;

	internal static int __PropertyOffset_bGroupFadeActive;

	private static nint __CacheGroupFade_NativeFunctionPtr;

	private static nint __GetHandle_NativeFunctionPtr;

	private static nint __AfterSpawnEffect_NativeFunctionPtr;

	private static nint __GetStreamingBoundsEx_NativeFunctionPtr;

	private static nint __StopEffect_NativeFunctionPtr;

	private static nint __PlayEffect_NativeFunctionPtr;

	private static nint __Play_NativeFunctionPtr;

	private static nint __Stop_NativeFunctionPtr;

	private static nint __IsEditor_NativeFunctionPtr;

	private static nint __CalculateLifeTime_NativeFunctionPtr;

	private static nint __Refresh_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __RemoveHandle_NativeFunctionPtr;

	private static nint __SetHandle_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __DoHiddenInGame_NativeFunctionPtr;

	private static nint __OnReceiveHideSceneEffectActor_NativeFunctionPtr;

	private static nint __OnReceiveShowSceneEffectActor_NativeFunctionPtr;

	private static nint __EditorDestroy_NativeFunctionPtr;

	private static nint __UpdateGroupFade_NativeFunctionPtr;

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

	public FSoftObjectPath EffectData
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _EffectData;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_EffectData, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_EffectData = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_EffectData, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool DebugPrintOnConstruction
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugPrintOnConstruction);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugPrintOnConstruction) = value;
		}
	}

	public unsafe bool EditorTickWithoutSelected
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EditorTickWithoutSelected);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EditorTickWithoutSelected) = value;
		}
	}

	public unsafe int EffectComponent
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectComponent);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectComponent) = value;
		}
	}

	public unsafe TEnumAsByte<EEffectPlay> PlayType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EEffectPlay>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayType), value);
		}
	}

	public unsafe TEnumAsByte<AkiClient.Game.Aki.Data.Effect.Struct.EEffectType> EffectType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<AkiClient.Game.Aki.Data.Effect.Struct.EEffectType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EffectType), value);
		}
	}

	public unsafe bool FirstTick
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FirstTick);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_FirstTick) = value;
		}
	}

	public unsafe bool 使用特效参数
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用特效参数);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_使用特效参数) = value;
		}
	}

	public unsafe float 环境光影响强度覆盖
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_环境光影响强度覆盖);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_环境光影响强度覆盖) = value;
		}
	}

	public TArray<SEffectFloatParameter> 用户参数Float
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _用户参数Float ?? (_用户参数Float = new TArray<SEffectFloatParameter>(((UnrealObject)this).NativePtr + __PropertyOffset_用户参数Float, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SEffectFloatParameter>(用户参数Float, value);
		}
	}

	public TArray<SEffectColorParameter> 用户参数Color
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _用户参数Color ?? (_用户参数Color = new TArray<SEffectColorParameter>(((UnrealObject)this).NativePtr + __PropertyOffset_用户参数Color, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SEffectColorParameter>(用户参数Color, value);
		}
	}

	public TArray<SEffectVectorParameter> 用户参数Vector
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _用户参数Vector ?? (_用户参数Vector = new TArray<SEffectVectorParameter>(((UnrealObject)this).NativePtr + __PropertyOffset_用户参数Vector, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SEffectVectorParameter>(用户参数Vector, value);
		}
	}

	public TArray<SEffectFloatParameter> 材质参数Float
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _材质参数Float ?? (_材质参数Float = new TArray<SEffectFloatParameter>(((UnrealObject)this).NativePtr + __PropertyOffset_材质参数Float, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SEffectFloatParameter>(材质参数Float, value);
		}
	}

	public TArray<SEffectColorParameter> 材质参数Color
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _材质参数Color ?? (_材质参数Color = new TArray<SEffectColorParameter>(((UnrealObject)this).NativePtr + __PropertyOffset_材质参数Color, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SEffectColorParameter>(材质参数Color, value);
		}
	}

	public TArray<SEffectFloatParameter> 材质参数Float_Temp
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _材质参数Float_Temp ?? (_材质参数Float_Temp = new TArray<SEffectFloatParameter>(((UnrealObject)this).NativePtr + __PropertyOffset_材质参数Float_Temp, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<SEffectFloatParameter>(材质参数Float_Temp, value);
		}
	}

	public unsafe bool UsedInBossFight
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UsedInBossFight);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UsedInBossFight) = value;
		}
	}

	public unsafe bool ShouldBePlaying
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShouldBePlaying);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShouldBePlaying) = value;
		}
	}

	public unsafe bool OpenVisibilityOptimize
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OpenVisibilityOptimize);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_OpenVisibilityOptimize) = value;
		}
	}

	public unsafe bool ForceStoppingTime
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceStoppingTime);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceStoppingTime) = value;
		}
	}

	public unsafe bool IgnoreStoppingTime
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreStoppingTime);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreStoppingTime) = value;
		}
	}

	public unsafe bool MobileOnly
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileOnly);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_MobileOnly) = value;
		}
	}

	public unsafe float CustomProcess
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomProcess);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CustomProcess) = value;
		}
	}

	public unsafe bool IsSimulateFromSequence
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSimulateFromSequence);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsSimulateFromSequence) = value;
		}
	}

	public unsafe bool IsPublicToSequence
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPublicToSequence);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPublicToSequence) = value;
		}
	}

	public unsafe float FloatParameter0
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameter0);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameter0) = value;
		}
	}

	public unsafe float FloatParameter1
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameter1);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameter1) = value;
		}
	}

	public unsafe float FloatParameter2
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameter2);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameter2) = value;
		}
	}

	public unsafe string FloatParameterName0
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameterName0));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameterName0), value);
		}
	}

	public unsafe string FloatParameterName1
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameterName1));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameterName1), value);
		}
	}

	public unsafe string FloatParameterName2
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameterName2));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FloatParameterName2), value);
		}
	}

	public unsafe TEnumAsByte<EEffectPlay> EditorPlayType
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EEffectPlay>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EditorPlayType));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_EditorPlayType), value);
		}
	}

	public unsafe bool VisibleInRaytracing
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_VisibleInRaytracing);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_VisibleInRaytracing) = value;
		}
	}

	public unsafe bool InUIScene
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InUIScene);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InUIScene) = value;
		}
	}

	public unsafe float GroupFadeTriggerThreshold
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroupFadeTriggerThreshold);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroupFadeTriggerThreshold) = value;
		}
	}

	public unsafe bool bGroupFadeInitialized
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bGroupFadeInitialized);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bGroupFadeInitialized) = value;
		}
	}

	public unsafe bool bGroupFadeActive
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bGroupFadeActive);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bGroupFadeActive) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Effect/BP_EffectActor.BP_EffectActor_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_EffectActor_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_EffectActor_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual bool CacheGroupFade()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__CacheGroupFade_FunctionParams* ptr = (__CacheGroupFade_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CacheGroupFade_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CacheGroupFade_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	protected unsafe virtual bool CacheGroupFade_Implementation()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__CacheGroupFade_FunctionParams* ptr = (__CacheGroupFade_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CacheGroupFade_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __CacheGroupFade_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetHandle(ref int Handle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetHandle_FunctionParams* ptr = (__GetHandle_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetHandle_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Handle = Handle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetHandle_NativeFunctionPtr, (void*)ptr);
		Handle = ptr->Handle;
	}

	[SkipLocalsInit]
	public unsafe virtual void AfterSpawnEffect(int EffectHandle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__AfterSpawnEffect_FunctionParams* ptr = (__AfterSpawnEffect_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AfterSpawnEffect_NativeFunctionPtr), (void*)ptr, 1);
		ptr->EffectHandle = EffectHandle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AfterSpawnEffect_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override FBox GetStreamingBoundsEx()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		__GetStreamingBoundsEx_FunctionParams* ptr = (__GetStreamingBoundsEx_FunctionParams*)(((long)stackalloc byte[207] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetStreamingBoundsEx_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetStreamingBoundsEx_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	protected unsafe override FBox GetStreamingBoundsEx_Implementation()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		__GetStreamingBoundsEx_FunctionParams* ptr = (__GetStreamingBoundsEx_FunctionParams*)(((long)stackalloc byte[207] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetStreamingBoundsEx_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __GetStreamingBoundsEx_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void StopEffect()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __StopEffect_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayEffect()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayEffect_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Play(string Reason)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		__Play_FunctionParams* ptr = (__Play_FunctionParams*)(((long)stackalloc byte[191] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Play_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->Reason), Reason);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Play_NativeFunctionPtr, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__Play_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual bool Stop(string Reason, bool Immediately)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		__Stop_FunctionParams* ptr = (__Stop_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Stop_NativeFunctionPtr), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->Reason), Reason);
		ptr->Immediately = Immediately;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Stop_NativeFunctionPtr, (void*)ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__Stop_NativeFunctionPtr), (void*)ptr, 1);
		return _Result;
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
	public unsafe virtual void CalculateLifeTime()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CalculateLifeTime_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Refresh()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Refresh_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void RemoveHandle()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RemoveHandle_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetHandle(int Handle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetHandle_FunctionParams* ptr = (__SetHandle_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetHandle_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Handle = Handle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetHandle_NativeFunctionPtr, (void*)ptr);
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
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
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
	public unsafe override void DoHiddenInGame(bool bValue)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__DoHiddenInGame_FunctionParams* ptr = (__DoHiddenInGame_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DoHiddenInGame_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bValue = bValue;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DoHiddenInGame_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void DoHiddenInGame_Implementation(bool bValue)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__DoHiddenInGame_FunctionParams* ptr = (__DoHiddenInGame_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DoHiddenInGame_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bValue = bValue;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __DoHiddenInGame_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void OnReceiveHideSceneEffectActor()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnReceiveHideSceneEffectActor_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnReceiveHideSceneEffectActor_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnReceiveHideSceneEffectActor_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void OnReceiveShowSceneEffectActor()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnReceiveShowSceneEffectActor_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnReceiveShowSceneEffectActor_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnReceiveShowSceneEffectActor_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void EditorDestroy()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorDestroy_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorDestroy_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorDestroy_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateGroupFade(float Weight)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdateGroupFade_FunctionParams* ptr = (__UpdateGroupFade_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateGroupFade_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Weight = Weight;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateGroupFade_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UpdateGroupFade_Implementation(float Weight)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdateGroupFade_FunctionParams* ptr = (__UpdateGroupFade_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateGroupFade_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Weight = Weight;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UpdateGroupFade_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_EffectActor_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
