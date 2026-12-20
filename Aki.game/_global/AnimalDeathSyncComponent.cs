using CSharpScript.Game.Common.Event;

public class AnimalDeathSyncComponent : BaseDeathComponent
{
	private const int DISAPPEAR_REMOVE_DELAY = 1600;

	private BaseTagComponent? TagComponent;

	private BaseUnifiedStateComponent? UnifiedStateComponent;

	private bool HadPlayDeathAnim;

	internal bool IsDeathPresentationInProgress => HadPlayDeathAnim;

	public override bool NeedStartInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Invalid comparison between Unknown and I4
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		if (!base.OnStart())
		{
			return false;
		}
		TagComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseTagComponent>();
		UnifiedStateComponent = ((EntityComponent)this).Entity.CheckGetComponent<BaseUnifiedStateComponent>();
		EventSystem.Instance.AddWithTarget<HitInformation, HitContext>(((EntityComponent)this).Entity, EEventName.CharBeHitLocal, OnBeHit);
		if ((int)((EntityComponent)this).Entity.CheckGetComponent<CreatureDataComponent>().GetLivingStatus().GetValueOrDefault() == 1)
		{
			TimerSystem.Instance.Next((TTimerAction)((float _) =>
			{
				ExecuteDeath(null);
			}), (Stat)null, (string)null);
		}
		HadPlayDeathAnim = false;
		return true;
	}

	private void OnBeHit(HitInformation hitData, HitContext hitContext)
	{
		if (hitData.DamageId != 0L && !TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.无敌.通用无敌"]) && !TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]))
		{
			((EntityComponent)this).Entity.GetComponent<CharacterAiComponent>()?.DisableAi("动物死亡");
			TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]);
			CreatureController.Instance.AnimalDieRequest(((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetCreatureDataId(), ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>().ActorLocationProxy);
		}
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveWithTarget<HitInformation, HitContext>(((EntityComponent)this).Entity, EEventName.CharBeHitLocal, OnBeHit);
		return true;
	}

	public override bool ExecuteDeath(long? preMessageId)
	{
		if (!base.ExecuteDeath(preMessageId))
		{
			return false;
		}
		TagComponent?.AddTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.濒死"]);
		UnifiedStateComponent?.ResetCharState();
		PlayDieAnimation();
		EventSystem.Instance.Emit(EEventName.CharOnRoleDead, ((ObjectBase)((EntityComponent)this).Entity).Id);
		EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.CharOnRoleDeadTargetSelf);
		return true;
	}

	public void PlayDieAnimation()
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Expected Obj, but got Unknown
		if (HadPlayDeathAnim)
		{
			return;
		}
		HadPlayDeathAnim = true;
		if (!TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不播放死亡动画"]))
		{
			BaseMontageComponent? montageComponent = MontageComponent;
			if (montageComponent != null && ((EntityComponent)montageComponent).Valid)
			{
				if (TagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.消失"]))
				{
					TimerSystem.Instance.Delay((TTimerAction)OnDeathEnded, 1600f, (Stat)null, (string)null, true, 1f);
				}
				else if (UnifiedStateComponent.PositionState == ECharPositionState.Water)
				{
					PlayDeathMontageWithType(ECharacterDeathMontageType.DieInWater, OnDeathEnded, null, true);
				}
				else
				{
					PlayDeathMontageWithType(ECharacterDeathMontageType.Die, OnDeathEnded, null, true);
				}
				return;
			}
		}
		OnDeathEnded(0f);
	}

	public void OnDeathEnded(float delta)
	{
		OnDeathEndedInternal();
	}

	public void OnDeathEnded(bool bInterrupted)
	{
		OnDeathEndedInternal();
	}

	private void OnDeathEndedInternal()
	{
		((EntityComponent)this).Entity.Disable("[BaseAttributeComponent.DieAnimationFinished] 死亡动画播放完后隐藏");
		((EntityComponent)this).Entity.GetComponent<BaseAnimationComponent>()?.CancelForceDisableAnimOptimization(EForceDisableAnimOptimization.Death);
		CreatureController.Instance.DelayRemoveEntityFinished(((EntityComponent)this).Entity);
		HadPlayDeathAnim = false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!base.ClearComponent(componentTemplate))
		{
			return false;
		}
		AnimalDeathSyncComponent animalDeathSyncComponent = (AnimalDeathSyncComponent)(object)componentTemplate;
		if (animalDeathSyncComponent.TagComponent == null)
		{
			TagComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TagComponent), "TagComponent"))
		{
			return false;
		}
		if (animalDeathSyncComponent.UnifiedStateComponent == null)
		{
			UnifiedStateComponent = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)UnifiedStateComponent), "UnifiedStateComponent"))
		{
			return false;
		}
		HadPlayDeathAnim = animalDeathSyncComponent.HadPlayDeathAnim;
		return true;
	}
}
