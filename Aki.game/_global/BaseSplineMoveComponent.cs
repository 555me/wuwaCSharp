using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.Common;
using UnrealEngine;

public class BaseSplineMoveComponent : EntityComponent
{
	public const int INVALID_TIME_KEY = -1;

	public const int AUTO_PILOT_ROUTE_ID = -1;

	protected BaseActorComponent? ActorComp;

	protected BaseTagComponent? TagComp;

	protected int? DisableKey;

	protected readonly Dictionary<int, SplineMoveParams> SplineMoveParamsMap = new Dictionary<int, SplineMoveParams>();

	protected readonly List<int> SplineStack = new List<int>();

	protected SplineMoveParams? CurrentSplineMoveParamsInternal;

	private bool IsPositiveMovingInternal = true;

	public float SplineTimeKey;

	public Vector SplineDirection = Vector.Create();

	public Vector SplineLocation = Vector.Create();

	protected Quat SplineQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected float LastTimeKey = -1f;

	protected Vector LastSplineLocation = Vector.Create();

	protected Vector LastSplineDirection = Vector.Create();

	protected bool AllowInherit;

	protected bool InheritThisFrame;

	protected Vector LastLocation = Vector.Create();

	protected Vector TargetLocation = Vector.Create();

	protected Quat TargetRotation = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected Vector OffsetVector = Vector.Create();

	public bool IsDebug;

	protected Vector TmpVector = Vector.Create();

	protected Vector TmpVector1 = Vector.Create();

	protected Vector TmpVector2 = Vector.Create();

	protected Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected Quat TmpQuat1 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	protected Rotator TmpRotator = Rotator.Create();

	private bool CacheNeedUpdateSplineGravityLeave;

	public ESplineMovePattern CurrentSplineMoveType
	{
		get
		{
			//IL_0010: Unknown result type (might be due to invalid IL or missing references)
			if (CurrentSplineMoveParamsInternal == null)
			{
				return (ESplineMovePattern)0;
			}
			return CurrentSplineMoveParamsInternal.Type;
		}
	}

	public SplineMoveParams? CurrentSplineMoveParams => CurrentSplineMoveParamsInternal;

	public bool IsPositiveMoving
	{
		get
		{
			return IsPositiveMovingInternal;
		}
		protected set
		{
			if (IsPositiveMovingInternal != value)
			{
				IsPositiveMovingInternal = value;
				OnPositiveMovingChanged();
			}
		}
	}

	protected virtual bool Using3d => false;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected virtual void OnPositiveMovingChanged()
	{
	}

	protected override bool OnStart()
	{
		DisableKey = ((EntityComponent)this).Disable("[SplineMoveComponent.OnStart] 默认Disable");
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		TagComp = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.TeleportChangeLocation, OnTeleportWrapper);
		return true;
	}

	protected override void OnTick(float delta)
	{
		SplineMoveParams currentSplineMoveParams = CurrentSplineMoveParams;
		if (currentSplineMoveParams == null)
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)6, "Tick in No SplineMove!", default(ReadOnlySpan<(string, object)>));
			DisableKey = ((EntityComponent)this).Disable("[SplineMoveComponent.OnTick] this.CurrentSplineMoveParams为false");
			return;
		}
		if (!SplineMoveParamsMap.ContainsKey(currentSplineMoveParams.Id) && currentSplineMoveParams.EarliestLeaveTime <= Time.Instance.NowSeconds)
		{
			if (currentSplineMoveParams.IsDelayClear)
			{
				currentSplineMoveParams.EnableParams(enable: false);
			}
			if (!SelectNextSplineMove())
			{
				return;
			}
		}
		UpdateSplineLocationAndDirection();
		UpdateLastSplineLocationAndDirection();
		float deltaSeconds = delta * 0.001f;
		PositionAdjust(SplineTimeKey, deltaSeconds);
		InputAdjust();
		CheckAutoExitCurrentSpline();
		LastLocation.DeepCopy(TargetLocation);
		LastTimeKey = SplineTimeKey;
		UpdateSplineGravity(ESplineGravityUpdateType.Update);
	}

	protected override bool OnEnd()
	{
		ClearSplineMoveParams();
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.TeleportChangeLocation, OnTeleportWrapper);
		return true;
	}

	protected virtual void PositionAdjust(float timeKey, float deltaSeconds)
	{
		PositionAdjustCommon(timeKey, deltaSeconds);
	}

	protected virtual void PositionAdjustCommon(float timeKey, float deltaSeconds)
	{
		TargetLocation.DeepCopy(ActorComp.ActorLocationProxy);
		TargetRotation.DeepCopy(ActorComp.ActorQuatProxy);
		CheckAndLimitOnlyForwardMove();
		LimitLocation();
		LimitRotation();
		MoveToTargetLocationAndRotation(deltaSeconds);
	}

	protected void LimitLocation()
	{
		SplineMoveParams currentSplineMoveParamsInternal = CurrentSplineMoveParamsInternal;
		SplineLocation.Subtraction(TargetLocation, OffsetVector);
		SplineQuat.UnRotateVector(OffsetVector, OffsetVector);
		OffsetVector.X = 0.0;
		float currentMaxOffset = CurrentSplineMoveParamsInternal.CurrentMaxOffset;
		if (currentMaxOffset < 0f)
		{
			return;
		}
		double num = 0.0;
		if (Using3d)
		{
			num = OffsetVector.Size();
			if (num > (double)currentMaxOffset)
			{
				OffsetVector.Multiply((num - (double)currentMaxOffset) / num, TmpVector);
				SplineQuat.RotateVector(TmpVector, TmpVector);
				TargetLocation.AdditionEqual(TmpVector);
			}
		}
		else
		{
			OffsetVector.Z = 0.0;
			num = Math.Abs(OffsetVector.Y);
			if (num > (double)currentMaxOffset)
			{
				TmpVector.Set(0.0, (double)Math.Sign(OffsetVector.Y) * (num - (double)currentMaxOffset), 0.0);
				SplineQuat.RotateVector(TmpVector, TmpVector);
				TargetLocation.AdditionEqual(TmpVector);
			}
		}
		currentSplineMoveParamsInternal.CurrentMaxOffset = (float)Math.Max(currentSplineMoveParamsInternal.MaxOffsetDist, Math.Min(currentSplineMoveParamsInternal.CurrentMaxOffset, num));
	}

	protected virtual void LimitRotation()
	{
	}

	protected virtual void MoveToTargetLocationAndRotation(float deltaSeconds)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Vector.DistSquared(ActorComp.ActorLocationProxy, TargetLocation) > 1E-08;
		bool flag2 = !TargetRotation.Equals(ActorComp.ActorQuatProxy, 0.0001f);
		if (flag || flag2)
		{
			if (!flag2)
			{
				ActorComp.SetActorLocation(TargetLocation.ToUeVector(false), "样条移动", sweep: false);
			}
			else if (!flag)
			{
				ActorComp.SetActorRotation(TargetRotation.Rotator(TmpRotator).ToUeRotator(), "样条移动", sweep: false);
			}
			else
			{
				ActorComp.SetActorLocationAndRotation(TargetLocation.ToUeVector(false), TargetRotation.Rotator(TmpRotator).ToUeRotator(), "样条移动");
			}
		}
	}

	protected bool CheckAndLimitOnlyForwardMove()
	{
		ActorComp.ActorLocationProxy.Subtraction(LastLocation, TmpVector);
		bool flag = TmpVector.DotProduct(SplineDirection) > 0.0;
		if (!CurrentSplineMoveParamsInternal.OnlyForward | flag)
		{
			return false;
		}
		LastLocation.Subtraction(TargetLocation, OffsetVector);
		double num = SplineDirection.DotProduct(OffsetVector);
		SplineDirection.Multiply(num, TmpVector);
		TargetLocation.AdditionEqual(TmpVector);
		return true;
	}

	protected virtual void InputAdjust()
	{
	}

	public void StartSplineMove(int id, ISplineMovePattern config, bool allowInherit = false)
	{
		if (StartMoveConditionCheck(id, config))
		{
			SplineMoveParams splineMoveParams = new SplineMoveParams();
			splineMoveParams.InitBase(id, config, ((EntityComponent)this).Entity);
			splineMoveParams.AllowInherit = allowInherit;
			StartSplineMoveInternal(splineMoveParams);
		}
	}

	public void InheritStartSplineMove(SplineMoveParams splineMoveParams)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Invalid comparison between Unknown and I4
		if (StartMoveConditionCheck(splineMoveParams.Id, splineMoveParams.Config))
		{
			SplineMoveParams splineMoveParams2 = new SplineMoveParams();
			if (splineMoveParams.Id == -1 && (int)splineMoveParams.Type == 4)
			{
				splineMoveParams2.InitByAutoPilotRoute(splineMoveParams.AutopilotRoute, ((EntityComponent)this).Entity);
			}
			else
			{
				splineMoveParams2.InitBase(splineMoveParams.Id, splineMoveParams.Config, ((EntityComponent)this).Entity);
			}
			splineMoveParams.MarkInherited = true;
			splineMoveParams2.AllowInherit = true;
			StartSplineMoveInternal(splineMoveParams2);
		}
	}

	public void StartSplineMoveWithAutoPilotRoute(UAutopilotRoute autoPilotRoute)
	{
		SplineMoveParams splineMoveParams = new SplineMoveParams();
		splineMoveParams.InitByAutoPilotRoute(autoPilotRoute, ((EntityComponent)this).Entity);
		StartSplineMoveInternal(splineMoveParams);
	}

	public virtual void StartSplineMoveInternal(SplineMoveParams config)
	{
		int id = config.Id;
		if (DisableKey.HasValue)
		{
			((EntityComponent)this).Enable((int?)DisableKey.Value, "SplineMoveComponent.StartSplineMoveInternal");
			DisableKey = null;
			OnSplineMoveEnable(id, config);
		}
		AddSplineMoveParams(id, config);
		SelectNextSplineMove();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Spline Id", id);
		buffer[1] = ("Actor", ActorComp.Owner);
		buffer[2] = ("StackCount", SplineStack.Count);
		instance.Info((ELogModule)85, (ELogAuthor)6, "StartSplineMove", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void EndSplineMove(int id)
	{
		if (EndMoveConditionCheck(id))
		{
			bool flag = CurrentSplineMoveParamsInternal.EarliestLeaveTime > Time.Instance.NowSeconds;
			RemoveSplineMoveParams(id, flag);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("Spline Id", id);
			buffer[1] = ("Actor", ActorComp.Owner);
			buffer[2] = ("StackCount", SplineStack.Count);
			instance.Info((ELogModule)85, (ELogAuthor)6, "EndSplineMove", (ReadOnlySpan<(string, object)>)buffer);
			if (!flag)
			{
				SelectNextSplineMove();
			}
		}
	}

	public void EndSplineMoveForAutoPilot()
	{
		EndSplineMove(-1);
	}

	public void ForceStopSplineMove()
	{
		if (!DisableKey.HasValue)
		{
			DisableKey = ((EntityComponent)this).Disable("SplineMoveComponent.ForceStopSplineMove");
			OnSplineMoveDisable();
		}
		CurrentSplineMoveParamsInternal = null;
		ClearSplineMoveParams();
	}

	public virtual bool IsPlannerMove()
	{
		return true;
	}

	protected virtual bool StartMoveConditionCheck(int id, ISplineMovePattern config)
	{
		if (SplineStack.Count > 0 && SplineStack[SplineStack.Count - 1] == id)
		{
			return false;
		}
		return true;
	}

	protected virtual bool EndMoveConditionCheck(int id)
	{
		if (!SplineMoveParamsMap.ContainsKey(id))
		{
			return false;
		}
		return true;
	}

	protected bool SelectNextSplineMove()
	{
		OnSelectNextSplineMoveBegin();
		if (SplineStack.Count > 0)
		{
			SplineMoveParams currentSplineMoveParamsInternal = SplineMoveParamsMap[SplineStack[SplineStack.Count - 1]];
			CurrentSplineMoveParamsInternal = currentSplineMoveParamsInternal;
			UpdateSplineLocationAndDirection();
		}
		else
		{
			if (!DisableKey.HasValue)
			{
				DisableKey = ((EntityComponent)this).Disable("[SplineMoveComponent.EndSplineMove] 没有下一个SplineMove");
				OnSplineMoveDisable();
			}
			CurrentSplineMoveParamsInternal = null;
		}
		OnSelectNextSplineMoveEnd();
		return CurrentSplineMoveParams != null;
	}

	protected void AddSplineMoveParams(int id, SplineMoveParams config)
	{
		if (!SplineMoveParamsMap.ContainsKey(id))
		{
			config.EnableParams(enable: true);
			SplineMoveParamsMap[id] = config;
		}
		SplineStack.Add(id);
	}

	protected void RemoveSplineMoveParams(int id, bool bDelayClear)
	{
		if (SplineMoveParamsMap.TryGetValue(id, out SplineMoveParams value))
		{
			if (!bDelayClear)
			{
				value.EnableParams(enable: false);
			}
			value.IsDelayClear = bDelayClear;
		}
		SplineMoveParamsMap.Remove(id);
		while (SplineStack.Count > 0 && !SplineMoveParamsMap.ContainsKey(SplineStack[SplineStack.Count - 1]))
		{
			SplineStack.RemoveAt(SplineStack.Count - 1);
		}
	}

	protected void ClearSplineMoveParams()
	{
		foreach (int key in SplineMoveParamsMap.Keys)
		{
			GameSplineModel.Instance.ReleaseSpline(key, ((ObjectBase)((EntityComponent)this).Entity).Id, EIdType.EntityId);
		}
		SplineMoveParamsMap.Clear();
		SplineStack.Clear();
	}

	protected virtual void OnSplineMoveEnable(int id, SplineMoveParams config)
	{
	}

	protected virtual void OnSplineMoveDisable()
	{
	}

	protected virtual void OnSelectNextSplineMoveBegin()
	{
		CacheNeedUpdateSplineGravityLeave = CurrentSplineMoveParams?.UseSplineGravity ?? false;
	}

	protected virtual void OnSelectNextSplineMoveEnd()
	{
		LastLocation.DeepCopy(ActorComp.ActorLocationProxy);
		LastSplineDirection.DeepCopy(SplineDirection);
		LastSplineLocation.DeepCopy(SplineLocation);
		LastTimeKey = -1f;
		SplineMoveParams? currentSplineMoveParams = CurrentSplineMoveParams;
		if (currentSplineMoveParams != null && currentSplineMoveParams.UseSplineGravity)
		{
			UpdateSplineGravity(ESplineGravityUpdateType.Enter);
		}
		else if (CacheNeedUpdateSplineGravityLeave)
		{
			UpdateSplineGravity(ESplineGravityUpdateType.Leave);
		}
	}

	protected virtual void UpdateSplineLocationAndDirection()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		USplineComponent spline = CurrentSplineMoveParams.Spline;
		float num = 0f;
		FVectorDouble val;
		if (CurrentSplineMoveParams.UseSplineGravity || Using3d)
		{
			val = ActorComp.ActorLocationProxy.ToUeVector(false);
			num = spline.D_FindInputKeyClosestToWorldLocation(ref val);
		}
		else
		{
			val = ActorComp.ActorLocationProxy.ToUeVector(false);
			num = spline.D_FindInputKeyClosestToWorldLocationInGravity(ref val, ActorComp.ActorGravityDirectProxy.ToUeVectorOld(), CurrentSplineMoveParams.LayerVerticalLimit);
		}
		SplineTimeKey = num;
		Vector splineLocation = SplineLocation;
		val = spline.D_GetLocationAtSplineInputKey(num, (ESplineCoordinateSpace)1);
		splineLocation.FromUeVector(ref val);
		Vector splineDirection = SplineDirection;
		FVector directionAtSplineInputKey = spline.GetDirectionAtSplineInputKey(num, (ESplineCoordinateSpace)1);
		val = FVectorDouble.op_Implicit(ref directionAtSplineInputKey);
		splineDirection.DeepCopy(ref val);
		if (CurrentSplineMoveParams.OnlyForward || CurrentSplineMoveParams.OnlyPositiveMove)
		{
			IsPositiveMoving = true;
		}
		else
		{
			Vector actorForwardProxy = ActorComp.ActorForwardProxy;
			double num2 = SplineDirection.DotProduct(actorForwardProxy);
			IsPositiveMoving = num2 >= 0.0;
		}
		if (IsPlannerMove())
		{
			GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, SplineDirection);
		}
		SplineDirection.Normalize(9.99999993922529E-09);
		ActorComp.ActorGravityDirectProxy.UnaryNegation(TmpVector);
		if (IsPositiveMoving)
		{
			TmpVector1.DeepCopy(SplineDirection);
		}
		else
		{
			SplineDirection.UnaryNegation(TmpVector1);
		}
		if (Using3d)
		{
			MathUtils.Instance.LookRotationForwardFirst(TmpVector1, TmpVector, (object)SplineQuat);
		}
		else
		{
			MathUtils.Instance.LookRotationUpFirst(TmpVector1, TmpVector, (object)SplineQuat);
		}
	}

	protected void UpdateLastSplineLocationAndDirection()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (LastTimeKey != -1f)
		{
			USplineComponent spline = CurrentSplineMoveParamsInternal.Spline;
			Vector lastSplineLocation = LastSplineLocation;
			FVectorDouble val = spline.D_GetLocationAtSplineInputKey(LastTimeKey, (ESplineCoordinateSpace)1);
			lastSplineLocation.FromUeVector(ref val);
			Vector lastSplineDirection = LastSplineDirection;
			FVector directionAtSplineInputKey = spline.GetDirectionAtSplineInputKey(LastTimeKey, (ESplineCoordinateSpace)1);
			lastSplineDirection.FromUeVector(ref directionAtSplineInputKey);
			if (IsPlannerMove())
			{
				GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, LastSplineDirection);
			}
			LastSplineDirection.Normalize(9.99999993922529E-09);
		}
	}

	protected void OnTeleportWrapper()
	{
		if (SplineMoveParamsMap.Count != 0 || SplineStack.Count != 0)
		{
			OnTeleportChangeLocation();
		}
	}

	protected void OnTeleportChangeLocation()
	{
		LastLocation.DeepCopy(ActorComp.ActorLocationProxy);
		LastSplineDirection.DeepCopy(SplineDirection);
		LastSplineLocation.DeepCopy(SplineLocation);
		LastTimeKey = -1f;
	}

	protected virtual void UpdateSplineGravity(ESplineGravityUpdateType type)
	{
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		BaseGravityComponent component = ((EntityComponent)this).Entity.GetComponent<BaseGravityComponent>();
		switch (type)
		{
		case ESplineGravityUpdateType.Leave:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("Spline Id", CurrentSplineMoveParams?.Id);
			buffer[1] = ("Actor", ActorComp.Owner);
			instance.Info((ELogModule)85, (ELogAuthor)6, "ResetSpline MoveGravity", (ReadOnlySpan<(string, object)>)buffer);
			component?.StopGravityByPriority(1, clearGround: true, CalcGravitySwitchSmoothTime(component.GetActiveGravityDirect(), component.GetDefaultGravityDirect()));
			break;
		}
		case ESplineGravityUpdateType.Enter:
		{
			SplineMoveParams? currentSplineMoveParams2 = CurrentSplineMoveParams;
			if (currentSplineMoveParams2 != null && currentSplineMoveParams2.UseSplineGravity)
			{
				Vector tmpVector2 = TmpVector;
				FVector upVectorAtSplineInputKey = CurrentSplineMoveParams.Spline.GetUpVectorAtSplineInputKey(SplineTimeKey, (ESplineCoordinateSpace)1);
				FVectorDouble val = FVectorDouble.op_Implicit(ref upVectorAtSplineInputKey);
				tmpVector2.DeepCopy(ref val);
				TmpVector.UnaryNegation(TmpVector);
				component?.SetGravityByPriority(1, (IVector)(object)TmpVector, clearGround: true, CalcGravitySwitchSmoothTime(component.GetActiveGravityDirect(), TmpVector));
			}
			break;
		}
		default:
		{
			SplineMoveParams? currentSplineMoveParams = CurrentSplineMoveParams;
			if (currentSplineMoveParams != null && currentSplineMoveParams.UseSplineGravity)
			{
				Vector tmpVector = TmpVector;
				FVector upVectorAtSplineInputKey = CurrentSplineMoveParams.Spline.GetUpVectorAtSplineInputKey(SplineTimeKey, (ESplineCoordinateSpace)1);
				FVectorDouble val = FVectorDouble.op_Implicit(ref upVectorAtSplineInputKey);
				tmpVector.DeepCopy(ref val);
				TmpVector.UnaryNegation(TmpVector);
				component?.SetGravityByPriority(1, (IVector)(object)TmpVector, clearGround: true, -1f, withoutRotate: false, clearInput: false);
			}
			break;
		}
		}
	}

	protected float CalcGravitySwitchSmoothTime(Vector from, Vector to)
	{
		SplineMoveParams? currentSplineMoveParams = CurrentSplineMoveParams;
		float? num;
		if (currentSplineMoveParams == null)
		{
			num = null;
		}
		else
		{
			ISplineMovePattern? config = currentSplineMoveParams.Config;
			num = ((config != null) ? config.GravitySwitchAngularVelocity : ((float?)null));
		}
		float? num2 = num;
		if (!num2.HasValue || num2 <= 0f)
		{
			return -1f;
		}
		return (float)(Math.Acos(MathUtils.Instance.Clamp(from.DotProduct(to), -1.0, 1.0)) * 57.295780181884766 / (double?)num2 * 1000.0).Value;
	}

	protected void CheckAutoExitCurrentSpline()
	{
		if (CurrentSplineMoveParams.AutoExitSplineDist <= 0f)
		{
			return;
		}
		USplineComponent spline = CurrentSplineMoveParams.Spline;
		float distanceAlongSplineAtSplineInputKey = spline.GetDistanceAlongSplineAtSplineInputKey(SplineTimeKey);
		if (IsPositiveMoving)
		{
			float distanceAlongSplineAtSplineInputKey2 = spline.GetDistanceAlongSplineAtSplineInputKey((float)spline.GetNumberOfSplinePoints());
			if (distanceAlongSplineAtSplineInputKey > distanceAlongSplineAtSplineInputKey2 - CurrentSplineMoveParams.AutoExitSplineDist)
			{
				EndSplineMove(CurrentSplineMoveParams.Id);
			}
		}
		else if (distanceAlongSplineAtSplineInputKey < CurrentSplineMoveParams.AutoExitSplineDist)
		{
			EndSplineMove(CurrentSplineMoveParams.Id);
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BaseSplineMoveComponent baseSplineMoveComponent = (BaseSplineMoveComponent)(object)componentTemplate;
		if (baseSplineMoveComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (baseSplineMoveComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		DisableKey = baseSplineMoveComponent.DisableKey;
		if (baseSplineMoveComponent.SplineMoveParamsMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineMoveParamsMap), "SplineMoveParamsMap"))
		{
			return false;
		}
		if (baseSplineMoveComponent.SplineStack != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineStack), "SplineStack"))
		{
			return false;
		}
		if (baseSplineMoveComponent.CurrentSplineMoveParamsInternal == null)
		{
			CurrentSplineMoveParamsInternal = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentSplineMoveParamsInternal), "CurrentSplineMoveParamsInternal"))
		{
			return false;
		}
		IsPositiveMovingInternal = baseSplineMoveComponent.IsPositiveMovingInternal;
		SplineTimeKey = baseSplineMoveComponent.SplineTimeKey;
		if (baseSplineMoveComponent.SplineDirection == null)
		{
			SplineDirection = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineDirection), "SplineDirection"))
		{
			return false;
		}
		if (baseSplineMoveComponent.SplineLocation == null)
		{
			SplineLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineLocation), "SplineLocation"))
		{
			return false;
		}
		if (baseSplineMoveComponent.SplineQuat == null)
		{
			SplineQuat = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineQuat), "SplineQuat"))
		{
			return false;
		}
		LastTimeKey = baseSplineMoveComponent.LastTimeKey;
		if (baseSplineMoveComponent.LastSplineLocation == null)
		{
			LastSplineLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastSplineLocation), "LastSplineLocation"))
		{
			return false;
		}
		if (baseSplineMoveComponent.LastSplineDirection == null)
		{
			LastSplineDirection = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastSplineDirection), "LastSplineDirection"))
		{
			return false;
		}
		AllowInherit = baseSplineMoveComponent.AllowInherit;
		InheritThisFrame = baseSplineMoveComponent.InheritThisFrame;
		if (baseSplineMoveComponent.LastLocation == null)
		{
			LastLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastLocation), "LastLocation"))
		{
			return false;
		}
		if (baseSplineMoveComponent.TargetLocation == null)
		{
			TargetLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetLocation), "TargetLocation"))
		{
			return false;
		}
		if (baseSplineMoveComponent.TargetRotation == null)
		{
			TargetRotation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TargetRotation), "TargetRotation"))
		{
			return false;
		}
		if (baseSplineMoveComponent.OffsetVector == null)
		{
			OffsetVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OffsetVector), "OffsetVector"))
		{
			return false;
		}
		IsDebug = baseSplineMoveComponent.IsDebug;
		if (baseSplineMoveComponent.TmpVector == null)
		{
			TmpVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector), "TmpVector"))
		{
			return false;
		}
		if (baseSplineMoveComponent.TmpVector1 == null)
		{
			TmpVector1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector1), "TmpVector1"))
		{
			return false;
		}
		if (baseSplineMoveComponent.TmpVector2 == null)
		{
			TmpVector2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpVector2), "TmpVector2"))
		{
			return false;
		}
		if (baseSplineMoveComponent.TmpQuat == null)
		{
			TmpQuat = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat), "TmpQuat"))
		{
			return false;
		}
		if (baseSplineMoveComponent.TmpQuat1 == null)
		{
			TmpQuat1 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpQuat1), "TmpQuat1"))
		{
			return false;
		}
		if (baseSplineMoveComponent.TmpRotator == null)
		{
			TmpRotator = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TmpRotator), "TmpRotator"))
		{
			return false;
		}
		CacheNeedUpdateSplineGravityLeave = baseSplineMoveComponent.CacheNeedUpdateSplineGravityLeave;
		return true;
	}
}
