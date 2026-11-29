using UnrealEngine;

public class CodeSkill_Execute_Xunren : CodeSkillBase
{
	private const int EXECUTE_MONTAGE_INDEX = 0;

	private const long MULTIPLAYER_TIME_STOP_BUFF_ID = 1101013023L;

	public CodeSkill_Execute_Xunren(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(Skill skill)
	{
		ClearForceSpeed();
		TryAddMultiplayerTimeStopBuff();
		PlayExecuteMontage(skill);
	}

	private void ClearForceSpeed()
	{
		Entity.GetComponent<CharacterMoveComponent>()?.SetForceSpeed((IVector)(object)Vector.ZeroVectorProxy);
	}

	private void TryAddMultiplayerTimeStopBuff()
	{
		BaseTagComponent component = Entity.GetComponent<BaseTagComponent>();
		if (component != null && component.HasTag(GameplayTagDefine.EGameplayTagId["功能.逻辑状态标识.战斗逻辑.多人联机"]))
		{
			WorldEntity? worldEntity = SkillComp.SkillTarget?.Entity;
			BaseBuffComponent baseBuffComponent = ((worldEntity != null) ? ((Entity)worldEntity).GetComponent<BaseBuffComponent>() : null);
			baseBuffComponent?.AddBuff(1101013023L, new AddBuffParam
			{
				InstigatorId = baseBuffComponent.CreatureDataId,
				OuterStackCount = 1,
				Reason = "CodeSkill_Execute_Xunren.AddMultiplayerTimeStopBuff"
			});
		}
	}

	private void PlayExecuteMontage(Skill skill)
	{
		if (!SkillComp.PlaySkillMontage(0, "", 0f, (bool isInterrupted) =>
		{
			EndSelf(skill);
		}, (bool isInterrupted) =>
		{
			EndSelf(skill);
		}))
		{
			EndSelf(skill);
		}
	}
}
