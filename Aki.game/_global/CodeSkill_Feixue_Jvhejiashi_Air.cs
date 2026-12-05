using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;

public class CodeSkill_Feixue_Jvhejiashi_Air(SpecialSkillBase specialSkill) : CodeSkillBase(specialSkill)
{
	private const int STANCE_MONTAGE_INDEX = 0;

	private const float MAX_TARGET_DISTANCE = 1500f;

	private const float FORWARD_INPUT_THRESHOLD = 0.75f;

	private const float BACK_STEP_OFFSET = -500f;

	private const long AIR_JVHE_BUFF_ID = 1101004005L;

	private const string JVHE_STAGE_BLACKBOARD_KEY = "居合段数";

	private ITagTask? ForegroundLostTask;

	private bool CanLand;

	private bool LandCheckDone;

	private bool StanceActive;

	private bool EventListenerActive;

	private readonly Vector MoveVector = Vector.Create();

	private readonly SSkillBehaviorAction LocationAction = CreateBackStepLocationAction();

	private readonly SSkillBehaviorAction RotationAction = new SSkillBehaviorAction();

	public override void OnBegin(Skill skill)
	{
		ClearForegroundLostTask();
		RemoveCanLandEventListener();
		CanLand = false;
		LandCheckDone = false;
		StanceActive = false;
		Entity.GetComponent<BaseBuffComponent>()?.RemoveBuff(1101004005L, 1, "CodeSkill_Feixue_Jvhejiashi_Air.RemoveBuffById");
		BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)Entity).Id, "居合段数", 0);
		if (ShouldBackStepToTarget())
		{
			ApplyBackStepAndRotation(skill);
		}
		PlayStanceMontage(skill);
	}

	public override void OnTick(float delta, Skill skill)
	{
		if (!StanceActive || !CanLand || LandCheckDone)
		{
			return;
		}
		BaseTagComponent component = Entity.GetComponent<BaseTagComponent>();
		if (component != null && !component.HasAllTag(new int[2]
		{
			GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"],
			GameplayTagDefine.EGameplayTagId["行为状态.动作状态.其他"]
		}))
		{
			LandCheckDone = true;
			if (component.HasAnyTag((IEnumerable<int>)new int[1] { GameplayTagDefine.EGameplayTagId["行为状态.位置状态.地面"] }))
			{
				EndSelf(skill);
			}
		}
	}

	public override void OnEnd(Skill skill)
	{
		StanceActive = false;
		ClearForegroundLostTask();
		RemoveCanLandEventListener();
	}

	private void PlayStanceMontage(Skill skill)
	{
		StanceActive = true;
		if (!SkillComp.PlaySkillMontage(0, "", 0f, (bool isInterrupted) =>
		{
			EndSelf(skill);
		}, (bool isInterrupted) =>
		{
			EndSelf(skill);
		}))
		{
			EndSelf(skill);
			return;
		}
		RegisterForegroundLostListener(skill);
		RegisterCanLandEventListener();
	}

	private bool ShouldBackStepToTarget()
	{
		if (GetForwardInputValue() < 0.75f)
		{
			return false;
		}
		EntityHandle? skillTarget = SkillComp.SkillTarget;
		if (skillTarget == null || !skillTarget.Valid)
		{
			return false;
		}
		return GetSkillTargetDistance() <= 1500.0;
	}

	private float GetForwardInputValue()
	{
		CharacterInputComponent component = Entity.GetComponent<CharacterInputComponent>();
		if (component == null)
		{
			return 0f;
		}
		component.GetMoveVector(MoveVector);
		return (float)MoveVector.X;
	}

	private double GetSkillTargetDistance()
	{
		CharacterActorComponent component = Entity.GetComponent<CharacterActorComponent>();
		EntityHandle? skillTarget = SkillComp.SkillTarget;
		object obj;
		if (skillTarget == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = skillTarget.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		}
		BaseActorComponent baseActorComponent = (BaseActorComponent)obj;
		if (component == null || baseActorComponent == null)
		{
			return double.MaxValue;
		}
		return Vector.Dist(component.ActorLocationProxy, baseActorComponent.ActorLocationProxy);
	}

	private void ApplyBackStepAndRotation(Skill skill)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = Entity.GetComponent<CharacterActorComponent>();
		if (component != null)
		{
			BeginSkillBehaviorActionParam param = new BeginSkillBehaviorActionParam
			{
				Entity = Entity,
				SkillComponent = SkillComp,
				Skill = skill
			};
			FVectorDouble value = SkillBehaviorAction.CalculateLocation(LocationAction, param);
			component.SetActorLocation(value, "CodeSkill_Feixue_Jvhejiashi_Air.LocationAction", sweep: false);
			FRotator value2 = SkillBehaviorAction.CalculateRotation(RotationAction, param);
			component.SetActorRotation(value2, "CodeSkill_Feixue_Jvhejiashi_Air.RotationAction", sweep: false);
		}
	}

	private void RegisterForegroundLostListener(Skill skill)
	{
		ForegroundLostTask = Entity.GetComponent<BaseTagComponent>()?.ListenForTagAddOrRemove(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.前台不受控制"], (int tagId, bool tagExist) =>
		{
			if (tagExist)
			{
				EndSelf(skill);
			}
		});
	}

	private void ClearForegroundLostTask()
	{
		ForegroundLostTask?.EndTask();
		ForegroundLostTask = null;
	}

	private void RegisterCanLandEventListener()
	{
		BaseAbilityComponent component = Entity.GetComponent<BaseAbilityComponent>();
		if (component != null && !EventListenerActive)
		{
			component.AddGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.事件相关.可接地"], OnCanLandEvent);
			EventListenerActive = true;
		}
	}

	private void RemoveCanLandEventListener()
	{
		if (EventListenerActive)
		{
			EventListenerActive = false;
			Entity.GetComponent<BaseAbilityComponent>()?.RemoveGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.事件相关.可接地"], OnCanLandEvent);
		}
	}

	private void OnCanLandEvent(int tagId, FGameplayEventData payload)
	{
		CanLand = true;
		RemoveCanLandEventListener();
	}

	private static SSkillBehaviorAction CreateBackStepLocationAction()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		return new SSkillBehaviorAction
		{
			LocationType = TEnumAsByte<ESkillBehaviorLocationType>.op_Implicit(ESkillBehaviorLocationType.技能施法者),
			LocationForwardType = TEnumAsByte<ESkillBehaviorLocationForwardType>.op_Implicit(ESkillBehaviorLocationForwardType.位置基准目标正方向),
			LocationOffset = new FVector(-500f, 0f, 0f)
		};
	}
}
