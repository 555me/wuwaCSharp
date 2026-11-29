using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class AddBattleFlag(int activeHandleId, int index, RequireAndLimits requireAndLimits, BaseBuffComponent ownerBuffComponent, CharacterBuffComponent? instigatorBuffComponent) : BuffEffect(activeHandleId, index, requireAndLimits, ownerBuffComponent, instigatorBuffComponent)
{
	private EAddBattleFlagType AddBattleFlagType = EAddBattleFlagType.AllSkill;

	private long[] SkillIds = Array.Empty<long>();

	private int[] SkillGenres = Array.Empty<int>();

	private HashSet<long>? ExcludeSkillIds;

	private bool IsApplyToVision = true;

	private string BattleFlag = string.Empty;

	protected override void InitParameters(ExtraEffectParameters parameters)
	{
		AddBattleFlagType = (EAddBattleFlagType)int.Parse(parameters.ExtraEffectParameters_[0]);
		BattleFlag = parameters.ExtraEffectParameters_[2];
		switch (AddBattleFlagType)
		{
		case EAddBattleFlagType.SkillId:
		{
			string[] array2 = parameters.ExtraEffectParameters_[1].Split('#');
			SkillIds = new long[array2.Length];
			for (int j = 0; j < array2.Length; j++)
			{
				SkillIds[j] = long.Parse(array2[j]);
			}
			break;
		}
		case EAddBattleFlagType.SkillGenre:
		{
			string[] array = parameters.ExtraEffectParameters_[1].Split('#');
			SkillGenres = new int[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				SkillGenres[i] = int.Parse(array[i]);
			}
			break;
		}
		}
		string text = parameters.ExtraEffectParameters_[3];
		if (!string.IsNullOrEmpty(text))
		{
			ExcludeSkillIds = new HashSet<long>();
			string[] array3 = text.Split('#');
			for (int k = 0; k < array3.Length; k++)
			{
				ExcludeSkillIds.Add(long.Parse(array3[k]));
			}
		}
		string[] extraEffectParameters_ = parameters.ExtraEffectParameters_;
		IsApplyToVision = int.Parse(((extraEffectParameters_.Length > 4) ? extraEffectParameters_[4] : null) ?? "1") == 1;
	}

	public override object? OnExecute(params object[] parameters)
	{
		bool flag = default;
		int num;
		if (parameters.Length != 0)
		{
			object obj = parameters[0];
			if (obj is bool)
			{
				flag = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		if (((uint)num & (flag ? 1u : 0u)) != 0 && !IsApplyToVision)
		{
			return null;
		}
		return BattleFlag;
	}

	public override string GetDebugEffectString()
	{
		string text = string.Empty;
		switch (AddBattleFlagType)
		{
		case EAddBattleFlagType.AllSkill:
			text = "所有技能";
			break;
		case EAddBattleFlagType.SkillId:
			text = "技能Id " + string.Join(",", SkillIds);
			break;
		case EAddBattleFlagType.SkillGenre:
			text = "技能类型 " + string.Join(",", SkillGenres);
			break;
		}
		return "添加战斗标记 " + BattleFlag + " 到 " + text;
	}

	protected override bool CheckExecutable()
	{
		return OwnerBuffComponent?.HasBuffAuthority() ?? false;
	}

	private static void ApplyEffectsInner(Entity owner, Skill skill, bool isVision, List<string> battleFlags)
	{
		CharacterBuffComponent component = owner.GetComponent<CharacterBuffComponent>();
		ExtraEffectManager extraEffectManager = component?.BuffEffectManager;
		if (extraEffectManager == null)
		{
			return;
		}
		foreach (AddBattleFlag item in extraEffectManager.FilterById<AddBattleFlag>(EExtraEffectId.AddBattleFlag))
		{
			if (!item.Check(new Partial_RequirementPayload(), component))
			{
				continue;
			}
			HashSet<long>? excludeSkillIds = item.ExcludeSkillIds;
			if (excludeSkillIds != null && excludeSkillIds.Contains(skill.SkillId))
			{
				continue;
			}
			string text = null;
			switch (item.AddBattleFlagType)
			{
			case EAddBattleFlagType.AllSkill:
				text = item.Execute(isVision) as string;
				break;
			case EAddBattleFlagType.SkillId:
			{
				for (int k = 0; k < item.SkillIds.Length; k++)
				{
					if (item.SkillIds[k] == skill.SkillId)
					{
						text = item.Execute(isVision) as string;
						break;
					}
				}
				break;
			}
			case EAddBattleFlagType.SkillGenre:
			{
				IReadOnlyList<ESkillGenre> skillGenres = skill.SkillGenres;
				for (int i = 0; i < skillGenres.Count; i++)
				{
					for (int j = 0; j < item.SkillGenres.Length; j++)
					{
						if (item.SkillGenres[j] == (int)skillGenres[i])
						{
							text = item.Execute(isVision) as string;
							break;
						}
					}
					if (text != null)
					{
						break;
					}
				}
				break;
			}
			}
			if (!string.IsNullOrEmpty(text))
			{
				battleFlags.Add(text);
			}
		}
	}

	public static void ApplyEffects(Entity owner, Skill skill)
	{
		skill.BattleContext = new SkillBattleContext
		{
			BattleFlags = new List<string>(),
			VisionId = 0
		};
		List<string> battleFlags = skill.BattleContext.BattleFlags;
		ApplyEffectsInner(owner, skill, isVision: false, battleFlags);
		CreatureDataComponent component = owner.GetComponent<CreatureDataComponent>();
		bool? flag = component?.IsVision();
		long? num = component?.GetSummonerId();
		if (flag == true && num.HasValue && num != 0)
		{
			WorldEntity worldEntity = CreatureModel.Instance.GetEntity(num.Value)?.Entity;
			if (worldEntity != null)
			{
				ApplyEffectsInner((Entity)(object)worldEntity, skill, isVision: true, battleFlags);
			}
		}
		_ = battleFlags.Count;
		_ = 0;
	}
}
