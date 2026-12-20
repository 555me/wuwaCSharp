using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.NewWorld.SceneItem;
using UnrealEngine;

public class SplineMoveParams
{
	private const float MAX_OFFSET_INCREASE = 100000f;

	private const float HEIGHT_LIMIT = 100000f;

	public int Id;

	public ISplineMovePattern? Config;

	public Entity? Entity;

	public bool AllowInherit;

	public bool MarkInherited;

	public USplineComponent? Spline;

	private float CurrentMaxOffsetInternal;

	private float CurrentMaxOffsetSquaredInternal;

	public ESplineMovePattern Type;

	public float MaxOffsetDist;

	public bool OnlyForward;

	private bool PositiveMoveInternal;

	public float InputLimitAngle;

	public float InputLimitCos;

	public float InputLimitSin;

	public float LayerVerticalLimit = 100000f;

	public float AutoExitSplineDist;

	public bool UseSplineGravity;

	public Nullable AdjustFacingType;

	public string? ConfigDaPath;

	public bool IsAdaptiveClimbInput;

	public bool IsDisableStopAnim;

	public bool IsAllowEarlyExitClimb;

	public float AdjustFacingLimit;

	public UCurveFloat? AdjustFacingLimitCurve;

	public CurveBase EdgeLimitCurve = (CurveBase)(object)CurveUtils.DefaultLinear;

	public bool IsDelayClear;

	public double EarliestLeaveTime;

	public bool NeedLimitSoarTransform;

	public float MaxSoarSplineSpeed;

	public float SoarFriction;

	public float SoarSprintLimit;

	public float AdjustFacingLimitPitchSin = (float)Math.Sin(1.0471975803375244);

	public float PredictDist = 2000f;

	public float InputCorrectionBaseAngle = 30f;

	public UCurveFloat? InputCorrectionCurve;

	public float AutoDriveStandbyTime;

	public bool AutoSprint;

	public bool DisableAutoForward;

	public UAutopilotRoute? AutopilotRoute;

	public int CurrentRouteIndex;

	protected readonly List<float> KeyOfAutopilotRoute = new List<float>();

	public float FlightStartHalfWidth;

	public float FlightEndHalfWidth;

	public bool FlightInBand;

	public float CurrentMaxOffset
	{
		get
		{
			return CurrentMaxOffsetInternal;
		}
		set
		{
			CurrentMaxOffsetInternal = value;
			CurrentMaxOffsetSquaredInternal = value * value;
		}
	}

	public float CurrentMaxOffsetSquared => CurrentMaxOffsetSquaredInternal;

	public bool OnlyPositiveMove
	{
		get
		{
			if (!OnlyForward)
			{
				return PositiveMoveInternal;
			}
			return true;
		}
	}

	public void InitBase(int id, ISplineMovePattern config, Entity entity)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected I4, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Invalid comparison between Unknown and I4
		//IL_0629: Unknown result type (might be due to invalid IL or missing references)
		//IL_062f: Invalid comparison between Unknown and I4
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Invalid comparison between Unknown and I4
		//IL_0186: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Invalid comparison between Unknown and I4
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Expected Obj, but got Unknown
		Id = id;
		Config = config;
		Entity = entity;
		Type = config.Type;
		MaxOffsetDist = config.MaxOffsetDistance.GetValueOrDefault();
		OnlyForward = config.IsOneWay == true;
		AutoExitSplineDist = config.AutoExitDistance.GetValueOrDefault();
		UseSplineGravity = config.DynamicGravity == true;
		LayerVerticalLimit = config.LayerVerticalLimit ?? 100000f;
		ESplineMovePattern type = config.Type;
		float autoDriveStandbyTime;
		switch ((int)type)
		{
		case 1:
			InputLimitAngle = ((IRacingTrackMove)((config is IRacingTrackMove) ? config : null)).DirectionAngleLimit;
			InputLimitCos = (float)Math.Cos(InputLimitAngle * ((float)Math.PI / 180f));
			InputLimitSin = (float)Math.Sin(InputLimitAngle * ((float)Math.PI / 180f));
			break;
		case 2:
			InputLimitAngle = ((ISlideTrackMove)((config is ISlideTrackMove) ? config : null)).DirectionAngleLimit;
			EdgeLimitCurve = (CurveBase)new PowerCurve3(new float[1] { ((ISlideTrackMove)((config is ISlideTrackMove) ? config : null)).EdgeLimitCurveFactor });
			break;
		case 0:
		{
			IPathLineFacingType facingConfig = ((IPathLineMove)((config is IPathLineMove) ? config : null)).FacingConfig;
			AdjustFacingType = ((facingConfig != null) ? new Nullable(facingConfig.Type) : ((Nullable)null));
			if (((IPathLineMove)((config is IPathLineMove) ? config : null)).FacingConfig != null)
			{
				EPathLineFacingType type2 = ((IPathLineMove)((config is IPathLineMove) ? config : null)).FacingConfig.Type;
				if ((int)type2 != 0)
				{
					if ((int)type2 == 1)
					{
						IPathLineFacingType facingConfig2 = ((IPathLineMove)((config is IPathLineMove) ? config : null)).FacingConfig;
						AdjustFacingLimit = ((IPathLineFacingCustomDirection)((facingConfig2 is IPathLineFacingCustomDirection) ? facingConfig2 : null)).Yaw;
					}
				}
				else
				{
					IPathLineFacingType facingConfig3 = ((IPathLineMove)((config is IPathLineMove) ? config : null)).FacingConfig;
					AdjustFacingLimit = ((IPathLineFacingCurrentDirection)((facingConfig3 is IPathLineFacingCurrentDirection) ? facingConfig3 : null)).YawOffset.GetValueOrDefault();
				}
			}
			ConfigDaPath = ((IPathLineMove)((config is IPathLineMove) ? config : null)).SplineMoveConfigDaPath;
			IsAdaptiveClimbInput = ((IPathLineMove)((config is IPathLineMove) ? config : null)).IsAdaptiveClimbInput == true;
			IsDisableStopAnim = ((IPathLineMove)((config is IPathLineMove) ? config : null)).IsDisableStopAnim == true;
			IsAllowEarlyExitClimb = ((IPathLineMove)((config is IPathLineMove) ? config : null)).IsAllowEarlyExitClimb == true;
			break;
		}
		case 3:
		{
			EntityHandle? entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(id);
			object obj;
			if (entityByPbDataId == null)
			{
				obj = null;
			}
			else
			{
				WorldEntity? entity2 = entityByPbDataId.Entity;
				obj = ((entity2 != null) ? ((Entity)entity2).GetComponent<SceneItemWindPipelineComponent>() : null);
			}
			SceneItemWindPipelineComponent sceneItemWindPipelineComponent = (SceneItemWindPipelineComponent)obj;
			if (sceneItemWindPipelineComponent?.SplineData != null)
			{
				MaxSoarSplineSpeed = sceneItemWindPipelineComponent.SplineData.SpeedLimit;
				MaxOffsetDist = sceneItemWindPipelineComponent.SplineData.MovableRadius;
				SoarFriction = sceneItemWindPipelineComponent.SplineData.Resistance;
				SoarSprintLimit = sceneItemWindPipelineComponent.SplineData.SprintSpeedLimit;
			}
			else
			{
				MaxSoarSplineSpeed = 3000f;
				SoarFriction = 0.5f;
				SoarSprintLimit = 0f;
			}
			NeedLimitSoarTransform = ((IAirPassageMove)((config is IAirPassageMove) ? config : null)).Limit != null;
			if (((IAirPassageMove)((config is IAirPassageMove) ? config : null)).Limit != null)
			{
				InputLimitAngle = ((IAirPassageMove)((config is IAirPassageMove) ? config : null)).Limit.DirectionAngleLimit;
				EdgeLimitCurve = (CurveBase)new PowerCurve3(new float[1] { ((IAirPassageMove)((config is IAirPassageMove) ? config : null)).Limit.EdgeLimitCurveFactor });
			}
			break;
		}
		case 4:
		{
			if (MaxOffsetDist <= 0f)
			{
				MaxOffsetDist = 1f;
			}
			AdjustFacingLimit = ((((IMotorcycleTrack)((config is IMotorcycleTrack) ? config : null)).ForwardAngleLimit >= 0f) ? ((IMotorcycleTrack)((config is IMotorcycleTrack) ? config : null)).ForwardAngleLimit : 180f);
			if (((IMotorcycleTrack)((config is IMotorcycleTrack) ? config : null)).LongitudinalAngleLimit.HasValue)
			{
				AdjustFacingLimitPitchSin = (float)Math.Sin((float)Math.PI / 180f * ((IMotorcycleTrack)((config is IMotorcycleTrack) ? config : null)).LongitudinalAngleLimit.Value);
			}
			if (((IMotorcycleTrack)((config is IMotorcycleTrack) ? config : null)).CorrectionPredictionDistance.HasValue)
			{
				PredictDist = ((IMotorcycleTrack)((config is IMotorcycleTrack) ? config : null)).CorrectionPredictionDistance.Value;
			}
			else
			{
				PredictDist = 2000f;
			}
			InputCorrectionBaseAngle = ((IMotorcycleTrack)((config is IMotorcycleTrack) ? config : null)).InputCorrectionBaseAngle ?? 30f;
			if (((IMotorcycleTrack)((config is IMotorcycleTrack) ? config : null)).ForwardAngleLimitCurve != null)
			{
				AdjustFacingLimitCurve = ResourceSystem.Instance.Load<UCurveFloat>(((IMotorcycleTrack)((config is IMotorcycleTrack) ? config : null)).ForwardAngleLimitCurve, "js_undefined");
			}
			InputCorrectionCurve = ResourceSystem.Instance.Load<UCurveFloat>(((IMotorcycleTrack)((config is IMotorcycleTrack) ? config : null)).InputCorrectionCurve, "js_undefined");
			IAutomaticDrive automaticDrive = ((IMotorcycleTrack)((config is IMotorcycleTrack) ? config : null)).AutomaticDrive;
			if (automaticDrive != null)
			{
				_ = automaticDrive.StandbyTime;
				if (true)
				{
					autoDriveStandbyTime = ((IMotorcycleTrack)((config is IMotorcycleTrack) ? config : null)).AutomaticDrive.StandbyTime;
					goto IL_0487;
				}
			}
			autoDriveStandbyTime = -1f;
			goto IL_0487;
		}
		case 5:
		{
			if (!config.MaxOffsetDistance.HasValue)
			{
				EntityHandle? entityByPbDataId2 = CreatureModel.Instance.GetEntityByPbDataId(id);
				object obj2;
				if (entityByPbDataId2 == null)
				{
					obj2 = null;
				}
				else
				{
					WorldEntity? entity3 = entityByPbDataId2.Entity;
					obj2 = ((entity3 != null) ? ((Entity)entity3).GetComponent<SceneItemWindPipelineComponent>() : null);
				}
				SceneItemWindPipelineComponent sceneItemWindPipelineComponent2 = (SceneItemWindPipelineComponent)obj2;
				if (sceneItemWindPipelineComponent2?.SplineData != null)
				{
					MaxOffsetDist = sceneItemWindPipelineComponent2.SplineData.MovableRadius;
				}
			}
			IMechaAirPassageMove val2 = (IMechaAirPassageMove)(object)((config is IMechaAirPassageMove) ? config : null);
			AdjustFacingLimit = ((val2.ForwardAngleLimit >= 0f) ? val2.ForwardAngleLimit : 180f);
			PredictDist = val2.CorrectionPredictionDistance ?? 2000f;
			InputCorrectionBaseAngle = val2.InputCorrectionBaseAngle ?? 30f;
			if (val2.ForwardAngleLimitCurve != null)
			{
				AdjustFacingLimitCurve = ResourceSystem.Instance.Load<UCurveFloat>(val2.ForwardAngleLimitCurve, "js_undefined");
			}
			InputCorrectionCurve = ResourceSystem.Instance.Load<UCurveFloat>(val2.InputCorrectionCurve, "js_undefined");
			break;
		}
		case 6:
			{
				IPetalGrabMove val = (IPetalGrabMove)(object)((config is IPetalGrabMove) ? config : null);
				if (val != null)
				{
					IPetalGrabMoveLinear controlType = val.ControlType;
					if (controlType != null)
					{
						FlightStartHalfWidth = Math.Max(0, controlType.StartHalfWidth);
						FlightEndHalfWidth = Math.Max(0, controlType.EndHalfWidth);
						MaxOffsetDist = FlightStartHalfWidth;
					}
				}
				OnlyForward = true;
				if (AutoExitSplineDist <= 0f)
				{
					AutoExitSplineDist = 0.0001f;
				}
				FlightInBand = false;
				break;
			}
			IL_0487:
			AutoDriveStandbyTime = autoDriveStandbyTime;
			DisableAutoForward = ((IMotorcycleTrack)((config is IMotorcycleTrack) ? config : null)).DisableAutoForward == true;
			break;
		}
		CurrentMaxOffset = MaxOffsetDist + 100000f;
		if ((int)Type == 3 || (int)Type == 5)
		{
			EarliestLeaveTime = Time.Instance.NowSeconds + 1.0;
		}
		else if ((int)Type == 4 && UseSplineGravity)
		{
			EarliestLeaveTime = Time.Instance.NowSeconds + 0.5;
		}
		else
		{
			EarliestLeaveTime = Time.Instance.NowSeconds;
		}
	}

	public void InitByAutoPilotRoute(UAutopilotRoute route, Entity entity)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Id = -1;
		Entity = entity;
		AutopilotRoute = route;
		Spline = route.RoadSpline;
		Type = (ESplineMovePattern)4;
		CurrentMaxOffset = 0f;
		UpdateRouteParamsByIndex(0);
		CurrentMaxOffset += 100000f;
		OnlyForward = false;
		PositiveMoveInternal = true;
		LayerVerticalLimit = 100000f;
		AdjustFacingLimit = 180f;
		AdjustFacingLimitPitchSin = (float)Math.Sin(1.0471975803375244);
		PredictDist = 2000f;
		AdjustFacingLimitCurve = null;
		InputCorrectionCurve = null;
		EarliestLeaveTime = Time.Instance.NowSeconds;
		int num = route.RoadSegmentInfos.Num();
		for (int i = 0; i < num; i++)
		{
			FRoadSegmentInfo val = route.RoadSegmentInfos.Get(i);
			KeyOfAutopilotRoute.Add(val.StartKey);
		}
	}

	public void UpdateParamsByTimeKey(float timeKey)
	{
		if (AutopilotRoute == null)
		{
			return;
		}
		int num = 0;
		int num2 = KeyOfAutopilotRoute.Count;
		while (num2 - num > 1)
		{
			int num3 = num + num2 >> 1;
			if (KeyOfAutopilotRoute[num3] <= timeKey)
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
		}
		UpdateRouteParamsByIndex(num);
	}

	protected void UpdateRouteParamsByIndex(int index)
	{
		CurrentRouteIndex = index;
		UKuroRoadway roadInfo = AutopilotRoute.RoadSegmentInfos.Get(index).RoadInfo;
		MaxOffsetDist = roadInfo.Width / 2;
		AutoSprint = MathUtils.Instance.IsNearlyEqual((double)roadInfo.PavedRoadConfig, 2.0, (double?)null);
		if (MaxOffsetDist <= 0f)
		{
			MaxOffsetDist = 1f;
		}
		CurrentMaxOffset = Math.Max(CurrentMaxOffset, MaxOffsetDist);
	}

	public void UpdateFlightHalfWidth(float progress)
	{
		float maxOffsetDist = MaxOffsetDist;
		MaxOffsetDist = Math.Max(0f, FlightStartHalfWidth + (FlightEndHalfWidth - FlightStartHalfWidth) * progress);
		if (!FlightInBand && CurrentMaxOffset <= maxOffsetDist + 1f)
		{
			FlightInBand = true;
		}
		if (FlightInBand)
		{
			CurrentMaxOffset = MaxOffsetDist;
		}
	}

	public void EnableParams(bool enable)
	{
		if ((Spline == null) & enable)
		{
			Spline = GameSplineModel.Instance.LoadAndGetSplineComponent(Id, ((ObjectBase)Entity).Id, EIdType.EntityId);
		}
		else if (Spline != null && !enable)
		{
			GameSplineModel.Instance.ReleaseSpline(Id, ((ObjectBase)Entity).Id, EIdType.EntityId);
			Spline = null;
		}
		if (!enable)
		{
			Clear();
		}
	}

	public void Clear()
	{
		if (AutopilotRoute != null && !MarkInherited)
		{
			AutopilotRoute.Clear();
		}
	}
}
