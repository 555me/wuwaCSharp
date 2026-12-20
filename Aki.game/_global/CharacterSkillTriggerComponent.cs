using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Utils;
using UnrealEngine;

public class CharacterSkillTriggerComponent : EntityComponent, ISkillTableChangeListener
{
	[StaticVariableRuleIgnore]
	private static readonly Stat OnSkillIdsChangedStat = Stat.Create("CharacterSkillTriggerComponent.OnSkillIdsChanged", "", "");

	private BaseSkillComponent? SkillComp;

	private CharacterTriggerComponent? TriggerComp;

	private readonly Dictionary<int, List<int>> SkillTriggerHandles = new Dictionary<int, List<int>>();

	private readonly Dictionary<int, UDataTable> SkillTriggerSources = new Dictionary<int, UDataTable>();

	public override bool NeedInitInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnInit()
	{
		SkillComp = ((EntityComponent)this).Entity.CheckGetComponent<BaseSkillComponent>();
		TriggerComp = ((EntityComponent)this).Entity.CheckGetComponent<CharacterTriggerComponent>();
		return true;
	}

	protected override bool OnStart()
	{
		return true;
	}

	protected override void OnActivate()
	{
		foreach (int item in SkillComp.GetAllSkillId())
		{
			RefreshSkillTriggerById(item);
		}
		SkillComp?.AddSkillTableChangeListener(this);
	}

	protected override bool OnEnd()
	{
		SkillComp?.RemoveSkillTableChangeListener(this);
		foreach (int item in new List<int>(SkillTriggerHandles.Keys))
		{
			UnregisterSkillTriggerById(item);
		}
		return true;
	}

	public void OnSkillIdsChanged(IReadOnlyList<int> candidateSkillIds)
	{
		try
		{
			foreach (int candidateSkillId in candidateSkillIds)
			{
				RefreshSkillTriggerById(candidateSkillId);
			}
		}
		finally
		{
		}
	}

	public void AddSkillTriggerDebug(int skillId, SSkillInfo info)
	{
		if (SkillTriggerHandles.ContainsKey(skillId))
		{
			UnregisterSkillTriggerById(skillId);
		}
		List<int> list = AddSkillTrigger(skillId, info);
		if (list.Count > 0)
		{
			SkillTriggerHandles[skillId] = list;
		}
	}

	private void RefreshSkillTriggerById(int skillId)
	{
		ResolvedSkillInfo resolvedSkillInfo = SkillComp.FindSkillInfo(skillId);
		UDataTable value;
		if (resolvedSkillInfo == null)
		{
			UnregisterSkillTriggerById(skillId);
		}
		else if (!SkillTriggerSources.TryGetValue(skillId, out value) || value != resolvedSkillInfo.SourceTable)
		{
			UnregisterSkillTriggerById(skillId);
			List<int> list = AddSkillTrigger(skillId, resolvedSkillInfo.Info);
			if (list.Count > 0)
			{
				SkillTriggerHandles[skillId] = list;
				SkillTriggerSources[skillId] = resolvedSkillInfo.SourceTable;
			}
		}
	}

	private void UnregisterSkillTriggerById(int skillId)
	{
		if (SkillTriggerHandles.TryGetValue(skillId, out List<int> value))
		{
			foreach (int item in value)
			{
				TriggerComp.RemoveTrigger(item);
			}
		}
		SkillTriggerHandles.Remove(skillId);
		SkillTriggerSources.Remove(skillId);
	}

	private List<int> AddSkillTrigger(int skillId, SSkillInfo info)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < info.SkillTriggers.Num(); i++)
		{
			SSkillTrigger skillTrigger = info.SkillTriggers.Get(i);
			if (!Enum.TryParse<ETriggerEvent>(skillTrigger.TriggerType, out var result))
			{
				CombatLog instance = CombatLog.Instance;
				Entity entity = ((EntityComponent)this).Entity;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("技能Id", skillId);
				buffer[1] = ("触发器类型", skillTrigger.TriggerType);
				instance.Error(CombatLog.EDebugModule.Skill, entity, "技能触发器类型不合法", buffer);
				continue;
			}
			List<string> list2 = new List<string>();
			if (skillTrigger.TriggerPreset != null)
			{
				for (int j = 0; j < skillTrigger.TriggerPreset.Num(); j++)
				{
					list2.Add(skillTrigger.TriggerPreset.Get(j));
				}
			}
			if (result == ETriggerEvent.GlobalDamageTrigger)
			{
				CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "禁止白名单之外的技能使用全局伤害监听", ("skillId", (object)skillId));
				continue;
			}
			int num = TriggerComp.AddTrigger(new TriggerConfigData
			{
				Type = skillTrigger.TriggerType,
				Preset = list2.ToArray(),
				Params = (string.IsNullOrEmpty(skillTrigger.TriggerParams) ? "{}" : skillTrigger.TriggerParams),
				Formula = (string.IsNullOrEmpty(skillTrigger.TriggerFormula) ? "TRUE" : skillTrigger.TriggerFormula),
				ExecuteType = EExecuteType.Default
			}, (Dictionary<string, TFormulaValue>? parameters, Dictionary<string, TFormulaValue>? extraParams) =>
			{
				string triggerTarget = skillTrigger.TriggerTarget;
				Entity value = null;
				if (!string.IsNullOrEmpty(triggerTarget) && extraParams != null && extraParams.TryGetValue(triggerTarget, out var value2) && !value2.TryGetEntity(out value))
				{
					CombatLog.Instance.Error(CombatLog.EDebugModule.Skill, ((EntityComponent)this).Entity, "技能触发器配的技能目标不正确或不存在", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					string triggerTargetSocket = skillTrigger.TriggerTargetSocket;
					string socketName = null;
					if (!string.IsNullOrEmpty(triggerTargetSocket) && extraParams != null && extraParams.TryGetValue(triggerTargetSocket, out var value3) && value3.TryGetString(out string value4))
					{
						socketName = value4;
					}
					SkillComp.BeginSkill(skillId, new SkillParam
					{
						Reason = "技能触发器触发",
						Target = value,
						SocketName = socketName
					});
				}
			}, null, 0L);
			if (num != -1)
			{
				TriggerComp.SetTriggerActive(num, active: true);
				list.Add(num);
			}
		}
		return list;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterSkillTriggerComponent characterSkillTriggerComponent = (CharacterSkillTriggerComponent)(object)componentTemplate;
		if (characterSkillTriggerComponent.SkillComp == null)
		{
			SkillComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillComp), "SkillComp"))
		{
			return false;
		}
		if (characterSkillTriggerComponent.TriggerComp == null)
		{
			TriggerComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TriggerComp), "TriggerComp"))
		{
			return false;
		}
		if (characterSkillTriggerComponent.SkillTriggerHandles != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillTriggerHandles), "SkillTriggerHandles"))
		{
			return false;
		}
		if (characterSkillTriggerComponent.SkillTriggerSources != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SkillTriggerSources), "SkillTriggerSources"))
		{
			return false;
		}
		return true;
	}
}
