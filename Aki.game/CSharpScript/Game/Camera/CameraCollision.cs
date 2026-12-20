using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Data.Entity.Struct;
using AkiClient.Game.Aki.Render.RuntimeBP.Character.Manager;
using CSharpScript.Core.Utils.LockingHandler;
using CSharpScript.Game.Utils;
using UnrealEngine;

namespace CSharpScript.Game.Camera;

public class CameraCollision
{
	private readonly struct CollisionResult(Vector location, float outputArmLength, float targetArmLength, bool isNonForced = false)
	{
		public readonly Vector Location = location;

		public readonly float OutputArmLength = outputArmLength;

		public readonly float TargetArmLength = targetArmLength;

		public readonly bool IsNonForced = isNonForced;
	}

	public const float MinDither = 0.01f;

	public const int MaxValue = 9999999;

	public const int ProbeRatio = 4;

	public const int PlayerCollisionRadius = 20;

	public const string ProfileKey1 = "FightCameraLogicComponent_CheckCollision_Camera";

	public const string ProfileKey2 = "FightCameraLogicComponent_CheckCollision_Npc";

	public const string ProfileKey3 = "FightCameraLogicComponent_CheckCollision_Camera_Caught_PlayerLocation";

	public const string ProfileKey4 = "FightCameraLogicComponent_CheckCollision_Player";

	public const string ProfileKey5 = "FightCameraLogicComponent_CheckCollision_Camera_InPlace";

	public const int MaxNonForcedTrace = 3;

	public static readonly FName TagIgnoreOcclusionDither = new FName("Ignore_Occlusion_Dither");

	[StaticVariableRuleIgnore]
	private static readonly int[] IgnoreNpcDitherTagList = new int[2]
	{
		GameplayTagDefine.EGameplayTagId["功能.通用镜头.忽略碰撞隐藏"],
		GameplayTagDefine.EGameplayTagId["载具.摩托.第一人称"]
	};

	private FightCameraLogicComponent? Camera;

	private TsBaseCharacter? Character;

	private CharacterSwimComponent? CharSwimComp;

	private UTraceSphereElement? CameraSphereTrace;

	private UTraceSphereElement? CameraLeftSphereTrace;

	private UTraceSphereElement? CameraRightSphereTrace;

	private UTraceSphereElement? CameraNpcSphereTrace;

	private UTraceSphereElement? CameraPlayerSphereTrace;

	private UTraceSphereElement? CameraInPlaceSphereTrace;

	private bool IsHitSomethingBetweenCameraAndPlayer;

	private readonly Vector GravityDirect = Vector.Create();

	private readonly Vector StartLocation = Vector.Create();

	private readonly Vector EndLocation = Vector.Create();

	private readonly Vector ArmDirection = Vector.Create();

	private readonly Vector OffsetVector = Vector.Create();

	private readonly Vector CameraTargetLocation = Vector.Create();

	private readonly Vector FinalCameraLocation = Vector.Create();

	private readonly Vector CameraCollisionLocation = Vector.Create();

	private readonly Vector CurrentArmVector = Vector.Create();

	private readonly Vector TargetArmVector = Vector.Create();

	private readonly Vector NewArmVector = Vector.Create();

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector CollisionStartLocation = Vector.Create();

	private readonly Vector CollisionArmDirection = Vector.Create();

	private readonly Vector PreviousEntityCollisionLocation = Vector.Create();

	private readonly Vector PreviousForcedCollisionLocation = Vector.Create();

	private readonly Vector NonForcedCollisionLocation = Vector.Create();

	private readonly Vector NonForcedHitLocation = Vector.Create();

	private float NonForcedArmLength = -1f;

	private double NonForcedHitDistanceSquared = double.MaxValue;

	private readonly CameraWaterSurfaceCollisionResolver WaterSurfaceResolver = new CameraWaterSurfaceCollisionResolver();

	private bool HasEntityCollisionContext;

	private bool IsWaterSurfaceUpdating;

	private bool IsWaterSurfaceCollisionActive;

	private bool HasPhysicalWaterHit;

	private float CurrentArmLength;

	private float TargetArmLength;

	private int MiddleCollisionHitIndex;

	private bool IsMiddleCollision;

	private bool IsInPlaceCollision;

	private bool IsCameraBlockedByWaterSurface;

	private bool CanNonForcedCollisionUnblockYaw;

	public bool IsLeftCollision;

	public bool IsRightCollision;

	public bool IsOpenBlend = true;

	public ECameraCollisionMode CollisionMode;

	private CameraCollisionViewOverride? ViewOverride;

	private ECameraBlendPauseType BlendPauseType;

	public ECollisionBlendState CurrentBlendState;

	private float CurrentCollisionDifferenceSize;

	private float CameraCollisionRadius;

	private float CurrentCameraDitherStartHideDistance;

	private float CurrentCameraDitherFov;

	private float CameraCollisionProbeSizeSquared;

	private float CameraMinFloorZnOffset;

	private readonly UniqueLockingHandler<ECameraCollisionLockType> CameraCollisionLockingHandler = new UniqueLockingHandler<ECameraCollisionLockType>();

	private readonly UniqueLockingHandler<ENpcDitherLockType> NpcDitherLockingHandler = new UniqueLockingHandler<ENpcDitherLockType>();

	public bool IsPlayerXRayEnable = true;

	private readonly List<ABaseCharacter> DitheredNpcSet = new List<ABaseCharacter>();

	private readonly Dictionary<ABaseCharacter, float> DitheredNpcDistanceMap = new Dictionary<ABaseCharacter, float>();

	public bool GmCameraCollisionEnable = true;

	public bool GmNpcDitherEnable = true;

	public bool IsActiveOcclusionDither = true;

	private readonly Dictionary<ABaseCharacter, OcclusionDitherData> OcclusionDitherDataMap = new Dictionary<ABaseCharacter, OcclusionDitherData>();

	private readonly List<ABaseCharacter> WaitRemoveActorList = new List<ABaseCharacter>();

	private readonly HashSet<ABaseCharacter> LastFrameActiveDitherActors = new HashSet<ABaseCharacter>();

	private static int NonForcedCollisionTagId => GameplayTagDefine.EGameplayTagId["功能.通用镜头.非强制挤兑碰撞"];

	private Vector PreviousBlendLocation
	{
		get
		{
			if (!(NonForcedArmLength >= 0f))
			{
				if (!IsWaterSurfaceUpdating)
				{
					return ViewCameraLocation;
				}
				return PreviousEntityCollisionLocation;
			}
			return PreviousForcedCollisionLocation;
		}
	}

	private Vector ViewCameraLocation => ViewOverride?.LastOutputLocation ?? Camera.CameraLocation;

	private Vector ViewForward => ViewOverride?.Forward ?? Camera.CameraForward;

	private float ViewFov => ViewOverride?.Fov ?? Camera.Fov;

	private float ViewMaxArmLength => ViewOverride?.MaxArmLength ?? Camera.MaxArmLength;

	private float ViewInSpeed
	{
		get
		{
			if (ViewOverride == null || !(ViewOverride.InSpeed > 0f))
			{
				return Camera.InSpeed;
			}
			return ViewOverride.InSpeed;
		}
	}

	private float ViewOutSpeed
	{
		get
		{
			if (ViewOverride == null || !(ViewOverride.OutSpeed > 0f))
			{
				return Camera.OutSpeed;
			}
			return ViewOverride.OutSpeed;
		}
	}

	public bool IsViewOverridden => ViewOverride != null;

	public Vector? ViewOverrideLocation => ViewOverride?.LastOutputLocation;

	public bool ShouldBlockYawInput
	{
		get
		{
			if (CurrentBlendState == ECollisionBlendState.BlendIn)
			{
				return !CanNonForcedCollisionUnblockYaw;
			}
			return false;
		}
	}

	public void Init(FightCameraLogicComponent camera)
	{
		Camera = camera;
		ResetNonForcedCollisionData();
		ResetWaterSurfaceData();
		WaterSurfaceResolver.Init(camera);
	}

	public void InitTraceElements()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0137: Expected Obj, but got Unknown
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Expected Obj, but got Unknown
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		CameraSphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)CameraSphereTrace).bIsSingle = false;
		((UTraceBaseElement)CameraSphereTrace).bTraceComplex = false;
		((UTraceBaseElement)CameraSphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)CameraSphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Camera);
		CameraRightSphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)CameraRightSphereTrace).bIsSingle = true;
		((UTraceBaseElement)CameraRightSphereTrace).bTraceComplex = false;
		((UTraceBaseElement)CameraRightSphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)CameraRightSphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Camera);
		CameraLeftSphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)CameraLeftSphereTrace).bIsSingle = true;
		((UTraceBaseElement)CameraLeftSphereTrace).bTraceComplex = false;
		((UTraceBaseElement)CameraLeftSphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)CameraLeftSphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Camera);
		CameraNpcSphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)CameraNpcSphereTrace).bIsSingle = false;
		((UTraceBaseElement)CameraNpcSphereTrace).bTraceComplex = false;
		((UTraceBaseElement)CameraNpcSphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)CameraNpcSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.Pawn);
		((UTraceBaseElement)CameraNpcSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnMonster);
		((UTraceBaseElement)CameraNpcSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnPlayer);
		((UTraceBaseElement)CameraNpcSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.Vehicle);
		CameraPlayerSphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)CameraPlayerSphereTrace).bIsSingle = false;
		((UTraceBaseElement)CameraPlayerSphereTrace).bTraceComplex = false;
		((UTraceBaseElement)CameraPlayerSphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)CameraPlayerSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.Pawn);
		((UTraceBaseElement)CameraPlayerSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnMonster);
		((UTraceBaseElement)CameraPlayerSphereTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnPlayer);
		CameraInPlaceSphereTrace = new UTraceSphereElement();
		((UTraceBaseElement)CameraInPlaceSphereTrace).bIsSingle = true;
		((UTraceBaseElement)CameraInPlaceSphereTrace).bTraceComplex = false;
		((UTraceBaseElement)CameraInPlaceSphereTrace).bIgnoreSelf = true;
		((UTraceBaseElement)CameraInPlaceSphereTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Camera);
		WaterSurfaceResolver.InitTraceElements();
	}

	public void SetDrawDebugEnable(bool isEnable)
	{
		WaterSurfaceResolver.SetDrawDebugEnable(isEnable);
		if (isEnable)
		{
			((UTraceBaseElement)CameraSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)1);
			((UTraceBaseElement)CameraSphereTrace).DrawTime = 5f;
			((UTraceBaseElement)CameraRightSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)1);
			((UTraceBaseElement)CameraRightSphereTrace).DrawTime = 5f;
			((UTraceBaseElement)CameraLeftSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)1);
			((UTraceBaseElement)CameraLeftSphereTrace).DrawTime = 5f;
			((UTraceBaseElement)CameraNpcSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)1);
			((UTraceBaseElement)CameraNpcSphereTrace).DrawTime = 5f;
			((UTraceBaseElement)CameraPlayerSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)0);
			((UTraceBaseElement)CameraPlayerSphereTrace).DrawTime = 5f;
			((UTraceBaseElement)CameraInPlaceSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)1);
			((UTraceBaseElement)CameraInPlaceSphereTrace).DrawTime = 5f;
		}
		else
		{
			((UTraceBaseElement)CameraSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)0);
			((UTraceBaseElement)CameraSphereTrace).DrawTime = 0f;
			((UTraceBaseElement)CameraRightSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)0);
			((UTraceBaseElement)CameraRightSphereTrace).DrawTime = 0f;
			((UTraceBaseElement)CameraLeftSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)0);
			((UTraceBaseElement)CameraLeftSphereTrace).DrawTime = 0f;
			((UTraceBaseElement)CameraNpcSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)0);
			((UTraceBaseElement)CameraNpcSphereTrace).DrawTime = 0f;
			((UTraceBaseElement)CameraPlayerSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)0);
			((UTraceBaseElement)CameraPlayerSphereTrace).DrawTime = 0f;
			((UTraceBaseElement)CameraInPlaceSphereTrace).SetDrawDebugTrace((EDrawDebugTrace)0);
			((UTraceBaseElement)CameraInPlaceSphereTrace).DrawTime = 0f;
		}
	}

	public void SetCharacter(TsBaseCharacter character)
	{
		ResetNonForcedCollisionData();
		ResetWaterSurfaceData();
		Character = character;
		((UTraceBaseElement)CameraSphereTrace).ActorsToIgnore.Add((AActor)(object)character);
		((UTraceBaseElement)CameraRightSphereTrace).ActorsToIgnore.Add((AActor)(object)character);
		((UTraceBaseElement)CameraLeftSphereTrace).ActorsToIgnore.Add((AActor)(object)character);
		((UTraceBaseElement)CameraNpcSphereTrace).ActorsToIgnore.Add((AActor)(object)character);
		((UTraceBaseElement)CameraPlayerSphereTrace).ActorsToIgnore.Add((AActor)(object)character);
		((UTraceBaseElement)CameraInPlaceSphereTrace).ActorsToIgnore.Add((AActor)(object)character);
		object charSwimComp;
		if (character == null)
		{
			charSwimComp = null;
		}
		else
		{
			CharacterActorComponent? characterActorComponent = character.CharacterActorComponent;
			charSwimComp = ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterSwimComponent>() : null);
		}
		CharSwimComp = (CharacterSwimComponent?)charSwimComp;
		WaterSurfaceResolver.SetCharacter(character);
	}

	public void SetCameraConfig(float collisionProbeSize, float minFloorZnOffset)
	{
		CameraCollisionProbeSizeSquared = collisionProbeSize * collisionProbeSize * 4f;
		CameraMinFloorZnOffset = minFloorZnOffset;
	}

	public void Clear()
	{
		if (CameraSphereTrace != null)
		{
			((UTraceBaseElement)CameraSphereTrace).Dispose();
			CameraSphereTrace = null;
		}
		if (CameraLeftSphereTrace != null)
		{
			((UTraceBaseElement)CameraLeftSphereTrace).Dispose();
			CameraLeftSphereTrace = null;
		}
		if (CameraRightSphereTrace != null)
		{
			((UTraceBaseElement)CameraRightSphereTrace).Dispose();
			CameraRightSphereTrace = null;
		}
		if (CameraNpcSphereTrace != null)
		{
			((UTraceBaseElement)CameraNpcSphereTrace).Dispose();
			CameraNpcSphereTrace = null;
		}
		if (CameraPlayerSphereTrace != null)
		{
			((UTraceBaseElement)CameraPlayerSphereTrace).Dispose();
			CameraPlayerSphereTrace = null;
		}
		if (CameraInPlaceSphereTrace != null)
		{
			((UTraceBaseElement)CameraInPlaceSphereTrace).Dispose();
			CameraInPlaceSphereTrace = null;
		}
		ResetWaterSurfaceData();
		WaterSurfaceResolver.Clear();
		IsMiddleCollision = false;
		IsInPlaceCollision = false;
		IsCameraBlockedByWaterSurface = false;
		ResetNonForcedCollisionData();
		IsLeftCollision = false;
		IsRightCollision = false;
		DitheredNpcSet.Clear();
		OcclusionDitherDataMap.Clear();
		LastFrameActiveDitherActors.Clear();
		WaitRemoveActorList.Clear();
	}

	public void ResetBlendData()
	{
		CurrentBlendState = ECollisionBlendState.None;
		ResetNonForcedCollisionData();
		ResetWaterSurfaceData();
	}

	private void ResetNonForcedCollisionData()
	{
		NonForcedArmLength = -1f;
		NonForcedHitDistanceSquared = double.MaxValue;
		CanNonForcedCollisionUnblockYaw = false;
	}

	public void ResetWaterSurfaceData()
	{
		HasEntityCollisionContext = false;
		IsWaterSurfaceUpdating = false;
		IsWaterSurfaceCollisionActive = false;
		WaterSurfaceResolver.Reset();
	}

	public void UpdateWaterSurfaceState(float deltaTime)
	{
		if (Camera == null || Character?.CharacterActorComponent == null || !IsCameraCollisionEnable() || !GmCameraCollisionEnable)
		{
			ResetNonForcedCollisionData();
			ResetWaterSurfaceData();
		}
		else
		{
			WaterSurfaceResolver.UpdateState(deltaTime);
		}
	}

	public void UpdateWaterSurfaceRotation(float deltaTime)
	{
		WaterSurfaceResolver.UpdateRotation(deltaTime);
	}

	public Vector CheckCollision(Vector armLocation, Vector cameraLocation, float deltaTime)
	{
		CanNonForcedCollisionUnblockYaw = false;
		NonForcedHitDistanceSquared = double.MaxValue;
		CameraTargetLocation.DeepCopy(cameraLocation);
		FinalCameraLocation.DeepCopy(cameraLocation);
		CollisionStartLocation.DeepCopy(armLocation);
		HasPhysicalWaterHit = false;
		if (IsCameraCollisionEnable() && GmCameraCollisionEnable)
		{
			IsWaterSurfaceUpdating = WaterSurfaceResolver.IsActive;
			IsWaterSurfaceCollisionActive = WaterSurfaceResolver.HandlesWaterCollision;
			if (IsWaterSurfaceUpdating && !HasEntityCollisionContext)
			{
				PreviousEntityCollisionLocation.DeepCopy(ViewCameraLocation);
				if (IsWaterSurfaceCollisionActive && IsCameraBlockedByWaterSurface)
				{
					CurrentBlendState = ECollisionBlendState.None;
				}
			}
			if (!IsWaterSurfaceUpdating)
			{
				HasEntityCollisionContext = false;
			}
			SetCollisionSize();
			WaterSurfaceResolver.PrepareFrame(cameraLocation);
			if (IsWaterSurfaceCollisionActive)
			{
				double minimumStartZn = PrepareCollision(armLocation);
				WaterSurfaceResolver.AdjustCollisionStart(minimumStartZn, CollisionStartLocation);
			}
		}
		else
		{
			ResetNonForcedCollisionData();
			ResetWaterSurfaceData();
		}
		if (CollisionMode == ECameraCollisionMode.Default)
		{
			DefaultCheckWorkFlow(armLocation, cameraLocation, deltaTime);
		}
		else if (CollisionMode == ECameraCollisionMode.InPlaceProbe)
		{
			ResetNonForcedCollisionData();
			InPlaceProbeCheckWorkFlow(armLocation, cameraLocation, deltaTime);
		}
		return FinalCameraLocation;
	}

	public void GetCollisionProbeStart(Vector result)
	{
		result.DeepCopy(CollisionStartLocation);
	}

	private void DefaultCheckWorkFlow(Vector armLocation, Vector cameraLocation, float deltaTime)
	{
		if (IsCameraCollisionEnable() && GmCameraCollisionEnable)
		{
			bool flag = IsOpenBlend && BlendPauseType == ECameraBlendPauseType.None && Camera.CameraDialogueController.State == EBlendState.None && !GameModeModel.Instance.IsSilentLogin;
			if (!flag)
			{
				ResetNonForcedCollisionData();
			}
			cameraLocation.Subtraction(armLocation, CollisionArmDirection);
			float desiredArmLength = (float)CollisionArmDirection.Size();
			CollisionArmDirection.Normalize(9.99999993922529E-09);
			CollisionResult forcedResult = CalculateForcedCollision(armLocation, cameraLocation, desiredArmLength, deltaTime, flag);
			CollisionResult? nonForcedResult = (flag ? CalculateNonForcedCollision(armLocation, desiredArmLength, deltaTime) : ((CollisionResult?)null));
			CollisionResult selectedResult = SelectCollisionResult(forcedResult, nonForcedResult);
			CameraTargetLocation.DeepCopy(selectedResult.Location);
			UpdateCollisionInputState(forcedResult, selectedResult);
			ApplyWaterSurfaceResult(deltaTime, allowNewWaterFallback: true, IsCameraBlockedByWaterSurface);
		}
		ResetAllOcclusionDither();
		UpdateNpcDither();
		TraceElementBetweenCameraAndPlayer(armLocation);
		bool needXRay = IsHitSomethingBetweenCameraAndPlayer && IsPlayerBlueStateEnable(((UTraceBaseElement)CameraPlayerSphereTrace).HitResult);
		UpdatePlayerXRayState(needXRay);
		UpdateOcclusionDither();
		CalculateAllOcclusionDitherValue(deltaTime);
		SetAllDitherValue();
	}

	private void InPlaceProbeCheckWorkFlow(Vector armLocation, Vector cameraLocation, float deltaTime)
	{
		if (IsCameraCollisionEnable() && GmCameraCollisionEnable)
		{
			bool isWaterSurfaceCollisionActive = IsWaterSurfaceCollisionActive;
			CheckInPlaceCollision(cameraLocation);
			IsCameraBlockedByWaterSurface = false;
			if (IsInPlaceCollision)
			{
				CheckMiddleCollision(armLocation, cameraLocation, isWaterSurfaceCollisionActive, useNonForcedCollision: false);
			}
			UpdateInPlaceBlendState(armLocation, cameraLocation);
			UpdateBlendLocation(armLocation, cameraLocation, deltaTime);
			bool hasLegacyWaterCollision = !isWaterSurfaceCollisionActive && IsInPlaceCollision && IsMiddleCollision && IsTraceHitWater(CameraSphereTrace, MiddleCollisionHitIndex);
			ApplyWaterSurfaceResult(deltaTime, IsInPlaceCollision, hasLegacyWaterCollision);
		}
		ResetAllOcclusionDither();
		UpdateNpcDither();
		UpdatePlayerXRayState(needXRay: true);
		CalculateAllOcclusionDitherValue(deltaTime);
		SetAllDitherValue();
	}

	private double PrepareCollision(Vector armLocation)
	{
		GravityDirect.DeepCopy(Camera.GravityDirect);
		CollisionStartLocation.DeepCopy(armLocation);
		CharacterActorComponent characterActorComponent = Character?.CharacterActorComponent;
		double result = double.NegativeInfinity;
		if (characterActorComponent != null)
		{
			TmpVector.DeepCopy(characterActorComponent.FloorLocation);
			GravityUtils.Instance.AddZnInGravityForDirect(GravityDirect, TmpVector, CameraMinFloorZnOffset);
			double znInGravityForDirect = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, TmpVector);
			result = znInGravityForDirect;
			double znInGravityForDirect2 = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, CollisionStartLocation);
			GravityUtils.Instance.AddZnInGravityForDirect(GravityDirect, CollisionStartLocation, (float)Math.Max(0.0, znInGravityForDirect - znInGravityForDirect2));
		}
		return result;
	}

	private void CheckMiddleCollision(Vector armLocation, Vector cameraLocation, bool useWaterSurfaceResolver, bool useNonForcedCollision)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		GravityDirect.DeepCopy(Camera.GravityDirect);
		StartLocation.DeepCopy(useWaterSurfaceResolver ? CollisionStartLocation : armLocation);
		EndLocation.DeepCopy(cameraLocation);
		((UTraceBaseElement)CameraSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		CameraSphereTrace.Radius = Camera.CurrentCollisionSize;
		if (!useWaterSurfaceResolver && CharSwimComp != null)
		{
			double znInGravityForDirect = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, StartLocation);
			Vector tmpVector = TmpVector;
			FVectorDouble waterLocation = CharSwimComp.GetWaterLocation();
			tmpVector.DeepCopy(ref waterLocation);
			GravityUtils.Instance.AddZnInGravityForDirect(GravityDirect, tmpVector, Camera.CollisionAdditionalHeightInWater);
			double znInGravityForDirect2 = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, tmpVector);
			double num = Math.Max(znInGravityForDirect, znInGravityForDirect2);
			GravityUtils.Instance.AddZnInGravityForDirect(GravityDirect, StartLocation, (float)(num - znInGravityForDirect));
		}
		if (!useWaterSurfaceResolver)
		{
			double znInGravityForDirect3 = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, StartLocation);
			Vector tmpVector2 = TmpVector;
			tmpVector2.DeepCopy(Camera.Character.CharacterActorComponent.FloorLocation);
			GravityUtils.Instance.AddZnInGravityForDirect(GravityDirect, tmpVector2, CameraMinFloorZnOffset);
			double znInGravityForDirect4 = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, tmpVector2);
			double num2 = Math.Max(znInGravityForDirect3, znInGravityForDirect4);
			GravityUtils.Instance.AddZnInGravityForDirect(GravityDirect, StartLocation, (float)(num2 - znInGravityForDirect3));
		}
		CollisionStartLocation.DeepCopy(StartLocation);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)StartLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)EndLocation);
		IsMiddleCollision = false;
		if (!TraceCameraCollision(CameraSphereTrace, useNonForcedCollision, recordNonForcedHit: true))
		{
			return;
		}
		for (int i = 0; i < ((UTraceBaseElement)CameraSphereTrace).HitResult.GetHitCount(); i++)
		{
			if (IsTraceHitWater(CameraSphereTrace, i))
			{
				HasPhysicalWaterHit = true;
				break;
			}
		}
		MiddleCollisionHitIndex = GetValidHitIndex(StartLocation, EndLocation, ((UTraceBaseElement)CameraSphereTrace).HitResult, useWaterSurfaceResolver);
		if (MiddleCollisionHitIndex >= 0)
		{
			TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)CameraSphereTrace).HitResult, MiddleCollisionHitIndex, (IVector)(object)CameraTargetLocation);
			IsMiddleCollision = true;
		}
	}

	private void CheckWaterSurfaceCollision()
	{
		IsCameraBlockedByWaterSurface = false;
		if (IsMiddleCollision && IsTraceHitWater(CameraSphereTrace, MiddleCollisionHitIndex))
		{
			IsCameraBlockedByWaterSurface = true;
		}
	}

	private void CheckTwoSideCollision(Vector armLocation, Vector cameraLocation, bool useWaterSurfaceResolver, bool useNonForcedCollision)
	{
		if (IsMiddleCollision)
		{
			armLocation.Subtraction(cameraLocation, ArmDirection);
			ArmDirection.Normalize(9.99999993922529E-09);
			double num = (double)(Camera.CheckWidth + CurrentCollisionDifferenceSize) / Vector.Dist(cameraLocation, CameraTargetLocation);
			double num2 = Vector.Dist(cameraLocation, armLocation) * num;
			ArmDirection.CrossProduct(GravityDirect, OffsetVector);
			OffsetVector.MultiplyEqual(num2);
			armLocation.Addition(OffsetVector, StartLocation);
			UKuroHitResult hitResult = ((UTraceBaseElement)CameraRightSphereTrace).HitResult;
			if (hitResult != null)
			{
				hitResult.Clear();
			}
			((UTraceBaseElement)CameraRightSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
			CameraRightSphereTrace.Radius = Camera.CheckCollisionProbeSize;
			StartLocation.DeepCopy(ModifyLocation(StartLocation, ArmDirection, 0f - CameraRightSphereTrace.Radius));
			EndLocation.DeepCopy(cameraLocation);
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraRightSphereTrace, (IVector)(object)StartLocation);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraRightSphereTrace, (IVector)(object)EndLocation);
			IsRightCollision = TraceCameraCollision(CameraRightSphereTrace, useNonForcedCollision) && (!useWaterSurfaceResolver || !IsTraceHitWater(CameraRightSphereTrace, 0));
			if (!IsRightCollision)
			{
				TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraRightSphereTrace, (IVector)(object)EndLocation);
				TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraRightSphereTrace, (IVector)(object)StartLocation);
				IsRightCollision = TraceCameraCollision(CameraRightSphereTrace, useNonForcedCollision) && (!useWaterSurfaceResolver || !IsTraceHitWater(CameraRightSphereTrace, 0));
			}
			OffsetVector.UnaryNegation(OffsetVector);
			armLocation.Addition(OffsetVector, StartLocation);
			UKuroHitResult hitResult2 = ((UTraceBaseElement)CameraLeftSphereTrace).HitResult;
			if (hitResult2 != null)
			{
				hitResult2.Clear();
			}
			((UTraceBaseElement)CameraLeftSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
			CameraLeftSphereTrace.Radius = Camera.CheckCollisionProbeSize;
			StartLocation.DeepCopy(ModifyLocation(StartLocation, ArmDirection, 0f - CameraLeftSphereTrace.Radius));
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraLeftSphereTrace, (IVector)(object)StartLocation);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraLeftSphereTrace, (IVector)(object)EndLocation);
			IsLeftCollision = TraceCameraCollision(CameraLeftSphereTrace, useNonForcedCollision) && (!useWaterSurfaceResolver || !IsTraceHitWater(CameraLeftSphereTrace, 0));
			if (!IsLeftCollision)
			{
				TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraLeftSphereTrace, (IVector)(object)EndLocation);
				TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraLeftSphereTrace, (IVector)(object)StartLocation);
				IsLeftCollision = TraceCameraCollision(CameraLeftSphereTrace, useNonForcedCollision) && (!useWaterSurfaceResolver || !IsTraceHitWater(CameraLeftSphereTrace, 0));
			}
		}
	}

	private bool IsTraceHitWater(UTraceSphereElement traceElement, int hitIndex)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		UKuroHitResult hitResult = ((UTraceBaseElement)traceElement).HitResult;
		Nullable val = ((hitResult != null) ? new Nullable(hitResult.Components.Get(hitIndex)) : ((Nullable)null));
		UKuroHitResult hitResult2 = ((UTraceBaseElement)traceElement).HitResult;
		TArray<int> val2 = ((hitResult2 != null) ? hitResult2.ItemArray : null);
		int num = ((val2 != null && hitIndex < val2.Num()) ? val2.Get(hitIndex) : 0);
		if (val.HasValue && val.GetValueOrDefault().IsValid(false, false))
		{
			Nullable val3 = val;
			return UKuroCollisionLibrary.GetCollisionResponseToChannel(val3.HasValue ? TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val3.GetValueOrDefault()) : null, KuroCollisionChannel.Water, num) == TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)2);
		}
		return false;
	}

	private void ApplyWaterSurfaceResult(float deltaTime, bool allowNewWaterFallback, bool hasLegacyWaterCollision)
	{
		if (IsWaterSurfaceUpdating)
		{
			PreviousEntityCollisionLocation.DeepCopy(CameraTargetLocation);
			HasEntityCollisionContext = true;
			WaterSurfaceResolver.UpdateLocation(CameraTargetLocation, deltaTime, hasLegacyWaterCollision, FinalCameraLocation);
			return;
		}
		FinalCameraLocation.DeepCopy(CameraTargetLocation);
		if (allowNewWaterFallback && !HasPhysicalWaterHit)
		{
			WaterSurfaceResolver.ApplyNewWaterFallback(CollisionStartLocation, CameraTargetLocation, FinalCameraLocation);
		}
	}

	private void UpdateBlendState(Vector armLocation, Vector cameraLocation)
	{
		if (!IsOpenBlend)
		{
			CurrentBlendState = (IsMiddleCollision ? ECollisionBlendState.Loop : ECollisionBlendState.None);
		}
		else
		{
			if (SpecialUpdateBlend())
			{
				return;
			}
			switch (CurrentBlendState)
			{
			case ECollisionBlendState.None:
				if (IsMiddleCollision && (IsLeftCollision || IsRightCollision))
				{
					armLocation.Subtraction(PreviousBlendLocation, CurrentArmVector);
					armLocation.Subtraction(CameraTargetLocation, TargetArmVector);
					CurrentArmLength = (float)CurrentArmVector.Size();
					TargetArmLength = (float)TargetArmVector.Size();
					CurrentBlendState = ECollisionBlendState.BlendIn;
				}
				break;
			case ECollisionBlendState.BlendIn:
				if (IsMiddleCollision && IsLeftCollision && IsRightCollision)
				{
					CurrentBlendState = ECollisionBlendState.Loop;
				}
				else if (IsMiddleCollision && (IsLeftCollision || IsRightCollision))
				{
					armLocation.Subtraction(PreviousBlendLocation, CurrentArmVector);
					armLocation.Subtraction(CameraTargetLocation, TargetArmVector);
					CurrentArmLength = (float)CurrentArmVector.Size();
					TargetArmLength = (float)TargetArmVector.Size();
					if (IsResetCamera(armLocation, cameraLocation, CurrentArmLength))
					{
						CurrentBlendState = ECollisionBlendState.None;
					}
					else if (CurrentArmLength <= TargetArmLength)
					{
						CurrentBlendState = ECollisionBlendState.Loop;
					}
				}
				else if (IsMiddleCollision)
				{
					CurrentBlendState = ECollisionBlendState.BlendIn;
				}
				else
				{
					CurrentBlendState = ECollisionBlendState.BlendOut;
				}
				break;
			case ECollisionBlendState.BlendOut:
				if (IsMiddleCollision && (IsLeftCollision || IsRightCollision))
				{
					CurrentBlendState = ECollisionBlendState.BlendIn;
					break;
				}
				armLocation.Subtraction(PreviousBlendLocation, CurrentArmVector);
				armLocation.Subtraction(cameraLocation, TargetArmVector);
				CurrentArmLength = (float)CurrentArmVector.Size();
				TargetArmLength = (float)TargetArmVector.Size();
				if (IsResetCamera(armLocation, cameraLocation, CurrentArmLength))
				{
					CurrentBlendState = ECollisionBlendState.None;
				}
				else if (CurrentArmLength >= TargetArmLength || CurrentArmLength >= ViewMaxArmLength)
				{
					CurrentBlendState = ECollisionBlendState.None;
				}
				break;
			case ECollisionBlendState.Loop:
				if (!IsMiddleCollision && !IsLeftCollision && !IsRightCollision)
				{
					armLocation.Subtraction(PreviousBlendLocation, CurrentArmVector);
					armLocation.Subtraction(cameraLocation, TargetArmVector);
					CurrentArmLength = (float)CurrentArmVector.Size();
					TargetArmLength = (float)TargetArmVector.Size();
					CurrentBlendState = ECollisionBlendState.BlendOut;
				}
				break;
			}
		}
	}

	private bool TraceCameraCollision(UTraceSphereElement trace, bool useNonForcedCollision, bool recordNonForcedHit = false)
	{
		if (!useNonForcedCollision)
		{
			return TraceElementCommon.Instance.SphereTrace(trace, "FightCameraLogicComponent_CheckCollision_Camera");
		}
		int num = ((UTraceBaseElement)trace).ActorsToIgnore.Num();
		try
		{
			for (int i = 0; i < 3; i++)
			{
				if (!TraceElementCommon.Instance.SphereTrace(trace, "FightCameraLogicComponent_CheckCollision_Camera"))
				{
					return false;
				}
				if (i == 2)
				{
					return true;
				}
				bool flag = false;
				UKuroHitResult hitResult = ((UTraceBaseElement)trace).HitResult;
				for (int j = 0; j < hitResult.GetHitCount(); j++)
				{
					AActor nonForcedCollisionActor = GetNonForcedCollisionActor(trace, j);
					if (nonForcedCollisionActor == null || IsTraceHitWater(trace, j))
					{
						continue;
					}
					if (recordNonForcedHit)
					{
						TraceElementCommon.Instance.GetHitLocation(hitResult, j, (IVector)(object)TmpVector);
						double num2 = Vector.DistSquared(CollisionStartLocation, TmpVector);
						if (num2 < NonForcedHitDistanceSquared)
						{
							NonForcedHitDistanceSquared = num2;
							NonForcedHitLocation.DeepCopy(TmpVector);
						}
					}
					((UTraceBaseElement)trace).ActorsToIgnore.Add(nonForcedCollisionActor);
					flag = true;
				}
				if (!flag)
				{
					return true;
				}
			}
			return false;
		}
		finally
		{
			for (int num3 = ((UTraceBaseElement)trace).ActorsToIgnore.Num() - 1; num3 >= num; num3--)
			{
				((UTraceBaseElement)trace).ActorsToIgnore.RemoveAt(num3);
			}
		}
	}

	private static AActor? GetNonForcedCollisionActor(UTraceSphereElement trace, int hitIndex)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		UKuroHitResult hitResult = ((UTraceBaseElement)trace).HitResult;
		AActor val = ((hitResult != null) ? hitResult.Actors.Get(hitIndex).Get() : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		WorldEntity? obj = ActorUtils.GetEntityByActor(val, showLog: false)?.Entity ?? ActorUtils.GetEntityByActor(val.GetOwner(), showLog: false)?.Entity;
		if (obj == null || ((Entity)obj).GetComponent<BaseTagComponent>()?.HasTag(NonForcedCollisionTagId) != true)
		{
			return null;
		}
		return val;
	}

	private CollisionResult CalculateForcedCollision(Vector armLocation, Vector cameraLocation, float desiredArmLength, float deltaTime, bool useNonForcedCollision)
	{
		bool isWaterSurfaceCollisionActive = IsWaterSurfaceCollisionActive;
		CheckMiddleCollision(armLocation, cameraLocation, isWaterSurfaceCollisionActive, useNonForcedCollision);
		CheckTwoSideCollision(armLocation, cameraLocation, isWaterSurfaceCollisionActive, useNonForcedCollision);
		IsCameraBlockedByWaterSurface = false;
		if (!isWaterSurfaceCollisionActive)
		{
			CheckWaterSurfaceCollision();
		}
		float collisionArmLength = GetCollisionArmLength(armLocation, CameraTargetLocation, desiredArmLength);
		UpdateBlendState(armLocation, cameraLocation);
		UpdateBlendLocation(armLocation, cameraLocation, deltaTime);
		PreviousForcedCollisionLocation.DeepCopy(CameraTargetLocation);
		float collisionArmLength2 = GetCollisionArmLength(armLocation, CameraTargetLocation, desiredArmLength);
		return new CollisionResult(PreviousForcedCollisionLocation, collisionArmLength2, collisionArmLength);
	}

	private CollisionResult? CalculateNonForcedCollision(Vector armLocation, float desiredArmLength, float deltaTime)
	{
		bool flag = NonForcedHitDistanceSquared < double.MaxValue;
		if (!flag && NonForcedArmLength < 0f)
		{
			return null;
		}
		if ((double)desiredArmLength <= 0.0001)
		{
			ResetNonForcedCollisionData();
			return null;
		}
		float num = (flag ? GetCollisionArmLength(armLocation, NonForcedHitLocation, desiredArmLength) : desiredArmLength);
		if (NonForcedArmLength < 0f)
		{
			Vector val = ((IsWaterSurfaceUpdating && HasEntityCollisionContext) ? PreviousEntityCollisionLocation : ViewCameraLocation);
			NonForcedArmLength = (float)Vector.Dist(armLocation, val);
		}
		NonForcedArmLength = Math.Min(NonForcedArmLength, desiredArmLength);
		NonForcedArmLength = ((NonForcedArmLength > num) ? Math.Max(num, NonForcedArmLength - ViewInSpeed * deltaTime) : Math.Min(num, NonForcedArmLength + ViewOutSpeed * deltaTime));
		if (!flag && NonForcedArmLength >= desiredArmLength)
		{
			ResetNonForcedCollisionData();
			return null;
		}
		CollisionArmDirection.Multiply((double)NonForcedArmLength, NonForcedCollisionLocation);
		NonForcedCollisionLocation.AdditionEqual(armLocation);
		return new CollisionResult(NonForcedCollisionLocation, NonForcedArmLength, num, isNonForced: true);
	}

	private float GetCollisionArmLength(Vector armLocation, Vector location, float desiredArmLength)
	{
		location.Subtraction(armLocation, TmpVector);
		return Math.Clamp((float)TmpVector.DotProduct(CollisionArmDirection), 0f, desiredArmLength);
	}

	private CollisionResult SelectCollisionResult(CollisionResult forcedResult, CollisionResult? nonForcedResult)
	{
		if (!IsCameraBlockedByWaterSurface && nonForcedResult.HasValue && (double)nonForcedResult.Value.OutputArmLength + 0.0001 < (double)forcedResult.OutputArmLength)
		{
			return nonForcedResult.Value;
		}
		return forcedResult;
	}

	private void UpdateCollisionInputState(CollisionResult forcedResult, CollisionResult selectedResult)
	{
		CanNonForcedCollisionUnblockYaw = selectedResult.IsNonForced && (CurrentBlendState != ECollisionBlendState.BlendIn || selectedResult.OutputArmLength <= forcedResult.TargetArmLength);
	}

	private void UpdateBlendLocation(Vector armLocation, Vector cameraLocation, float deltaTime)
	{
		if (!IsCameraBlockedByWaterSurface)
		{
			switch (CurrentBlendState)
			{
			case ECollisionBlendState.BlendIn:
			{
				float val2 = CurrentArmLength - ViewInSpeed * deltaTime;
				val2 = Math.Max(TargetArmLength, val2);
				cameraLocation.Subtraction(armLocation, ArmDirection);
				ArmDirection.Normalize(9.99999993922529E-09);
				ArmDirection.Multiply((double)val2, NewArmVector);
				armLocation.Addition(NewArmVector, CameraTargetLocation);
				break;
			}
			case ECollisionBlendState.BlendOut:
			{
				float val = CurrentArmLength + ViewOutSpeed * deltaTime;
				val = Math.Min(TargetArmLength, val);
				val = Math.Min(ViewMaxArmLength, val);
				cameraLocation.Subtraction(armLocation, ArmDirection);
				ArmDirection.Normalize(9.99999993922529E-09);
				ArmDirection.Multiply((double)val, NewArmVector);
				armLocation.Addition(NewArmVector, CameraTargetLocation);
				break;
			}
			case ECollisionBlendState.None:
				CameraTargetLocation.DeepCopy(cameraLocation);
				break;
			case ECollisionBlendState.Loop:
				break;
			}
		}
	}

	private void CheckInPlaceCollision(Vector cameraLocation)
	{
		IsInPlaceCollision = false;
		UKuroHitResult hitResult = ((UTraceBaseElement)CameraInPlaceSphereTrace).HitResult;
		if (hitResult != null)
		{
			hitResult.Clear();
		}
		((UTraceBaseElement)CameraInPlaceSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		CameraInPlaceSphereTrace.Radius = Camera.CurrentCollisionSize;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraInPlaceSphereTrace, (IVector)(object)cameraLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraInPlaceSphereTrace, (IVector)(object)cameraLocation);
		IsInPlaceCollision = TraceElementCommon.Instance.SphereTrace(CameraInPlaceSphereTrace, "FightCameraLogicComponent_CheckCollision_Camera_InPlace") && (!IsWaterSurfaceCollisionActive || !IsTraceHitWater(CameraInPlaceSphereTrace, 0));
	}

	private void UpdateInPlaceBlendState(Vector armLocation, Vector cameraLocation)
	{
		if (IsInPlaceCollision && IsMiddleCollision)
		{
			CurrentBlendState = ECollisionBlendState.Loop;
			return;
		}
		ECollisionBlendState currentBlendState = CurrentBlendState;
		if (currentBlendState != ECollisionBlendState.None && (uint)(currentBlendState - 1) <= 2u)
		{
			armLocation.Subtraction(PreviousBlendLocation, CurrentArmVector);
			armLocation.Subtraction(cameraLocation, TargetArmVector);
			CurrentArmLength = (float)CurrentArmVector.Size();
			TargetArmLength = (float)TargetArmVector.Size();
			if (CurrentBlendState == ECollisionBlendState.BlendOut && (CurrentArmLength >= TargetArmLength || CurrentArmLength >= ViewMaxArmLength))
			{
				CurrentBlendState = ECollisionBlendState.None;
			}
			else
			{
				CurrentBlendState = ECollisionBlendState.BlendOut;
			}
		}
	}

	private void SetDitherGroupEffect(ABaseCharacter actor, float ditherValue)
	{
		Entity? entityNoBlueprint = actor.GetEntityNoBlueprint();
		long? num = ((entityNoBlueprint == null) ? ((long?)null) : entityNoBlueprint.CheckGetComponent<CreatureDataComponent>()?.GetCreatureDataId());
		if (!num.HasValue)
		{
			return;
		}
		long valueOrDefault = num.GetValueOrDefault();
		if (valueOrDefault == 0L)
		{
			return;
		}
		IReadOnlyList<long> set = Camera.CameraModel.DitherEntityGroups.GetSet(valueOrDefault);
		if (set == null || set.Count == 0)
		{
			return;
		}
		foreach (long item in set)
		{
			EntityHandle entity = CreatureModel.Instance.GetEntity(item);
			if (entity == null || !entity.Valid)
			{
				continue;
			}
			WorldEntity? entity2 = entity.Entity;
			if (entity2 != null && ((ObjectBase)entity2).Valid)
			{
				AActor? obj = ((Entity)entity.Entity).CheckGetComponent<BaseActorComponent>()?.Owner;
				ABaseCharacter val = (ABaseCharacter)(object)((obj is ABaseCharacter) ? obj : null);
				if (val != null && IsCharacterRenderingType((AActor?)(object)val))
				{
					val.SetDitherEffect(ditherValue, ECharacterDitherType.Fight);
				}
			}
		}
	}

	private void UpdateNpcDither()
	{
		if (!IsCameraNpcDitherEnable() || !GmNpcDitherEnable)
		{
			if (DitheredNpcSet.Count <= 0)
			{
				return;
			}
			foreach (ABaseCharacter item in DitheredNpcSet)
			{
				if (((UnrealObject)item).IsValid())
				{
					SetDitherEffect(item, 1f, ECameraDitherType.CameraDither);
				}
			}
			DitheredNpcSet.Clear();
			return;
		}
		UpdateCameraCollisionRadius();
		UpdateCameraCollisionLocation();
		UKuroHitResult hitResult = ((UTraceBaseElement)CameraNpcSphereTrace).HitResult;
		if (hitResult != null)
		{
			hitResult.Clear();
		}
		((UTraceBaseElement)CameraNpcSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		CameraNpcSphereTrace.Radius = CameraCollisionRadius;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraNpcSphereTrace, (IVector)(object)FinalCameraLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraNpcSphereTrace, (IVector)(object)CameraCollisionLocation);
		bool flag = TraceElementCommon.Instance.SphereTrace(CameraNpcSphereTrace, "FightCameraLogicComponent_CheckCollision_Npc");
		int hitCount = ((UTraceBaseElement)CameraNpcSphereTrace).HitResult.GetHitCount();
		if (flag)
		{
			UpdateDitheredNpcDistance(((UTraceBaseElement)CameraNpcSphereTrace).HitResult);
			foreach (KeyValuePair<ABaseCharacter, float> item2 in DitheredNpcDistanceMap)
			{
				ABaseCharacter key = item2.Key;
				float value = item2.Value;
				if (IsCharacterIgnoreNpcDither(key))
				{
					SetDitherEffect(key, 1f, ECameraDitherType.CameraDither);
					continue;
				}
				float npcDitherValue = GetNpcDitherValue(key, value);
				SetDitherEffect(key, npcDitherValue, ECameraDitherType.CameraDither);
				int num = DitheredNpcSet.IndexOf(key);
				if (num != -1)
				{
					DitheredNpcSet.RemoveAt(num);
				}
				DitheredNpcSet.Add(key);
				_ = -1;
			}
		}
		for (int i = 0; i < DitheredNpcSet.Count - hitCount; i++)
		{
			ABaseCharacter actor = DitheredNpcSet[0];
			if (IsCharacterRenderingType((AActor?)(object)actor))
			{
				SetDitherEffect(actor, 1f, ECameraDitherType.CameraDither);
			}
			DitheredNpcSet.RemoveAt(0);
		}
	}

	private void UpdatePlayerXRayState(bool needXRay)
	{
		if (!IsPlayerXRayEnable)
		{
			Character?.CharacterActorComponent?.SetActorXRayState(enable: false);
		}
		else
		{
			Character?.CharacterActorComponent?.SetActorXRayState(needXRay);
		}
	}

	public void ResetAllNpcDither()
	{
		foreach (ABaseCharacter item in DitheredNpcSet)
		{
			if (((UnrealObject)item).IsValid())
			{
				SetDitherEffect(item, 1f, ECameraDitherType.CameraDither);
			}
		}
		DitheredNpcSet.Clear();
	}

	private void SetCollisionSize()
	{
		if (Camera.NearCollisionProbeSize <= Camera.CollisionProbeSize)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CollisionProbeSize", Camera.CollisionProbeSize);
			buffer[1] = ("NearCollisionProbeSize", Camera.NearCollisionProbeSize);
			instance.Error((ELogModule)29, (ELogAuthor)58, "CollisionSize数据错误:NearCollisionProbeSize <= this.CollisionProbeSize", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		CurrentCollisionDifferenceSize = Camera.NearCollisionProbeSize - Camera.CollisionProbeSize;
		float num = MathUtils.Instance.Clamp(Camera.CameraInputController.InputSpeedPercentage / Camera.CollisionSizePercentage, 0f, 1f);
		Camera.CurrentCollisionSize = CurrentCollisionDifferenceSize * num + Camera.CollisionProbeSize;
		Camera.CurrentCollisionSize = MathUtils.Instance.Clamp(Camera.CurrentCollisionSize, Camera.CurrentCollisionSize, Camera.NearCollisionProbeSize);
		if (CurrentBlendState != ECollisionBlendState.None)
		{
			Camera.CurrentCollisionSize = Camera.NearCollisionProbeSize;
		}
		if (ViewOverride != null)
		{
			Camera.CurrentCollisionSize = Math.Max(Camera.CurrentCollisionSize, ViewOverride.MinProbeRadius);
		}
	}

	private Vector ModifyLocation(Vector inLocation, Vector direction, float length)
	{
		direction.Multiply((double)length, TmpVector);
		inLocation.Addition(TmpVector, TmpVector);
		return TmpVector;
	}

	private bool SpecialUpdateBlend()
	{
		if (Camera.CameraDialogueController.State != EBlendState.None)
		{
			CurrentBlendState = (IsMiddleCollision ? ECollisionBlendState.Loop : ECollisionBlendState.None);
			return true;
		}
		if (GameModeModel.Instance.IsSilentLogin)
		{
			CurrentBlendState = ECollisionBlendState.None;
			return true;
		}
		if (BlendPauseType == ECameraBlendPauseType.Forever)
		{
			CurrentBlendState = (IsMiddleCollision ? ECollisionBlendState.Loop : ECollisionBlendState.None);
			return true;
		}
		if (BlendPauseType == ECameraBlendPauseType.ForOneFrame)
		{
			BlendPauseType = ECameraBlendPauseType.None;
			CurrentBlendState = (IsMiddleCollision ? ECollisionBlendState.Loop : ECollisionBlendState.None);
			return true;
		}
		return false;
	}

	private bool IsResetCamera(Vector armLocation, Vector cameraLocation, float currentDistance)
	{
		double num = armLocation.Subtraction(cameraLocation, TmpVector).SizeSquared();
		return (double)(currentDistance * currentDistance) > num;
	}

	private bool IsCharacterIgnoreNpcDither(ABaseCharacter character)
	{
		Entity entityNoBlueprint = character.GetEntityNoBlueprint();
		if (entityNoBlueprint == null || !((ObjectBase)entityNoBlueprint).Valid)
		{
			return false;
		}
		BaseTagComponent component = entityNoBlueprint.GetComponent<BaseTagComponent>();
		if (component != null && component.HasAnyTag((IEnumerable<int>)IgnoreNpcDitherTagList))
		{
			return true;
		}
		NpcPerformComponent component2 = entityNoBlueprint.GetComponent<NpcPerformComponent>();
		if (component2 != null && component2.IsNpcIgnoreCameraHide)
		{
			return true;
		}
		return false;
	}

	private void UpdateCameraCollisionRadius()
	{
		if (!MathUtils.Instance.IsNearlyZero((double)Camera.CameraModel.CameraDitherStartHideDistance, (double?)0.0001) && (!MathUtils.Instance.IsNearlyEqual((double)CurrentCameraDitherStartHideDistance, (double)Camera.CameraModel.CameraDitherStartHideDistance, (double?)null) || !MathUtils.Instance.IsNearlyEqual((double)CurrentCameraDitherFov, (double)ViewFov, (double?)null)))
		{
			CurrentCameraDitherStartHideDistance = Camera.CameraModel.CameraDitherStartHideDistance;
			CurrentCameraDitherFov = ViewFov;
			float currentCameraDitherStartHideDistance = CurrentCameraDitherStartHideDistance;
			float aspectRatio = Camera.CameraActor.CameraComponent.AspectRatio;
			double num = Math.Sin(MathUtils.Instance.VerticalFovToHorizontally((double)ViewFov, (double)aspectRatio) / 2.0 * 0.01745329238474369) * (double)currentCameraDitherStartHideDistance * 2.0;
			CameraCollisionRadius = (float)MathUtils.Instance.GetTriangleCircumradius((double)currentCameraDitherStartHideDistance, (double)currentCameraDitherStartHideDistance, num);
		}
	}

	private void UpdateCameraCollisionLocation()
	{
		Vector viewForward = ViewForward;
		viewForward.Normalize(9.99999993922529E-09);
		viewForward.Multiply((double)CameraCollisionRadius, TmpVector);
		FinalCameraLocation.Addition(TmpVector, CameraCollisionLocation);
	}

	private void UpdateDitheredNpcDistance(UKuroHitResult hitResult)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		int hitCount = hitResult.GetHitCount();
		DitheredNpcDistanceMap.Clear();
		for (int i = 0; i < hitCount; i++)
		{
			AActor val = hitResult.Actors.Get(i).Get();
			ABaseCharacter val2 = (ABaseCharacter)(object)((val is ABaseCharacter) ? val : null);
			if (!IsCharacterRenderingType((AActor?)(object)val2))
			{
				continue;
			}
			Entity? entityNoBlueprint = val2.GetEntityNoBlueprint();
			SModelConfig sModelConfig = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CreatureDataComponent>() : null)?.GetModelConfig();
			if (sModelConfig != null && sModelConfig.主角蓝透)
			{
				continue;
			}
			if (((ACharacter)val2).CapsuleComponent != null && ((UPrimitiveComponent)((ACharacter)val2).CapsuleComponent).GetCollisionObjectType() == TEnumAsByte<ECollisionChannel>.op_Implicit(KuroCollisionChannel.Vehicle))
			{
				Entity entityNoBlueprint2 = val2.GetEntityNoBlueprint();
				if (entityNoBlueprint2 == null || entityNoBlueprint2.GetComponent<MotorcycleActorComponent>() == null || VehicleModel.Instance.MaterialControllerHandles.Count > 0)
				{
					DitheredNpcSet.Remove(val2);
					continue;
				}
			}
			TraceElementCommon.Instance.GetImpactPoint(hitResult, i, (IVector)(object)TmpVector);
			float valueOrDefault = DitheredNpcDistanceMap.GetValueOrDefault(val2, 9999999f);
			double num = Vector.Dist(TmpVector, FinalCameraLocation);
			if (!(num >= (double)valueOrDefault))
			{
				DitheredNpcDistanceMap[val2] = (float)num;
			}
		}
	}

	private float GetNpcDitherValue(ABaseCharacter actor, float distance)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between I4 and Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between I4 and Unknown
		if (!((UnrealObject)actor).IsValid() || ((ACharacter)actor).CapsuleComponent == null)
		{
			return 1f;
		}
		float completeHideDistance = Camera.CompleteHideDistance;
		float startHideDistance = Camera.StartHideDistance;
		float startDitherValue = Camera.StartDitherValue;
		if (TEnumAsByte<ECollisionChannel>.op_Implicit(((UPrimitiveComponent)((ACharacter)actor).CapsuleComponent).GetCollisionObjectType()) == (int)KuroCollisionChannel.PawnMonster)
		{
			Entity? entityNoBlueprint = (actor as TsBaseCharacter).GetEntityNoBlueprint();
			CharacterActorComponent characterActorComponent = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CharacterActorComponent>() : null);
			if (characterActorComponent != null)
			{
				completeHideDistance = characterActorComponent.CompleteHideDistance;
				startHideDistance = characterActorComponent.StartHideDistance;
				startDitherValue = characterActorComponent.StartDitherValue;
			}
		}
		else if (TEnumAsByte<ECollisionChannel>.op_Implicit(((UPrimitiveComponent)((ACharacter)actor).CapsuleComponent).GetCollisionObjectType()) == (int)KuroCollisionChannel.Vehicle)
		{
			Entity? entityNoBlueprint2 = (actor as TsBaseVehicle).GetEntityNoBlueprint();
			VehicleActorComponent vehicleActorComponent = ((entityNoBlueprint2 != null) ? entityNoBlueprint2.GetComponent<VehicleActorComponent>() : null);
			if (vehicleActorComponent != null && vehicleActorComponent.StartHideDistance > 0f)
			{
				completeHideDistance = vehicleActorComponent.CompleteHideDistance;
				startHideDistance = vehicleActorComponent.StartHideDistance;
				startDitherValue = vehicleActorComponent.StartDitherValue;
			}
		}
		return MathUtils.Instance.RangeClamp(distance, completeHideDistance, startHideDistance, 0.01f, startDitherValue);
	}

	private int GetValidHitIndex(Vector startLocation, Vector endLocation, UKuroHitResult hitResult, bool useWaterSurfaceResolver)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		double znInGravityForDirect = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, startLocation);
		double znInGravityForDirect2 = GravityUtils.Instance.GetZnInGravityForDirect(GravityDirect, endLocation);
		if (!useWaterSurfaceResolver && znInGravityForDirect > znInGravityForDirect2)
		{
			return 0;
		}
		int result = -1;
		float num = 9999999f;
		int hitCount = hitResult.GetHitCount();
		for (int i = 0; i < hitCount; i++)
		{
			Nullable val = hitResult.Components?.Get(i);
			if (val.HasValue && val.GetValueOrDefault().IsValid(false, false))
			{
				TArray<int> itemArray = hitResult.ItemArray;
				int num2 = ((itemArray != null && i < itemArray.Num()) ? itemArray.Get(i) : 0);
				TraceElementCommon.Instance.GetImpactPoint(hitResult, i, (IVector)(object)TmpVector);
				float num3 = (float)Vector.DistSquared(TmpVector, startLocation);
				Nullable val2 = val;
				if ((!(UKuroCollisionLibrary.GetCollisionResponseToChannel(val2.HasValue ? TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val2.GetValueOrDefault()) : null, KuroCollisionChannel.Water, num2) == TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)2)) || (!useWaterSurfaceResolver && !(num3 <= CameraCollisionProbeSizeSquared))) && num3 < num)
				{
					num = num3;
					result = i;
				}
			}
		}
		return result;
	}

	private bool IsPlayerBlueStateEnable(UKuroHitResult hitResult)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int hitCount = hitResult.GetHitCount();
		for (int i = 0; i < hitCount; i++)
		{
			AActor val = hitResult.Actors.Get(i).Get();
			ABaseCharacter val2 = (ABaseCharacter)(object)((val is ABaseCharacter) ? val : null);
			if (IsCharacterRenderingType((AActor?)(object)val2))
			{
				Entity? entityNoBlueprint = val2.GetEntityNoBlueprint();
				SModelConfig sModelConfig = ((entityNoBlueprint != null) ? entityNoBlueprint.GetComponent<CreatureDataComponent>() : null)?.GetModelConfig();
				if (sModelConfig != null && sModelConfig.主角蓝透)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool TraceCheckPlayerLocation(Vector beginLocation, Vector endLocation, Vector outLocation)
	{
		((UTraceBaseElement)CameraSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
		CameraSphereTrace.Radius = Camera.CurrentCollisionSize;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)beginLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraSphereTrace, (IVector)(object)endLocation);
		if (TraceElementCommon.Instance.SphereTrace(CameraSphereTrace, "FightCameraLogicComponent_CheckCollision_Camera_Caught_PlayerLocation"))
		{
			TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)CameraSphereTrace).HitResult, 0, (IVector)(object)outLocation);
			return true;
		}
		return false;
	}

	public void SetCameraBlendPauseType(ECameraBlendPauseType pauseType)
	{
		BlendPauseType = pauseType;
		if (pauseType != ECameraBlendPauseType.None)
		{
			ResetNonForcedCollisionData();
		}
		if (pauseType == ECameraBlendPauseType.ForOneFrame)
		{
			ResetWaterSurfaceData();
		}
	}

	public static bool IsCharacterRenderingType(AActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return false;
		}
		if (actor is TsBaseCharacter tsBaseCharacter)
		{
			return CharacterModel.Instance.GetHandle(tsBaseCharacter.GetEntityIdNoBlueprint())?.Valid ?? false;
		}
		if (actor is TsBaseVehicle tsBaseVehicle)
		{
			return CharacterModel.Instance.GetHandle(tsBaseVehicle.GetEntityIdNoBlueprint())?.Valid ?? false;
		}
		return false;
	}

	public void LockCameraCollision(ECameraCollisionLockType lockType)
	{
		CameraCollisionLockingHandler.Lock(lockType);
		ResetNonForcedCollisionData();
	}

	public void UnlockCameraCollision(ECameraCollisionLockType lockType)
	{
		CameraCollisionLockingHandler.Unlock(lockType);
	}

	public bool IsCameraCollisionEnable()
	{
		return CameraCollisionLockingHandler.IsUnlocked();
	}

	public void LockCameraNpcDither(ENpcDitherLockType lockType)
	{
		NpcDitherLockingHandler.Lock(lockType);
	}

	public void UnlockCameraNpcDither(ENpcDitherLockType lockType)
	{
		NpcDitherLockingHandler.Unlock(lockType);
	}

	public bool IsCameraNpcDitherEnable()
	{
		return NpcDitherLockingHandler.IsUnlocked();
	}

	public bool GetIsMiddleCollision()
	{
		return IsMiddleCollision;
	}

	public bool CheckIsOcclusionDitherActiveActor(ABaseCharacter actor)
	{
		Entity? entityNoBlueprint = actor.GetEntityNoBlueprint();
		return ((entityNoBlueprint == null) ? null : entityNoBlueprint.GetComponent<CharacterActorComponent>()?.OcclusionDitherConfig)?.IsEnableOcclusionDither ?? false;
	}

	public bool CheckOcclusionDitherActive(ABaseCharacter actor)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (!IsActiveOcclusionDither)
		{
			return false;
		}
		Entity entityNoBlueprint = actor.GetEntityNoBlueprint();
		if (entityNoBlueprint == null || !((ObjectBase)entityNoBlueprint).Valid)
		{
			return false;
		}
		OcclusionDitherConfig occlusionDitherConfig = entityNoBlueprint.GetComponent<CharacterActorComponent>()?.OcclusionDitherConfig;
		Nullable val = occlusionDitherConfig?.IgnoreOcclusionDitherTag;
		if (val.HasValue)
		{
			FGameplayTag valueOrDefault = val.GetValueOrDefault();
			BaseTagComponent component = entityNoBlueprint.GetComponent<BaseTagComponent>();
			if (component != null && component.HasTag(GameplayTagExtensions.TagId(valueOrDefault)))
			{
				return false;
			}
		}
		return occlusionDitherConfig?.IsEnableOcclusionDither ?? false;
	}

	public void CalculateAllOcclusionDitherValue(float deltaTime)
	{
		foreach (KeyValuePair<ABaseCharacter, OcclusionDitherData> item in OcclusionDitherDataMap)
		{
			OcclusionDitherData value = item.Value;
			if (value != null)
			{
				float currentValue = value.CurrentValue;
				float targetOcclusionDitherValue = value.TargetOcclusionDitherValue;
				float targetCameraDitherValue = value.TargetCameraDitherValue;
				float interpSpeed = value.InterpSpeed;
				value.CurrentValue = MathUtils.Instance.Lerp(currentValue, Math.Min(targetOcclusionDitherValue, targetCameraDitherValue), interpSpeed * deltaTime);
			}
		}
	}

	public float GetActorInterpSpeed(ABaseCharacter actor)
	{
		Entity? entityNoBlueprint = actor.GetEntityNoBlueprint();
		return ((entityNoBlueprint == null) ? ((float?)null) : entityNoBlueprint.GetComponent<CharacterActorComponent>()?.OcclusionDitherConfig?.OcclusionDitherInterpSpeed) ?? 1f;
	}

	public void ResetAllOcclusionDither()
	{
		foreach (ABaseCharacter lastFrameActiveDitherActor in LastFrameActiveDitherActors)
		{
			if (OcclusionDitherDataMap.TryGetValue(lastFrameActiveDitherActor, out OcclusionDitherData value))
			{
				value.TargetCameraDitherValue = 1f;
				value.TargetOcclusionDitherValue = 1f;
			}
		}
		LastFrameActiveDitherActors.Clear();
		WaitRemoveActorList.Clear();
	}

	public void SetOcclusionDitherTargetValue(ABaseCharacter actor, float targetOcclusionDitherValue)
	{
		if (!OcclusionDitherDataMap.TryGetValue(actor, out OcclusionDitherData value))
		{
			value = new OcclusionDitherData
			{
				CurrentValue = 1f,
				TargetCameraDitherValue = 1f,
				TargetOcclusionDitherValue = 1f,
				InterpSpeed = GetActorInterpSpeed(actor)
			};
			OcclusionDitherDataMap[actor] = value;
		}
		value.TargetOcclusionDitherValue = targetOcclusionDitherValue;
		LastFrameActiveDitherActors.Add(actor);
	}

	public void SetCameraDitherTargetValue(ABaseCharacter actor, float targetCameraDitherValue)
	{
		if (!OcclusionDitherDataMap.TryGetValue(actor, out OcclusionDitherData value))
		{
			value = new OcclusionDitherData
			{
				CurrentValue = 1f,
				TargetCameraDitherValue = 1f,
				TargetOcclusionDitherValue = 1f,
				InterpSpeed = GetActorInterpSpeed(actor)
			};
			OcclusionDitherDataMap[actor] = value;
		}
		value.TargetCameraDitherValue = targetCameraDitherValue;
		LastFrameActiveDitherActors.Add(actor);
	}

	private void UpdateOcclusionDither()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (!IsActiveOcclusionDither)
		{
			return;
		}
		UKuroHitResult hitResult = ((UTraceBaseElement)CameraPlayerSphereTrace).HitResult;
		int hitCount = hitResult.GetHitCount();
		for (int i = 0; i < hitCount; i++)
		{
			TWeakObjectPtr<AActor> val = hitResult.Actors.Get(i);
			AActor val2 = val.Get();
			if (val2 == null || !((UnrealObject)val2).IsValid())
			{
				continue;
			}
			UPrimitiveComponent val3 = hitResult.Components.Get(i).Get();
			if ((val3 == null || !((UActorComponent)val3).ComponentHasTag(TagIgnoreOcclusionDither)) && IsCharacterRenderingType(val.Get()))
			{
				AActor val4 = val.Get();
				ABaseCharacter val5 = (ABaseCharacter)(object)((val4 is ABaseCharacter) ? val4 : null);
				if (val5 != null && CheckOcclusionDitherActive(val5))
				{
					Entity? entityNoBlueprint = val5.GetEntityNoBlueprint();
					SetOcclusionDitherTargetValue(val5, ((entityNoBlueprint == null) ? null : entityNoBlueprint.GetComponent<CharacterActorComponent>()?.OcclusionDitherConfig)?.OcclusionDitherValue ?? 1f);
				}
			}
		}
	}

	private void SetAllDitherValue()
	{
		foreach (KeyValuePair<ABaseCharacter, OcclusionDitherData> item in OcclusionDitherDataMap)
		{
			ABaseCharacter key = item.Key;
			OcclusionDitherData value = item.Value;
			if (IsCharacterRenderingType((AActor?)(object)key))
			{
				float currentValue = value.CurrentValue;
				if (value.TargetCameraDitherValue >= 1f && value.TargetOcclusionDitherValue >= 1f && MathUtils.Instance.IsNearlyEqual((double)currentValue, 1.0, (double?)0.0001))
				{
					key.SetDitherEffect(1f, ECharacterDitherType.Fight);
					SetDitherGroupEffect(key, 1f);
					WaitRemoveActorList.Add(key);
				}
				else
				{
					key.SetDitherEffect(currentValue, ECharacterDitherType.Fight);
					SetDitherGroupEffect(key, currentValue);
				}
			}
			else
			{
				WaitRemoveActorList.Add(key);
			}
		}
		foreach (ABaseCharacter waitRemoveActor in WaitRemoveActorList)
		{
			OcclusionDitherDataMap.Remove(waitRemoveActor);
		}
	}

	private void SetDitherEffect(ABaseCharacter actor, float ditherValue, ECameraDitherType ditherType)
	{
		if (CheckIsOcclusionDitherActiveActor(actor))
		{
			switch (ditherType)
			{
			case ECameraDitherType.OcclusionDither:
				SetOcclusionDitherTargetValue(actor, ditherValue);
				break;
			case ECameraDitherType.CameraDither:
				SetCameraDitherTargetValue(actor, ditherValue);
				break;
			}
		}
		else
		{
			actor.SetDitherEffect(ditherValue, ECharacterDitherType.Fight);
			SetDitherGroupEffect(actor, ditherValue);
		}
	}

	private void TraceElementBetweenCameraAndPlayer(Vector armLocation)
	{
		if (IsPlayerXRayEnable || IsActiveOcclusionDither)
		{
			UKuroHitResult hitResult = ((UTraceBaseElement)CameraPlayerSphereTrace).HitResult;
			if (hitResult != null)
			{
				hitResult.Clear();
			}
			((UTraceBaseElement)CameraPlayerSphereTrace).WorldContextObject = (UObject)(object)GlobalData.World;
			CameraPlayerSphereTrace.Radius = 20f;
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)CameraPlayerSphereTrace, (IVector)(object)FinalCameraLocation);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)CameraPlayerSphereTrace, (IVector)(object)armLocation);
			IsHitSomethingBetweenCameraAndPlayer = TraceElementCommon.Instance.SphereTrace(CameraPlayerSphereTrace, "FightCameraLogicComponent_CheckCollision_Player");
		}
	}

	public void SetCameraCollisionMode(ECameraCollisionMode mode)
	{
		if (CollisionMode != mode)
		{
			CollisionMode = mode;
			ResetBlendData();
		}
	}

	public void SetViewOverride(CameraCollisionViewOverride? viewOverride)
	{
		if (ViewOverride != viewOverride)
		{
			ViewOverride = viewOverride;
			ResetBlendData();
		}
	}

	public void RemoveAiControlCharacterFromIgnoreList(TsBaseCharacter character)
	{
		RemoveIgnoreActor(CameraNpcSphereTrace, (AActor)(object)character);
		RemoveIgnoreActor(CameraPlayerSphereTrace, (AActor)(object)character);
	}

	private static void RemoveIgnoreActor(UTraceSphereElement trace, AActor actor)
	{
		for (int num = ((UTraceBaseElement)trace).ActorsToIgnore.Num() - 1; num >= 0; num--)
		{
			if (((UTraceBaseElement)trace).ActorsToIgnore.Get(num) == actor)
			{
				((UTraceBaseElement)trace).ActorsToIgnore.RemoveAt(num);
			}
		}
	}

	static CameraCollision()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
	}
}
