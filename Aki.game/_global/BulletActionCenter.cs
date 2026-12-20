using System;
using System.Collections.Generic;

public class BulletActionCenter
{
	private BulletActionContainer[]? BulletActionContainerList;

	private Dictionary<List<BulletActionOverride>, BulletActionCenter>? VariantCenterMap;

	public void Init()
	{
		InitActions();
	}

	public void Clear()
	{
		if (VariantCenterMap != null)
		{
			foreach (BulletActionCenter value in VariantCenterMap.Values)
			{
				value.Clear();
			}
			VariantCenterMap = null;
		}
		BulletActionContainerList = null;
	}

	private void InitAsVariant(BulletActionCenter baseCenter, List<BulletActionOverride> overrides)
	{
		BulletActionContainer[] bulletActionContainerList = baseCenter.BulletActionContainerList;
		BulletActionContainerList = new BulletActionContainer[bulletActionContainerList.Length];
		Array.Copy(bulletActionContainerList, BulletActionContainerList, bulletActionContainerList.Length);
		foreach (BulletActionOverride @override in overrides)
		{
			BulletActionContainer bulletActionContainer = new BulletActionContainer();
			bulletActionContainer.InitAsOverride(bulletActionContainerList[(int)@override.Type], @override.ActionClass, @override.IsPersistentAction);
			BulletActionContainerList[(int)@override.Type] = bulletActionContainer;
		}
	}

	public BulletActionCenter GetVariant(List<BulletActionOverride> overrides)
	{
		if (VariantCenterMap != null && VariantCenterMap.TryGetValue(overrides, out BulletActionCenter value))
		{
			return value;
		}
		if (VariantCenterMap == null)
		{
			VariantCenterMap = new Dictionary<List<BulletActionOverride>, BulletActionCenter>();
		}
		BulletActionCenter bulletActionCenter = new BulletActionCenter();
		bulletActionCenter.InitAsVariant(this, overrides);
		VariantCenterMap[overrides] = bulletActionCenter;
		return bulletActionCenter;
	}

	private void InitActions()
	{
		BulletActionContainerList = new BulletActionContainer[21];
		InitAction(EBulletAction.Test, typeof(BulletActionInfoSimple), typeof(BulletActionTest));
		InitAction(EBulletAction.InitBullet, typeof(BulletActionInfoSimple), typeof(BulletActionInitBullet));
		InitAction(EBulletAction.InitHit, typeof(BulletActionInfoSimple), typeof(BulletActionInitHit));
		InitAction(EBulletAction.InitMove, typeof(BulletActionInfoSimple), typeof(BulletActionInitMove));
		InitAction(EBulletAction.InitRender, typeof(BulletActionInfoSimple), typeof(BulletActionInitRender), isPersistentAction: true);
		InitAction(EBulletAction.TimeScale, typeof(BulletActionInfoSimple), typeof(BulletActionTimeScale), isPersistentAction: true);
		InitAction(EBulletAction.AfterInit, typeof(BulletActionInfoSimple), typeof(BulletActionAfterInit));
		InitAction(EBulletAction.InitCollision, typeof(BulletActionInfoSimple), typeof(BulletActionInitCollision));
		InitAction(EBulletAction.UpdateEffect, typeof(BulletActionInfoSimple), typeof(BulletActionUpdateEffect), isPersistentAction: true);
		InitAction(EBulletAction.UpdateAttackerFrozen, typeof(BulletActionInfoSimple), typeof(BulletActionUpdateAttackerFrozen), isPersistentAction: true);
		InitAction(EBulletAction.UpdateLiveTime, typeof(BulletActionInfoSimple), typeof(BulletActionUpdateLiveTime), isPersistentAction: true);
		InitAction(EBulletAction.Child, typeof(BulletActionInfoSimple), typeof(BulletActionChild), isPersistentAction: true);
		InitAction(EBulletAction.SummonBullet, typeof(BulletActionInfoSummonBullet), typeof(BulletActionSummonBullet));
		InitAction(EBulletAction.SummonEntity, typeof(BulletActionInfoSimple), typeof(BulletActionSummonEntity));
		InitAction(EBulletAction.DestroyBullet, typeof(BulletActionInfoDestroyBullet), typeof(BulletActionDestroyBullet));
		InitAction(EBulletAction.AttachActor, typeof(BulletActionInfoAttachActor), typeof(BulletActionAttachActor));
		InitAction(EBulletAction.AttachParentEffect, typeof(BulletActionInfoSimple), typeof(BulletActionAttachParentEffect), isPersistentAction: true);
		InitAction(EBulletAction.DelayDestroyBullet, typeof(BulletActionInfoDelayDestroyBullet), typeof(BulletActionDelayDestroyBullet), isPersistentAction: true);
		InitAction(EBulletAction.SceneInteract, typeof(BulletActionInfoSimple), typeof(BulletActionSceneInteract), isPersistentAction: true);
		InitAction(EBulletAction.UpdateKfc, typeof(BulletActionInfoSimple), typeof(BulletActionUpdateKfc), isPersistentAction: true);
		InitAction(EBulletAction.DestroyOnReachDest, typeof(BulletActionInfoSimple), typeof(BulletActionDestroyOnReachDest), isPersistentAction: true);
	}

	private void InitAction(EBulletAction type, Type actionInfoClass, Type actionClass, bool isPersistentAction = false)
	{
		if (BulletActionContainerList[(int)type] == null)
		{
			BulletActionContainer bulletActionContainer = new BulletActionContainer();
			bulletActionContainer.Init(type, actionInfoClass, actionClass, isPersistentAction);
			BulletActionContainerList[(int)type] = bulletActionContainer;
		}
	}

	public BulletActionContainer GetBulletActionContainer(EBulletAction type)
	{
		return BulletActionContainerList[(int)type];
	}

	public BulletActionInfoBase CreateBulletActionInfo(EBulletAction type)
	{
		return GetBulletActionContainer(type).GetActionInfo();
	}

	public void RecycleBulletActionInfo(BulletActionInfoBase actionInfo)
	{
		GetBulletActionContainer(actionInfo.Type).RecycleActionInfo(actionInfo);
	}

	public BulletActionBase CreateBulletAction(EBulletAction type)
	{
		return GetBulletActionContainer(type).GetAction();
	}

	public void RecycleBulletAction(BulletActionBase action)
	{
		GetBulletActionContainer(action.Type).RecycleAction(action);
	}
}
