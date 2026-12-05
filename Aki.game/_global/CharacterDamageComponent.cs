using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.DeadRevive;

public class CharacterDamageComponent : BaseDamageComponent
{
	private CharacterHitComponent? HitComponent;

	private CharacterUnifiedStateComponent? UnifiedStateComponent;

	private CharacterMoveComponent? MoveComponent;

	private double FallingSpeedThreshold;

	private double FallingStartTime;

	private new CharacterActorComponent? ActorComponent => base.ActorComponent as CharacterActorComponent;

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnStart()
	{
		if (!base.OnStart())
		{
			return false;
		}
		base.ActorComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterActorComponent>();
		HitComponent = ((EntityComponent)this).Entity.CheckGetComponent<CharacterHitComponent>();
		UnifiedStateComponent = ((EntityComponent)this).Entity.GetComponent<CharacterUnifiedStateComponent>();
		MoveComponent = ((EntityComponent)this).Entity.GetComponent<CharacterMoveComponent>();
		FallingSpeedThreshold = GetFallingSpeedThreshold();
		return true;
	}

	protected override void OnTick(float delta)
	{
		if ((MoveComponent?.GravityDirect ?? Vector.DownVectorProxy).DotProduct(ActorComponent.ActorVelocityProxy) >= FallingSpeedThreshold)
		{
			if (FallingStartTime == 0.0)
			{
				FallingStartTime = Time.Instance.WorldTimeSeconds;
			}
		}
		else
		{
			FallingStartTime = 0.0;
		}
	}

	public void FallInjure()
	{
		if (!TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.无敌"]) && UnifiedStateComponent?.IsInGame == true && !DeadReviveModel.Instance.SkipFallInjure && !TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.跌落无伤"]))
		{
			double num = (MoveComponent?.GravityUp ?? Vector.UpVectorProxy).DotProduct(ActorComponent.ActorVelocityProxy);
			double fallingHeight = GetFallingHeight();
			if (0.0 - num < FallingSpeedThreshold)
			{
				FallingStartTime = 0.0;
			}
			double num2 = ((FallingStartTime != 0.0) ? (Time.Instance.WorldTimeSeconds - FallingStartTime) : 0.0);
			double num3 = Math.Ceiling(CalculateFallInjure(0.0 - num, fallingHeight, num2));
			((EntityComponent)this).Entity.GetComponent<UeMovementTickManageComponent>()?.DumpVelocityCacheInfo("跌落伤害处理");
			if (!(num3 <= 0.0))
			{
				long creatureDataId = CreatureDataComponent.GetCreatureDataId();
				((EntityComponent)this).Entity.GetComponent<CharacterMovementSyncComponent>().CollectSampleAndSend();
				CreatureController.Instance.LandingDamageRequest(creatureDataId, num, (int)(num2 * 1000.0));
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnFallInjure, (float)num3, p2: false);
				BuffComponent?.RemoveBuffByEffectType(EExtraEffectId.Frozen, "跌落伤害移除冰冻buff");
				HitComponent.NeedCalculateFallInjure = false;
			}
		}
	}

	private double CalculateFallInjure(double lastSpeedZ, double height, double time)
	{
		double num = 0.0;
		float currentValue = AttributeComponent.GetCurrentValue((EAttributeType)2);
		num = ((!CreatureDataComponent.IsRealMonster()) ? Calculation.LandingDamageCalculationRole(lastSpeedZ, time, currentValue) : Calculation.LandingDamageCalculationMonster(height, currentValue));
		if (num <= 0.0)
		{
			return 0.0;
		}
		return num;
	}

	private double GetFallingHeight()
	{
		if (!HitComponent.NeedCalculateFallInjure)
		{
			return 0.0;
		}
		double z = HitComponent.BeHitLocation.Z;
		double z2 = ActorComponent.ActorLocationProxy.Z;
		if (!(z > z2))
		{
			return 0.0;
		}
		return z - z2;
	}

	private double GetFallingSpeedThreshold()
	{
		return ConfigCommonParamById.GetIntArrayConfig("landing_damage_args_role")[1];
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterDamageComponent characterDamageComponent = (CharacterDamageComponent)(object)componentTemplate;
		if (characterDamageComponent.HitComponent == null)
		{
			HitComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)HitComponent), "HitComponent"))
		{
			return false;
		}
		if (characterDamageComponent.UnifiedStateComponent == null)
		{
			UnifiedStateComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComponent), "UnifiedStateComponent"))
		{
			return false;
		}
		if (characterDamageComponent.MoveComponent == null)
		{
			MoveComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComponent), "MoveComponent"))
		{
			return false;
		}
		FallingSpeedThreshold = characterDamageComponent.FallingSpeedThreshold;
		FallingStartTime = characterDamageComponent.FallingStartTime;
		return true;
	}
}
