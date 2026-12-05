using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.VehicleStream.StateMachineContainer;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneBulletComponent : EntityComponent
{
	private bool IsInitComplete;

	private bool IsEnterTrigger;

	private int CurrentState;

	private Vector? CacheOffset;

	private Vector? CacheRange;

	private Dictionary<int, List<BulletData>>? BulletState;

	private RangeComponent? RangeComp;

	private BaseActorComponent? ActorComp;

	private RoadNetworkNavigationComponent? RoadNetworkComp;

	private long? ContextMessageId;

	private bool DisableGenerateByRange;

	private bool IsPermanentBullet;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		CacheRange = Vector.Create(0.0, 0.0, 0.0);
		CacheOffset = Vector.Create(0.0, 0.0, 0.0);
		BulletState = new Dictionary<int, List<BulletData>>();
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneBulletComponent>();
		SceneBulletComponent val = (SceneBulletComponent)((param is SceneBulletComponent) ? param : null);
		foreach (ISceneBulletGroup bulletGroup in val.BulletGroups)
		{
			int tagIdByName = GameplayTagUtils.GetTagIdByName(bulletGroup.EntityState);
			if (!BulletState.ContainsKey(tagIdByName))
			{
				BulletState[tagIdByName] = new List<BulletData>();
			}
			BulletState.GetValueOrDefault(tagIdByName).Add(new BulletData(bulletGroup, Transform.Create()));
		}
		EntityComponentPb val2 = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.ComponentDataMap.GetValueOrDefault("EntityBulletComponentPb");
		long? contextMessageId;
		if (val2 == null)
		{
			contextMessageId = null;
		}
		else
		{
			EntityBulletComponentPb entityBulletComponentPb = val2.EntityBulletComponentPb;
			contextMessageId = ((entityBulletComponentPb != null) ? new long?(entityBulletComponentPb.ContextId) : ((long?)null));
		}
		ContextMessageId = contextMessageId;
		DisableGenerateByRange = val.DisableGenerateByRange == true;
		RoadNetworkComp = ((EntityComponent)this).Entity.GetComponent<RoadNetworkNavigationComponent>();
		EventSystem.Instance.AddWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, HandleUpdateState);
		return true;
	}

	protected override bool OnStart()
	{
		RangeComponent component = ((EntityComponent)this).Entity.GetComponent<RangeComponent>();
		if (!DisableGenerateByRange && component != null)
		{
			RangeComp = component;
			RangeComp.AddOnEntityOverlapCallback(OnEntityTrigger);
		}
		else
		{
			IsPermanentBullet = true;
		}
		LevelTagComponent component2 = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		foreach (int key in BulletState.Keys)
		{
			if (component2.HasTag(key))
			{
				CurrentState = key;
				break;
			}
		}
		return true;
	}

	protected override void OnActivate()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		IsInitComplete = true;
		if (Global.BaseCharacter?.CharacterActorComponent != null && GameModeModel.Instance.WorldDone)
		{
			if (IsPermanentBullet)
			{
				CreateBullets(CurrentState);
			}
		}
		else if (IsPermanentBullet)
		{
			EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		}
	}

	private void OnWorldDone()
	{
		CreateBullets(CurrentState);
	}

	private void OnEntityTrigger(bool isEnter, EntityHandle handle)
	{
		WorldEntity entity = handle.Entity;
		if (!IsInitComplete || entity == null || (((Entity)entity).GetComponent<CharacterHitComponent>() == null && ((Entity)entity).GetComponent<SceneItemHitComponent>() == null))
		{
			return;
		}
		IsEnterTrigger = isEnter;
		if (!isEnter)
		{
			foreach (int key in BulletState.Keys)
			{
				DestroyBullets(key);
			}
			return;
		}
		CreateBullets(CurrentState);
	}

	protected override void OnTick(float delta)
	{
		ProcessTrafficBullet();
	}

	private void ProcessTrafficBullet()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeModel.Instance.WorldDone || BulletState == null || RoadNetworkComp == null)
		{
			return;
		}
		VehicleTeamMember vehicleTeamMember = RoadNetworkComp.GetVehicleTeamMember();
		if (vehicleTeamMember == null)
		{
			return;
		}
		List<BulletData> valueOrDefault = BulletState.GetValueOrDefault(CurrentState);
		if (valueOrDefault == null || valueOrDefault.Count == 0)
		{
			return;
		}
		foreach (BulletData item in valueOrDefault)
		{
			ISceneBulletGroup? bulletGroup = item.BulletGroup;
			ITrafficBulletLogic val = ((bulletGroup != null) ? bulletGroup.CustomBulletLogic : null);
			if (val == null || (int)((ICustomBulletLogic)val).Type != 0)
			{
				continue;
			}
			bool flag = vehicleTeamMember.GetSpeed() >= val.MinSpeed;
			bool flag2 = RoadNetworkComp.IsInPerceptionRange();
			if (flag & flag2)
			{
				if (!item.BulletEntityId.HasValue)
				{
					CreateBullet(item);
				}
			}
			else
			{
				DestroyBullet(item);
			}
		}
	}

	private void CreateBullets(int state)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		if (BulletState == null)
		{
			return;
		}
		List<BulletData> valueOrDefault = BulletState.GetValueOrDefault(state);
		if (valueOrDefault == null || valueOrDefault.Count == 0)
		{
			return;
		}
		foreach (BulletData item in valueOrDefault)
		{
			if (item.BulletEntityId.HasValue)
			{
				continue;
			}
			ISceneBulletGroup? bulletGroup = item.BulletGroup;
			if (bulletGroup != null)
			{
				ITrafficBulletLogic customBulletLogic = bulletGroup.CustomBulletLogic;
				if (((customBulletLogic != null) ? new Nullable(((ICustomBulletLogic)customBulletLogic).Type) : ((Nullable)null)) == (Nullable)0)
				{
					if (RoadNetworkComp == null)
					{
						continue;
					}
					VehicleTeamMember vehicleTeamMember = RoadNetworkComp.GetVehicleTeamMember();
					if (vehicleTeamMember == null || vehicleTeamMember.GetSpeed() < item.BulletGroup.CustomBulletLogic.MinSpeed)
					{
						continue;
					}
				}
			}
			if (CreateBullet(item) && EventSystem.Instance.Has(EEventName.WorldDone, OnWorldDone))
			{
				EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
			}
		}
	}

	private bool CreateBullet(BulletData bulletData)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_0196: Unknown result type (might be due to invalid IL or missing references)
		if (bulletData.BulletEntityId.HasValue)
		{
			return false;
		}
		CreateBulletTransform(bulletData);
		ISceneBulletGroup bulletGroup = bulletData.BulletGroup;
		Transform bulletTransform = bulletData.BulletTransform;
		BulletController.BulletCreateParams bulletCreateParams = null;
		if (bulletGroup.Range != null)
		{
			CacheRange.Set((double)bulletGroup.Range.X.GetValueOrDefault(), (double)bulletGroup.Range.Y.GetValueOrDefault(), (double)bulletGroup.Range.Z.GetValueOrDefault());
			bulletCreateParams = new BulletController.BulletCreateParams
			{
				Size = CacheRange
			};
		}
		EntityHandle sceneBulletOwner = BulletController.Instance.GetSceneBulletOwner();
		if (sceneBulletOwner == null || !sceneBulletOwner.IsInit)
		{
			Log.Instance.Error((ELogModule)74, (ELogAuthor)17, "Bullet生成错误, 找不到场景子弹owner", new ReadOnlySpan<(string, object)>(("EntityID", (object)((ObjectBase)((EntityComponent)this).Entity).Id)));
			return false;
		}
		BulletEntity bulletEntity = BulletController.Instance.CreateBulletCustomTarget((Entity?)(object)sceneBulletOwner.Entity, bulletGroup.BulletId.ToString(), bulletTransform.ToUeTransform(), bulletCreateParams ?? new BulletController.BulletCreateParams(), ContextMessageId);
		AActor? obj = ((bulletEntity == null) ? null : ((Entity)bulletEntity).GetComponent<BulletActorComponent>()?.Owner);
		if (obj != null && ((UnrealObject)obj).IsValid())
		{
			EAttachmentRule value = (EAttachmentRule)1;
			BulletActionInfoAttachActor bulletActionInfoAttachActor = BulletController.Instance.GetActionCenter().CreateBulletActionInfo(EBulletAction.AttachActor) as BulletActionInfoAttachActor;
			bulletActionInfoAttachActor.IsParentActor = true;
			bulletActionInfoAttachActor.Actor = ActorComp.Owner;
			bulletActionInfoAttachActor.LocationRule = value;
			bulletActionInfoAttachActor.RotationRule = value;
			bulletActionInfoAttachActor.ScaleRule = value;
			bulletActionInfoAttachActor.WeldSimulatedBodies = false;
			BulletController.Instance.GetActionRunner().AddAction(bulletEntity.GetBulletInfo(), bulletActionInfoAttachActor);
		}
		bulletData.BulletEntityId = ((ObjectBase)(bulletEntity?)).Id;
		if (bulletEntity == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("BulletID", bulletGroup.BulletId);
			buffer[1] = ("当前Bullet的EntityState", bulletGroup.EntityState);
			buffer[2] = ("EntityID", ((ObjectBase)((EntityComponent)this).Entity).Id);
			instance.Error((ELogModule)74, (ELogAuthor)43, "Bullet生成错误", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (bulletEntity == null)
		{
			return false;
		}
		return ((ObjectBase)bulletEntity).Valid;
	}

	private void DestroyBullets(int state)
	{
		if (!BulletState.ContainsKey(state) || BulletState.GetValueOrDefault(state).Count == 0)
		{
			return;
		}
		foreach (BulletData item in BulletState.GetValueOrDefault(state))
		{
			DestroyBullet(item);
		}
	}

	private bool DestroyBullet(BulletData bulletData)
	{
		if (!bulletData.BulletEntityId.HasValue)
		{
			return false;
		}
		Entity val = EntitySystem.Instance.Get(bulletData.BulletEntityId.Value);
		if (val != null && ((ObjectBase)val).Valid)
		{
			AActor? owner = val.GetComponent<BulletActorComponent>().Owner;
			if (owner != null)
			{
				owner.K2_DetachFromActor((EDetachmentRule)1, (EDetachmentRule)1, (EDetachmentRule)1);
			}
		}
		BulletController.Instance.DestroyBullet(bulletData.BulletEntityId.Value, summonChild: false);
		bulletData.BulletEntityId = null;
		return true;
	}

	private void HandleUpdateState(int stateId, bool isReady)
	{
		CurrentState = stateId;
		if (!(IsInitComplete & isReady))
		{
			return;
		}
		if (IsEnterTrigger || IsPermanentBullet)
		{
			CreateBullets(CurrentState);
		}
		foreach (int key in BulletState.Keys)
		{
			if (key != CurrentState)
			{
				DestroyBullets(key);
			}
		}
	}

	private void CreateBulletTransform(BulletData bullet)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		bullet.BulletTransform = Transform.Create();
		Transform? bulletTransform = bullet.BulletTransform;
		FTransformDouble actorTransform = ActorComp.ActorTransform;
		bulletTransform.FromUeTransform(ref actorTransform);
		if (bullet.BulletGroup.Offset != null)
		{
			CacheOffset.Set((double)bullet.BulletGroup.Offset.X.GetValueOrDefault(), (double)bullet.BulletGroup.Offset.Y.GetValueOrDefault(), (double)bullet.BulletGroup.Offset.Z.GetValueOrDefault());
			bullet.BulletTransform.TransformPositionNoScale(CacheOffset, CacheOffset);
			bullet.BulletTransform.SetLocation((IVector)(object)CacheOffset);
		}
	}

	protected override bool OnEnd()
	{
		if (EventSystem.Instance.Has(EEventName.WorldDone, OnWorldDone))
		{
			EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		}
		RangeComp?.RemoveOnEntityOverlapCallback(OnEntityTrigger);
		foreach (int key in BulletState.Keys)
		{
			DestroyBullets(key);
		}
		BulletState.Clear();
		IsInitComplete = false;
		IsEnterTrigger = false;
		return true;
	}

	protected override bool OnClear()
	{
		if (EventSystem.Instance.HasWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, HandleUpdateState))
		{
			EventSystem.Instance.RemoveWithTarget<int, bool>(((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, HandleUpdateState);
		}
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneBulletComponent sceneBulletComponent = (SceneBulletComponent)(object)componentTemplate;
		IsInitComplete = sceneBulletComponent.IsInitComplete;
		IsEnterTrigger = sceneBulletComponent.IsEnterTrigger;
		CurrentState = sceneBulletComponent.CurrentState;
		if (sceneBulletComponent.CacheOffset == null)
		{
			CacheOffset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheOffset), "CacheOffset"))
		{
			return false;
		}
		if (sceneBulletComponent.CacheRange == null)
		{
			CacheRange = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheRange), "CacheRange"))
		{
			return false;
		}
		if (sceneBulletComponent.BulletState == null)
		{
			BulletState = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BulletState), "BulletState"))
		{
			return false;
		}
		if (sceneBulletComponent.RangeComp == null)
		{
			RangeComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RangeComp), "RangeComp"))
		{
			return false;
		}
		if (sceneBulletComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneBulletComponent.RoadNetworkComp == null)
		{
			RoadNetworkComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RoadNetworkComp), "RoadNetworkComp"))
		{
			return false;
		}
		ContextMessageId = sceneBulletComponent.ContextMessageId;
		DisableGenerateByRange = sceneBulletComponent.DisableGenerateByRange;
		IsPermanentBullet = sceneBulletComponent.IsPermanentBullet;
		return true;
	}
}
