using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Core.Fight;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Scene.Assets.PCG.BP_Tools.RippleSwim;

[UnrealObjectPath("/Game/Aki/Scene/Assets/PCG/BP_Tools/RippleSwim/BP_RippleSwim.BP_RippleSwim_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_RippleSwim_C : AKuroBPCustomCookActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1344)]
	protected ref struct __CheckAndSetPos_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;

		[FieldOffset(4)]
		public float LastRippleTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __Set_Bullet_Data_FunctionParams
	{
		[FieldOffset(0)]
		public nint Config;
	}

	[StructLayout(LayoutKind.Explicit, Size = 136)]
	protected ref struct __TexcoordToPosition_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble RippleCenter;

		[FieldOffset(24)]
		public FVector2D RippleUV;

		[FieldOffset(32)]
		public float CaptureSize;

		[FieldOffset(36)]
		public FVector2D Position;
	}

	[StructLayout(LayoutKind.Explicit, Size = 144)]
	protected ref struct __Calc_Circle_Weapon_2_FunctionParams
	{
		[FieldOffset(0)]
		public nint BulletConfig;

		[FieldOffset(8)]
		public FVectorDouble AvailblePoint;
	}

	[StructLayout(LayoutKind.Explicit, Size = 232)]
	protected ref struct __Calc_Capsule_Weapon_2_FunctionParams
	{
		[FieldOffset(0)]
		public nint BulletConfig;

		[FieldOffset(8)]
		public FVectorDouble AvailblePoint;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __Compare_New_Point_Weapon_2_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble V2;

		[FieldOffset(24)]
		public bool Vaild;
	}

	[StructLayout(LayoutKind.Explicit, Size = 480)]
	protected ref struct __Calc_Catmull_Weapon_2_FunctionParams
	{
		[FieldOffset(0)]
		public nint BulletConfig;

		[FieldOffset(8)]
		public FVectorDouble AvailblePoint;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __Compare_New_Point_Weapon_1_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble V2;

		[FieldOffset(24)]
		public bool Vaild;
	}

	[StructLayout(LayoutKind.Explicit, Size = 480)]
	protected ref struct __Calc_Catmull_Weapon_1_FunctionParams
	{
		[FieldOffset(0)]
		public nint BulletConfig;

		[FieldOffset(8)]
		public FVectorDouble AvailblePoint;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __Compare_New_Point_Weapon_0_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble V2;

		[FieldOffset(24)]
		public bool Vaild;
	}

	[StructLayout(LayoutKind.Explicit, Size = 480)]
	protected ref struct __Calc_Catmull_Weapon_0_FunctionParams
	{
		[FieldOffset(0)]
		public nint BulletConfig;

		[FieldOffset(8)]
		public FVectorDouble AvailblePoint;
	}

	[StructLayout(LayoutKind.Explicit, Size = 136)]
	protected ref struct __CalcTexCoord2D_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble RippleCenter;

		[FieldOffset(24)]
		public FVector2D RipplePointLocation;

		[FieldOffset(32)]
		public float CaptureSize;

		[FieldOffset(36)]
		public FVector2D TexCoord;
	}

	[StructLayout(LayoutKind.Explicit, Size = 328)]
	protected ref struct __GetPointsV3_FunctionParams
	{
		[FieldOffset(0)]
		public byte PointList;

		[FieldOffset(16)]
		public bool Vaild;

		[FieldOffset(20)]
		public FVector2D P_0;

		[FieldOffset(28)]
		public FVector2D P_1;

		[FieldOffset(36)]
		public FVector2D P_2;

		[FieldOffset(44)]
		public FVector2D P_3;
	}

	[StructLayout(LayoutKind.Explicit, Size = 152)]
	protected ref struct __GetPoints_FunctionParams
	{
		[FieldOffset(0)]
		public byte PointList;

		[FieldOffset(16)]
		public bool Vaild;

		[FieldOffset(20)]
		public FVector2D P_0;

		[FieldOffset(28)]
		public FVector2D P_1;

		[FieldOffset(36)]
		public FVector2D P_2;

		[FieldOffset(44)]
		public FVector2D P_3;
	}

	[StructLayout(LayoutKind.Explicit, Size = 208)]
	protected ref struct __CatmullRom_FunctionParams
	{
		[FieldOffset(0)]
		public byte PointList;

		[FieldOffset(16)]
		public int StepCount;

		[FieldOffset(20)]
		public bool Vaild;

		[FieldOffset(24)]
		public byte CurveList;
	}

	[StructLayout(LayoutKind.Explicit, Size = 152)]
	protected ref struct __CalcDistance2D_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble V1;

		[FieldOffset(24)]
		public FVectorDouble V2;

		[FieldOffset(48)]
		public double Distance;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __Choose_Available_Point_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble CollisionPoint;

		[FieldOffset(24)]
		public FVectorDouble WeaponPoint;

		[FieldOffset(48)]
		public nint ConfigDA;

		[FieldOffset(56)]
		public FVectorDouble AvailblePoint;
	}

	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __CalcTexCoord_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble RippleCenter;

		[FieldOffset(24)]
		public FVectorDouble RipplePointLocation;

		[FieldOffset(48)]
		public float CaptureSize;

		[FieldOffset(52)]
		public FVector TexCoord;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __AboveWater_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Location;

		[FieldOffset(12)]
		public bool bAboveWater;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __OnBulletHitWater_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble ImpactPoint;

		[FieldOffset(24)]
		public nint Config;

		[FieldOffset(32)]
		public FVectorDouble OriginPoint;

		[FieldOffset(56)]
		public int Id;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __BulletHitPos_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble ImpactPoint;

		[FieldOffset(24)]
		public nint Config;

		[FieldOffset(32)]
		public FVectorDouble OriginPoint;

		[FieldOffset(56)]
		public int Id;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __OnBulletHitPos_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble ImpactPoint;

		[FieldOffset(24)]
		public nint Config;

		[FieldOffset(32)]
		public FVectorDouble OriginPoint;

		[FieldOffset(56)]
		public int Id;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __TestHitEvent_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble ImpactPoint;

		[FieldOffset(24)]
		public nint Config;

		[FieldOffset(32)]
		public FVectorDouble OriginPoint;

		[FieldOffset(56)]
		public int Id;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	public const string __ObjectPath = "/Game/Aki/Scene/Assets/PCG/BP_Tools/RippleSwim/BP_RippleSwim.BP_RippleSwim_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_AddNewMaterial;

	internal static int __PropertyOffset_tempToPrevMaterial;

	internal static int __PropertyOffset_DrawMaterial;

	internal static int __PropertyOffset_bSim;

	internal static int __PropertyOffset_Plane;

	internal static int __PropertyOffset_PrevState;

	internal static int __PropertyOffset_State;

	internal static int __PropertyOffset_Tag_Container;

	private FGameplayTagContainer? _Tag_Container;

	internal static int __PropertyOffset_Step;

	internal static int __PropertyOffset_captureSize;

	internal static int __PropertyOffset_rippleMaterial;

	internal static int __PropertyOffset_prevRT;

	internal static int __PropertyOffset_currentRT;

	internal static int __PropertyOffset_tempRTRef;

	internal static int __PropertyOffset_PlayerLocation;

	internal static int __PropertyOffset_Offset;

	internal static int __PropertyOffset_TestActor;

	internal static int __PropertyOffset_PlayerSize;

	internal static int __PropertyOffset_Global_MPC;

	internal static int __PropertyOffset_bPlayerInWaterLast;

	internal static int __PropertyOffset_RippleDistanceNormal;

	internal static int __PropertyOffset_RippleDistanceFluo;

	internal static int __PropertyOffset_PositionOffset;

	internal static int __PropertyOffset_LastRippleLocationNormal;

	internal static int __PropertyOffset_RippleOffset;

	internal static int __PropertyOffset_LastRippleLocationFluo;

	internal static int __PropertyOffset_SwimRippleOffset;

	internal static int __PropertyOffset_PlayerPosNormal;

	internal static int __PropertyOffset_PlayerPosFluo;

	internal static int __PropertyOffset_LastRipplePastTime;

	internal static int __PropertyOffset_InFixedRippleArea;

	internal static int __PropertyOffset_PersistRT;

	internal static int __PropertyOffset_FinalRT;

	internal static int __PropertyOffset_bCustomRippleState;

	internal static int __PropertyOffset_BulletConfig;

	internal static int __PropertyOffset_BulletUV;

	internal static int __PropertyOffset_LastBulletUV;

	internal static int __PropertyOffset_bSetUV;

	internal static int __PropertyOffset_bShowDebugData;

	internal static int __PropertyOffset_翱翔射线长度;

	internal static int __PropertyOffset_CurrRippleOffset;

	internal static int __PropertyOffset_CurrRippleIntensity;

	internal static int __PropertyOffset_RippleIntensity;

	internal static int __PropertyOffset_FlyMaxDistance;

	internal static int __PropertyOffset_FlyMinDistance;

	internal static int __PropertyOffset_RippleAttenuation;

	internal static int __PropertyOffset_AvailblePoint;

	internal static int __PropertyOffset_LastAvailblePoint;

	internal static int __PropertyOffset_BulletMinConnectDistance;

	internal static int __PropertyOffset_BulletMaxConnectDistance;

	internal static int __PropertyOffset_Distance;

	internal static int __PropertyOffset_BulletLastHitTime0;

	internal static int __PropertyOffset_BulletPointList0;

	private TArray<FVectorDouble>? _BulletPointList0;

	internal static int __PropertyOffset_BulletLastHitTime1;

	internal static int __PropertyOffset_BulletPointList1;

	private TArray<FVectorDouble>? _BulletPointList1;

	internal static int __PropertyOffset_BulletLastHitTime2;

	internal static int __PropertyOffset_BulletPointList2;

	private TArray<FVectorDouble>? _BulletPointList2;

	internal static int __PropertyOffset_CatMullStep;

	internal static int __PropertyOffset_Alpha;

	internal static int __PropertyOffset_Tension;

	internal static int __PropertyOffset_AvailblePointList;

	private TArray<FVectorDouble>? _AvailblePointList;

	internal static int __PropertyOffset_PointRT;

	internal static int __PropertyOffset_AddPointsMaterial;

	internal static int __PropertyOffset_AddCapsuleMaterial;

	internal static int __PropertyOffset_Fly_Ray_Debug_Type;

	internal static int __PropertyOffset_CurrentRippleCenter;

	internal static int __PropertyOffset_UseOldRipple;

	internal static int __PropertyOffset_NewCaptureSize;

	internal static int __PropertyOffset_NewRipplePrevMaterial;

	internal static int __PropertyOffset_Weapon_0_Debug_Color;

	internal static int __PropertyOffset_Weapon_1_Debug_Color;

	internal static int __PropertyOffset_Weapon_2_Debug_Color;

	internal static int __PropertyOffset_RippleCenterOffset;

	internal static int __PropertyOffset_bEnableSwimRipple;

	internal static int __PropertyOffset_WaterDepth;

	internal static int __PropertyOffset_FallJumpDepthThreshold;

	internal static int __PropertyOffset_bForceSwimRipple;

	private static nint __Ripple_Stamp_NativeFunctionPtr;

	private static nint __Ripple_Simulation_NativeFunctionPtr;

	private static nint __CheckAndSetPos_NativeFunctionPtr;

	private static nint __SetCloseSwimRipple_NativeFunctionPtr;

	private static nint __Set_Bullet_Data_NativeFunctionPtr;

	private static nint __SetNewRipple_NativeFunctionPtr;

	private static nint __SetOldRipple_NativeFunctionPtr;

	private static nint __TexcoordToPosition_NativeFunctionPtr;

	private static nint __Calc_Circle_Weapon_2_NativeFunctionPtr;

	private static nint __Calc_Capsule_Weapon_2_NativeFunctionPtr;

	private static nint __Compare_New_Point_Weapon_2_NativeFunctionPtr;

	private static nint __Calc_Catmull_Weapon_2_NativeFunctionPtr;

	private static nint __Compare_New_Point_Weapon_1_NativeFunctionPtr;

	private static nint __Calc_Catmull_Weapon_1_NativeFunctionPtr;

	private static nint __Compare_New_Point_Weapon_0_NativeFunctionPtr;

	private static nint __Calc_Catmull_Weapon_0_NativeFunctionPtr;

	private static nint __CalcTexCoord2D_NativeFunctionPtr;

	private static nint __GetPointsV3_NativeFunctionPtr;

	private static nint __GetPoints_NativeFunctionPtr;

	private static nint __CatmullRom_NativeFunctionPtr;

	private static nint __CalcDistance2D_NativeFunctionPtr;

	private static nint __Choose_Available_Point_NativeFunctionPtr;

	private static nint __CalcTexCoord_NativeFunctionPtr;

	private static nint __Clear_RT_NativeFunctionPtr;

	private static nint __AboveWater_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __Refresh_NativeFunctionPtr;

	private static nint __BeforeCookForMobile_NativeFunctionPtr;

	private static nint __OnBulletHitWater_NativeFunctionPtr;

	private static nint __BulletHitPos_NativeFunctionPtr;

	private static nint __OnBulletHitPos_NativeFunctionPtr;

	private static nint __TestHitEvent_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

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

	public unsafe UMaterialInstanceDynamic? AddNewMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AddNewMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AddNewMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? tempToPrevMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_tempToPrevMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_tempToPrevMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DrawMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DrawMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DrawMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bSim
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bSim);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bSim) = value;
		}
	}

	public unsafe AActor? Plane
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Plane));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Plane), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int PrevState
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrevState);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PrevState) = value;
		}
	}

	public unsafe int State
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_State);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_State) = value;
		}
	}

	public FGameplayTagContainer Tag_Container
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FGameplayTagContainer obj = _Tag_Container;
			if (obj == null)
			{
				FGameplayTagContainer val = new FGameplayTagContainer(((UnrealObject)this).NativePtr + __PropertyOffset_Tag_Container, (UnrealObject)(object)this);
				FGameplayTagContainer val2 = val;
				_Tag_Container = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FGameplayTagContainer.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_Tag_Container, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float Step
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Step);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Step) = value;
		}
	}

	public unsafe float captureSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_captureSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_captureSize) = value;
		}
	}

	public unsafe UMaterialInstanceDynamic? rippleMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_rippleMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_rippleMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTextureRenderTarget2D? prevRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_prevRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_prevRT), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTextureRenderTarget2D? currentRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_currentRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_currentRT), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTextureRenderTarget2D? tempRTRef
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_tempRTRef));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_tempRTRef), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVector PlayerLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerLocation), value);
		}
	}

	public unsafe FVector2D Offset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Offset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Offset), value);
		}
	}

	public unsafe AActor? TestActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TestActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_TestActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float PlayerSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerSize) = value;
		}
	}

	public unsafe UMaterialParameterCollection? Global_MPC
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialParameterCollection>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Global_MPC));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Global_MPC), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bPlayerInWaterLast
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPlayerInWaterLast);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPlayerInWaterLast) = value;
		}
	}

	public unsafe float RippleDistanceNormal
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleDistanceNormal);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleDistanceNormal) = value;
		}
	}

	public unsafe float RippleDistanceFluo
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleDistanceFluo);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleDistanceFluo) = value;
		}
	}

	public unsafe FVector2D PositionOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PositionOffset), value);
		}
	}

	public unsafe FVector LastRippleLocationNormal
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastRippleLocationNormal));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastRippleLocationNormal), value);
		}
	}

	public unsafe float RippleOffset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleOffset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleOffset) = value;
		}
	}

	public unsafe FVector LastRippleLocationFluo
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastRippleLocationFluo));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastRippleLocationFluo), value);
		}
	}

	public unsafe float SwimRippleOffset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SwimRippleOffset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SwimRippleOffset) = value;
		}
	}

	public unsafe FVector2D PlayerPosNormal
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerPosNormal));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerPosNormal), value);
		}
	}

	public unsafe FVector2D PlayerPosFluo
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerPosFluo));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerPosFluo), value);
		}
	}

	public unsafe float LastRipplePastTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastRipplePastTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastRipplePastTime) = value;
		}
	}

	public unsafe bool InFixedRippleArea
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InFixedRippleArea);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InFixedRippleArea) = value;
		}
	}

	public unsafe UTextureRenderTarget2D? PersistRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PersistRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PersistRT), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTextureRenderTarget2D? FinalRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FinalRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FinalRT), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bCustomRippleState
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bCustomRippleState);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bCustomRippleState) = value;
		}
	}

	public unsafe BP_SceneBattleInteract_C? BulletConfig
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_SceneBattleInteract_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletConfig));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletConfig), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVector2D BulletUV
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletUV));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletUV), value);
		}
	}

	public unsafe FVector2D LastBulletUV
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastBulletUV));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastBulletUV), value);
		}
	}

	public unsafe bool bSetUV
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bSetUV);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bSetUV) = value;
		}
	}

	public unsafe bool bShowDebugData
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bShowDebugData);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bShowDebugData) = value;
		}
	}

	public unsafe double 翱翔射线长度
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_翱翔射线长度);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_翱翔射线长度) = value;
		}
	}

	public unsafe float CurrRippleOffset
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrRippleOffset);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrRippleOffset) = value;
		}
	}

	public unsafe float CurrRippleIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrRippleIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrRippleIntensity) = value;
		}
	}

	public unsafe float RippleIntensity
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleIntensity);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleIntensity) = value;
		}
	}

	public unsafe float FlyMaxDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyMaxDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyMaxDistance) = value;
		}
	}

	public unsafe float FlyMinDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyMinDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FlyMinDistance) = value;
		}
	}

	public unsafe float RippleAttenuation
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleAttenuation);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleAttenuation) = value;
		}
	}

	public unsafe FVectorDouble AvailblePoint
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AvailblePoint));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_AvailblePoint), value);
		}
	}

	public unsafe FVectorDouble LastAvailblePoint
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVectorDouble>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastAvailblePoint));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastAvailblePoint), value);
		}
	}

	public unsafe float BulletMinConnectDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletMinConnectDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletMinConnectDistance) = value;
		}
	}

	public unsafe float BulletMaxConnectDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletMaxConnectDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletMaxConnectDistance) = value;
		}
	}

	public unsafe double Distance
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Distance) = value;
		}
	}

	public unsafe float BulletLastHitTime0
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletLastHitTime0);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletLastHitTime0) = value;
		}
	}

	public TArray<FVectorDouble> BulletPointList0
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BulletPointList0 ?? (_BulletPointList0 = new TArray<FVectorDouble>(((UnrealObject)this).NativePtr + __PropertyOffset_BulletPointList0, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVectorDouble>(BulletPointList0, value);
		}
	}

	public unsafe float BulletLastHitTime1
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletLastHitTime1);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletLastHitTime1) = value;
		}
	}

	public TArray<FVectorDouble> BulletPointList1
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BulletPointList1 ?? (_BulletPointList1 = new TArray<FVectorDouble>(((UnrealObject)this).NativePtr + __PropertyOffset_BulletPointList1, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVectorDouble>(BulletPointList1, value);
		}
	}

	public unsafe float BulletLastHitTime2
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletLastHitTime2);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BulletLastHitTime2) = value;
		}
	}

	public TArray<FVectorDouble> BulletPointList2
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _BulletPointList2 ?? (_BulletPointList2 = new TArray<FVectorDouble>(((UnrealObject)this).NativePtr + __PropertyOffset_BulletPointList2, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVectorDouble>(BulletPointList2, value);
		}
	}

	public unsafe int CatMullStep
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CatMullStep);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CatMullStep) = value;
		}
	}

	public unsafe float Alpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Alpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Alpha) = value;
		}
	}

	public unsafe float Tension
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tension);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tension) = value;
		}
	}

	public TArray<FVectorDouble> AvailblePointList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AvailblePointList ?? (_AvailblePointList = new TArray<FVectorDouble>(((UnrealObject)this).NativePtr + __PropertyOffset_AvailblePointList, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVectorDouble>(AvailblePointList, value);
		}
	}

	public unsafe UTextureRenderTarget2D? PointRT
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PointRT));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_PointRT), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? AddPointsMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AddPointsMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AddPointsMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? AddCapsuleMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AddCapsuleMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_AddCapsuleMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe TEnumAsByte<EDrawDebugTrace> Fly_Ray_Debug_Type
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EDrawDebugTrace>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fly_Ray_Debug_Type));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Fly_Ray_Debug_Type), value);
		}
	}

	public unsafe FVector2D CurrentRippleCenter
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentRippleCenter));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentRippleCenter), value);
		}
	}

	public unsafe bool UseOldRipple
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseOldRipple);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_UseOldRipple) = value;
		}
	}

	public unsafe float NewCaptureSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NewCaptureSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NewCaptureSize) = value;
		}
	}

	public unsafe UMaterialInstanceDynamic? NewRipplePrevMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NewRipplePrevMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_NewRipplePrevMaterial), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FLinearColor Weapon_0_Debug_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Weapon_0_Debug_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Weapon_0_Debug_Color), value);
		}
	}

	public unsafe FLinearColor Weapon_1_Debug_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Weapon_1_Debug_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Weapon_1_Debug_Color), value);
		}
	}

	public unsafe FLinearColor Weapon_2_Debug_Color
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FLinearColor>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Weapon_2_Debug_Color));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_Weapon_2_Debug_Color), value);
		}
	}

	public unsafe FVector2D RippleCenterOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleCenterOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RippleCenterOffset), value);
		}
	}

	public unsafe bool bEnableSwimRipple
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableSwimRipple);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableSwimRipple) = value;
		}
	}

	public unsafe float WaterDepth
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterDepth);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WaterDepth) = value;
		}
	}

	public unsafe float FallJumpDepthThreshold
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FallJumpDepthThreshold);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FallJumpDepthThreshold) = value;
		}
	}

	public unsafe bool bForceSwimRipple
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bForceSwimRipple);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bForceSwimRipple) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Scene/Assets/PCG/BP_Tools/RippleSwim/BP_RippleSwim.BP_RippleSwim_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_RippleSwim_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_RippleSwim_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void Ripple_Stamp()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Ripple_Stamp_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Ripple_Simulation()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Ripple_Simulation_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CheckAndSetPos(float DeltaSeconds, ref float LastRippleTime)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__CheckAndSetPos_FunctionParams* ptr = (__CheckAndSetPos_FunctionParams*)(((long)stackalloc byte[1359] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CheckAndSetPos_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		ptr->LastRippleTime = LastRippleTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CheckAndSetPos_NativeFunctionPtr, (void*)ptr);
		LastRippleTime = ptr->LastRippleTime;
	}

	[SkipLocalsInit]
	public unsafe virtual void SetCloseSwimRipple()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetCloseSwimRipple_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Set_Bullet_Data(BP_SceneBattleInteract_C? Config)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__Set_Bullet_Data_FunctionParams* ptr = (__Set_Bullet_Data_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Set_Bullet_Data_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Config = ((Config != null) ? ((UnrealObject)Config).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Set_Bullet_Data_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetNewRipple()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetNewRipple_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetOldRipple()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetOldRipple_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TexcoordToPosition(FVectorDouble RippleCenter, FVector2D RippleUV, float CaptureSize, ref FVector2D Position)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		__TexcoordToPosition_FunctionParams* ptr = (__TexcoordToPosition_FunctionParams*)(((long)stackalloc byte[151] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TexcoordToPosition_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->RippleCenter, RippleCenter);
		Unsafe.Write(&ptr->RippleUV, RippleUV);
		ptr->CaptureSize = CaptureSize;
		Unsafe.Write(&ptr->Position, Position);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TexcoordToPosition_NativeFunctionPtr, (void*)ptr);
		Position = ptr->Position;
	}

	[SkipLocalsInit]
	public unsafe virtual void Calc_Circle_Weapon_2(BP_SceneBattleInteract_C? BulletConfig, FVectorDouble AvailblePoint)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		__Calc_Circle_Weapon_2_FunctionParams* ptr = (__Calc_Circle_Weapon_2_FunctionParams*)(((long)stackalloc byte[159] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Calc_Circle_Weapon_2_NativeFunctionPtr), (void*)ptr, 1);
		ptr->BulletConfig = ((BulletConfig != null) ? ((UnrealObject)BulletConfig).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->AvailblePoint, AvailblePoint);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Calc_Circle_Weapon_2_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Calc_Capsule_Weapon_2(BP_SceneBattleInteract_C? BulletConfig, FVectorDouble AvailblePoint)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		__Calc_Capsule_Weapon_2_FunctionParams* ptr = (__Calc_Capsule_Weapon_2_FunctionParams*)(((long)stackalloc byte[247] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Calc_Capsule_Weapon_2_NativeFunctionPtr), (void*)ptr, 1);
		ptr->BulletConfig = ((BulletConfig != null) ? ((UnrealObject)BulletConfig).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->AvailblePoint, AvailblePoint);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Calc_Capsule_Weapon_2_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Compare_New_Point_Weapon_2(FVectorDouble V2, ref bool Vaild)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__Compare_New_Point_Weapon_2_FunctionParams* ptr = (__Compare_New_Point_Weapon_2_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Compare_New_Point_Weapon_2_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->V2, V2);
		ptr->Vaild = Vaild;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Compare_New_Point_Weapon_2_NativeFunctionPtr, (void*)ptr);
		Vaild = ptr->Vaild;
	}

	[SkipLocalsInit]
	public unsafe virtual void Calc_Catmull_Weapon_2(BP_SceneBattleInteract_C? BulletConfig, FVectorDouble AvailblePoint)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		__Calc_Catmull_Weapon_2_FunctionParams* ptr = (__Calc_Catmull_Weapon_2_FunctionParams*)(((long)stackalloc byte[495] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Calc_Catmull_Weapon_2_NativeFunctionPtr), (void*)ptr, 1);
		ptr->BulletConfig = ((BulletConfig != null) ? ((UnrealObject)BulletConfig).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->AvailblePoint, AvailblePoint);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Calc_Catmull_Weapon_2_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Compare_New_Point_Weapon_1(FVectorDouble V2, ref bool Vaild)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__Compare_New_Point_Weapon_1_FunctionParams* ptr = (__Compare_New_Point_Weapon_1_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Compare_New_Point_Weapon_1_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->V2, V2);
		ptr->Vaild = Vaild;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Compare_New_Point_Weapon_1_NativeFunctionPtr, (void*)ptr);
		Vaild = ptr->Vaild;
	}

	[SkipLocalsInit]
	public unsafe virtual void Calc_Catmull_Weapon_1(BP_SceneBattleInteract_C? BulletConfig, FVectorDouble AvailblePoint)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		__Calc_Catmull_Weapon_1_FunctionParams* ptr = (__Calc_Catmull_Weapon_1_FunctionParams*)(((long)stackalloc byte[495] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Calc_Catmull_Weapon_1_NativeFunctionPtr), (void*)ptr, 1);
		ptr->BulletConfig = ((BulletConfig != null) ? ((UnrealObject)BulletConfig).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->AvailblePoint, AvailblePoint);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Calc_Catmull_Weapon_1_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Compare_New_Point_Weapon_0(FVectorDouble V2, ref bool Vaild)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__Compare_New_Point_Weapon_0_FunctionParams* ptr = (__Compare_New_Point_Weapon_0_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Compare_New_Point_Weapon_0_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->V2, V2);
		ptr->Vaild = Vaild;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Compare_New_Point_Weapon_0_NativeFunctionPtr, (void*)ptr);
		Vaild = ptr->Vaild;
	}

	[SkipLocalsInit]
	public unsafe virtual void Calc_Catmull_Weapon_0(BP_SceneBattleInteract_C? BulletConfig, FVectorDouble AvailblePoint)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		__Calc_Catmull_Weapon_0_FunctionParams* ptr = (__Calc_Catmull_Weapon_0_FunctionParams*)(((long)stackalloc byte[495] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Calc_Catmull_Weapon_0_NativeFunctionPtr), (void*)ptr, 1);
		ptr->BulletConfig = ((BulletConfig != null) ? ((UnrealObject)BulletConfig).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->AvailblePoint, AvailblePoint);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Calc_Catmull_Weapon_0_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void CalcTexCoord2D(FVectorDouble RippleCenter, FVector2D RipplePointLocation, float CaptureSize, ref FVector2D TexCoord)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		__CalcTexCoord2D_FunctionParams* ptr = (__CalcTexCoord2D_FunctionParams*)(((long)stackalloc byte[151] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CalcTexCoord2D_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->RippleCenter, RippleCenter);
		Unsafe.Write(&ptr->RipplePointLocation, RipplePointLocation);
		ptr->CaptureSize = CaptureSize;
		Unsafe.Write(&ptr->TexCoord, TexCoord);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CalcTexCoord2D_NativeFunctionPtr, (void*)ptr);
		TexCoord = ptr->TexCoord;
	}

	[SkipLocalsInit]
	public unsafe virtual void GetPointsV3(ref TArray<FVectorDouble>? PointList, ref bool Vaild, ref FVector2D P_0, ref FVector2D P_1, ref FVector2D P_2, ref FVector2D P_3)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		__GetPointsV3_FunctionParams* ptr = (__GetPointsV3_FunctionParams*)(((long)stackalloc byte[343] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetPointsV3_NativeFunctionPtr), (void*)ptr, 1);
		TArray<FVectorDouble>? obj = PointList;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FVectorDouble>(obj, (nint)(&ptr->PointList));
		}
		ptr->Vaild = Vaild;
		Unsafe.Write(&ptr->P_0, P_0);
		Unsafe.Write(&ptr->P_1, P_1);
		Unsafe.Write(&ptr->P_2, P_2);
		Unsafe.Write(&ptr->P_3, P_3);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetPointsV3_NativeFunctionPtr, (void*)ptr);
		TArray<FVectorDouble>? obj2 = PointList;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->PointList));
		}
		Vaild = ptr->Vaild;
		P_0 = ptr->P_0;
		P_1 = ptr->P_1;
		P_2 = ptr->P_2;
		P_3 = ptr->P_3;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetPointsV3_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetPoints(ref TArray<FVector2D>? PointList, ref bool Vaild, ref FVector2D P_0, ref FVector2D P_1, ref FVector2D P_2, ref FVector2D P_3)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		__GetPoints_FunctionParams* ptr = (__GetPoints_FunctionParams*)(((long)stackalloc byte[167] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetPoints_NativeFunctionPtr), (void*)ptr, 1);
		TArray<FVector2D>? obj = PointList;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FVector2D>(obj, (nint)(&ptr->PointList));
		}
		ptr->Vaild = Vaild;
		Unsafe.Write(&ptr->P_0, P_0);
		Unsafe.Write(&ptr->P_1, P_1);
		Unsafe.Write(&ptr->P_2, P_2);
		Unsafe.Write(&ptr->P_3, P_3);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetPoints_NativeFunctionPtr, (void*)ptr);
		TArray<FVector2D>? obj2 = PointList;
		if (obj2 != null)
		{
			((UnrealProxyObject)obj2).MoveAssign((nint)(&ptr->PointList));
		}
		Vaild = ptr->Vaild;
		P_0 = ptr->P_0;
		P_1 = ptr->P_1;
		P_2 = ptr->P_2;
		P_3 = ptr->P_3;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetPoints_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void CatmullRom(ref TArray<FVector2D>? PointList, int StepCount, ref bool Vaild, ref TArray<FVector2D>? CurveList)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		__CatmullRom_FunctionParams* ptr = (__CatmullRom_FunctionParams*)(((long)stackalloc byte[223] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CatmullRom_NativeFunctionPtr), (void*)ptr, 1);
		TArray<FVector2D>? obj = PointList;
		if (obj != null)
		{
			TArrayExtensions.MoveTo<FVector2D>(obj, (nint)(&ptr->PointList));
		}
		ptr->StepCount = StepCount;
		ptr->Vaild = Vaild;
		TArray<FVector2D>? obj2 = CurveList;
		if (obj2 != null)
		{
			TArrayExtensions.MoveTo<FVector2D>(obj2, (nint)(&ptr->CurveList));
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CatmullRom_NativeFunctionPtr, (void*)ptr);
		TArray<FVector2D>? obj3 = PointList;
		if (obj3 != null)
		{
			((UnrealProxyObject)obj3).MoveAssign((nint)(&ptr->PointList));
		}
		Vaild = ptr->Vaild;
		TArray<FVector2D>? obj4 = CurveList;
		if (obj4 != null)
		{
			((UnrealProxyObject)obj4).MoveAssign((nint)(&ptr->CurveList));
		}
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(__CatmullRom_NativeFunctionPtr), (void*)ptr, 1);
	}

	[SkipLocalsInit]
	public unsafe virtual void CalcDistance2D(FVectorDouble V1, FVectorDouble V2, ref double Distance)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		__CalcDistance2D_FunctionParams* ptr = (__CalcDistance2D_FunctionParams*)(((long)stackalloc byte[167] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CalcDistance2D_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->V1, V1);
		Unsafe.Write(&ptr->V2, V2);
		ptr->Distance = Distance;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CalcDistance2D_NativeFunctionPtr, (void*)ptr);
		Distance = ptr->Distance;
	}

	[SkipLocalsInit]
	public unsafe virtual void Choose_Available_Point(FVectorDouble CollisionPoint, FVectorDouble WeaponPoint, BP_SceneBattleInteract_C? ConfigDA, ref FVectorDouble AvailblePoint)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		__Choose_Available_Point_FunctionParams* ptr = (__Choose_Available_Point_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Choose_Available_Point_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->CollisionPoint, CollisionPoint);
		Unsafe.Write(&ptr->WeaponPoint, WeaponPoint);
		ptr->ConfigDA = ((ConfigDA != null) ? ((UnrealObject)ConfigDA).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->AvailblePoint, AvailblePoint);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Choose_Available_Point_NativeFunctionPtr, (void*)ptr);
		AvailblePoint = ptr->AvailblePoint;
	}

	[SkipLocalsInit]
	public unsafe virtual void CalcTexCoord(FVectorDouble RippleCenter, FVectorDouble RipplePointLocation, float CaptureSize, ref FVector TexCoord)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		__CalcTexCoord_FunctionParams* ptr = (__CalcTexCoord_FunctionParams*)(((long)stackalloc byte[191] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CalcTexCoord_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->RippleCenter, RippleCenter);
		Unsafe.Write(&ptr->RipplePointLocation, RipplePointLocation);
		ptr->CaptureSize = CaptureSize;
		Unsafe.Write(&ptr->TexCoord, TexCoord);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CalcTexCoord_NativeFunctionPtr, (void*)ptr);
		TexCoord = ptr->TexCoord;
	}

	[SkipLocalsInit]
	public unsafe virtual void Clear_RT()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Clear_RT_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void AboveWater(FVector Location, ref bool bAboveWater)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__AboveWater_FunctionParams* ptr = (__AboveWater_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__AboveWater_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Location, Location);
		ptr->bAboveWater = bAboveWater;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AboveWater_NativeFunctionPtr, (void*)ptr);
		bAboveWater = ptr->bAboveWater;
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
	public unsafe virtual void Refresh()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Refresh_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void BeforeCookForMobile()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BeforeCookForMobile_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe override void BeforeCookForMobile_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BeforeCookForMobile_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnBulletHitWater(FVectorDouble ImpactPoint, BP_SceneBattleInteract_C? Config, FVectorDouble OriginPoint, int Id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		__OnBulletHitWater_FunctionParams* ptr = (__OnBulletHitWater_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnBulletHitWater_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->ImpactPoint, ImpactPoint);
		ptr->Config = ((Config != null) ? ((UnrealObject)Config).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->OriginPoint, OriginPoint);
		ptr->Id = Id;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnBulletHitWater_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void BulletHitPos(FVectorDouble ImpactPoint, BP_SceneBattleInteract_C? Config, FVectorDouble OriginPoint, int Id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		__BulletHitPos_FunctionParams* ptr = (__BulletHitPos_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BulletHitPos_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->ImpactPoint, ImpactPoint);
		ptr->Config = ((Config != null) ? ((UnrealObject)Config).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->OriginPoint, OriginPoint);
		ptr->Id = Id;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BulletHitPos_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnBulletHitPos(FVectorDouble ImpactPoint, BP_SceneBattleInteract_C? Config, FVectorDouble OriginPoint, int Id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		__OnBulletHitPos_FunctionParams* ptr = (__OnBulletHitPos_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnBulletHitPos_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->ImpactPoint, ImpactPoint);
		ptr->Config = ((Config != null) ? ((UnrealObject)Config).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->OriginPoint, OriginPoint);
		ptr->Id = Id;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnBulletHitPos_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void TestHitEvent(FVectorDouble ImpactPoint, BP_SceneBattleInteract_C? Config, FVectorDouble OriginPoint, int Id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		__TestHitEvent_FunctionParams* ptr = (__TestHitEvent_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TestHitEvent_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->ImpactPoint, ImpactPoint);
		ptr->Config = ((Config != null) ? ((UnrealObject)Config).NativePtr : IntPtr.Zero);
		Unsafe.Write(&ptr->OriginPoint, OriginPoint);
		ptr->Id = Id;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TestHitEvent_NativeFunctionPtr, (void*)ptr);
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

	protected BP_RippleSwim_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
