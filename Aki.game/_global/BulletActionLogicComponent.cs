using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.TypeScript.Game.NewWorld.Bullet.LogicDataClass;
using UnrealEngine;

public class BulletActionLogicComponent : EntityComponent
{
	private BulletInfo? BulletInfo;

	private BulletDataMain? BulletData;

	private List<BulletLogicControllerBase>? OnBeginController;

	private List<BulletLogicControllerBase>? OnHitController;

	private List<BulletLogicControllerBase>? OnDestroyController;

	private List<BulletLogicReboundController>? OnReboundController;

	private List<BulletLogicBulletCollisionController>? OnCollisionController;

	private List<BulletLogicControllerBase>? OnSupportController;

	private List<BulletLogicControllerBase>? OnMovementController;

	private List<BulletLogicControllerBase>? OnHitBulletController;

	private List<BulletLogicControllerBase>? OnTickController;

	private bool ObstaclesDetectInternal;

	private bool BulletIsProcessByTime;

	public bool ObstaclesDetect => ObstaclesDetectInternal;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		BulletInfo = (((EntityComponent)this).Entity as BulletEntity)?.GetBulletInfo();
		BulletInfo.ActionLogicComponent = this;
		BulletData = BulletInfo.BulletDataMain;
		BulletIsProcessByTime = BulletData.Base.ContinuesCollision && (BulletInfo.CollisionInfo.IntervalMs > 0f || BulletData.Base.CollisionActiveDelay > 0f);
		List<LogicDataBase> gbDataList = BulletData.Execution.GbDataList;
		if (gbDataList != null && gbDataList.Count > 0)
		{
			foreach (LogicDataBase item in gbDataList)
			{
				BulletLogicControllerBase bulletLogicControllerBase = NewController((UKuroBpDataAsset)(object)item);
				if (bulletLogicControllerBase == null)
				{
					continue;
				}
				if (item.ExecuteStage == EBulletLogicStage.OnBegin)
				{
					if (OnBeginController == null)
					{
						OnBeginController = new List<BulletLogicControllerBase>();
					}
					OnBeginController.Add(bulletLogicControllerBase);
				}
				else if (item.ExecuteStage == EBulletLogicStage.OnDestroy)
				{
					if (OnDestroyController == null)
					{
						OnDestroyController = new List<BulletLogicControllerBase>();
					}
					OnDestroyController.Add(bulletLogicControllerBase);
				}
				else if (item.ExecuteStage == EBulletLogicStage.OnHit)
				{
					if (OnHitController == null)
					{
						OnHitController = new List<BulletLogicControllerBase>();
					}
					OnHitController.Add(bulletLogicControllerBase);
				}
				else if (item.ExecuteStage == EBulletLogicStage.OnRebound)
				{
					if (OnReboundController == null)
					{
						OnReboundController = new List<BulletLogicReboundController>();
					}
					OnReboundController.Add(bulletLogicControllerBase as BulletLogicReboundController);
				}
				else if (item.ExecuteStage == EBulletLogicStage.OnSupport)
				{
					if (OnSupportController == null)
					{
						OnSupportController = new List<BulletLogicControllerBase>();
					}
					OnSupportController.Add(bulletLogicControllerBase);
				}
				else if (item.ExecuteStage == EBulletLogicStage.ReplaceMove)
				{
					if (OnMovementController == null)
					{
						OnMovementController = new List<BulletLogicControllerBase>();
					}
					OnMovementController.Add(bulletLogicControllerBase);
				}
				else if (item.ExecuteStage == EBulletLogicStage.OnHitBullet)
				{
					if (OnHitBulletController == null)
					{
						OnHitBulletController = new List<BulletLogicControllerBase>();
					}
					OnHitBulletController.Add(bulletLogicControllerBase);
				}
				else if (item.ExecuteStage == EBulletLogicStage.OnBulletCollision)
				{
					if (OnCollisionController == null)
					{
						OnCollisionController = new List<BulletLogicBulletCollisionController>();
					}
					OnCollisionController.Add(bulletLogicControllerBase as BulletLogicBulletCollisionController);
				}
				if (bulletLogicControllerBase.NeedTick)
				{
					if (OnTickController == null)
					{
						OnTickController = new List<BulletLogicControllerBase>();
					}
					OnTickController.Add(bulletLogicControllerBase);
				}
			}
		}
		return true;
	}

	public void OnAfterInit()
	{
		if (OnBeginController != null)
		{
			foreach (BulletLogicControllerBase item in OnBeginController)
			{
				item.OnInit();
				item.BulletLogicActionFromBase();
			}
		}
		if (OnDestroyController != null)
		{
			foreach (BulletLogicControllerBase item2 in OnDestroyController)
			{
				item2.OnInit();
			}
		}
		if (OnHitController != null)
		{
			foreach (BulletLogicControllerBase item3 in OnHitController)
			{
				item3.OnInit();
			}
		}
		if (OnReboundController != null)
		{
			foreach (BulletLogicReboundController item4 in OnReboundController)
			{
				item4.OnInit();
			}
		}
		if (OnCollisionController != null)
		{
			foreach (BulletLogicBulletCollisionController item5 in OnCollisionController)
			{
				item5.OnInit();
			}
		}
		if (OnSupportController != null)
		{
			foreach (BulletLogicControllerBase item6 in OnSupportController)
			{
				item6.OnInit();
			}
		}
		if (OnMovementController != null)
		{
			foreach (BulletLogicControllerBase item7 in OnMovementController)
			{
				item7.OnInit();
			}
		}
		if (OnHitBulletController == null)
		{
			return;
		}
		foreach (BulletLogicControllerBase item8 in OnHitBulletController)
		{
			item8.OnInit();
		}
	}

	protected override void OnTick(float delta)
	{
		if (!BulletInfo.IsInit)
		{
			return;
		}
		if (BulletIsProcessByTime && BulletInfo.CollisionInfo.HaveCharacterInBullet && OnHitController != null)
		{
			foreach (BulletLogicControllerBase item in OnHitController)
			{
				item.BulletLogicActionFromBase();
			}
		}
		if (BulletInfo.NeedDestroy || OnTickController == null)
		{
			return;
		}
		foreach (BulletLogicControllerBase item2 in OnTickController)
		{
			item2.Tick(delta);
		}
	}

	protected override bool OnEnd()
	{
		if (OnBeginController != null)
		{
			foreach (BulletLogicControllerBase item in OnBeginController)
			{
				item.OnBulletDestroy();
			}
		}
		if (OnHitController != null)
		{
			foreach (BulletLogicControllerBase item2 in OnHitController)
			{
				item2.OnBulletDestroy();
			}
		}
		if (OnDestroyController != null)
		{
			foreach (BulletLogicControllerBase item3 in OnDestroyController)
			{
				item3.OnBulletDestroy();
			}
		}
		if (OnReboundController != null)
		{
			foreach (BulletLogicReboundController item4 in OnReboundController)
			{
				item4.OnBulletDestroy();
			}
		}
		if (OnCollisionController != null)
		{
			foreach (BulletLogicBulletCollisionController item5 in OnCollisionController)
			{
				item5.OnBulletDestroy();
			}
		}
		if (OnSupportController != null)
		{
			foreach (BulletLogicControllerBase item6 in OnSupportController)
			{
				item6.OnBulletDestroy();
			}
		}
		if (OnMovementController != null)
		{
			foreach (BulletLogicControllerBase item7 in OnMovementController)
			{
				item7.OnBulletDestroy();
			}
		}
		if (OnHitBulletController != null)
		{
			foreach (BulletLogicControllerBase item8 in OnHitBulletController)
			{
				item8.OnBulletDestroy();
			}
		}
		ObstaclesDetectInternal = false;
		return true;
	}

	public void ActionDestroy()
	{
		if (OnDestroyController == null)
		{
			return;
		}
		foreach (BulletLogicControllerBase item in OnDestroyController)
		{
			item.BulletLogicActionFromBase();
		}
	}

	public void ActionHit(BulletHitActorData hitActorData)
	{
		if (!BulletInfo.IsInit || BulletIsProcessByTime || OnHitController == null)
		{
			return;
		}
		foreach (BulletLogicControllerBase item in OnHitController)
		{
			item.BulletLogicActionFromBase(hitActorData);
		}
	}

	public void ActionHitObstacles(BulletHitActorData hitActorData)
	{
		if (!BulletInfo.IsInit || OnHitController == null)
		{
			return;
		}
		foreach (BulletLogicControllerBase item in OnHitController)
		{
			item.BulletLogicActionOnHitObstaclesFromBase(hitActorData);
		}
	}

	public void ActionRebound(BulletInfo otherBulletInfo)
	{
		if (OnReboundController == null)
		{
			return;
		}
		foreach (BulletLogicReboundController item in OnReboundController)
		{
			item.BulletLogicAction(otherBulletInfo);
		}
	}

	public void ActionCollision(BulletInfo otherBulletInfo)
	{
		if (OnCollisionController == null)
		{
			return;
		}
		foreach (BulletLogicBulletCollisionController item in OnCollisionController)
		{
			item.BulletLogicAction(otherBulletInfo);
		}
	}

	public void ActionSupport(Entity otherBullet)
	{
		if ((OnSupportController == null || OnSupportController.Count <= 0) && BulletConstant.Instance.OpenCollisionLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("This.Id", BulletInfo.BulletRowName);
			buffer[1] = ("this.OnSupportController.Len", OnSupportController?.Count);
			instance.Info((ELogModule)72, (ELogAuthor)21, "与子弹碰撞, 执行Support", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (OnSupportController == null)
		{
			return;
		}
		foreach (BulletLogicControllerBase item in OnSupportController)
		{
			item.BulletLogicActionFromBase(otherBullet);
		}
	}

	public void ActionTickMovement(float delta)
	{
		if (OnMovementController == null)
		{
			return;
		}
		foreach (BulletLogicControllerBase item in OnMovementController)
		{
			item.BulletLogicActionFromBase(delta);
		}
	}

	public void ActionHitBullet(BulletInfo otherBulletInfo)
	{
		if (OnHitBulletController == null)
		{
			return;
		}
		foreach (BulletLogicControllerBase item in OnHitBulletController)
		{
			item.BulletLogicActionFromBase(otherBulletInfo);
		}
	}

	private BulletLogicControllerBase? NewController(UKuroBpDataAsset bulletLogicBase)
	{
		if (bulletLogicBase is LogicDataCreateBullet bulletLogicBase2)
		{
			return new BulletLogicCreateBulletController(bulletLogicBase2, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataDestroyBullet bulletLogicBase3)
		{
			return new BulletLogicDestroyBulletController(bulletLogicBase3, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataForce bulletLogicBase4)
		{
			return new BulletLogicForceController(bulletLogicBase4, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataSpeedReduce bulletLogicBase5)
		{
			ObstaclesDetectInternal = true;
			return new BulletLogicSpeedReduceController(bulletLogicBase5, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataAdditiveAccelerate bulletLogicBase6)
		{
			return new BulletLogicAdditiveAccelerateController(bulletLogicBase6, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataFreeze bulletLogicBase7)
		{
			return new BulletLogicFreezeController(bulletLogicBase7, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataRebound logicConfig)
		{
			return new BulletLogicReboundController(logicConfig, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataBulletCollision logicConfig2)
		{
			return new BulletLogicBulletCollisionController(logicConfig2, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataSupport logicConfig3)
		{
			return new BulletLogicSupportController(logicConfig3, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataSplineMovement param)
		{
			return new BulletLogicCurveMovementController(param, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataShakeScreen param2)
		{
			return new BulletLogicShakeCameraController(param2, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataShowMesh bulletLogicBase8)
		{
			return new BulletLogicShowMesh(bulletLogicBase8, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataSuiGuang bulletLogicBase9)
		{
			return new BulletLogicSuiGuang(bulletLogicBase9, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataSpawnObstacles data)
		{
			return new BulletLogicSpawnObstacles(data, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataManipulatableCreateBullet bulletLogicBase10)
		{
			return new BulletLogicManipulatableCreateBullet(bulletLogicBase10, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataManipulatableTagsChange bulletLogicBase11)
		{
			return new BulletLogicManipulatableTagsChange(bulletLogicBase11, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataWhirlpool bulletLogicBase12)
		{
			return new BulletLogicWhirlpool(bulletLogicBase12, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataSpherePull bulletLogicBase13)
		{
			return new BulletLogicSpherePull(bulletLogicBase13, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataDestroyOtherBullet data2)
		{
			return new BulletLogicDestroyOtherBullet(data2, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataShield logicData)
		{
			return new BulletLogicShieldController(logicData, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataSummonRandom logicController)
		{
			return new BulletLogicSummonRandom(logicController, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataCameraModify logicData2)
		{
			return new BulletLogicCameraModify(logicData2, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataEffectSave logicController2)
		{
			return new BulletLogicEffectSave(logicController2, ((EntityComponent)this).Entity);
		}
		if (bulletLogicBase is LogicDataAddBuff logicData3)
		{
			return new BulletLogicAddBuff(logicData3, ((EntityComponent)this).Entity);
		}
		return null;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		BulletActionLogicComponent bulletActionLogicComponent = (BulletActionLogicComponent)(object)componentTemplate;
		if (bulletActionLogicComponent.BulletInfo == null)
		{
			BulletInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BulletInfo), "BulletInfo"))
		{
			return false;
		}
		if (bulletActionLogicComponent.BulletData == null)
		{
			BulletData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BulletData), "BulletData"))
		{
			return false;
		}
		if (bulletActionLogicComponent.OnBeginController == null)
		{
			OnBeginController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnBeginController), "OnBeginController"))
		{
			return false;
		}
		if (bulletActionLogicComponent.OnHitController == null)
		{
			OnHitController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnHitController), "OnHitController"))
		{
			return false;
		}
		if (bulletActionLogicComponent.OnDestroyController == null)
		{
			OnDestroyController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnDestroyController), "OnDestroyController"))
		{
			return false;
		}
		if (bulletActionLogicComponent.OnReboundController == null)
		{
			OnReboundController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnReboundController), "OnReboundController"))
		{
			return false;
		}
		if (bulletActionLogicComponent.OnCollisionController == null)
		{
			OnCollisionController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnCollisionController), "OnCollisionController"))
		{
			return false;
		}
		if (bulletActionLogicComponent.OnSupportController == null)
		{
			OnSupportController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnSupportController), "OnSupportController"))
		{
			return false;
		}
		if (bulletActionLogicComponent.OnMovementController == null)
		{
			OnMovementController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnMovementController), "OnMovementController"))
		{
			return false;
		}
		if (bulletActionLogicComponent.OnHitBulletController == null)
		{
			OnHitBulletController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnHitBulletController), "OnHitBulletController"))
		{
			return false;
		}
		if (bulletActionLogicComponent.OnTickController == null)
		{
			OnTickController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnTickController), "OnTickController"))
		{
			return false;
		}
		ObstaclesDetectInternal = bulletActionLogicComponent.ObstaclesDetectInternal;
		BulletIsProcessByTime = bulletActionLogicComponent.BulletIsProcessByTime;
		return true;
	}
}
