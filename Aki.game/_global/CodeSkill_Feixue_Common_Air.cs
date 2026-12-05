using System.Collections.Generic;
using UnrealEngine;

public class CodeSkill_Feixue_Common_Air : CodeSkillBase
{
	private const int COMMON_AIR_MONTAGE_INDEX = 0;

	private bool CanLand;

	private bool LandCheckDone;

	private bool ListenerActive;

	public CodeSkill_Feixue_Common_Air(SpecialSkillBase specialSkill)
		: base(specialSkill)
	{
	}

	public override void OnBegin(Skill skill)
	{
		CanLand = false;
		LandCheckDone = false;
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
		else
		{
			RegisterCanLandEventListener();
		}
	}

	public override void OnTick(float delta, Skill skill)
	{
		if (!CanLand || LandCheckDone)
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
		RemoveCanLandEventListener();
	}

	private void RegisterCanLandEventListener()
	{
		BaseAbilityComponent component = Entity.GetComponent<BaseAbilityComponent>();
		if (component != null)
		{
			component.AddGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.事件相关.可接地"], OnCanLandEvent);
			ListenerActive = true;
		}
	}

	private void RemoveCanLandEventListener()
	{
		if (ListenerActive)
		{
			ListenerActive = false;
			Entity.GetComponent<BaseAbilityComponent>()?.RemoveGameplayEventListener(GameplayTagDefine.EGameplayTagId["角色.R2T1TaidaonvMd10011.事件相关.可接地"], OnCanLandEvent);
		}
	}

	private void OnCanLandEvent(int tagId, FGameplayEventData payload)
	{
		CanLand = true;
		RemoveCanLandEventListener();
	}
}
