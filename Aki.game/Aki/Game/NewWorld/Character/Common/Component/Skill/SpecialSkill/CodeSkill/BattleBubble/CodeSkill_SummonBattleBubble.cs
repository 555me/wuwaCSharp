using System;
using CSharpScript.Game.NewWorld.Common.Component;

namespace Aki.Game.NewWorld.Character.Common.Component.Skill.SpecialSkill.CodeSkill.BattleBubble;

public class CodeSkill_SummonBattleBubble : CodeSkill_BattleBubbleBase
{
	private const int SUMMON_MONTAGE_INDEX = 0;

	private const int DISMISS_MONTAGE_INDEX = 1;

	private const long ALLOW_MONSTER_PASS_BUFF_ID = 70067013L;

	private BaseBuffComponent? MonsterPassBuffComp;

	private bool? TargetBubbleEnable;

	private bool Ended;

	public CodeSkill_SummonBattleBubble(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(global::Skill skill)
	{
		TargetBubbleEnable = null;
		Ended = false;
		RemoveMonsterPassBuff();
		Entity bubbleEntity = GetBubbleEntity(skill);
		if (bubbleEntity == null)
		{
			EndSelfOnce(skill);
			return;
		}
		bool flag = !bubbleEntity.HasDisableKey((EEntityDisableKey)2);
		TargetBubbleEnable = !flag;
		if (TargetBubbleEnable.Value)
		{
			AddMonsterPassBuff(bubbleEntity, skill);
		}
		int num = (flag ? 1 : 0);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("EntityId", ((ObjectBase)Entity).Id);
		buffer[1] = ("BubbleEntityId", ((ObjectBase)bubbleEntity).Id);
		buffer[2] = ("TargetBubbleEnable", TargetBubbleEnable);
		buffer[3] = ("MontageIndex", num);
		instance.Info((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 开关罩子技能开始", (ReadOnlySpan<(string, object)>)buffer);
		if (!SkillComp.PlaySkillMontage(num, "", 0f, (bool _) =>
		{
			EndSelfOnce(skill);
		}, (bool _) =>
		{
			EndSelfOnce(skill);
		}))
		{
			EndSelfOnce(skill);
		}
	}

	public override void OnEnd(global::Skill skill)
	{
		RemoveMonsterPassBuff();
		if (!TargetBubbleEnable.HasValue)
		{
			return;
		}
		Entity bubbleEntity = GetBubbleEntity(skill);
		if (bubbleEntity == null)
		{
			return;
		}
		if (!bubbleEntity.HasDisableKey((EEntityDisableKey)2) == TargetBubbleEnable.Value)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)Entity).Id);
			buffer[1] = ("TargetBubbleEnable", TargetBubbleEnable);
			instance.Info((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 技能结束时罩子已是目标状态，跳过", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		BattleBubbleComponent component = bubbleEntity.GetComponent<BattleBubbleComponent>();
		if (component == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("EntityId", ((ObjectBase)Entity).Id);
			buffer2[1] = ("SkillId", skill.SkillId);
			buffer2[2] = ("TargetBubbleEnable", TargetBubbleEnable);
			instance2.Error((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 技能结束时取不到罩子组件", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		if (TargetBubbleEnable.Value)
		{
			MoveBubbleToOwner(bubbleEntity);
		}
		Log instance3 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
		buffer3[0] = ("EntityId", ((ObjectBase)Entity).Id);
		buffer3[1] = ("TargetBubbleEnable", TargetBubbleEnable);
		instance3.Info((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 开关罩子技能结束", (ReadOnlySpan<(string, object)>)buffer3);
		component.SetBubbleEnable(TargetBubbleEnable.Value);
	}

	private void MoveBubbleToOwner(Entity bubbleEntity)
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		BaseActorComponent component = Entity.GetComponent<BaseActorComponent>();
		BaseActorComponent component2 = bubbleEntity.GetComponent<BaseActorComponent>();
		if (component == null || component2 == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("EntityId", ((ObjectBase)Entity).Id);
			buffer[1] = ("BubbleEntityId", ((ObjectBase)bubbleEntity).Id);
			instance.Error((ELogModule)35, (ELogAuthor)6, "[BattleBubble] 取不到 Actor 组件，罩子留在原地激活", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			component2.SetActorLocation(component.ActorLocation, "CodeSkill_SummonBattleBubble", sweep: false);
		}
	}

	private void AddMonsterPassBuff(Entity bubbleEntity, global::Skill skill)
	{
		BaseBuffComponent component = bubbleEntity.GetComponent<BaseBuffComponent>();
		if (component != null && !component.HasBuff(70067013L))
		{
			component.AddBuff(70067013L, new AddBuffParam
			{
				InstigatorId = (bubbleEntity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId() ?? 0),
				PreMessageId = skill.CombatMessageId,
				Reason = "[BattleBubble] 开罩子技能期间放行怪物"
			});
			MonsterPassBuffComp = component;
		}
	}

	private void RemoveMonsterPassBuff()
	{
		MonsterPassBuffComp?.RemoveBuff(70067013L, -1, "[BattleBubble] 开罩子技能结束，撤销怪物放行");
		MonsterPassBuffComp = null;
	}

	private void EndSelfOnce(global::Skill skill)
	{
		if (!Ended)
		{
			Ended = true;
			EndSelf(skill);
		}
	}
}
