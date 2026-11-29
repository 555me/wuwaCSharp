using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.Character.Custom.Components;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Controller;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemBuffConsumerComponent : EntityComponent
{
	private const string BLACKBOARD_KEY = "HeiShiSuo";

	private static readonly int HIT_CONDITION_TAGID = GameplayTagDefine.EGameplayTagId["关卡.黑石锁.功能.命中判定"];

	private const int MAX_BULLET_HIT_TIME = 5000;

	private SceneItemActorComponent? ActorComp;

	private LevelTagComponent? CommonTagComp;

	private SceneItemStateComponent? StateComp;

	private SceneItemHitComponent? HitComp;

	private RangeComponent? RangeComp;

	private long CreatureDataId;

	private string BulletId = "";

	private long BuffId;

	private TimerHandle? BulletTimeOutTimerHandle;

	private long? ContextMessageId;

	private bool IsBusyConsuming;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemBuffConsumerComponent>();
		BuffConsumerComponent val = (BuffConsumerComponent)((param is BuffConsumerComponent) ? param : null);
		BuffId = val.BuffId;
		long? bulletId = val.BulletId;
		if (bulletId.HasValue && bulletId.GetValueOrDefault() != 0L)
		{
			BulletId = val.BulletId.ToString();
		}
		EntityComponentPb val2 = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.ComponentDataMap.GetValueOrDefault("Proto_BuffConsumerComponentPb");
		long? num;
		if (val2 == null)
		{
			num = null;
		}
		else
		{
			BuffConsumerComponentPb buffConsumerComponentPb = val2.BuffConsumerComponentPb;
			num = ((buffConsumerComponentPb != null) ? new long?(buffConsumerComponentPb.ContextId) : ((long?)null));
		}
		bulletId = num;
		ContextMessageId = bulletId.GetValueOrDefault();
		return true;
	}

	protected override bool OnStart()
	{
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)103, (ELogAuthor)30, "[SceneItemBuffConsumerComponent] 组件初始化失败 Actor Component Undefined", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CommonTagComp = ((EntityComponent)this).Entity.GetComponent<LevelTagComponent>();
		if (CommonTagComp == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("CreatureDataId", ActorComp.CreatureData.GetCreatureDataId());
			buffer[1] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
			buffer[2] = ("PlayerId", ActorComp.CreatureData.GetPlayerId());
			instance.Error((ELogModule)103, (ELogAuthor)30, "[SceneItemBuffConsumerComponent] 组件初始化失败 实体缺少LevelTagComponent", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		StateComp = ((EntityComponent)this).Entity.GetComponent<SceneItemStateComponent>();
		if (StateComp == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("CreatureDataId", ActorComp.CreatureData.GetCreatureDataId());
			buffer2[1] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
			buffer2[2] = ("PlayerId", ActorComp.CreatureData.GetPlayerId());
			instance2.Error((ELogModule)103, (ELogAuthor)30, "[SceneItemBuffConsumerComponent] 组件初始化失败 实体缺少SceneItemStateComponent", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		RangeComp = ((EntityComponent)this).Entity.GetComponent<RangeComponent>();
		if (RangeComp == null)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("CreatureDataId", ActorComp.CreatureData.GetCreatureDataId());
			buffer3[1] = ("PbDataId", ActorComp.CreatureData.GetPbDataId());
			buffer3[2] = ("PlayerId", ActorComp.CreatureData.GetPlayerId());
			instance3.Error((ELogModule)103, (ELogAuthor)30, "[SceneItemBuffConsumerComponent] 组件初始化失败 实体缺少RangeComponent", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		if (GameModeModel.Instance.IsMulti && PlayerInfoModel.Instance.GetId() != CreatureModel.Instance.GetWorldOwner())
		{
			return true;
		}
		CreatureDataId = ActorComp.CreatureData.GetCreatureDataId();
		CommonTagComp.AddTag(HIT_CONDITION_TAGID);
		HitComp = ((EntityComponent)this).Entity.GetComponent<SceneItemHitComponent>();
		HitComp.RegisterComponent((EntityComponent)(object)this);
		RangeComp.AddOnPlayerOverlapCallback(OnPlayerInOutRange);
		return true;
	}

	protected override bool OnEnd()
	{
		RangeComp?.RemoveOnPlayerOverlapCallback(OnPlayerInOutRange);
		if (BulletTimeOutTimerHandle != null && TimerSystem.Instance.Remove(BulletTimeOutTimerHandle))
		{
			OnBulletTimeOut();
		}
		return true;
	}

	private void OnPlayerInOutRange(bool isEnter)
	{
		if (isEnter && CheckCanConsume())
		{
			IsBusyConsuming = true;
			SceneItemBuffController.Instance.BuffOperate(((ObjectBase)((EntityComponent)this).Entity).Id, (BuffOperateType)1, OnBuffOperateCallBack);
		}
	}

	private bool CheckCanConsume()
	{
		if (GameModeModel.Instance.IsMulti && PlayerInfoModel.Instance.GetId() != CreatureModel.Instance.GetWorldOwner())
		{
			return false;
		}
		if (IsBusyConsuming)
		{
			return false;
		}
		if (!StateComp.IsInState(SceneItemStateComponent.ESceneItemState.Normal))
		{
			return false;
		}
		if (SceneTeamModel.Instance.IsPhantomTeam)
		{
			return false;
		}
		if (!CheckPlayerHasBuff())
		{
			return false;
		}
		return true;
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

	private void OnBuffOperateCallBack(BuffOperateType type, bool isSuccess)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if (((int)type == 1) & isSuccess)
		{
			PlayPerformance();
		}
		else
		{
			IsBusyConsuming = false;
		}
	}

	private void PlayPerformance()
	{
		if (!string.IsNullOrEmpty(BulletId))
		{
			CreateBullet();
		}
		else
		{
			OnPerformanceComplete();
		}
	}

	private void CreateBullet()
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected Obj, but got Unknown
		TsBaseCharacter baseCharacter = Global.BaseCharacter;
		if (baseCharacter != null)
		{
			CharacterActorComponent characterActorComponent = baseCharacter.CharacterActorComponent;
			Entity entity = ((EntityComponent)characterActorComponent).Entity;
			BulletModel.Instance.SetEntityIdByCustomKey(((ObjectBase)entity).Id, "HeiShiSuo", ((ObjectBase)((EntityComponent)this).Entity).Id);
			BulletController.Instance.CreateBulletCustomTarget(Global.BaseCharacter, BulletId, characterActorComponent.ActorTransform, new BulletController.BulletCreateParams(), ContextMessageId);
			EventSystem.Instance.AddWithTarget<HitInformation>(this, EEventName.OnSceneItemHitByHitData, OnHit);
			BulletTimeOutTimerHandle = TimerSystem.Instance.Delay((TTimerAction)OnBulletTimeOut, 5000f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void OnHit(HitInformation hitData)
	{
		if (hitData.ReBulletData.Base.HitConditionTagId == HIT_CONDITION_TAGID)
		{
			Entity val = EntitySystem.Instance.Get(hitData.BulletEntityId);
			if (val != null && ((ObjectBase)val).Valid)
			{
				BulletController.Instance.DestroyBullet(hitData.BulletEntityId, summonChild: false);
			}
			if (BulletTimeOutTimerHandle != null)
			{
				TimerSystem.Instance.Remove(BulletTimeOutTimerHandle);
				BulletTimeOutTimerHandle = null;
			}
			EventSystem.Instance.RemoveWithTarget<HitInformation>(this, EEventName.OnSceneItemHitByHitData, OnHit);
			OnPerformanceComplete();
		}
	}

	private void OnBulletTimeOut(float delta)
	{
		OnBulletTimeOut();
	}

	private void OnBulletTimeOut()
	{
		if (EventSystem.Instance.HasWithTarget<HitInformation>(this, EEventName.OnSceneItemHitByHitData, OnHit))
		{
			EventSystem.Instance.RemoveWithTarget<HitInformation>(this, EEventName.OnSceneItemHitByHitData, OnHit);
		}
		BulletTimeOutTimerHandle = null;
		OnPerformanceComplete();
	}

	private void OnPerformanceComplete()
	{
		LevelGamePlayController.Instance.EntityBuffProducerRequest(CreatureDataId, (EntityBuffProducerResponse? response, CallbackStatus? _) =>
		{
			IsBusyConsuming = false;
		});
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemBuffConsumerComponent sceneItemBuffConsumerComponent = (SceneItemBuffConsumerComponent)(object)componentTemplate;
		if (sceneItemBuffConsumerComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemBuffConsumerComponent.CommonTagComp == null)
		{
			CommonTagComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CommonTagComp), "CommonTagComp"))
		{
			return false;
		}
		if (sceneItemBuffConsumerComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (sceneItemBuffConsumerComponent.HitComp == null)
		{
			HitComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitComp), "HitComp"))
		{
			return false;
		}
		if (sceneItemBuffConsumerComponent.RangeComp == null)
		{
			RangeComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RangeComp), "RangeComp"))
		{
			return false;
		}
		CreatureDataId = sceneItemBuffConsumerComponent.CreatureDataId;
		BulletId = sceneItemBuffConsumerComponent.BulletId;
		BuffId = sceneItemBuffConsumerComponent.BuffId;
		if (sceneItemBuffConsumerComponent.BulletTimeOutTimerHandle == null)
		{
			BulletTimeOutTimerHandle = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BulletTimeOutTimerHandle), "BulletTimeOutTimerHandle"))
		{
			return false;
		}
		ContextMessageId = sceneItemBuffConsumerComponent.ContextMessageId;
		IsBusyConsuming = sceneItemBuffConsumerComponent.IsBusyConsuming;
		return true;
	}
}
