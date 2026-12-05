using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using Google.Protobuf;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class DynamicPortalCreatorComponent : EntityComponent
{
	private CreatureDataComponent? CreatureDataComp;

	private DynamicPortalCreatorComponent? Config;

	private SceneItemHitComponent? HitComp;

	private readonly List<long> BulletIds = new List<long>();

	private IDynamicPortalByBullet? BulletTypeConfig;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		object param = args.GetP1<CreateEntityData>().GetParam<DynamicPortalCreatorComponent>();
		Config = (DynamicPortalCreatorComponent)param;
		if ((int)((IDynamicPortalCreateMode)Config.Model).Type == 0)
		{
			BulletTypeConfig = Config.Model;
			BulletIds.Add(BulletTypeConfig.TypeA.BulletId);
			BulletIds.Add(BulletTypeConfig.TypeB.BulletId);
		}
		return true;
	}

	protected override bool OnStart()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		CreatureDataComp = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		if ((int)((IDynamicPortalCreateMode)Config.Model).Type == 0)
		{
			HitComp = ((EntityComponent)this).Entity.GetComponent<SceneItemHitComponent>();
		}
		return true;
	}

	protected override void OnActivate()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((IDynamicPortalCreateMode)Config.Model).Type == 0)
		{
			AddHitEvent();
		}
	}

	protected override bool OnEnd()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if ((int)((IDynamicPortalCreateMode)Config.Model).Type == 0)
		{
			RemoveHitEvent();
		}
		return true;
	}

	public IPortalRenderConfig? GetPortalRenderConfig()
	{
		DynamicPortalCreatorComponent? config = Config;
		if (config == null)
		{
			return null;
		}
		return ((IDynamicPortalCreateMode)config.Model).RenderConfig;
	}

	private void AddHitEvent()
	{
		if (HitComp != null)
		{
			HitComp.AddComponentHitCondition((EntityComponent)(object)this, HitBulletIdCheck);
			EventSystem.Instance.AddWithTarget<HitInformation>(this, EEventName.OnSceneItemHitByHitData, OnSceneItemHit);
		}
	}

	private void RemoveHitEvent()
	{
		if (HitComp != null)
		{
			HitComp.RemoveComponentHitCondition((EntityComponent)(object)this, HitBulletIdCheck);
			if (EventSystem.Instance.HasWithTarget<HitInformation>(this, EEventName.OnSceneItemHitByHitData, OnSceneItemHit))
			{
				EventSystem.Instance.RemoveWithTarget<HitInformation>(this, EEventName.OnSceneItemHitByHitData, OnSceneItemHit);
			}
		}
	}

	private bool HitBulletIdCheck(HitInformation hitData)
	{
		long bulletId = hitData.BulletId;
		return BulletIds.Contains(bulletId);
	}

	private void OnSceneItemHit(HitInformation hitData)
	{
		AwakeDynamicPortalRequest val = AwakeDynamicPortalRequest.Create();
		val.EntityId = CreatureDataComp.GetCreatureDataId();
		val.BulletId = (int)((hitData.BulletId >= int.MinValue && hitData.BulletId <= int.MaxValue) ? hitData.BulletId : hitData.BulletEntityId);
		val.IsAwake = true;
		Net.Instance.Call((ERequestMessageId)24473, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Invalid comparison between Unknown and I4
			AwakeDynamicPortalResponse val2 = (AwakeDynamicPortalResponse)msg;
			Nullable val3 = ((val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
			if (val3.HasValue)
			{
				ErrorCode valueOrDefault = val3.GetValueOrDefault();
				if ((int)valueOrDefault == 0 || (int)valueOrDefault == 2000033)
				{
					return;
				}
			}
			ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 17133);
		}), 0);
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		DynamicPortalCreatorComponent dynamicPortalCreatorComponent = (DynamicPortalCreatorComponent)(object)componentTemplate;
		if (dynamicPortalCreatorComponent.CreatureDataComp == null)
		{
			CreatureDataComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureDataComp), "CreatureDataComp"))
		{
			return false;
		}
		if (dynamicPortalCreatorComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (dynamicPortalCreatorComponent.HitComp == null)
		{
			HitComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitComp), "HitComp"))
		{
			return false;
		}
		if (dynamicPortalCreatorComponent.BulletIds != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BulletIds), "BulletIds"))
		{
			return false;
		}
		if (dynamicPortalCreatorComponent.BulletTypeConfig == null)
		{
			BulletTypeConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)BulletTypeConfig), "BulletTypeConfig"))
		{
			return false;
		}
		return true;
	}
}
