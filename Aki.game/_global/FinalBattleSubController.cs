using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.KuroSimpleCombat;
using UnrealEngine;

public class FinalBattleSubController : KscSubControllerBase
{
	private readonly FinalBattleEntityRedirectFilter EntityRedirectFilter = new FinalBattleEntityRedirectFilter();

	protected override void CreateModel()
	{
		SubModel = new FinalBattleSubModel();
	}

	public FinalBattleSubModel GetModel()
	{
		return (FinalBattleSubModel)SubModel;
	}

	public override bool IsTargetMap(int instSubType)
	{
		return false;
	}

	protected override void CreateEntityFilter()
	{
		RedirectFilter = EntityRedirectFilter;
	}

	protected override void OnInitMap()
	{
	}

	protected override void OnMapLoaded()
	{
		InitBulletWorld();
		LoadBulletDataTable();
	}

	protected override void OnWorldDone()
	{
		DamageUiController.Instance.UpdateKscWorld();
	}

	protected override void OnWorldReset()
	{
		ClearBulletWorld();
		GetModel().BulletDataTable = null;
	}

	protected override void AddKscPlayerEntity()
	{
	}

	private void LoadBulletDataTable()
	{
		FinalBattleSubModel model = GetModel();
		string bulletDtPath = model.GetBulletDtPath();
		if (string.IsNullOrEmpty(bulletDtPath))
		{
			model.BulletDataTable = null;
			return;
		}
		UDataTable val = ResourceSystem.Instance.Load<UDataTable>(bulletDtPath, "js_undefined");
		if (val == null || !((UnrealObject)val).IsValid())
		{
			model.BulletDataTable = null;
			KscLog.Warn(KscLog.EModule.Common, (ELogAuthor)17, (UObject?)(object)KscEnv.Instance.KscWorld, "FinalBattle加载子弹DT失败", ("Path", (object)bulletDtPath));
			return;
		}
		model.BulletDataTable = val;
		UBulletWorld kuroBulletWorld = BulletModel.Instance.GetKuroBulletWorld();
		if (kuroBulletWorld != null)
		{
			kuroBulletWorld.AddCommonBulletDataTable(val);
		}
	}

	public override void OnEntityRemoved(KscRemoveContext context, Dictionary<long, SimpleCombatEntityDieContext> protoContexts)
	{
		IFinalBattleCombatInfo entity = GetModel().GetEntity((int)context.CreatureDataId);
		if (entity != null)
		{
			SimpleCombatEntityDieContext val = SimpleCombatEntityDieContext.Create();
			Vector val2 = Vector.Create();
			val2.X = (float)context.Location.X;
			val2.Y = (float)context.Location.Y;
			val2.Z = (float)context.Location.Z;
			val.DiePos = val2;
			if (entity.EntityType == EFinalBattleEntityType.Monster)
			{
				GPUMonsterKilledCtxPb val3 = GPUMonsterKilledCtxPb.Create();
				val3.EntityId = context.CreatureDataId;
				val.GPUMonsterKilledCtx = val3;
			}
			else if (entity.EntityType == EFinalBattleEntityType.Role)
			{
				GPURoleKilledCtxPb val4 = GPURoleKilledCtxPb.Create();
				val4.EntityId = context.CreatureDataId;
				val.GPURoleKilledCtx = val4;
			}
			protoContexts[context.CreatureDataId] = val;
		}
	}

	protected override void SyncPlayerTransform()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (GetModel().KscPlayerEntity == null)
		{
			return;
		}
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity != null && getCurrentEntity.Entity != null)
		{
			FTransformDouble val = ((AActor)((Entity)getCurrentEntity.Entity).GetComponent<CharacterActorComponent>().Actor).D_GetTransform();
			AKSC_Entity kscPlayerEntity = GetModel().KscPlayerEntity;
			if (kscPlayerEntity != null)
			{
				kscPlayerEntity.SetTransformByWorld(ref val);
			}
		}
	}
}
