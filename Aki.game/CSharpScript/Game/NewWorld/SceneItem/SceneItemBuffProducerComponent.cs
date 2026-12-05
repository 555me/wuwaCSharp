using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Controller;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemBuffProducerComponent : EntityComponent
{
	private const float DISTANCE_THRESHOLD = 100f;

	private const float NORMALIZE = 0.01f;

	private const float SPEED = 600f;

	private const int MAX_BULLET_HIT_TIME = 5000;

	private int ConfigId;

	private SceneItemActorComponent? ActorComp;

	private LevelTagComponent? CommonTagComp;

	private SceneItemStateComponent? StateComp;

	private RangeComponent? RangeComp;

	private bool IsInPerformance;

	private bool IsBusyOperatingBuff;

	private SceneItemStateComponent.ESceneItemState SelfState = SceneItemStateComponent.ESceneItemState.Normal;

	private bool IsInRange = true;

	private bool EventsInited;

	private bool WorldOwner;

	private long BuffId;

	private BuffProducerComponent? Config;

	private long? ContextMessageId;

	private Vector? Direction;

	private Vector? LocationCache;

	private Vector? BulletOffset;

	private string BulletId = "";

	private Entity? BulletEntity;

	private TimerHandle? TimerHandle;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected I4, but got Unknown
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemBuffProducerComponent>();
		BuffProducerComponent val = (Config = (BuffProducerComponent?)((param is BuffProducerComponent) ? param : null));
		BuffId = val.BuffId;
		EBuffProducerMode type = val.AddBuffMode.Type;
		switch ((int)type)
		{
		case 1:
			Direction = Vector.Create();
			LocationCache = Vector.Create();
			break;
		case 2:
		{
			IAddBuffMode addBuffMode = val.AddBuffMode;
			IFireBulletAddBuff val2 = (IFireBulletAddBuff)(object)((addBuffMode is IFireBulletAddBuff) ? addBuffMode : null);
			BulletId = val2.BulletId.ToString();
			BulletOffset = Vector.Create((double)val2.BulletOffset.X.GetValueOrDefault(), (double)val2.BulletOffset.Y.GetValueOrDefault(), (double)val2.BulletOffset.Z.GetValueOrDefault());
			break;
		}
		}
		EntityComponentPb val3 = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.ComponentDataMap.GetValueOrDefault("BuffProducerComponentPb");
		long? contextMessageId;
		if (val3 == null)
		{
			contextMessageId = null;
		}
		else
		{
			BuffProducerComponentPb buffProducerComponentPb = val3.BuffProducerComponentPb;
			contextMessageId = ((buffProducerComponentPb != null) ? new long?(buffProducerComponentPb.ContextId) : ((long?)null));
		}
		ContextMessageId = contextMessageId;
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)101, (ELogAuthor)30, "[BuffProducerComp] 组件初始化失败 Actor Component Undefined", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		ConfigId = ActorComp.CreatureData.GetPbDataId();
		CommonTagComp = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		if (CommonTagComp == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", ActorComp.CreatureData.GetCreatureDataId());
			buffer[1] = ("PbDataId", ConfigId);
			buffer[2] = ("PlayerId", ActorComp.CreatureData.GetPlayerId());
			instance.Error((ELogModule)101, (ELogAuthor)30, "[BuffProducerComp] 组件初始化失败 实体缺少LevelTagComponent", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		StateComp = ((EntityComponent)this).Entity.GetComponent<SceneItemStateComponent>();
		if (StateComp == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("CreatureDataId", ActorComp.CreatureData.GetCreatureDataId());
			buffer2[1] = ("PbDataId", ConfigId);
			buffer2[2] = ("PlayerId", ActorComp.CreatureData.GetPlayerId());
			instance2.Error((ELogModule)101, (ELogAuthor)40, "[BuffProducerComp] 组件初始化失败 实体缺少SceneItemStateComponent", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		IsInRange = true;
		WorldOwner = true;
		if (GameModeModel.Instance.IsMulti && PlayerInfoModel.Instance.GetId() != CreatureModel.Instance.GetWorldOwner())
		{
			WorldOwner = false;
			return true;
		}
		RangeComp = ((EntityComponent)this).Entity.GetComponent<RangeComponent>();
		if (RangeComp != null)
		{
			IsInRange = false;
			RangeComp.AddOnPlayerOverlapCallback(OnPlayerTriggerCallback);
		}
		SelfState = StateComp.State;
		AddEvents();
		return true;
	}

	protected override void OnActivate()
	{
		if (!StateComp.IsInState(SceneItemStateComponent.ESceneItemState.Born))
		{
			OnSceneItemStateChange();
		}
	}

	protected override void OnTick(float delta)
	{
		if (WorldOwner && SelfState == SceneItemStateComponent.ESceneItemState.Active)
		{
			if (IsInPerformance)
			{
				OnPerformanceUpdate(delta);
			}
			else if (!IsInRange)
			{
				UndoApplyBuffToPlayer();
			}
		}
	}

	protected override bool OnEnd()
	{
		if (RangeComp != null)
		{
			RangeComp.RemoveOnPlayerOverlapCallback(OnPlayerTriggerCallback);
		}
		RemoveEvents();
		return true;
	}

	private void AddEvents()
	{
		if (!EventsInited)
		{
			EventSystem.Instance.AddWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange);
			EventsInited = true;
		}
	}

	private void RemoveEvents()
	{
		if (EventsInited)
		{
			EventSystem.Instance.RemoveWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnSceneItemStateChange);
			EventsInited = false;
		}
	}

	private void OnPlayerTriggerCallback(bool isEnter)
	{
		IsInRange = isEnter;
		if (WorldOwner && SelfState == SceneItemStateComponent.ESceneItemState.Active && !IsInRange)
		{
			UndoApplyBuffToPlayer();
		}
	}

	private void OnSceneItemStateChange(int stateId, bool isReady)
	{
		OnSceneItemStateChange();
	}

	private void OnSceneItemStateChange()
	{
		if (!WorldOwner)
		{
			return;
		}
		SelfState = StateComp.State;
		switch (StateComp.State)
		{
		case SceneItemStateComponent.ESceneItemState.Active:
			if (!CheckPlayerHasBuff())
			{
				IsInPerformance = true;
			}
			break;
		case SceneItemStateComponent.ESceneItemState.Normal:
			UndoApplyBuffToPlayer();
			break;
		}
	}

	private void OnPerformanceUpdate(float delta)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Expected I4, but got Unknown
		BuffProducerComponent? config = Config;
		Nullable val = ((config != null) ? new Nullable(config.AddBuffMode.Type) : ((Nullable)null));
		if (val.HasValue)
		{
			EBuffProducerMode valueOrDefault = val.GetValueOrDefault();
			switch ((int)valueOrDefault)
			{
			case 1:
				FlyToPlayer(delta);
				break;
			case 0:
				OnPerformanceComplete();
				break;
			case 2:
				CreateBullet(delta);
				break;
			}
		}
	}

	private void OnPerformanceComplete()
	{
		IsInPerformance = false;
		ApplyBuffToPlayer();
	}

	private bool CheckPlayerHasBuff()
	{
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return false;
		}
		Entity entity = ((EntityComponent)baseCharacter.CharacterActorComponent).Entity;
		CharacterBuffComponent characterBuffComponent = entity.CheckGetComponent<CharacterBuffComponent>();
		if (characterBuffComponent == null)
		{
			return false;
		}
		bool flag = characterBuffComponent.GetBuffTotalStackById(BuffId) > 0;
		RoleBuffComponent roleBuffComponent = entity.CheckGetComponent<RoleBuffComponent>();
		if (roleBuffComponent != null)
		{
			flag = flag || (roleBuffComponent.GetFormationBuffComp()?.GetBuffTotalStackById(BuffId) ?? 0) > 0;
		}
		return flag;
	}

	private void UndoApplyBuffToPlayer()
	{
		if (!IsBusyOperatingBuff && CheckPlayerHasBuff())
		{
			IsBusyOperatingBuff = true;
			SceneItemBuffController.Instance.BuffOperate(((ObjectBase)((EntityComponent)this).Entity).Id, (BuffOperateType)2, OnBuffOperateCallBack);
		}
	}

	private void ApplyBuffToPlayer()
	{
		if (!IsBusyOperatingBuff && !CheckPlayerHasBuff())
		{
			IsBusyOperatingBuff = true;
			SceneItemBuffController.Instance.BuffOperate(((ObjectBase)((EntityComponent)this).Entity).Id, (BuffOperateType)0, OnBuffOperateCallBack);
		}
	}

	private void OnBuffOperateCallBack(BuffOperateType type, bool isSuccess)
	{
		IsBusyOperatingBuff = false;
	}

	private void FlyToPlayer(float delta)
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		if (Global.BaseCharacter == null)
		{
			return;
		}
		CharacterActorComponent characterActorComponent = Global.BaseCharacter.CharacterActorComponent;
		AActor? owner = ActorComp.Owner;
		if (owner == null || !((UnrealObject)owner).IsValid())
		{
			return;
		}
		AActor? owner2 = characterActorComponent.Owner;
		if (owner2 != null && ((UnrealObject)owner2).IsValid())
		{
			float num = delta * 0.001f;
			Vector actorLocationProxy = ActorComp.ActorLocationProxy;
			characterActorComponent.ActorLocationProxy.Subtraction(actorLocationProxy, Direction);
			if (Direction.SizeSquared() < 100.0)
			{
				Vector initLocation = ActorComp.CreatureData.GetInitLocation();
				LocationCache.X = initLocation.X;
				LocationCache.Y = initLocation.Y;
				LocationCache.Z = initLocation.Z;
				ActorComp.SetActorLocation(LocationCache.ToUeVector(false));
				Direction.DeepCopy(Vector.ZeroVectorProxy);
				LocationCache.DeepCopy(Vector.ZeroVectorProxy);
				OnPerformanceComplete();
			}
			else
			{
				Direction.Normalize(0.009999999776482582);
				Direction.MultiplyEqual((double)(600f * num));
				LocationCache.DeepCopy(ActorComp.ActorLocationProxy);
				LocationCache.AdditionEqual(Direction);
				ActorComp.SetActorLocation(LocationCache.ToUeVector(false));
			}
		}
	}

	private void CreateBullet(float delta)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Expected Obj, but got Unknown
		if (!string.IsNullOrEmpty(BulletId))
		{
			TsBaseCharacter baseCharacter = Global.BaseCharacter;
			if (baseCharacter != null)
			{
				CharacterActorComponent characterActorComponent = baseCharacter.CharacterActorComponent;
				FTransformDouble actorTransform = ActorComp.ActorTransform;
				FQuat rotation = actorTransform.GetRotation();
				FVectorDouble translation = actorTransform.GetTranslation();
				FVector scale3D = actorTransform.GetScale3D();
				FTransformDouble value = new FTransformDouble(ref rotation, ref translation, ref scale3D);
				Vector val = Vector.Create();
				rotation = actorTransform.GetRotation();
				translation = BulletOffset.ToUeVector(false);
				FVectorDouble val2 = rotation.RotateVectorDouble(ref translation);
				val.DeepCopy(ref val2);
				translation = val.ToUeVector(false);
				value.AddToTranslation(ref translation);
				BulletEntity = (Entity?)(object)BulletController.Instance.CreateBulletCustomTarget(characterActorComponent.Actor, BulletId, value, new BulletController.BulletCreateParams(), ContextMessageId);
				TimerHandle = TimerSystem.Instance.Delay((TTimerAction)OnBulletTimeOut, 5000f, (Stat)null, (string)null, true, 1f);
				EventSystem.Instance.AddWithTarget<HitInformation, IAttributeSet>(BulletEntity, EEventName.BulletHit, OnBulletHit);
				IsInPerformance = false;
			}
		}
	}

	private void OnBulletHit(HitInformation hitData, IAttributeSet? attackerAttribute)
	{
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter == null)
		{
			return;
		}
		Entity entity = ((EntityComponent)baseCharacter.CharacterActorComponent).Entity;
		if (hitData.Target == entity)
		{
			if (TimerHandle != null)
			{
				TimerSystem.Instance.Remove(TimerHandle);
				TimerHandle = null;
			}
			EventSystem.Instance.RemoveWithTarget<HitInformation, IAttributeSet>(BulletEntity, EEventName.BulletHit, OnBulletHit);
			BulletEntity = null;
			OnPerformanceComplete();
		}
	}

	private void OnBulletTimeOut(float delta)
	{
		if (EventSystem.Instance.HasWithTarget<HitInformation, IAttributeSet>(BulletEntity, EEventName.BulletHit, OnBulletHit))
		{
			EventSystem.Instance.RemoveWithTarget<HitInformation, IAttributeSet>(BulletEntity, EEventName.BulletHit, OnBulletHit);
		}
		TimerHandle = null;
		BulletEntity = null;
		OnPerformanceComplete();
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemBuffProducerComponent sceneItemBuffProducerComponent = (SceneItemBuffProducerComponent)(object)componentTemplate;
		ConfigId = sceneItemBuffProducerComponent.ConfigId;
		if (sceneItemBuffProducerComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemBuffProducerComponent.CommonTagComp == null)
		{
			CommonTagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CommonTagComp), "CommonTagComp"))
		{
			return false;
		}
		if (sceneItemBuffProducerComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (sceneItemBuffProducerComponent.RangeComp == null)
		{
			RangeComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RangeComp), "RangeComp"))
		{
			return false;
		}
		IsInPerformance = sceneItemBuffProducerComponent.IsInPerformance;
		IsBusyOperatingBuff = sceneItemBuffProducerComponent.IsBusyOperatingBuff;
		SelfState = sceneItemBuffProducerComponent.SelfState;
		IsInRange = sceneItemBuffProducerComponent.IsInRange;
		EventsInited = sceneItemBuffProducerComponent.EventsInited;
		WorldOwner = sceneItemBuffProducerComponent.WorldOwner;
		BuffId = sceneItemBuffProducerComponent.BuffId;
		if (sceneItemBuffProducerComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		ContextMessageId = sceneItemBuffProducerComponent.ContextMessageId;
		if (sceneItemBuffProducerComponent.Direction == null)
		{
			Direction = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Direction), "Direction"))
		{
			return false;
		}
		if (sceneItemBuffProducerComponent.LocationCache == null)
		{
			LocationCache = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LocationCache), "LocationCache"))
		{
			return false;
		}
		if (sceneItemBuffProducerComponent.BulletOffset == null)
		{
			BulletOffset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BulletOffset), "BulletOffset"))
		{
			return false;
		}
		BulletId = sceneItemBuffProducerComponent.BulletId;
		if (sceneItemBuffProducerComponent.BulletEntity == null)
		{
			BulletEntity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BulletEntity), "BulletEntity"))
		{
			return false;
		}
		if (sceneItemBuffProducerComponent.TimerHandle == null)
		{
			TimerHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TimerHandle), "TimerHandle"))
		{
			return false;
		}
		return true;
	}
}
