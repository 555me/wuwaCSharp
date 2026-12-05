using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities.Follow;
using CSharpScript.Utils;

public class SkillTrigger(ITriggerConfig? c, int h, CharacterTriggerComponent? o, Dictionary<string, Func<TFormulaValue[], TFormulaValue>> f, TTriggerCallback? cb, TTriggerChecker? ck) : Trigger(c, h, o, f, cb, ck)
{
	protected ETriggerTargetType TargetType;

	protected readonly List<int> SkillIds = new List<int>();

	protected bool AllSkill = true;

	protected bool CheckEnd;

	public override void OnInitParams(string[] triggerParams)
	{
		TargetType = (ETriggerTargetType)Convert.ToInt32((triggerParams.Length != 0) ? triggerParams[0] : "0");
		SkillIds.Clear();
		if (triggerParams.Length > 1 && !string.IsNullOrEmpty(triggerParams[1]))
		{
			string[] array = triggerParams[1].Split('#');
			AllSkill = false;
			for (int i = 0; i < array.Length; i++)
			{
				int num = Convert.ToInt32(array[i]);
				SkillIds.Add(num);
				if (num == -1)
				{
					AllSkill = true;
				}
			}
		}
		CheckEnd = Convert.ToInt32((triggerParams.Length > 2) ? triggerParams[2] : "0") != 0;
	}

	protected override void OnActive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target == null)
		{
			return;
		}
		if (CheckEnd)
		{
			if (!TriggerEventHelper.HasWithTarget(target, EEventName.OnSkillEnd, new Action<int, int>(OnSelfEvent)))
			{
				TriggerEventHelper.AddWithTarget(target, EEventName.OnSkillEnd, new Action<int, int>(OnSelfEvent));
			}
			return;
		}
		if (!TriggerEventHelper.HasWithTarget(target, EEventName.CharUseSkill, new Action<int, int, bool>(OnSelfEventWithProxy)))
		{
			TriggerEventHelper.AddWithTarget(target, EEventName.CharUseSkill, new Action<int, int, bool>(OnSelfEventWithProxy));
		}
		if (!EventSystem.Instance.HasWithTarget(target, EEventName.CharUseSkillRemote, (Delegate)new Action<int, int>(OnSelfEvent)))
		{
			EventSystem.Instance.AddWithTarget(target, EEventName.CharUseSkillRemote, (Delegate)new Action<int, int>(OnSelfEvent));
		}
	}

	protected override void OnInactive()
	{
		CharacterTriggerComponent? ownerTriggerComp = OwnerTriggerComp;
		object target = TriggerUtils.GetTarget((ownerTriggerComp != null) ? ((EntityComponent)ownerTriggerComp).Entity : null, TargetType);
		if (target == null)
		{
			return;
		}
		if (CheckEnd)
		{
			if (TriggerEventHelper.HasWithTarget(target, EEventName.OnSkillEnd, new Action<int, int>(OnSelfEvent)))
			{
				TriggerEventHelper.RemoveWithTarget(target, EEventName.OnSkillEnd, new Action<int, int>(OnSelfEvent));
			}
			return;
		}
		if (TriggerEventHelper.HasWithTarget(target, EEventName.CharUseSkill, new Action<int, int, bool>(OnSelfEventWithProxy)))
		{
			TriggerEventHelper.RemoveWithTarget(target, EEventName.CharUseSkill, new Action<int, int, bool>(OnSelfEventWithProxy));
		}
		if (EventSystem.Instance.HasWithTarget(target, EEventName.CharUseSkillRemote, (Delegate)new Action<int, int>(OnSelfEvent)))
		{
			EventSystem.Instance.RemoveWithTarget(target, EEventName.CharUseSkillRemote, (Delegate)new Action<int, int>(OnSelfEvent));
		}
	}

	protected void OnSelfEvent(int entityId, int skillId)
	{
		if (Checker != null && !Checker())
		{
			return;
		}
		if (!AllSkill)
		{
			bool flag = false;
			for (int i = 0; i < SkillIds.Count; i++)
			{
				if (SkillIds[i] == skillId)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				return;
			}
		}
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val != null && FollowUtils.IsFollowShooterByEntity(val))
		{
			val = FollowUtils.ShouldForwardToFrontChar(val);
		}
		BaseSkillComponent baseSkillComponent = ((val != null) ? val.GetComponent<BaseSkillComponent>() : null);
		if (baseSkillComponent != null)
		{
			Skill? skill = baseSkillComponent.GetSkill(skillId);
			int[] skillTypes = TriggerUtils.GetSkillTypes(skill?.SkillGenres);
			string[] array = skill?.BattleContext?.BattleFlags?.ToArray() ?? Array.Empty<string>();
			EvaluateAndExecute(new Dictionary<string, TFormulaValue>
			{
				["SkillTypes"] = skillTypes,
				["SkillTags"] = Array.Empty<string>(),
				["SkillID"] = skillId,
				["BattleFlags"] = array,
				["Attacker"] = val
			});
		}
	}

	protected void OnSelfEventWithProxy(int entityId, int skillId, bool isAutonomousProxy)
	{
		OnSelfEvent(entityId, skillId);
	}

	public override string GetDebugTriggerType()
	{
		return string.Empty;
	}
}
