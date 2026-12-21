using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.NewWorld.Character.Common.Capability;
using CSharpScript.Game.NewWorld.Character.Common.Component.Move;
using UnrealEngine;

public class CharacterWalkOnWaterComponent : EntityComponent
{
	private const float COS_EIGHTY = 0.173f;

	private const string PROFILE_DETECT_WATER_DEPTH = "CharacterWalkOnWaterComponent_DetectWaterDepth";

	private const string PROFILE_DETECT_WATER_UP_BLOCK = "CharacterWalkOnWaterComponent_WaterUpBlock";

	private const int ENTER_WALK_ON_WATER_DEPTH = 4;

	private const int PRE_FRAME_POSITION_MAX_DISTANCE = 1000;

	private const int PRE_FRAME_POSITION_MAX_DISTANCE_SQUARED = 1000000;

	private const int UP_TO_WATER_SURFACE_SPEED = 500;

	private const int CHECK_IN_GROUND_INTERVAL = 1000;

	private const int FIVE_HUNDRED_TO_FIND_SURFACE = 1000;

	private const int WALK_ON_WATER_HALF_HEIGHT_OFFSET = 3;

	private const int WALK_ON_WATER_RADIUS_OFFSET = 20;

	private const int WALK_ON_WATER_MOVEDIR_OFFSET = 3;

	private const int MODEL_BUFFER_TIME_LENGTH = 300;

	private const float SHALLOW_WATER_THRESOLD = 1.5f;

	private int freeWaterStateTag = GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.冻结水面"];

	public bool IsDebug;

	private UTraceLineElement? WaterUpTrace;

	private UTraceSphereElement? GroundTrace;

	private UTraceSphereElement? WaterTrace;

	private UTraceSphereElement? WaterEdgeTrace;

	private CharacterActorComponent? ActorComp;

	private BaseTagComponent? TagComp;

	private CharacterMoveComponent? MoveComp;

	private CharacterUnifiedStateComponent? StateComp;

	private CharacterFloatingComponent? FloatingComp;

	private ITagTask? OnGameplayTagNewOrRemove;

	private ITagTask? OnBattleBubbleTagAddOrRemove;

	private ITagTask? OnBattleBubbleTagAddOrRemoveForRequestCollision;

	private ITagTask? OnFreezeWaterTagAddOrRemove;

	public bool IsActive;

	private float CharacterHalfHeight;

	private Vector? TempVector;

	private Vector? TempVector2;

	private Vector? TempStartPoint;

	private Vector? TempEndPoint;

	private float Depth;

	private float OriginMaxSpeed;

	private readonly Vector PrePlayerLocation = Vector.Create();

	private Vector? TempNormalPoint;

	public EWalkOnWaterStage WalkOnWaterStage;

	public EWaterDepthType WaterDepthType;

	private Nullable OriginChannelResponse;

	private bool InChangeStateProcess;

	private EWalkOnWaterStage? CacheWalkOnWaterStage;

	private float WaterHeight;

	private readonly HashSet<string> WalkOnWaterSet = new HashSet<string>();

	private int DisableKey;

	private TMap<string, bool> EnableCollisionRequests = new TMap<string, bool>();

	private WaterDetectedCapability? FreezeWaterRenderCapability;

	private WaterDetectedCapability? MovementTrailCollisionCapability;

	private readonly List<WaterDetectedCapability> GameCapabilities = new List<WaterDetectedCapability>();

	private UKuroEnviInteractionComponent? InteractionComp;

	private bool WaterDetected;

	private readonly Vector WaterNormal = Vector.Create();

	private readonly Vector WaterImpactPoint = Vector.Create();

	private float StartUpZ;

	private double UpTime;

	private float CheckInGroundTime = 1000f;

	private static int PlayerInBattleBubbleTagId => GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.水下战斗区域开启.处于区域内部"];

	public override Type[] Dependencies => new Type[3]
	{
		typeof(CharacterActorComponent),
		typeof(CharacterMoveComponent),
		typeof(BaseTagComponent)
	};

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.GetComponent<CharacterActorComponent>();
		BaseTagComponent component = ((EntityComponent)this).Entity.GetComponent<BaseTagComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		TagComp = component;
		CharacterMoveComponent component2 = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		if (component2 == null || !((EntityComponent)component2).Valid)
		{
			return false;
		}
		WalkOnWaterStage = EWalkOnWaterStage.None;
		MoveComp = component2;
		StateComp = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		FloatingComp = ((EntityComponent)this).Entity.GetComponent<CharacterFloatingComponent>();
		CharacterHalfHeight = ActorComp.HalfHeight + 3f;
		CreateTempVector();
		RegisterEvent();
		InitTraceElements();
		OriginChannelResponse = TEnumAsByte<ECollisionResponse>.op_Implicit(((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).GetCollisionResponseToChannel(KuroCollisionChannel.KuroWater));
		if (CheckPerformanceOptimizationCondition())
		{
			((EntityComponent)this).Disable("场景性能优化禁用水上行走");
			UnregisterEvent();
			IsActive = false;
		}
		return true;
	}

	private bool CanEnterWalkOnWater()
	{
		if (TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不会入水"]))
		{
			return !TagComp.HasTag(PlayerInBattleBubbleTagId);
		}
		return false;
	}

	private bool CheckPerformanceOptimizationCondition()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		int? num;
		if (!config.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.InstSubType;
		}
		return num == 27;
	}

	protected override bool OnEnd()
	{
		UnregisterEvent();
		OnBattleBubbleTagAddOrRemoveForRequestCollision?.EndTask();
		ClearTempVector();
		foreach (WaterDetectedCapability gameCapability in GameCapabilities)
		{
			gameCapability.Deactivate();
		}
		GameCapabilities.Clear();
		return true;
	}

	protected override void OnEnable()
	{
		PrePlayerLocation.DeepCopy(ActorComp.ActorLocationProxy);
	}

	protected override void OnDisable(string reason)
	{
		SetWalkOnWaterStage(EWalkOnWaterStage.None);
	}

	private void RegisterEvent()
	{
		OnGameplayTagNewOrRemove = TagComp.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不会入水"], OnStateTagsChanged);
		OnBattleBubbleTagAddOrRemove = TagComp.ListenForTagAddOrRemove(PlayerInBattleBubbleTagId, OnBattleBubbleTagChanged);
		OnBattleBubbleTagAddOrRemoveForRequestCollision = TagComp.ListenForTagAddOrRemove(PlayerInBattleBubbleTagId, OnBattleBubbleTagChangedForCollisionRequest);
		SetWalkOnWaterEnable(CanEnterWalkOnWater(), "水上行走初始化");
		OnFreezeWaterTagChanged(freeWaterStateTag, TagComp.HasTag(freeWaterStateTag));
		OnFreezeWaterTagAddOrRemove = TagComp.ListenForTagAddOrRemove(freeWaterStateTag, OnFreezeWaterTagChanged);
		EventSystem.Instance.AddWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnMoveStateChange);
		EventSystem.Instance.AddWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.AddWithTarget<float>(((EntityComponent)this).Entity, EEventName.CustomMoveWalkOnWater, ReceiveWalkOnWaterEvent);
		EventSystem.Instance.AddWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChanged);
		EventSystem.Instance.AddWithTarget<Entity, float, float, bool>(((EntityComponent)this).Entity, EEventName.OnCharacterCapsuleChanged, OnCharacterCapsuleChanged);
		EventSystem.Instance.Add<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
	}

	private void UnregisterEvent()
	{
		OnGameplayTagNewOrRemove.EndTask();
		OnBattleBubbleTagAddOrRemove?.EndTask();
		EventSystem.Instance.RemoveWithTarget<Entity, bool>(((EntityComponent)this).Entity, EEventName.RoleOnStateInherit, OnStateInherit);
		EventSystem.Instance.RemoveWithTarget<float>(((EntityComponent)this).Entity, EEventName.CustomMoveWalkOnWater, ReceiveWalkOnWaterEvent);
		EventSystem.Instance.RemoveWithTarget<ECharMoveState, ECharMoveState>(((EntityComponent)this).Entity, EEventName.CharOnUnifiedMoveStateChanged, OnMoveStateChange);
		EventSystem.Instance.RemoveWithTarget<ECharPositionState, ECharPositionState>(((EntityComponent)this).Entity, EEventName.CharOnPositionStateChanged, OnPositionStateChanged);
		EventSystem.Instance.RemoveWithTarget<Entity, float, float, bool>(((EntityComponent)this).Entity, EEventName.OnCharacterCapsuleChanged, OnCharacterCapsuleChanged);
		EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
	}

	private void CreateTempVector()
	{
		TempVector = Vector.Create(0.0, 0.0, 0.0);
		TempVector2 = Vector.Create(0.0, 0.0, 0.0);
		TempStartPoint = Vector.Create(0.0, 0.0, 0.0);
		TempEndPoint = Vector.Create(0.0, 0.0, 0.0);
		TempNormalPoint = Vector.Create(0.0, 0.0, 0.0);
	}

	private void ClearTempVector()
	{
		TempVector = null;
		TempVector2 = null;
		TempStartPoint = null;
		TempEndPoint = null;
		TempNormalPoint = null;
	}

	private void InitTraceElements()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Expected Obj, but got Unknown
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d5: Expected Obj, but got Unknown
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_0245: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		WaterTrace = new UTraceSphereElement();
		((UTraceBaseElement)WaterTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		WaterTrace.Radius = 3f;
		((UTraceBaseElement)WaterTrace).bIgnoreSelf = true;
		((UTraceBaseElement)WaterTrace).bIsSingle = true;
		((UTraceBaseElement)WaterTrace).SetDrawDebugTrace((EDrawDebugTrace)(IsDebug ? 1 : 0));
		((UTraceBaseElement)WaterTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)WaterTrace, _003CCharacterWalkOnWaterComponent_003EFF096F69A2837D2CDA7523166AE83A46BA9B4E363B82D7E806D54E74C1F5B702F__CharacterSwimUtils.DebugColor3);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)WaterTrace, _003CCharacterWalkOnWaterComponent_003EFF096F69A2837D2CDA7523166AE83A46BA9B4E363B82D7E806D54E74C1F5B702F__CharacterSwimUtils.DebugColor4);
		WaterEdgeTrace = new UTraceSphereElement();
		((UTraceBaseElement)WaterEdgeTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		WaterEdgeTrace.Radius = ActorComp.Radius + 20f;
		((UTraceBaseElement)WaterEdgeTrace).bIgnoreSelf = true;
		((UTraceBaseElement)WaterEdgeTrace).bIsSingle = true;
		((UTraceBaseElement)WaterEdgeTrace).SetDrawDebugTrace((EDrawDebugTrace)(IsDebug ? 1 : 0));
		((UTraceBaseElement)WaterEdgeTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Water);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)WaterEdgeTrace, _003CCharacterWalkOnWaterComponent_003EFF096F69A2837D2CDA7523166AE83A46BA9B4E363B82D7E806D54E74C1F5B702F__CharacterSwimUtils.DebugColor1);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)WaterEdgeTrace, _003CCharacterWalkOnWaterComponent_003EFF096F69A2837D2CDA7523166AE83A46BA9B4E363B82D7E806D54E74C1F5B702F__CharacterSwimUtils.DebugColor2);
		WaterUpTrace = new UTraceLineElement();
		((UTraceBaseElement)WaterUpTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		((UTraceBaseElement)WaterUpTrace).bIgnoreSelf = true;
		((UTraceBaseElement)WaterUpTrace).bIsSingle = true;
		((UTraceBaseElement)WaterUpTrace).SetDrawDebugTrace((EDrawDebugTrace)(IsDebug ? 1 : 0));
		((UTraceBaseElement)WaterUpTrace).SetTraceTypeQuery(KuroTraceTypeQuery.Visible);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)WaterUpTrace, _003CCharacterWalkOnWaterComponent_003EFF096F69A2837D2CDA7523166AE83A46BA9B4E363B82D7E806D54E74C1F5B702F__CharacterSwimUtils.DebugColor3);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)WaterUpTrace, _003CCharacterWalkOnWaterComponent_003EFF096F69A2837D2CDA7523166AE83A46BA9B4E363B82D7E806D54E74C1F5B702F__CharacterSwimUtils.DebugColor4);
		GroundTrace = new UTraceSphereElement();
		((UTraceBaseElement)GroundTrace).WorldContextObject = (UObject)(object)ActorComp.Actor;
		GroundTrace.Radius = 3f;
		((UTraceBaseElement)GroundTrace).bIgnoreSelf = true;
		((UTraceBaseElement)GroundTrace).bIsSingle = false;
		((UTraceBaseElement)GroundTrace).SetDrawDebugTrace((EDrawDebugTrace)(IsDebug ? 1 : 0));
		((UTraceBaseElement)GroundTrace).SetTraceTypeQuery(KuroTraceTypeQuery.IkGround);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)GroundTrace, _003CCharacterWalkOnWaterComponent_003EFF096F69A2837D2CDA7523166AE83A46BA9B4E363B82D7E806D54E74C1F5B702F__CharacterSwimUtils.DebugColor1);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)GroundTrace, _003CCharacterWalkOnWaterComponent_003EFF096F69A2837D2CDA7523166AE83A46BA9B4E363B82D7E806D54E74C1F5B702F__CharacterSwimUtils.DebugColor2);
	}

	private void AddFreezeWaterCapabilities()
	{
		if (GameCapabilities.Count > 0)
		{
			return;
		}
		CharacterActorComponent? actorComp = ActorComp;
		if (actorComp == null)
		{
			return;
		}
		AActor? owner = actorComp.Owner;
		if (((owner != null) ? new bool?(((UnrealObject)owner).IsValid()) : ((bool?)null)) != true)
		{
			return;
		}
		string text = ConfigCommonParamById.GetStringConfig("FeixueTrailCollisionAsset") ?? string.Empty;
		UKuroTrailCollisionAsset val = ResourceSystem.Instance.Load<UKuroTrailCollisionAsset>(text, "js_undefined");
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Error((ELogModule)85, (ELogAuthor)73, "CharacterWalkOnWaterComponent: kuroTrailCollisionAsset is invalid", new ReadOnlySpan<(string, object)>(("path", (object)text)));
			return;
		}
		FreezeWaterRenderCapability = new FreezeWaterRenderCapability(ActorComp.Owner, val);
		GameCapabilities.Add(FreezeWaterRenderCapability);
		foreach (WaterDetectedCapability gameCapability in GameCapabilities)
		{
			gameCapability.Activate();
		}
	}

	private float GetMaxSpeed(ECharMoveState state)
	{
		return state switch
		{
			ECharMoveState.Walk => MoveComp.WalkSpeed, 
			ECharMoveState.Run => MoveComp.RunSpeed, 
			ECharMoveState.Sprint => MoveComp.SprintSpeed, 
			_ => 0f, 
		};
	}

	private void OnMoveStateChange(ECharMoveState oldMoveState, ECharMoveState newMoveState)
	{
		if (WalkOnWaterStage == EWalkOnWaterStage.UpToWaterSurface && GetMaxSpeed(newMoveState) > 0f)
		{
			MoveComp.CharacterMovement.MaxCustomMovementSpeed = GetMaxSpeed(newMoveState);
		}
	}

	private void ReceiveWalkOnWaterEvent(float deltaTime)
	{
		MoveComp.CharacterMovement.KuroFlying(deltaTime, 0f, 0f, 0f, MoveComp.CurrentMovementSettings.Acceleration, GetMaxSpeed(StateComp.MoveState), 1f);
	}

	private void OnStateInherit(Entity other, bool notInheritMoveAndAnim)
	{
		if (other != null && ((ObjectBase)other).Valid && !CanEnterWalkOnWater())
		{
			SetWalkOnWaterEnable(active: false, "状态继承不符合tag");
		}
	}

	private void OnFreezeWaterTagChanged(int tagId, bool tagExists)
	{
		if (tagExists)
		{
			AddFreezeWaterCapabilities();
		}
		else
		{
			BroadcastWaterDetectedEnd();
		}
	}

	private void OnBattleBubbleTagChanged(int tagId, bool tagExists)
	{
		if (tagExists)
		{
			SetWalkOnWaterEnable(active: false, "空泡tag");
		}
		else if (!IsActive && TagComp.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不会入水"]))
		{
			SetWalkOnWaterEnable(active: true, "空泡tag");
		}
	}

	private void OnBattleBubbleTagChangedForCollisionRequest(int tagId, bool tagExists)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (EnableCollisionRequests.Count <= 0)
		{
			return;
		}
		Enumerator<string, bool> enumerator;
		if (tagExists)
		{
			enumerator = EnableCollisionRequests.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, bool> current = enumerator.Current;
					EnableOrDisableWalkOnWater(enable: false, current.Key, current.Value);
				}
				return;
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		enumerator = EnableCollisionRequests.GetEnumerator();
		try
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<string, bool> current2 = enumerator.Current;
				EnableOrDisableWalkOnWater(enable: true, current2.Key, current2.Value);
			}
		}
		finally
		{
			((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
		}
	}

	private void OnStateTagsChanged(int tagId, bool tagExists)
	{
		SetWalkOnWaterEnable(tagExists && !TagComp.HasTag(PlayerInBattleBubbleTagId), "不会入水tag");
	}

	private void SetWalkOnWaterEnable(bool active, string reason)
	{
		if (active)
		{
			if (DisableKey != 0)
			{
				((EntityComponent)this).Enable((int?)DisableKey, reason);
				DisableKey = 0;
			}
		}
		else if (DisableKey == 0)
		{
			DisableKey = ((EntityComponent)this).Disable(reason);
		}
		IsActive = active;
		if (!active)
		{
			SetWalkOnWaterStage(EWalkOnWaterStage.None);
		}
	}

	private void OnPositionStateChanged(ECharPositionState oldPositionState, ECharPositionState newPositionState)
	{
		if (IsActive && newPositionState == ECharPositionState.Ground)
		{
			if (CheckEnterWater() || CheckWaterEdge() || CheckUpWaterSurface())
			{
				StateComp.SetPositionSubState(ECharPositionSubState.WaterSurface);
			}
			else
			{
				StateComp.SetPositionSubState(ECharPositionSubState.None);
			}
		}
	}

	private void OnCharacterCapsuleChanged(Entity entity, float radius, float halfHeight, bool bUpdateOverlaps)
	{
		CharacterHalfHeight = halfHeight + 3f;
	}

	private void OnTeleportComplete(TeleportContext? teleportContext)
	{
		if (IsActive)
		{
			CharacterUnifiedStateComponent? stateComp = StateComp;
			if (stateComp != null && stateComp.PositionState == ECharPositionState.Ground && (CheckEnterWater() || CheckWaterEdge() || CheckUpWaterSurface()))
			{
				StateComp.SetPositionSubState(ECharPositionSubState.WaterSurface);
			}
		}
	}

	public bool BlockMoveModeInherit(UCharacterMovementComponent otherCharacterMovement)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (!CanEnterWalkOnWater() && otherCharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6) && otherCharacterMovement.CustomMovementMode == 5)
		{
			return true;
		}
		return false;
	}

	private bool IsNormalAccepted(Vector normal)
	{
		return Math.Abs(MathUtils.Instance.DotProduct((IVector)(object)normal, (IVector)(object)ActorComp.ActorUpProxy)) > 0.17299999296665192;
	}

	private bool CheckUpWaterSurface()
	{
		Vector tempStartPoint = TempStartPoint;
		ActorComp.ActorUpProxy.Multiply(1000.0, tempStartPoint);
		ActorComp.ActorLocationProxy.Addition(tempStartPoint, tempStartPoint);
		Vector tempEndPoint = TempEndPoint;
		ActorComp.ActorUpProxy.Multiply((double)(0f - CharacterHalfHeight), tempEndPoint);
		ActorComp.ActorLocationProxy.Subtraction(tempEndPoint, tempEndPoint);
		bool flag = CheckIntoWater(tempStartPoint, tempEndPoint);
		if (flag)
		{
			TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)WaterUpTrace, (IVector)(object)tempEndPoint);
			TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)WaterUpTrace, (IVector)(object)tempStartPoint);
			Vector tempVector = TempVector;
			if (TraceElementCommon.Instance.LineTrace(WaterUpTrace, "CharacterWalkOnWaterComponent_WaterUpBlock") && ((UTraceBaseElement)WaterUpTrace).HitResult.bBlockingHit)
			{
				TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)WaterUpTrace).HitResult, 0, (IVector)(object)tempVector);
				WaterHeight = (float)GravityUtils.Instance.GetZnInGravityForActor(ActorComp, tempVector);
				TraceElementCommon.Instance.GetImpactNormal(((UTraceBaseElement)WaterTrace).HitResult, 0, (IVector)(object)WaterNormal);
				TraceElementCommon.Instance.GetImpactPoint(((UTraceBaseElement)WaterTrace).HitResult, 0, (IVector)(object)WaterImpactPoint);
				if ((double)WaterHeight - GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.FloorLocation) < (double)Depth)
				{
					return false;
				}
			}
		}
		return flag;
	}

	private bool CheckEnterWater()
	{
		Vector tempStartPoint = TempStartPoint;
		Vector tempEndPoint = TempEndPoint;
		if (WalkOnWaterStage == EWalkOnWaterStage.None)
		{
			Vector tempVector = TempVector2;
			ActorComp.ActorLocationProxy.Subtraction(PrePlayerLocation, tempVector);
			if (GravityUtils.Instance.GetZnInGravityForActor(ActorComp, tempVector) < 0.0 && Vector.DistSquared(PrePlayerLocation, ActorComp.ActorLocationProxy) < 1000000.0)
			{
				Vector tempVector2 = TempVector;
				ActorComp.ActorUpProxy.Multiply((double)(CharacterHalfHeight - 3f), tempVector2);
				Vector tempVector3 = TempVector2;
				ActorComp.ActorLocationProxy.Subtraction(PrePlayerLocation, tempVector3);
				tempVector3.Normalize(9.99999993922529E-09);
				tempVector3.Multiply(3.0, tempVector3);
				PrePlayerLocation.Addition(tempVector2, tempStartPoint);
				tempStartPoint.SubtractionEqual(tempVector3);
				ActorComp.ActorLocationProxy.Subtraction(tempVector2, tempEndPoint);
				tempEndPoint.AdditionEqual(tempVector3);
				return CheckIntoWater(tempStartPoint, tempEndPoint);
			}
		}
		Vector tempVector4 = TempVector;
		ActorComp.ActorUpProxy.Multiply((double)CharacterHalfHeight, tempVector4);
		ActorComp.ActorLocationProxy.Addition(tempVector4, tempStartPoint);
		ActorComp.ActorLocationProxy.Subtraction(tempVector4, tempEndPoint);
		return CheckIntoWater(tempStartPoint, tempEndPoint);
	}

	private bool CheckWaterEdge()
	{
		Vector tempVector = TempVector;
		ActorComp.ActorUpProxy.Multiply((double)CharacterHalfHeight, tempVector);
		Vector tempStartPoint = TempStartPoint;
		ActorComp.ActorLocationProxy.Addition(tempVector, tempStartPoint);
		Vector tempEndPoint = TempEndPoint;
		ActorComp.ActorLocationProxy.Subtraction(tempVector, tempEndPoint);
		return SimpleWaterEdgeTrace(tempStartPoint, tempEndPoint);
	}

	private bool CheckIntoWater(Vector start, Vector end)
	{
		Depth = DetectWaterDepth(start, end);
		if (Depth == 0f)
		{
			return false;
		}
		TraceElementCommon.Instance.GetImpactNormal(((UTraceBaseElement)WaterTrace).HitResult, 0, (IVector)(object)TempNormalPoint);
		if (IsNormalAccepted(TempNormalPoint))
		{
			return true;
		}
		return false;
	}

	private float DetectWaterDepth(Vector start, Vector end)
	{
		bool flag = SimpleWaterTrace(start, end);
		Vector tempVector = TempVector;
		if (flag && ((UTraceBaseElement)WaterTrace).HitResult.bBlockingHit)
		{
			TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)WaterTrace).HitResult, 0, (IVector)(object)tempVector);
			WaterHeight = (float)GravityUtils.Instance.GetZnInGravityForActor(ActorComp, tempVector);
			double num = (double)WaterHeight - GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.FloorLocation);
			if (num > 0.0)
			{
				return (float)num;
			}
		}
		return 0f;
	}

	private void FixedEnterWaterDepth(float deltaTime)
	{
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		if (!(Depth < 4f))
		{
			UpTime += (double)deltaTime * TimeUtil.Instance.Millisecond;
			Vector tempVector = TempVector;
			tempVector.DeepCopy(ActorComp.ActorLocationProxy);
			double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorLocationProxy);
			double num = MathUtils.Instance.Clamp((double)StartUpZ + UpTime * 500.0, (double)StartUpZ, znInGravityForActor + (double)Depth - 1.0);
			tempVector.AdditionEqual(ActorComp.ActorUpProxy.Multiply(num - znInGravityForActor, TempVector2));
			ActorComp.SetActorLocation(tempVector.ToUeVector(false), "修正在水中的Z轴");
		}
	}

	private void EnterUpToWalkOnWater()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		TempVector.DeepCopy(ActorComp.ActorVelocityProxy);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TempVector);
		ActorComp.SetActorVelocity(TempVector);
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 5,
			Context = "[CharacterWalkOnWaterComponent.EnterUpToWalkOnWater]"
		});
		UpTime = 0.0;
		StartUpZ = (float)GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorLocationProxy);
		OriginMaxSpeed = MoveComp.CharacterMovement.MaxCustomMovementSpeed;
	}

	private void ExitUpToWalkOnWater()
	{
		MoveComp.CharacterMovement.MaxCustomMovementSpeed = OriginMaxSpeed;
	}

	private void EnterWalkOnWater()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		TempVector.DeepCopy(ActorComp.ActorVelocityProxy);
		GravityUtils.Instance.ConvertToPlanarVectorForActor(ActorComp, TempVector);
		ActorComp.SetActorVelocity(TempVector);
		EnableOrDisableWalkOnWater(enable: true, "CharWalkOnWaterComp");
		ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)1,
			Context = "[CharacterWalkOnWaterComponent.EnterWalkOnWater]"
		});
	}

	private void ExitWalkOnWater(bool isBuffEnd = false)
	{
		if (isBuffEnd && CheckUpWaterSurface())
		{
			FixedEnterWaterDepth(TimeUtil.Instance.InverseMillisecond);
		}
		EnableOrDisableWalkOnWater(enable: false, "CharWalkOnWaterComp");
	}

	private bool SimpleWaterTrace(Vector start, Vector end)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)WaterTrace, (IVector)(object)start);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)WaterTrace, (IVector)(object)end);
		if (TraceElementCommon.Instance.SphereTrace(WaterTrace, "CharacterWalkOnWaterComponent_DetectWaterDepth") && ((UTraceBaseElement)WaterTrace).HitResult.bBlockingHit)
		{
			TWeakObjectPtr<UPrimitiveComponent> val = ((UTraceBaseElement)WaterTrace).HitResult.Components.Get(0);
			int num = ((UTraceBaseElement)WaterTrace).HitResult.ItemArray.Get(0);
			UKuroCollisionLibrary.GetCollisionResponseToChannel(TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val), TEnumAsByte<ECollisionChannel>.op_Implicit(((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).GetCollisionObjectType()), num);
			return true;
		}
		return false;
	}

	private bool SimpleWaterEdgeTrace(Vector start, Vector end)
	{
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)WaterEdgeTrace, (IVector)(object)start);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)WaterEdgeTrace, (IVector)(object)end);
		if (TraceElementCommon.Instance.SphereTrace(WaterEdgeTrace, "CharacterWalkOnWaterComponent_DetectWaterDepth"))
		{
			return ((UTraceBaseElement)WaterEdgeTrace).HitResult.bBlockingHit;
		}
		return false;
	}

	private void SetWalkOnWaterStage(EWalkOnWaterStage stage)
	{
		if (InChangeStateProcess)
		{
			CacheWalkOnWaterStage = stage;
		}
		else if (WalkOnWaterStage != stage)
		{
			InChangeStateProcess = true;
			ExitStage(WalkOnWaterStage);
			EnterStage(stage);
			InChangeStateProcess = false;
			if (CacheWalkOnWaterStage.HasValue && CacheWalkOnWaterStage != WalkOnWaterStage)
			{
				ExitStage(stage);
				EnterStage(CacheWalkOnWaterStage.Value);
				CacheWalkOnWaterStage = null;
			}
		}
	}

	private void EnterStage(EWalkOnWaterStage newStage)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		WalkOnWaterStage = newStage;
		switch (newStage)
		{
		case EWalkOnWaterStage.UpToWaterSurface:
			EnterUpToWalkOnWater();
			break;
		case EWalkOnWaterStage.WalkOnWaterSurface:
			EnterWalkOnWater();
			break;
		case EWalkOnWaterStage.None:
		{
			SetWaterDepthType(EWaterDepthType.None);
			CharacterFloatingComponent? floatingComp = FloatingComp;
			if (floatingComp != null && floatingComp.IsFloating)
			{
				FloatingComp.ExternalEnterFloatingState();
			}
			else if (MoveComp.CharacterMovement.MovementMode != TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)5) && (!(MoveComp.CharacterMovement.MovementMode == TEnumAsByte<EMovementMode>.op_Implicit((EMovementMode)6)) || MoveComp.CharacterMovement.CustomMovementMode != 6))
			{
				CharacterActorComponent? actorComp = ActorComp;
				if (actorComp == null || !actorComp.Actor.OnMovementModeChanged)
				{
					ActorComp?.Actor.KuroSetMovementMode(new SetMovementModeInfo
					{
						Mode = (EMovementMode)3,
						Context = "[CharacterWalkOnWaterComponent.EnterStage]"
					});
				}
			}
			break;
		}
		}
	}

	private void ExitStage(EWalkOnWaterStage oldStage)
	{
		switch (oldStage)
		{
		case EWalkOnWaterStage.UpToWaterSurface:
			ExitUpToWalkOnWater();
			break;
		case EWalkOnWaterStage.WalkOnWaterSurface:
			ExitWalkOnWater(!IsActive);
			break;
		case EWalkOnWaterStage.None:
			StateComp.SetPositionSubState(ECharPositionSubState.WaterSurface);
			break;
		}
	}

	private void TickWalkOnWaterStage(float deltaTime)
	{
		switch (WalkOnWaterStage)
		{
		case EWalkOnWaterStage.UpToWaterSurface:
			FixedEnterWaterDepth(deltaTime);
			break;
		case EWalkOnWaterStage.None:
		case EWalkOnWaterStage.WalkOnWaterSurface:
			break;
		}
	}

	protected override void OnTick(float deltaTime)
	{
		EWalkOnWaterStage walkOnWaterStage = EWalkOnWaterStage.None;
		if (CheckEnterWater())
		{
			walkOnWaterStage = ((!(Depth < 4f)) ? EWalkOnWaterStage.UpToWaterSurface : EWalkOnWaterStage.WalkOnWaterSurface);
		}
		else if (CheckUpWaterSurface())
		{
			walkOnWaterStage = EWalkOnWaterStage.UpToWaterSurface;
		}
		else if (WalkOnWaterStage != EWalkOnWaterStage.None)
		{
			walkOnWaterStage = (CheckWaterEdge() ? EWalkOnWaterStage.WalkOnWaterSurface : EWalkOnWaterStage.None);
		}
		SetWalkOnWaterStage(walkOnWaterStage);
		TickWalkOnWaterStage(deltaTime);
		if (WalkOnWaterStage == EWalkOnWaterStage.None)
		{
			CheckInGroundTime -= deltaTime;
			if (CheckInGroundTime < 0f)
			{
				CheckInGroundTime = 1000f;
				CharacterUnifiedStateComponent? stateComp = StateComp;
				if (stateComp != null && stateComp.PositionState == ECharPositionState.Ground)
				{
					CharacterUnifiedStateComponent? stateComp2 = StateComp;
					if (stateComp2 != null && stateComp2.PositionSubState == ECharPositionSubState.WaterSurface)
					{
						StateComp.SetPositionSubState(ECharPositionSubState.None);
					}
				}
			}
		}
		else
		{
			CheckWaterDepthType(deltaTime);
		}
		PrePlayerLocation.DeepCopy(ActorComp.ActorLocationProxy);
	}

	private void CheckWaterDepthType(float deltaTime)
	{
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		//IL_0199: Unknown result type (might be due to invalid IL or missing references)
		Vector tempStartPoint = TempStartPoint;
		tempStartPoint.DeepCopy(ActorComp.ActorLocationProxy);
		if ((double)WaterHeight > GravityUtils.Instance.GetZnInGravityForActor(ActorComp, tempStartPoint) - (double)ActorComp.HalfHeight)
		{
			double znInGravityForActor = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, ActorComp.ActorLocationProxy);
			tempStartPoint.AdditionEqual(ActorComp.ActorUpProxy.Multiply((double)WaterHeight - znInGravityForActor, TempVector2));
		}
		else
		{
			tempStartPoint.AdditionEqual(ActorComp.ActorUpProxy.Multiply((double)(0f - ActorComp.HalfHeight), TempVector2));
		}
		Vector tempEndPoint = TempEndPoint;
		Vector tempVector = TempVector;
		ActorComp.ActorUpProxy.Multiply((double)(CharacterHalfHeight * 1.5f), tempVector);
		tempStartPoint.Subtraction(tempVector, tempEndPoint);
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)GroundTrace, (IVector)(object)tempStartPoint);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)GroundTrace, (IVector)(object)tempEndPoint);
		bool flag = TraceElementCommon.Instance.SphereTrace(GroundTrace, "CharacterWalkOnWaterComponent_DetectWaterDepth");
		Vector tempVector2 = TempVector2;
		if (flag && ((UTraceBaseElement)GroundTrace).HitResult.bBlockingHit)
		{
			int hitCount = ((UTraceBaseElement)GroundTrace).HitResult.GetHitCount();
			bool flag2 = false;
			float num = float.NegativeInfinity;
			TArray<TWeakObjectPtr<AActor>> actors = ((UTraceBaseElement)GroundTrace).HitResult.Actors;
			TArray<TWeakObjectPtr<UPrimitiveComponent>> components = ((UTraceBaseElement)GroundTrace).HitResult.Components;
			for (int i = 0; i < hitCount; i++)
			{
				TWeakObjectPtr<AActor> val = actors.Get(i);
				TWeakObjectPtr<UPrimitiveComponent> val2 = components.Get(i);
				if (val.Get() == null)
				{
					continue;
				}
				if (val.Get().bHidden)
				{
					UPrimitiveComponent val3 = val2.Get();
					if (val3 == null || !val3.bCanCharacterStandOn)
					{
						continue;
					}
				}
				flag2 = true;
				TraceElementCommon.Instance.GetHitLocation(((UTraceBaseElement)GroundTrace).HitResult, i, (IVector)(object)tempVector2);
				double znInGravityForActor2 = GravityUtils.Instance.GetZnInGravityForActor(ActorComp, tempVector2);
				if (znInGravityForActor2 > (double)num)
				{
					num = (float)znInGravityForActor2;
				}
			}
			if (!flag2)
			{
				CheckWaterNormal(deltaTime);
				SetWaterDepthType(EWaterDepthType.Deep);
			}
			else if (num <= WaterHeight)
			{
				CheckWaterNormal(deltaTime);
				SetWaterDepthType(EWaterDepthType.Shallow);
			}
			else
			{
				BroadcastWaterDetectedEnd();
				SetWaterDepthType(EWaterDepthType.None);
			}
		}
		else
		{
			CheckWaterNormal(deltaTime);
			SetWaterDepthType(EWaterDepthType.Deep);
		}
	}

	private void ChangeWaterDepthTypeTag(EWaterDepthType type, bool isAdd)
	{
		int? tagId = null;
		switch (type)
		{
		case EWaterDepthType.Shallow:
			tagId = GameplayTagUtils.GetTagIdByName("行为状态.水域状态.浅水区");
			break;
		case EWaterDepthType.Deep:
			tagId = GameplayTagUtils.GetTagIdByName("行为状态.水域状态.深水区");
			break;
		}
		if (tagId.HasValue)
		{
			if (isAdd)
			{
				TagComp?.AddTag(tagId);
			}
			else
			{
				TagComp?.RemoveTag(tagId);
			}
		}
	}

	private void BroadcastWaterDetectedStart()
	{
		if (WaterDetected)
		{
			return;
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !tagComp.HasTag(freeWaterStateTag))
		{
			return;
		}
		foreach (WaterDetectedCapability gameCapability in GameCapabilities)
		{
			gameCapability.OnWaterDetectedStart();
		}
		WaterDetected = true;
	}

	private void BroadcastWaterDetectedEnd()
	{
		if (!WaterDetected)
		{
			return;
		}
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !tagComp.HasTag(freeWaterStateTag))
		{
			return;
		}
		foreach (WaterDetectedCapability gameCapability in GameCapabilities)
		{
			gameCapability.OnWaterDetectedEnd();
		}
		WaterDetected = false;
	}

	private void BroadcastWaterDetectedTick(float deltaTime, Vector hitWaterPoint)
	{
		BaseTagComponent? tagComp = TagComp;
		if (tagComp == null || !tagComp.HasTag(freeWaterStateTag) || ActorComp == null)
		{
			return;
		}
		foreach (WaterDetectedCapability gameCapability in GameCapabilities)
		{
			gameCapability.OnWaterDetectedTick(deltaTime, hitWaterPoint, ActorComp.ActorUpProxy);
		}
	}

	private bool CheckWaterNormal(float deltaTime)
	{
		if (!(EntityComponent)(object)ActorComp)
		{
			BroadcastWaterDetectedEnd();
			return false;
		}
		Vector gravityDirectForActor = GravityUtils.Instance.GetGravityDirectForActor(ActorComp);
		if (!WaterNormal.Normalize(9.99999993922529E-09) || !Vector.Parallel(WaterNormal, gravityDirectForActor, 0.999845027923584))
		{
			BroadcastWaterDetectedEnd();
			return false;
		}
		BroadcastWaterDetectedStart();
		BroadcastWaterDetectedTick(deltaTime, WaterImpactPoint);
		return true;
	}

	private void SetWaterDepthType(EWaterDepthType newType)
	{
		if (WaterDepthType != newType)
		{
			ChangeWaterDepthTypeTag(WaterDepthType, isAdd: false);
			WaterDepthType = newType;
			ChangeWaterDepthTypeTag(newType, isAdd: true);
		}
	}

	public void RequestEnableWaterCollision(bool enable, string key, bool fixLocation = false)
	{
		if (enable)
		{
			EnableCollisionRequests.Add(key, fixLocation);
			if (!TagComp.HasTag(PlayerInBattleBubbleTagId))
			{
				EnableOrDisableWalkOnWater(enable: true, key, fixLocation);
			}
		}
		else
		{
			EnableCollisionRequests.Remove(key);
			EnableOrDisableWalkOnWater(enable: false, key, fixLocation);
		}
	}

	private void EnableOrDisableWalkOnWater(bool enable, string key, bool fixLocation = false)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		if (enable)
		{
			if (WalkOnWaterSet.Contains(key))
			{
				return;
			}
			if (WalkOnWaterSet.Count == 0)
			{
				UCapsuleComponent capsuleComponent = ((ACharacter)ActorComp.Actor).CapsuleComponent;
				if (capsuleComponent != null)
				{
					((UPrimitiveComponent)capsuleComponent).SetCollisionResponseToChannel(KuroCollisionChannel.KuroWater, (ECollisionResponse)2);
				}
				if (fixLocation)
				{
					var (flag, val) = ActorComp.FixActorLocation(0f, showLog: true, ActorComp.ActorLocationProxy, "WalkOnWater");
					if (flag)
					{
						CharacterAnimationComponent component = ((EntityComponent)this).Entity.GetComponent<CharacterAnimationComponent>();
						if (component != null)
						{
							component.SetLocationAndRotatorWithModelBuffer(val.ToUeVector(false), ActorComp.ActorRotation, 300f, "WalkOnWater.FixLocation", ESetRotationPriority.Anim, sweep: false);
						}
						else
						{
							ActorComp.SetActorLocation(val.ToUeVector(false), "WalkOnWater.FixLocation", sweep: false);
						}
					}
				}
			}
			WalkOnWaterSet.Add(key);
		}
		else
		{
			WalkOnWaterSet.Remove(key);
			if (WalkOnWaterSet.Count == 0)
			{
				((UPrimitiveComponent)((ACharacter)ActorComp.Actor).CapsuleComponent).SetCollisionResponseToChannel(KuroCollisionChannel.KuroWater, (ECollisionResponse)(((Nullable)OriginChannelResponse) ?? 1));
			}
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterWalkOnWaterComponent characterWalkOnWaterComponent = (CharacterWalkOnWaterComponent)(object)componentTemplate;
		freeWaterStateTag = characterWalkOnWaterComponent.freeWaterStateTag;
		IsDebug = characterWalkOnWaterComponent.IsDebug;
		if (characterWalkOnWaterComponent.WaterUpTrace == null)
		{
			WaterUpTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaterUpTrace), "WaterUpTrace"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.GroundTrace == null)
		{
			GroundTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GroundTrace), "GroundTrace"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.WaterTrace == null)
		{
			WaterTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaterTrace), "WaterTrace"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.WaterEdgeTrace == null)
		{
			WaterEdgeTrace = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaterEdgeTrace), "WaterEdgeTrace"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.TagComp == null)
		{
			TagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComp), "TagComp"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.FloatingComp == null)
		{
			FloatingComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FloatingComp), "FloatingComp"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.OnGameplayTagNewOrRemove == null)
		{
			OnGameplayTagNewOrRemove = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnGameplayTagNewOrRemove), "OnGameplayTagNewOrRemove"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.OnBattleBubbleTagAddOrRemove == null)
		{
			OnBattleBubbleTagAddOrRemove = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnBattleBubbleTagAddOrRemove), "OnBattleBubbleTagAddOrRemove"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.OnBattleBubbleTagAddOrRemoveForRequestCollision == null)
		{
			OnBattleBubbleTagAddOrRemoveForRequestCollision = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnBattleBubbleTagAddOrRemoveForRequestCollision), "OnBattleBubbleTagAddOrRemoveForRequestCollision"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.OnFreezeWaterTagAddOrRemove == null)
		{
			OnFreezeWaterTagAddOrRemove = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnFreezeWaterTagAddOrRemove), "OnFreezeWaterTagAddOrRemove"))
		{
			return false;
		}
		IsActive = characterWalkOnWaterComponent.IsActive;
		CharacterHalfHeight = characterWalkOnWaterComponent.CharacterHalfHeight;
		if (characterWalkOnWaterComponent.TempVector == null)
		{
			TempVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector), "TempVector"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.TempVector2 == null)
		{
			TempVector2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempVector2), "TempVector2"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.TempStartPoint == null)
		{
			TempStartPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempStartPoint), "TempStartPoint"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.TempEndPoint == null)
		{
			TempEndPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempEndPoint), "TempEndPoint"))
		{
			return false;
		}
		Depth = characterWalkOnWaterComponent.Depth;
		OriginMaxSpeed = characterWalkOnWaterComponent.OriginMaxSpeed;
		if (characterWalkOnWaterComponent.PrePlayerLocation != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PrePlayerLocation), "PrePlayerLocation"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.TempNormalPoint == null)
		{
			TempNormalPoint = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TempNormalPoint), "TempNormalPoint"))
		{
			return false;
		}
		WalkOnWaterStage = characterWalkOnWaterComponent.WalkOnWaterStage;
		WaterDepthType = characterWalkOnWaterComponent.WaterDepthType;
		OriginChannelResponse = characterWalkOnWaterComponent.OriginChannelResponse;
		InChangeStateProcess = characterWalkOnWaterComponent.InChangeStateProcess;
		CacheWalkOnWaterStage = characterWalkOnWaterComponent.CacheWalkOnWaterStage;
		WaterHeight = characterWalkOnWaterComponent.WaterHeight;
		if (characterWalkOnWaterComponent.WalkOnWaterSet != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject<string>(WalkOnWaterSet), "WalkOnWaterSet"))
		{
			return false;
		}
		DisableKey = characterWalkOnWaterComponent.DisableKey;
		if (characterWalkOnWaterComponent.EnableCollisionRequests == null)
		{
			EnableCollisionRequests = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)EnableCollisionRequests), "EnableCollisionRequests"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.FreezeWaterRenderCapability == null)
		{
			FreezeWaterRenderCapability = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FreezeWaterRenderCapability), "FreezeWaterRenderCapability"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.MovementTrailCollisionCapability == null)
		{
			MovementTrailCollisionCapability = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MovementTrailCollisionCapability), "MovementTrailCollisionCapability"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.GameCapabilities != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)GameCapabilities), "GameCapabilities"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.InteractionComp == null)
		{
			InteractionComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)InteractionComp), "InteractionComp"))
		{
			return false;
		}
		WaterDetected = characterWalkOnWaterComponent.WaterDetected;
		if (characterWalkOnWaterComponent.WaterNormal != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaterNormal), "WaterNormal"))
		{
			return false;
		}
		if (characterWalkOnWaterComponent.WaterImpactPoint != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaterImpactPoint), "WaterImpactPoint"))
		{
			return false;
		}
		StartUpZ = characterWalkOnWaterComponent.StartUpZ;
		UpTime = characterWalkOnWaterComponent.UpTime;
		CheckInGroundTime = characterWalkOnWaterComponent.CheckInGroundTime;
		return true;
	}
}
