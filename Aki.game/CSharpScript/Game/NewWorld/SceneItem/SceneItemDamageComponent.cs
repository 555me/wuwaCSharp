using System;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.NewWorld.SceneItem.Util;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemDamageComponent : EntityComponent
{
	private SceneItemHitComponent? HitComp;

	private float MaxDurablePoint;

	private float CurDurablePoint;

	private Action<HitInformation>? OnSceneItemHitByHitData;

	private Action<int>? OnSceneItemDurabilityChange;

	private DestructibleItem? Config;

	private BaseActorComponent? ActorComponent;

	private Vector? HitPointOffset;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemDamageComponent>();
		DestructibleItem config = (DestructibleItem)((param is DestructibleItem) ? param : null);
		Config = config;
		ActorComponent = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		float? x = Config.HitPoint.X;
		double num = ((x.HasValue && x.GetValueOrDefault() != 0f) ? Config.HitPoint.X.Value : 0f);
		x = Config.HitPoint.Y;
		double num2 = ((x.HasValue && x.GetValueOrDefault() != 0f) ? Config.HitPoint.Y.Value : 0f);
		x = Config.HitPoint.Z;
		HitPointOffset = Vector.Create(num, num2, (double)((x.HasValue && x.GetValueOrDefault() != 0f) ? Config.HitPoint.Z.Value : 0f));
		CreatureDataComponent component = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		int durability = Config.Durability;
		MaxDurablePoint = ((durability != 0) ? durability : 100);
		CurDurablePoint = component.GetDurabilityValue();
		return true;
	}

	protected override bool OnStart()
	{
		HitComp = ((EntityComponent)this).Entity.GetComponent<SceneItemHitComponent>();
		HitComp.RegisterComponent((EntityComponent)(object)this, (IHitComponentBase?)(object)Config);
		OnSceneItemHitByHitData = OnHit;
		EventSystem.Instance.AddWithTarget(this, EEventName.OnSceneItemHitByHitData, OnSceneItemHitByHitData);
		OnSceneItemDurabilityChange = (int durability) =>
		{
			if (CurDurablePoint != (float)durability)
			{
				CurDurablePoint = durability;
			}
		};
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneItemDurabilityChange, OnSceneItemDurabilityChange);
		return true;
	}

	protected override bool OnEnd()
	{
		if (OnSceneItemHitByHitData != null)
		{
			EventSystem.Instance.RemoveWithTarget(this, EEventName.OnSceneItemHitByHitData, OnSceneItemHitByHitData);
			OnSceneItemHitByHitData = null;
		}
		if (OnSceneItemDurabilityChange != null)
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnSceneItemDurabilityChange, OnSceneItemDurabilityChange);
			OnSceneItemDurabilityChange = null;
		}
		return true;
	}

	private void OnHit(HitInformation hitData)
	{
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		if (Config.MatchRoleOption != null && Config.MatchRoleOption.Count > 0)
		{
			if (!SceneTeamController.Instance.IsMatchRoleOption(Config.MatchRoleOption))
			{
				return;
			}
		}
		else if (SceneTeamModel.Instance.IsPhantomTeam)
		{
			return;
		}
		BaseActorComponent component = hitData.Attacker.GetComponent<BaseActorComponent>();
		bool flag = SceneItemHitUtils.CheckHitDataMatchPlayerAttack(hitData);
		if (component == null || !((EntityComponent)component).Valid || (!flag && !IgnoreOnlyPlayerAttack()))
		{
			return;
		}
		DestructibleItem? config = Config;
		if ((((config != null) ? ((IHitComponentBase)config).HitBullet : null) == null || SceneItemHitUtils.CheckHitDataMatchBulletType(((IHitComponentBase)Config).HitBullet, hitData, ((EntityComponent)this).Entity)) && !(CurDurablePoint <= 0f) && hitData.DamageId > 0 && CurDurablePoint > 0f)
		{
			BaseInfoComponent? baseInfo = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetBaseInfo();
			Nullable val;
			if (baseInfo == null)
			{
				val = null;
			}
			else
			{
				IEntityCategory category = baseInfo.Category;
				val = ((category != null) ? category.ControlMatchType : ((Nullable)null));
			}
			Nullable val2 = val;
			if (val2.HasValue)
			{
				val2.GetValueOrDefault();
				_ = 3;
			}
			LevelGamePlayController.Instance.ThrowDamageChangeRequest(((ObjectBase)((EntityComponent)this).Entity).Id, hitData.DamageId);
		}
	}

	public Vector GetHitPoint()
	{
		Vector val = Vector.Create((IVector)(object)HitPointOffset);
		Vector val2 = Vector.Create();
		Vector val3 = Vector.Create();
		ActorComponent.ActorForwardProxy.Multiply(val.X, val3);
		val2.AdditionEqual(val3);
		ActorComponent.ActorRightProxy.Multiply(val.Y, val3);
		val2.AdditionEqual(val3);
		ActorComponent.ActorUpProxy.Multiply(val.Z, val3);
		val2.AdditionEqual(val3);
		ActorComponent.ActorLocationProxy.Addition(val2, val2);
		return val2;
	}

	public float GetMaxDurablePoint()
	{
		return MaxDurablePoint;
	}

	private bool IgnoreOnlyPlayerAttack()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Invalid comparison between Unknown and I4
		DestructibleItem? config = Config;
		if (config == null)
		{
			return false;
		}
		IHitBulletType hitBullet = ((IHitComponentBase)config).HitBullet;
		return (int)((hitBullet != null) ? new Nullable(hitBullet.Type) : ((Nullable)null)).GetValueOrDefault() == 5;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemDamageComponent sceneItemDamageComponent = (SceneItemDamageComponent)(object)componentTemplate;
		if (sceneItemDamageComponent.HitComp == null)
		{
			HitComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitComp), "HitComp"))
		{
			return false;
		}
		MaxDurablePoint = sceneItemDamageComponent.MaxDurablePoint;
		CurDurablePoint = sceneItemDamageComponent.CurDurablePoint;
		if (sceneItemDamageComponent.OnSceneItemHitByHitData == null)
		{
			OnSceneItemHitByHitData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnSceneItemHitByHitData), "OnSceneItemHitByHitData"))
		{
			return false;
		}
		if (sceneItemDamageComponent.OnSceneItemDurabilityChange == null)
		{
			OnSceneItemDurabilityChange = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)OnSceneItemDurabilityChange), "OnSceneItemDurabilityChange"))
		{
			return false;
		}
		if (sceneItemDamageComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (sceneItemDamageComponent.ActorComponent == null)
		{
			ActorComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComponent), "ActorComponent"))
		{
			return false;
		}
		if (sceneItemDamageComponent.HitPointOffset == null)
		{
			HitPointOffset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitPointOffset), "HitPointOffset"))
		{
			return false;
		}
		return true;
	}
}
