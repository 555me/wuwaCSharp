using System;
using System.Collections.Generic;
using Aki.Config;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.World.Model;

public abstract class CombatDataBase
{
	protected readonly string DateCreate;

	protected string String = "";

	public readonly int AttackerId;

	public readonly int TargetId;

	public CombatDataBase(int attackerId, int targetId = 0)
	{
		AttackerId = attackerId;
		TargetId = targetId;
		DateTime now = DateTime.Now;
		DateCreate = StringUtils.Format("{0}-{1}-{2}", new string[3]
		{
			(now.Hour < 10) ? ("0" + now.Hour) : now.Hour.ToString(),
			(now.Minute < 10) ? ("0" + now.Minute) : now.Minute.ToString(),
			(now.Second < 10) ? ("0" + now.Second) : now.Second.ToString()
		});
	}

	public override string ToString()
	{
		if (!string.IsNullOrEmpty(String))
		{
			return String;
		}
		String = ParseToString();
		return String;
	}

	public abstract string ParseToString();

	public static string? GetEntityConfigName(int targetId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Invalid comparison between Unknown and I4
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(targetId);
		if (val == null)
		{
			return null;
		}
		CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
		Nullable val2 = component?.GetEntityType();
		if (val2 == (Nullable)0)
		{
			int id = (((EntityComponent)component).Valid ? component.GetRoleId() : 0);
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(id);
			if (baseRoleId == 0)
			{
				return null;
			}
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(baseRoleId);
			if (!roleConfig.HasValue)
			{
				return null;
			}
			RoleConfig instance = RoleConfig.Instance;
			RoleInfo value = roleConfig.Value;
			return instance.GetRoleName(value.Name);
		}
		if ((int)val2.GetValueOrDefault() == 2)
		{
			return PublicUtil.Instance.GetConfigTextByKey(component.GetEntityTidName() ?? "");
		}
		return null;
	}

	public static string? GetSkillConfigName(int entityId, int skillId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(entityId);
		if (val == null)
		{
			return null;
		}
		BaseSkillComponent component = val.GetComponent<BaseSkillComponent>();
		if (component == null)
		{
			return null;
		}
		SSkillInfo? skillInfo = component.GetSkillInfo(skillId);
		if (skillInfo == null)
		{
			return null;
		}
		return ((object)skillInfo.SkillName/*cast due to constrained. prefix*/).ToString();
	}

	public static string?[] GetEntityConfigNameAndSkillName(int entityId, long damageId, int skillId)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0182: Invalid comparison between Unknown and I4
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		Entity val = EntitySystem.Instance.Get(entityId);
		string text = null;
		string text2 = null;
		if (val == null)
		{
			return new string[2];
		}
		CreatureDataComponent component = val.GetComponent<CreatureDataComponent>();
		Nullable val2 = component?.GetEntityType();
		if (val2 == (Nullable)0)
		{
			int id = (((EntityComponent)component).Valid ? component.GetRoleId() : 0);
			int baseRoleId = RoleConfig.Instance.GetBaseRoleId(id);
			if (baseRoleId == 0)
			{
				return new string[2];
			}
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(baseRoleId);
			if (!roleConfig.HasValue)
			{
				return new string[2];
			}
			RoleConfig instance = RoleConfig.Instance;
			RoleInfo value = roleConfig.Value;
			text = instance.GetRoleName(value.Name);
			RoleSkillConfig instance2 = RoleSkillConfig.Instance;
			value = roleConfig.Value;
			IReadOnlyList<Skill> skillList = instance2.GetSkillList(value.SkillId);
			int num = -1;
			if (skillList != null)
			{
				foreach (Skill item in skillList)
				{
					Skill current = item;
					if (SkillContainsDamage(current, damageId))
					{
						text2 = CharacterStatisticsComponent.skillTypeToString[current.SkillType - 1];
						num = current.SkillType;
						break;
					}
				}
			}
			if (num < 0)
			{
				Nullable damageConfigById = DamageModel.Instance.GetDamageConfigById(damageId);
				int num2;
				if (!damageConfigById.HasValue)
				{
					num2 = -1;
				}
				else
				{
					Damage valueOrDefault = damageConfigById.GetValueOrDefault();
					num2 = valueOrDefault.Type;
				}
				if (num2 == 5)
				{
					text2 = "幻象技能";
				}
			}
			return new string[2] { text, text2 };
		}
		if ((int)val2.GetValueOrDefault() == 2)
		{
			text = PublicUtil.Instance.GetConfigTextByKey(component.GetEntityTidName() ?? "");
			BaseSkillComponent component2 = val.GetComponent<BaseSkillComponent>();
			object obj;
			if (component2 == null)
			{
				obj = null;
			}
			else
			{
				SSkillInfo? skillInfo = component2.GetSkillInfo(skillId);
				obj = ((skillInfo != null) ? ((object)skillInfo.SkillName/*cast due to constrained. prefix*/).ToString() : null);
			}
			text2 = (string)obj;
			return new string[2] { text, text2 };
		}
		return new string[2];
	}

	private static bool SkillContainsDamage(Skill skill, long damageId)
	{
		try
		{
			Span<long> damageListBytes = skill.GetDamageListBytes();
			for (int i = 0; i < damageListBytes.Length; i++)
			{
				long num = damageListBytes[i];
				if (num == damageId || num == (int)damageId)
				{
					return true;
				}
			}
		}
		catch
		{
		}
		return false;
	}
}
