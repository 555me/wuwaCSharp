using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.Data.Camera;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

[UClass(/*Could not decode attribute arguments.*/)]
[UnrealObjectPath("/Game/Aki/TypeScript/Game/Module/Photograph/TsPhotographer.TsPhotographer_C")]
public class TsPhotographer : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __SetPlayerSourceLocation_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble location;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SetCameraInitializeTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransformDouble transform;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __GetCameraInitializeTransform_FunctionParams
	{
		[FieldOffset(0)]
		public FTransformDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetCameraInitializeFov_FunctionParams
	{
		[FieldOffset(0)]
		public float fov;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetCameraInitializeFov_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __SetCameraArmTargetOffset_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble cameraLocation;

		[FieldOffset(24)]
		public bool isInit;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __MoveUp_FunctionParams
	{
		[FieldOffset(0)]
		public float addValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __MoveRight_FunctionParams
	{
		[FieldOffset(0)]
		public float addValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __MoveForward_FunctionParams
	{
		[FieldOffset(0)]
		public float addValue;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetFov_FunctionParams
	{
		[FieldOffset(0)]
		public float fov;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetFov_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SetCameraLUT_FunctionParams
	{
		[FieldOffset(0)]
		public FString texturePath;
	}

	private const string CONFIG_PATH = "/Game/Aki/Data/Camera/DA_PhotographCameraConfig.DA_PhotographCameraConfig";

	private const string MOBILE_CONFIG_PATH = "/Game/Aki/Data/Camera/DA_PhotographCameraConfig_Mobile.DA_PhotographCameraConfig_Mobile";

	private const float MIN_DITHER = 0.01f;

	private const int HIDE_DISTANCE_OFFSET = 50;

	private ACineCameraActor? CameraActor;

	private Nullable RelativeVectorCache;

	private Nullable PlayerSourceLocation;

	private Nullable CameraInitializeTransform;

	private Nullable DefaultRotation;

	private float InitialCapsuleRoll;

	private float SourceMaxPitch;

	private float SourceMinPitch;

	private TsBaseCharacter? Character;

	private float StartDitherValue;

	private float NpcStartDitherValue;

	private float StartHidePitch;

	private float CompleteHidePitch;

	private bool IsLoadingConfigCompleted;

	private double CurrentDither;

	private Vector? PlayerLocation;

	private Vector? CameraLocation;

	private float StartHideDistance;

	private float CompleteHideDistance;

	private float StartHideSizeInFrame;

	private float CompleteHideSizeInFrame;

	private float NpcStartHideDistance;

	private float NpcCompleteHideDistance;

	private float PitchInput;

	private float YawInput;

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Rotator TmpRotator2 = Rotator.Create();

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpQuat3 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public readonly Quat GravityQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public readonly Quat InverseGravityQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private UTraceSphereElement? CameraNpcSphereTrace;

	private Dictionary<TsBaseCharacter, double> DitheredNpcDistanceMap = new Dictionary<TsBaseCharacter, double>();

	private float CurrentCameraDitherFov;

	private double CameraCollisionRadius;

	private readonly Vector CameraCollisionLocation = Vector.Create();

	private HashSet<TsBaseCharacter> DitheredNpcSet = new HashSet<TsBaseCharacter>();

	private Dictionary<TsBaseCharacter, double> TeamMemberDitherMap = new Dictionary<TsBaseCharacter, double>();

	public const string __ObjectPath = "/Game/Aki/TypeScript/Game/Module/Photograph/TsPhotographer.TsPhotographer_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static int __PropertyOffset_DefaultSceneRoot;

	private static int __PropertyOffset_CapsuleCollision;

	private static int __PropertyOffset_CameraArm;

	private static int __PropertyOffset_CameraInitializeFov;

	private static int __PropertyOffset_CameraArmInitializeSocketOffset;

	private static int __PropertyOffset_CameraUpAndDownMaxDistance;

	private static int __PropertyOffset_CameraLeftAndRightMaxDistance;

	private static int __PropertyOffset_CameraForwardAndBackMaxDistance;

	private static int __PropertyOffset_CameraUpAndDownSpeed;

	private static int __PropertyOffset_CameraLeftAndRightSpeed;

	private static int __PropertyOffset_CameraForwardAndBackSpeed;

	private static int __PropertyOffset_MinFov;

	private static int __PropertyOffset_MaxFov;

	private static int __PropertyOffset_CurCameraUpAndDownDistance;

	private static int __PropertyOffset_CurCameraLeftAndRightDistance;

	private static int __PropertyOffset_CurCameraForwardAndBackDistance;

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe UCapsuleComponent? CapsuleCollision
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCapsuleComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapsuleCollision));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CapsuleCollision), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe USpringArmComponent? CameraArm
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USpringArmComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraArm));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraArm), (IUnrealUObject)(object)value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CameraInitializeFov
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraInitializeFov);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraInitializeFov) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe FVector CameraArmInitializeSocketOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraArmInitializeSocketOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraArmInitializeSocketOffset), value);
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CameraUpAndDownMaxDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraUpAndDownMaxDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraUpAndDownMaxDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CameraLeftAndRightMaxDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraLeftAndRightMaxDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraLeftAndRightMaxDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CameraForwardAndBackMaxDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraForwardAndBackMaxDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraForwardAndBackMaxDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CameraUpAndDownSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraUpAndDownSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraUpAndDownSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CameraLeftAndRightSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraLeftAndRightSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraLeftAndRightSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CameraForwardAndBackSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraForwardAndBackSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CameraForwardAndBackSpeed) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MinFov
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinFov);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MinFov) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float MaxFov
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxFov);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxFov) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CurCameraUpAndDownDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurCameraUpAndDownDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurCameraUpAndDownDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CurCameraLeftAndRightDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurCameraLeftAndRightDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurCameraLeftAndRightDistance) = value;
		}
	}

	[UProperty(/*Could not decode attribute arguments.*/)]
	public unsafe float CurCameraForwardAndBackDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurCameraForwardAndBackDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurCameraForwardAndBackDistance) = value;
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot => BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void Initialize()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("Initialize"), StaticClass(), ref num, ref num2))
		{
			Initialize_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void Initialize_Implementation()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		RelativeVectorCache = new FVector();
		DefaultRotation = new FRotator(0f, 0f, 0f);
		InitialCapsuleRoll = ((USceneComponent)CapsuleCollision).K2_GetComponentRotation().Roll;
		CameraLocation = Vector.Create();
		PlayerLocation = Vector.Create();
		SourceMaxPitch = ConfigCommonParamById.GetIntConfig("CameraSourceMaxPitch").Value;
		SourceMinPitch = ConfigCommonParamById.GetIntConfig("CameraSourceMinPitch").Value;
		CameraUpAndDownSpeed = 1f;
		CameraLeftAndRightSpeed = 1f;
		MaxFov = 90f;
		MinFov = 30f;
		CameraUpAndDownSpeed = 1f;
		CameraLeftAndRightSpeed = 1f;
		CameraForwardAndBackSpeed = ConfigCommonParamById.GetIntConfig("CameraForwardAndBackSpeed").Value;
		CameraInitializeFov = -1f;
		bool isFightPhotoCamera = PhotographController.Instance.CheckIfInFightPhotographCamera();
		CameraUpAndDownMaxDistance = (isFightPhotoCamera ? ConfigCommonParamById.GetIntConfig("FightCameraUpAndDownDistance").Value : ConfigCommonParamById.GetIntConfig("CameraUpAndDownDistance").Value);
		CameraLeftAndRightMaxDistance = (isFightPhotoCamera ? ConfigCommonParamById.GetIntConfig("FightCameraLeftAndRightDistance").Value : ConfigCommonParamById.GetIntConfig("CameraLeftAndRightDistance").Value);
		CameraForwardAndBackMaxDistance = ConfigCommonParamById.GetIntConfig("CameraForwardAndDownDistance") ?? 50;
		if (isFightPhotoCamera)
		{
			MinFov = ConfigCommonParamById.GetIntConfig("FightCameraMinFov").Value;
			MaxFov = ConfigCommonParamById.GetIntConfig("FightCameraMaxFov").Value;
			CameraUpAndDownSpeed = ConfigCommonParamById.GetIntConfig("FightCameraUpAndDownSpeed").Value;
			CameraLeftAndRightSpeed = ConfigCommonParamById.GetIntConfig("FightCameraLeftAndRightSpeed").Value;
		}
		else
		{
			MinFov = ConfigCommonParamById.GetIntConfig("CameraMinFov").Value;
			MaxFov = ConfigCommonParamById.GetIntConfig("CameraMaxFov").Value;
			CameraUpAndDownSpeed = ConfigCommonParamById.GetIntConfig("CameraUpAndDownSpeed").Value;
			CameraLeftAndRightSpeed = ConfigCommonParamById.GetIntConfig("CameraLeftAndRightSpeed").Value;
		}
		CurCameraUpAndDownDistance = 0f;
		CurCameraLeftAndRightDistance = 0f;
		CurCameraForwardAndBackDistance = 0f;
		CurrentDither = 0.0;
		Character = Global.BaseCharacter;
		Vector? playerLocation = PlayerLocation;
		FVectorDouble val = ((AActor)Character).D_K2_GetActorLocation();
		playerLocation.FromUeVector(ref val);
		GravityUtils.Instance.GetBaseQuatInGravityForActor(Character.CharacterActorComponent, GravityQuat);
		GravityQuat.Inverse(InverseGravityQuat);
		CurrentCameraDitherFov = 0f;
		CameraCollisionRadius = 0.0;
		DitheredNpcSet = new HashSet<TsBaseCharacter>();
		DitheredNpcDistanceMap = new Dictionary<TsBaseCharacter, double>();
		TeamMemberDitherMap = new Dictionary<TsBaseCharacter, double>();
		InitCameraNpcSphereTrace();
		IsLoadingConfigCompleted = false;
		string text = (Info.Instance.IsMobilePlatform() ? "/Game/Aki/Data/Camera/DA_PhotographCameraConfig_Mobile.DA_PhotographCameraConfig_Mobile" : "/Game/Aki/Data/Camera/DA_PhotographCameraConfig.DA_PhotographCameraConfig");
		ResourceSystem.Instance.LoadAsync<BP_PhotographCameraConfig_C>(text, (Action<BP_PhotographCameraConfig_C, string>)((BP_PhotographCameraConfig_C? cameraConfig, string _) =>
		{
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_00af: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_0160: Unknown result type (might be due to invalid IL or missing references)
			//IL_018e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0180: Unknown result type (might be due to invalid IL or missing references)
			TMap<TEnumAsByte<EPhotographCamera>, float> 基础 = cameraConfig.基础;
			StartHidePitch = (isFightPhotoCamera ? 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.战斗拍照角色开始虚化仰视角)) : 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.角色开始虚化仰视角)));
			float val2 = (isFightPhotoCamera ? 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.战斗拍照角色开始虚化距离)) : 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.角色开始虚化距离)));
			float val3 = (isFightPhotoCamera ? 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.战斗拍照角色最大虚化距离)) : 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.角色最大虚化距离)));
			StartHideDistance = Math.Max(val2, val3) + 50f;
			CompleteHideDistance = Math.Min(val2, val3) + 50f;
			float val4 = 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.拍照界面npc开始虚化距离));
			float val5 = 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.拍照界面npc最大虚化距离));
			NpcStartHideDistance = Math.Max(val4, val5) + 50f;
			NpcCompleteHideDistance = Math.Min(val4, val5) + 50f;
			NpcStartDitherValue = 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.拍照界面npc虚化不透明度));
			CompleteHidePitch = (isFightPhotoCamera ? 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.战斗拍照角色最大虚化仰视角)) : 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.角色最大虚化仰视角)));
			StartHideSizeInFrame = 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.角色开始虚化屏幕占比));
			CompleteHideSizeInFrame = 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.角色最大虚化屏幕占比));
			StartDitherValue = (isFightPhotoCamera ? 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.战斗拍照角色虚化不透明度)) : 基础.Get(TEnumAsByte<EPhotographCamera>.op_Implicit(EPhotographCamera.角色虚化不透明度)));
			IsLoadingConfigCompleted = true;
		}), 100, "Ui.PhotographUi");
		RefreshDitherEffect();
	}

	private void InitCameraNpcSphereTrace()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		CameraNpcSphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)CameraNpcSphereTrace).bIsSingle = false;
		((UTraceBaseElement)CameraNpcSphereTrace).bTraceComplex = false;
		((UTraceBaseElement)CameraNpcSphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)CameraNpcSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.Pawn);
		((UTraceBaseElement)CameraNpcSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnMonster);
		((UTraceBaseElement)CameraNpcSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnPlayer);
		((UTraceBaseElement)CameraNpcSphereTrace).ActorsToIgnore.Add((AActor)(object)Character);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveDestroyed()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveDestroyed"), StaticClass(), ref num, ref num2))
		{
			ReceiveDestroyed_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected virtual void ReceiveDestroyed_Implementation()
	{
		Character = null;
		IsLoadingConfigCompleted = false;
		if (CameraNpcSphereTrace != null)
		{
			((UTraceBaseElement)CameraNpcSphereTrace).Dispose();
			CameraNpcSphereTrace = null;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe override void ReceiveTick(float deltaSeconds)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ReceiveTick"), StaticClass(), ref num, ref num2))
		{
			ReceiveTick_Implementation(deltaSeconds);
			return;
		}
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		((__ReceiveTick_FunctionParams)ptr).DeltaSeconds = deltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected virtual void ReceiveTick_Implementation(float deltaSeconds)
	{
		RefreshPlayerLocation();
		if (PhotographController.Instance.CheckIfInFightPhotographCamera())
		{
			RefreshTeamDither();
			UpdateNpcDither();
			RefreshCameraPosition();
		}
		else
		{
			RefreshDitherEffect();
		}
		RefreshCameraArm();
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void RefreshPlayerLocation()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("RefreshPlayerLocation"), StaticClass(), ref num, ref num2))
		{
			RefreshPlayerLocation_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void RefreshPlayerLocation_Implementation()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		if (PlayerLocation != null)
		{
			FVectorDouble val = PlayerLocation.ToUeVector(false);
			FVectorDouble val2 = ((AActor)Character).D_K2_GetActorLocation();
			if (val.Equals(ref val2, 0.009999999776482582))
			{
				Vector? playerLocation = PlayerLocation;
				val2 = ((AActor)Character).D_K2_GetActorLocation();
				playerLocation.FromUeVector(ref val2);
			}
		}
	}

	private void RefreshDitherEffect()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (IsLoadingConfigCompleted && CameraActor != null && CameraArm != null)
		{
			FVectorDouble val = ((AActor)CameraActor).D_K2_GetActorLocation();
			FVector val2 = FVectorDouble.op_Implicit(ref val);
			CameraLocation.FromUeVector(ref val2);
			double distance = Vector.Dist(PlayerLocation, CameraLocation);
			double characterDither = GetCharacterDither(Character, distance, GetArmPitch());
			if (CurrentDither != characterDither)
			{
				CurrentDither = characterDither;
				Character.SetDitherEffect((float)characterDither, ECharacterDitherType.Fight);
			}
		}
	}

	private void RefreshTeamDither()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		if (!IsLoadingConfigCompleted || CameraActor == null || CameraArm == null)
		{
			return;
		}
		Vector? cameraLocation = CameraLocation;
		FVectorDouble val = ((AActor)CameraActor).D_K2_GetActorLocation();
		cameraLocation.FromUeVector(ref val);
		float armPitch = GetArmPitch();
		foreach (EntityHandle teamEntity in SceneTeamModel.Instance.GetTeamEntities(onlyMyRole: true))
		{
			WorldEntity? entity = teamEntity.Entity;
			TsBaseCharacter tsBaseCharacter = ((entity == null) ? null : ((Entity)entity).GetComponent<CharacterActorComponent>()?.Actor);
			if (tsBaseCharacter != null && ((UnrealObject)tsBaseCharacter).IsValid())
			{
				Vector tmpVector = TmpVector;
				val = ((AActor)tsBaseCharacter).D_K2_GetActorLocation();
				tmpVector.FromUeVector(ref val);
				double distance = Vector.Dist(TmpVector, CameraLocation);
				double characterDither = GetCharacterDither(tsBaseCharacter, distance, armPitch);
				if (!TeamMemberDitherMap.TryGetValue(tsBaseCharacter, out var value) || value != characterDither)
				{
					TeamMemberDitherMap[tsBaseCharacter] = characterDither;
					tsBaseCharacter.SetDitherEffect((float)characterDither, ECharacterDitherType.Fight);
				}
			}
		}
	}

	private void RefreshCameraArm()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Expected Obj, but got Unknown
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		if (PitchInput != 0f || YawInput != 0f)
		{
			Rotator tmpRotator = TmpRotator;
			FRotator val = ((USceneComponent)CapsuleCollision).K2_GetComponentRotation();
			tmpRotator.DeepCopy(ref val);
			TmpRotator.Quaternion(TmpQuat);
			Quat.ConstructorByAxisAngle(GravityUtils.Instance.GetGravityUpForActor(Global.BaseCharacter?.CharacterActorComponent), YawInput * ((float)Math.PI / 180f), TmpQuat2);
			TmpQuat2.Multiply(TmpQuat, TmpQuat3);
			TmpQuat.DeepCopy(TmpQuat3);
			float armPitch = GetArmPitch();
			float num = MathUtils.Instance.Clamp(PitchInput + armPitch, SourceMinPitch, SourceMaxPitch) - armPitch;
			if ((double)Math.Abs(num) > 1E-08)
			{
				TmpRotator2.Set(num, 0f, 0f);
				TmpRotator2.Quaternion(TmpQuat2);
				TmpQuat.Multiply(TmpQuat2, TmpQuat3);
				TmpQuat.DeepCopy(TmpQuat3);
			}
			TmpQuat.Rotator(TmpRotator);
			FHitResult val2 = new FHitResult();
			((USceneComponent)CapsuleCollision).K2_SetRelativeRotation(TmpRotator.ToUeRotator(), false, ref val2, false);
			PitchInput = 0f;
			YawInput = 0f;
		}
	}

	private void RefreshCameraPosition()
	{
		float rightValue = PhotographModel.Instance.RightValue;
		float upValue = PhotographModel.Instance.UpValue;
		float forwardValue = PhotographModel.Instance.ForwardValue;
		if (rightValue != 0f || upValue != 0f || forwardValue != 0f)
		{
			MoveRight(rightValue);
			MoveUp(upValue);
			MoveForward(forwardValue);
		}
	}

	private float GetArmPitch()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Vector gravityUpForActor = GravityUtils.Instance.GetGravityUpForActor(Global.BaseCharacter?.CharacterActorComponent);
		Vector tmpVector = TmpVector;
		FVector forwardVector = ((USceneComponent)CapsuleCollision).GetForwardVector();
		FVectorDouble val = FVectorDouble.op_Implicit(ref forwardVector);
		tmpVector.DeepCopy(ref val);
		return (float)(Math.Asin(TmpVector.DotProduct(gravityUpForActor)) * 57.295780181884766);
	}

	private double GetCharacterDither(TsBaseCharacter character, double distance, float cameraPitch)
	{
		List<double> list = new List<double> { 1.0 };
		if ((PhotographController.Instance.CheckIfInFightPhotographCamera() || PhotographController.Instance.CheckIfInNormalCamera()) && character?.CharacterActorComponent != null)
		{
			float num = (float)Math.Atan((double)character.CharacterActorComponent.HalfHeight / distance) * 57.29578f * 2f / GetFov();
			if (num > StartHideSizeInFrame)
			{
				list.Add(MathUtils.Instance.RangeClamp(num, StartHideSizeInFrame, CompleteHideSizeInFrame, StartDitherValue, 0.01f));
			}
		}
		if (distance < (double)StartHideDistance)
		{
			list.Add(MathUtils.Instance.RangeClamp(distance, (double)StartHideDistance, (double)CompleteHideDistance, (double)StartDitherValue, 0.009999999776482582));
		}
		float num2 = MathUtils.Instance.WrapAngle(cameraPitch);
		if (num2 > StartHidePitch)
		{
			list.Add(MathUtils.Instance.RangeClamp(num2, StartHidePitch, CompleteHidePitch, StartDitherValue, 0.01f));
		}
		double num3 = list[0];
		for (int i = 1; i < list.Count; i++)
		{
			if (list[i] < num3)
			{
				num3 = list[i];
			}
		}
		return num3;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetPlayerSourceLocation(FVectorDouble location)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetPlayerSourceLocation"), StaticClass(), ref num, ref num2))
		{
			SetPlayerSourceLocation_Implementation(location);
			return;
		}
		__SetPlayerSourceLocation_FunctionParams* ptr = (__SetPlayerSourceLocation_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&ptr->location, location);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetPlayerSourceLocation_Implementation(FVectorDouble location)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		PlayerSourceLocation = location;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetCameraInitializeTransform(FTransformDouble transform)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetCameraInitializeTransform"), StaticClass(), ref num, ref num2))
		{
			SetCameraInitializeTransform_Implementation(transform);
			return;
		}
		__SetCameraInitializeTransform_FunctionParams* ptr = (__SetCameraInitializeTransform_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&ptr->transform, transform);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetCameraInitializeTransform_Implementation(FTransformDouble transform)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		CameraInitializeTransform = transform;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual FTransformDouble GetCameraInitializeTransform()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetCameraInitializeTransform"), StaticClass(), ref num, ref num2))
		{
			return GetCameraInitializeTransform_Implementation();
		}
		__GetCameraInitializeTransform_FunctionParams* ptr = (__GetCameraInitializeTransform_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		FTransformDouble _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected FTransformDouble GetCameraInitializeTransform_Implementation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return CameraInitializeTransform.Value;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetCameraInitializeFov(float fov)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetCameraInitializeFov"), StaticClass(), ref num, ref num2))
		{
			SetCameraInitializeFov_Implementation(fov);
			return;
		}
		__SetCameraInitializeFov_FunctionParams* ptr = (__SetCameraInitializeFov_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->fov = fov;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetCameraInitializeFov_Implementation(float fov)
	{
		CameraInitializeFov = fov;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual float GetCameraInitializeFov()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetCameraInitializeFov"), StaticClass(), ref num, ref num2))
		{
			return GetCameraInitializeFov_Implementation();
		}
		__GetCameraInitializeFov_FunctionParams* ptr = (__GetCameraInitializeFov_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		float _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected float GetCameraInitializeFov_Implementation()
	{
		if (CameraInitializeFov != -1f)
		{
			return CameraInitializeFov;
		}
		return 60f;
	}

	public void ActivateCamera(ACineCameraActor cameraActor)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		((AActor)cameraActor).K2_AttachToComponent((USceneComponent)(object)CameraArm, FNameUtil.NONE, (EAttachmentRule)2, (EAttachmentRule)2, (EAttachmentRule)2, false, true);
		CameraActor = cameraActor;
		if (!PhotographController.Instance.CheckIfInFightPhotographCamera())
		{
			SetFov(60f);
		}
	}

	public void DeactivateCamera()
	{
		ACineCameraActor? cameraActor = CameraActor;
		if (cameraActor != null && ((UnrealObject)cameraActor).IsValid())
		{
			((AActor)CameraActor).K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
		}
		CameraActor = null;
	}

	public void SetCameraTransform(FTransform transform)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		FVector translation = transform.GetTranslation();
		FVectorDouble val = ((AActor)CameraActor).D_K2_GetActorLocation();
		FVector val2 = FVectorDouble.op_Implicit(ref val);
		RelativeVectorCache = new FVector(translation.X - val2.X, translation.Y - val2.Y, translation.Z - val2.Z);
		FHitResult val3 = null;
		((AActor)this).K2_AddActorWorldOffset(RelativeVectorCache.Value, false, ref val3, false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetCameraArmTargetOffset(FVectorDouble cameraLocation, bool isInit = false)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetCameraArmTargetOffset"), StaticClass(), ref num, ref num2))
		{
			SetCameraArmTargetOffset_Implementation(cameraLocation, isInit);
			return;
		}
		__SetCameraArmTargetOffset_FunctionParams* ptr = (__SetCameraArmTargetOffset_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		Unsafe.Write(&ptr->cameraLocation, cameraLocation);
		ptr->isInit = isInit;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetCameraArmTargetOffset_Implementation(FVectorDouble cameraLocation, bool isInit = false)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		FRotator val = ((USceneComponent)CameraArm).K2_GetComponentRotation();
		FVectorDouble val2 = ((AActor)this).D_K2_GetActorLocation();
		FVectorDouble val3 = new FVectorDouble((double)(0f - CameraArm.TargetArmLength), 0.0, 0.0);
		FVectorDouble val4 = val.RotateVectorDouble(ref val3);
		FVectorDouble val5 = (ref val2) + (ref val4);
		FVectorDouble val6 = (ref cameraLocation) - (ref val5);
		FQuat val7 = val.Quaternion();
		FQuat val8 = new FQuat(0f - val7.X, 0f - val7.Y, 0f - val7.Z, val7.W);
		val3 = val8.RotateVectorDouble(ref val6);
		FVector val9 = val3.ToVector();
		CameraArm.SocketOffset = val9;
		if (isInit)
		{
			CameraArmInitializeSocketOffset = val9;
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MoveUp(float addValue)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MoveUp"), StaticClass(), ref num, ref num2))
		{
			MoveUp_Implementation(addValue);
			return;
		}
		__MoveUp_FunctionParams* ptr = (__MoveUp_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->addValue = addValue;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MoveUp_Implementation(float addValue)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		float num = addValue * CameraUpAndDownSpeed;
		if (Math.Abs(CurCameraUpAndDownDistance + num) < CameraUpAndDownMaxDistance)
		{
			Vector vectorInGravity = GravityUtils.Instance.GetVectorInGravity(Vector.UpVectorProxy, GravityQuat, TmpVector);
			CurCameraUpAndDownDistance += num;
			Vector vector = vectorInGravity.Multiply((double)num, TmpVector);
			GravityUtils.Instance.GetVectorInNormal(vector, InverseGravityQuat, TmpVector2);
			USpringArmComponent? cameraArm = CameraArm;
			FVector socketOffset = CameraArm.SocketOffset;
			FVector val = TmpVector2.ToUeVectorOld();
			cameraArm.SocketOffset = (ref socketOffset) + (ref val);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MoveRight(float addValue)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MoveRight"), StaticClass(), ref num, ref num2))
		{
			MoveRight_Implementation(addValue);
			return;
		}
		__MoveRight_FunctionParams* ptr = (__MoveRight_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->addValue = addValue;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MoveRight_Implementation(float addValue)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		float num = addValue * CameraLeftAndRightSpeed;
		if (Math.Abs(CurCameraLeftAndRightDistance + num) < CameraLeftAndRightMaxDistance)
		{
			Vector vectorInGravity = GravityUtils.Instance.GetVectorInGravity(Vector.RightVectorProxy, GravityQuat, TmpVector);
			CurCameraLeftAndRightDistance += num;
			Vector vector = vectorInGravity.Multiply((double)num, TmpVector);
			GravityUtils.Instance.GetVectorInNormal(vector, InverseGravityQuat, TmpVector2);
			USpringArmComponent? cameraArm = CameraArm;
			FVector socketOffset = CameraArm.SocketOffset;
			FVector val = TmpVector2.ToUeVectorOld();
			cameraArm.SocketOffset = (ref socketOffset) + (ref val);
		}
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void MoveForward(float addValue)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("MoveForward"), StaticClass(), ref num, ref num2))
		{
			MoveForward_Implementation(addValue);
			return;
		}
		__MoveForward_FunctionParams* ptr = (__MoveForward_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->addValue = addValue;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void MoveForward_Implementation(float addValue)
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		float num = addValue * CameraForwardAndBackSpeed;
		if (Math.Abs(CurCameraForwardAndBackDistance + num) < CameraForwardAndBackMaxDistance)
		{
			Vector vectorInGravity = GravityUtils.Instance.GetVectorInGravity(Vector.ForwardVectorProxy, GravityQuat, TmpVector);
			CurCameraForwardAndBackDistance += num;
			Vector vector = vectorInGravity.Multiply((double)num, TmpVector);
			GravityUtils.Instance.GetVectorInNormal(vector, InverseGravityQuat, TmpVector2);
			USpringArmComponent? cameraArm = CameraArm;
			FVector socketOffset = CameraArm.SocketOffset;
			FVector val = TmpVector2.ToUeVectorOld();
			cameraArm.SocketOffset = (ref socketOffset) + (ref val);
		}
	}

	public void AddCameraArmPitchInput(float pitch)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (pitch != 0f)
		{
			float pitch2 = CameraArm.GetTargetRotation().Pitch;
			if ((!(pitch > 0f) || !(pitch2 <= SourceMinPitch)) && (!(pitch < 0f) || !(pitch2 >= SourceMaxPitch)))
			{
				PitchInput = pitch;
			}
		}
	}

	public void AddCameraArmYawInput(float yaw)
	{
		if (yaw != 0f)
		{
			YawInput = yaw;
		}
	}

	public void SetCameraArmRoll(float roll)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Expected Obj, but got Unknown
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		Rotator tmpRotator = TmpRotator;
		FRotator val = ((USceneComponent)CapsuleCollision).K2_GetComponentRotation();
		tmpRotator.DeepCopy(ref val);
		TmpRotator.Roll = InitialCapsuleRoll + roll;
		FHitResult val2 = new FHitResult();
		((USceneComponent)CapsuleCollision).K2_SetRelativeRotation(TmpRotator.ToUeRotator(), true, ref val2, false);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetFov(float fov)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetFov"), StaticClass(), ref num, ref num2))
		{
			SetFov_Implementation(fov);
			return;
		}
		__SetFov_FunctionParams* ptr = (__SetFov_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		ptr->fov = fov;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetFov_Implementation(float fov)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		double num = 50.0;
		if (PhotographController.Instance.CheckIfInEntityCamera())
		{
			MathUtils instance = MathUtils.Instance;
			double num2 = fov;
			double num3;
			GlobalConfigFromCsv value;
			if (!PhotographController.Instance.MinFov.HasValue)
			{
				num3 = 30.0;
			}
			else
			{
				value = PhotographController.Instance.MinFov.Value;
				num3 = double.Parse(value.Value);
			}
			double num4;
			if (!PhotographController.Instance.MaxFov.HasValue)
			{
				num4 = 90.0;
			}
			else
			{
				value = PhotographController.Instance.MaxFov.Value;
				num4 = double.Parse(value.Value);
			}
			num = instance.Clamp(num2, num3, num4);
		}
		else
		{
			num = MathUtils.Instance.Clamp(fov, MinFov, MaxFov);
		}
		((ACameraActor)CameraActor).CameraComponent.SetFieldOfView((float)num);
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual float GetFov()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("GetFov"), StaticClass(), ref num, ref num2))
		{
			return GetFov_Implementation();
		}
		__GetFov_FunctionParams* ptr = (__GetFov_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		float _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		return _Result;
	}

	protected float GetFov_Implementation()
	{
		return ((ACameraActor)CameraActor).CameraComponent.FieldOfView;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void ResetCamera()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("ResetCamera"), StaticClass(), ref num, ref num2))
		{
			ResetCamera_Implementation();
		}
		else
		{
			UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)null);
		}
	}

	protected void ResetCamera_Implementation()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		FHitResult val = new FHitResult();
		((USceneComponent)CapsuleCollision).K2_SetRelativeRotation(DefaultRotation.Value, true, ref val, false);
		FTransformDouble value = CameraInitializeTransform.Value;
		ActorExtensions.D_K2_SetActorTransform((AActor)(object)this, ref value, true, (FHitResult)null, false);
		((AActor)this).D_K2_SetActorLocation(PlayerSourceLocation.Value, true, ref val, false);
		float cameraInitializeFov = GetCameraInitializeFov();
		SetFov(cameraInitializeFov);
		CameraArm.SocketOffset = CameraArmInitializeSocketOffset;
		CurCameraUpAndDownDistance = 0f;
		CurCameraLeftAndRightDistance = 0f;
		CurCameraForwardAndBackDistance = 0f;
		CurrentDither = 0.0;
		TeamMemberDitherMap.Clear();
		PitchInput = 0f;
		YawInput = 0f;
	}

	[UFunction(/*Could not decode attribute arguments.*/)]
	public unsafe virtual void SetCameraLUT(string texturePath)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		nint num = default;
		int num2 = default;
		if (((object)this).GetType() == typeof(TsPhotographer) || !UnrealReflectionUtils.GetUFunctionPtrAndSizeAndNeedVirtualChecked(((UnrealObject)this).NativePtr, new FName("SetCameraLUT"), StaticClass(), ref num, ref num2))
		{
			SetCameraLUT_Implementation(texturePath);
			return;
		}
		__SetCameraLUT_FunctionParams* ptr = (__SetCameraLUT_FunctionParams*)(((long)stackalloc byte[(int)(uint)(num2 + 15)] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
		FString.CopyFrom((void*)(&ptr->texturePath), texturePath);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, num, (void*)ptr);
		UnrealReflectionUtils.DestroyStruct(UScriptStructStackOnlyPtr.op_Implicit(num), (void*)ptr, 1);
	}

	protected void SetCameraLUT_Implementation(string texturePath)
	{
		if (CameraActor == null)
		{
			return;
		}
		if (texturePath.Length == 0)
		{
			((ACameraActor)CameraActor).CameraComponent.PostProcessSettings.bOverride_ColorGradingLUT = false;
			return;
		}
		((ACameraActor)CameraActor).CameraComponent.PostProcessSettings.bOverride_ColorGradingLUT = true;
		ResourceSystem.Instance.LoadAsync<UTexture>(texturePath, (Action<UTexture, string>)((UTexture? image, string _) =>
		{
			((ACameraActor)CameraActor).CameraComponent.PostProcessSettings.ColorGradingLUT = image;
		}), 100, "Ui.PhotographUi");
	}

	private void UpdateNpcDither()
	{
		UpdateCameraCollisionRadius();
		UpdateCameraCollisionLocation();
		UKuroHitResult hitResult = ((UTraceBaseElement)CameraNpcSphereTrace).HitResult;
		if (hitResult != null)
		{
			hitResult.Clear();
		}
		((UTraceBaseElement)CameraNpcSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		CameraNpcSphereTrace.Radius = (float)CameraCollisionRadius;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraNpcSphereTrace, (IVector)(object)CameraLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraNpcSphereTrace, (IVector)(object)CameraCollisionLocation);
		bool flag = TraceElementCommon.Instance.SphereTrace(CameraNpcSphereTrace, "TsPhotographer_CheckCollision_Npc");
		int hitCount = ((UTraceBaseElement)CameraNpcSphereTrace).HitResult.GetHitCount();
		if (flag)
		{
			UpdateDitheredNpcDistance(((UTraceBaseElement)CameraNpcSphereTrace).HitResult);
			foreach (KeyValuePair<TsBaseCharacter, double> item in DitheredNpcDistanceMap)
			{
				TsBaseCharacter key = item.Key;
				double value = item.Value;
				if (IsCharacterIgnoreNpcDither(key))
				{
					key.SetDitherEffect(1f);
					continue;
				}
				key.SetDitherEffect((float)GetNpcDitherValue(key, value));
				if (DitheredNpcSet.Contains(key))
				{
					DitheredNpcSet.Remove(key);
				}
				DitheredNpcSet.Add(key);
			}
		}
		List<TsBaseCharacter> list = new List<TsBaseCharacter>(DitheredNpcSet);
		for (int i = 0; i < DitheredNpcSet.Count - hitCount; i++)
		{
			TsBaseCharacter tsBaseCharacter = list[i];
			if (IsCharacterRenderingType((AActor)(object)tsBaseCharacter))
			{
				tsBaseCharacter.SetDitherEffect(1f);
			}
			DitheredNpcSet.Remove(tsBaseCharacter);
		}
	}

	private void UpdateCameraCollisionRadius()
	{
		if (!MathUtils.Instance.IsNearlyEqual((double)CurrentCameraDitherFov, (double)GetFov(), (double?)null))
		{
			CurrentCameraDitherFov = GetFov();
			float startHideDistance = StartHideDistance;
			float aspectRatio = ((ACameraActor)CameraActor).CameraComponent.AspectRatio;
			float num = (float)(Math.Sin(MathUtils.Instance.VerticalFovToHorizontally((double)CurrentCameraDitherFov, (double)aspectRatio) / 2.0 * 0.01745329238474369) * (double)startHideDistance * 2.0);
			CameraCollisionRadius = MathUtils.Instance.GetTriangleCircumradius((double)startHideDistance, (double)startHideDistance, (double)num);
		}
	}

	private void UpdateCameraCollisionLocation()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = ((AActor)CameraActor).D_GetActorForwardVector();
		FVector val2 = FVectorDouble.op_Implicit(ref val);
		val2.Normalize(1E-08f);
		val2.Set(val2.X * (float)CameraCollisionRadius, val2.Y * (float)CameraCollisionRadius, val2.Z * (float)CameraCollisionRadius);
		CameraLocation.Addition(TmpVector, CameraCollisionLocation);
	}

	private bool IsCharacterIgnoreNpcDither(TsBaseCharacter character)
	{
		Entity? entityNoBlueprint = character.GetEntityNoBlueprint();
		if (entityNoBlueprint == null)
		{
			return false;
		}
		return entityNoBlueprint.GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["功能.通用镜头.忽略碰撞隐藏"]) == true;
	}

	private void UpdateDitheredNpcDistance(UKuroHitResult hitResult)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int hitCount = hitResult.GetHitCount();
		DitheredNpcDistanceMap.Clear();
		for (int i = 0; i < hitCount; i++)
		{
			if (hitResult.Actors.Get(i).Get() is TsBaseCharacter tsBaseCharacter && tsBaseCharacter != null && ((UnrealObject)tsBaseCharacter).IsValid() && IsCharacterRenderingType((AActor)(object)tsBaseCharacter))
			{
				TraceElementCommon.Instance.GetImpactPoint(hitResult, i, (IVector)(object)TmpVector);
				double num = (DitheredNpcDistanceMap.TryGetValue(tsBaseCharacter, out var value) ? value : 9999999.0);
				double num2 = Vector.Dist(TmpVector, CameraLocation);
				if (!(num2 >= num))
				{
					DitheredNpcDistanceMap[tsBaseCharacter] = num2;
				}
			}
		}
	}

	private bool IsCharacterRenderingType(AActor actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return false;
		}
		if (actor is TsBaseCharacter)
		{
			return CharacterModel.Instance.GetHandle((actor as TsBaseCharacter).GetEntityIdNoBlueprint())?.Valid ?? false;
		}
		return false;
	}

	private double GetNpcDitherValue(TsBaseCharacter actor, double distance)
	{
		if (actor == null || !((UnrealObject)actor).IsValid() || ((ACharacter)actor).CapsuleComponent == null)
		{
			return 1.0;
		}
		double num = 1.0;
		if (distance < (double)NpcStartHideDistance)
		{
			num = MathUtils.Instance.RangeClamp(distance, (double)NpcStartHideDistance, (double)NpcCompleteHideDistance, (double)NpcStartDitherValue, 0.009999999776482582);
		}
		return num;
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/TypeScript/Game/Module/Photograph/TsPhotographer.TsPhotographer_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public TsPhotographer()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public TsPhotographer(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected TsPhotographer(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}

	protected virtual void __CPPCALL_Initialize_Implementation()
	{
		Initialize_Implementation();
	}

	protected virtual void __CPPCALL_ReceiveDestroyed_Implementation()
	{
		ReceiveDestroyed_Implementation();
	}

	protected unsafe virtual void __CPPCALL_ReceiveTick_Implementation(__ReceiveTick_FunctionParams* __Params)
	{
		ReceiveTick_Implementation(((__ReceiveTick_FunctionParams)__Params).DeltaSeconds);
	}

	protected virtual void __CPPCALL_RefreshPlayerLocation_Implementation()
	{
		RefreshPlayerLocation_Implementation();
	}

	protected unsafe virtual void __CPPCALL_SetPlayerSourceLocation_Implementation(__SetPlayerSourceLocation_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SetPlayerSourceLocation_Implementation(__Params->location);
	}

	protected unsafe virtual void __CPPCALL_SetCameraInitializeTransform_Implementation(__SetCameraInitializeTransform_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SetCameraInitializeTransform_Implementation(__Params->transform);
	}

	protected unsafe virtual void __CPPCALL_GetCameraInitializeTransform_Implementation(__GetCameraInitializeTransform_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		Unsafe.Write(&__Params->__Result, GetCameraInitializeTransform_Implementation());
	}

	protected unsafe virtual void __CPPCALL_SetCameraInitializeFov_Implementation(__SetCameraInitializeFov_FunctionParams* __Params)
	{
		SetCameraInitializeFov_Implementation(__Params->fov);
	}

	protected unsafe virtual void __CPPCALL_GetCameraInitializeFov_Implementation(__GetCameraInitializeFov_FunctionParams* __Params)
	{
		__Params->__Result = GetCameraInitializeFov_Implementation();
	}

	protected unsafe virtual void __CPPCALL_SetCameraArmTargetOffset_Implementation(__SetCameraArmTargetOffset_FunctionParams* __Params)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SetCameraArmTargetOffset_Implementation(__Params->cameraLocation, __Params->isInit);
	}

	protected unsafe virtual void __CPPCALL_MoveUp_Implementation(__MoveUp_FunctionParams* __Params)
	{
		MoveUp_Implementation(__Params->addValue);
	}

	protected unsafe virtual void __CPPCALL_MoveRight_Implementation(__MoveRight_FunctionParams* __Params)
	{
		MoveRight_Implementation(__Params->addValue);
	}

	protected unsafe virtual void __CPPCALL_MoveForward_Implementation(__MoveForward_FunctionParams* __Params)
	{
		MoveForward_Implementation(__Params->addValue);
	}

	protected unsafe virtual void __CPPCALL_SetFov_Implementation(__SetFov_FunctionParams* __Params)
	{
		SetFov_Implementation(__Params->fov);
	}

	protected unsafe virtual void __CPPCALL_GetFov_Implementation(__GetFov_FunctionParams* __Params)
	{
		__Params->__Result = GetFov_Implementation();
	}

	protected virtual void __CPPCALL_ResetCamera_Implementation()
	{
		ResetCamera_Implementation();
	}

	protected unsafe virtual void __CPPCALL_SetCameraLUT_Implementation(__SetCameraLUT_FunctionParams* __Params)
	{
		string cameraLUT_Implementation = FString.ToString((void*)(&__Params->texturePath));
		SetCameraLUT_Implementation(cameraLUT_Implementation);
	}
}
