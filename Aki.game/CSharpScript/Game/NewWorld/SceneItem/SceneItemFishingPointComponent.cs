using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemFishingPointComponent : EntityComponent
{
	private CreatureDataComponent? CreatureDataComp;

	private PawnHeadInfoComponent? PawnHeadInfoComp;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		PawnHeadInfoComp = ((EntityComponent)this).Entity.GetComponent<PawnHeadInfoComponent>();
		BaseInfoComponent? baseInfo = CreatureDataComp.GetBaseInfo();
		Nullable val;
		if (baseInfo == null)
		{
			val = null;
		}
		else
		{
			IEntityCategory category = baseInfo.Category;
			val = ((category != null) ? category.FishingMechanismType : ((Nullable)null));
		}
		if (val != (Nullable)0)
		{
			RefreshPointEnable(enable: true);
			return true;
		}
		int pbDataId = CreatureDataComp.GetPbDataId();
		FishingPointData fishingPointDataByPbEntityId = FishingModel.Instance.GetFishingPointDataByPbEntityId(pbDataId);
		if (fishingPointDataByPbEntityId != null)
		{
			RefreshPointEnable(fishingPointDataByPbEntityId.CurrentCount > 0);
		}
		else
		{
			RefreshPointEnable(enable: false);
		}
		return true;
	}

	protected override bool OnEnd()
	{
		if (EventSystem.Instance.Has<bool>(EEventName.DriveFishingShipStateChanged, RefreshHeadInfoEnable))
		{
			EventSystem.Instance.Remove<bool>(EEventName.DriveFishingShipStateChanged, RefreshHeadInfoEnable);
		}
		return true;
	}

	public void RefreshFishingPoint(FishingPointData data)
	{
		RefreshPointEnable(data.CurrentCount > 0);
	}

	private void RefreshPointEnable(bool enable)
	{
		if (enable)
		{
			((EntityComponent)this).Entity.EnableByKey((EEntityDisableKey)3, true);
			bool enable2 = FishingModel.Instance.GetShipData().IsShipDriving();
			RefreshHeadInfoEnable(enable2);
			if (!EventSystem.Instance.Has<bool>(EEventName.DriveFishingShipStateChanged, RefreshHeadInfoEnable))
			{
				EventSystem.Instance.Add<bool>(EEventName.DriveFishingShipStateChanged, RefreshHeadInfoEnable);
			}
		}
		else
		{
			if (EventSystem.Instance.Has<bool>(EEventName.DriveFishingShipStateChanged, RefreshHeadInfoEnable))
			{
				EventSystem.Instance.Remove<bool>(EEventName.DriveFishingShipStateChanged, RefreshHeadInfoEnable);
			}
			((EntityComponent)this).Entity.DisableByKey((EEntityDisableKey)3, true);
			RefreshHeadInfoEnable(enable: false);
		}
	}

	private void RefreshHeadInfoEnable(bool enable)
	{
		PawnHeadInfoComp?.EnableHeadInfo(enable, EHeadInfoHiddenReason.FishingPoint);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemFishingPointComponent sceneItemFishingPointComponent = (SceneItemFishingPointComponent)(object)componentTemplate;
		if (sceneItemFishingPointComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (sceneItemFishingPointComponent.PawnHeadInfoComp == null)
		{
			PawnHeadInfoComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PawnHeadInfoComp), "PawnHeadInfoComp"))
		{
			return false;
		}
		return true;
	}
}
