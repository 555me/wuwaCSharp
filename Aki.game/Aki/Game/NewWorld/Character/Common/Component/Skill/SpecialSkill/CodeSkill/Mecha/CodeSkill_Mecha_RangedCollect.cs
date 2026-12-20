using System;
using System.Runtime.CompilerServices;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor;
using Aki.Game.NewWorld.Character.Common.Component.Input.Processor.MechaRangedCollect;
using UnrealEngine;

namespace Aki.Game.NewWorld.Character.Common.Component.Skill.SpecialSkill.CodeSkill.Mecha;

public class CodeSkill_Mecha_RangedCollect : CodeSkillBase
{
	private long BuffId;

	private long SessionToken;

	private IMechaRangedCollectService? RangedCollectService;

	public CodeSkill_Mecha_RangedCollect(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(global::Skill skill)
	{
		BuffId = 0L;
		SessionToken = 0L;
		RangedCollectService = GetRangedCollectService();
		if (RangedCollectService == null || !RangedCollectService.TryGetTargetSnapshot(out var snapshot) || snapshot.SkillId != skill.SkillId || !RangedCollectService.RequestExecute(snapshot.SessionToken).IsAccepted())
		{
			Log.Instance.Info((ELogModule)29, (ELogAuthor)80, "[CodeSkill_Mecha_RangedCollect] 机甲执行远程采集失败,服务无效或请求被拒绝", new ReadOnlySpan<(string, object)>(("HasService", (object)(RangedCollectService != null))));
			EndSelf(skill);
		}
		else
		{
			SessionToken = snapshot.SessionToken;
			BuffId = snapshot.BuffId;
			AddEffectBuff(skill);
		}
	}

	public override void OnTick(float delta, global::Skill skill)
	{
		if (!TryGetTargetSnapshot(out var snapshot))
		{
			EndSelf(skill);
			return;
		}
		if (snapshot.BuffId != BuffId)
		{
			RemoveEffectBuff(skill);
			BuffId = snapshot.BuffId;
			AddEffectBuff(skill);
		}
		if (snapshot.PresentationFinished)
		{
			EndSelf(skill);
		}
	}

	public override void OnEnd(global::Skill skill)
	{
		RemoveEffectBuff(skill);
		BuffId = 0L;
		SessionToken = 0L;
		RangedCollectService = null;
	}

	private void AddEffectBuff(global::Skill skill)
	{
		if (BuffId > 0)
		{
			long? num = Entity.GetComponent<CreatureDataComponent>()?.GetCreatureDataId();
			CharacterBuffComponent component = Entity.GetComponent<CharacterBuffComponent>();
			bool flag = ((!num.HasValue || num.GetValueOrDefault() == 0L) ? true : false);
			if (!flag && component != null)
			{
				long buffId = BuffId;
				AddBuffParam addBuffParam = new AddBuffParam
				{
					InstigatorId = num.Value,
					OuterStackCount = 1,
					PreMessageId = skill.CombatMessageId
				};
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(11, 2);
				defaultInterpolatedStringHandler.AppendLiteral("技能");
				defaultInterpolatedStringHandler.AppendFormatted(skill.SkillId);
				defaultInterpolatedStringHandler.AppendLiteral("GA");
				UClass? abilityClass = skill.AbilityClass;
				defaultInterpolatedStringHandler.AppendFormatted((abilityClass != null) ? ((UnrealUObject)abilityClass).GetName() : null);
				defaultInterpolatedStringHandler.AppendLiteral("的buff添加");
				addBuffParam.Reason = defaultInterpolatedStringHandler.ToStringAndClear();
				component.AddBuff(buffId, addBuffParam);
			}
		}
	}

	private void RemoveEffectBuff(global::Skill skill)
	{
		if (BuffId > 0)
		{
			Entity.GetComponent<BaseBuffComponent>()?.RemoveBuff(BuffId, 1, "CodeSkill_Mecha_RangedCollect.RemoveEffectBuff", skill.CombatMessageId);
		}
	}

	private IMechaRangedCollectService? GetRangedCollectService()
	{
		return SceneInteractSessionHostResolver.ResolveForOwner(Entity)?.FindService<IMechaRangedCollectService>(((ObjectBase)Entity).Id);
	}

	private bool TryGetTargetSnapshot(out MechaRangedCollectTargetSnapshot snapshot)
	{
		IMechaRangedCollectService? rangedCollectService = RangedCollectService;
		if (rangedCollectService != null && rangedCollectService.TryGetTargetSnapshot(SessionToken, out snapshot))
		{
			return true;
		}
		snapshot = default;
		return false;
	}
}
