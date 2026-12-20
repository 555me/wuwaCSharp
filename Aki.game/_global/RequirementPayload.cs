using System;
using Aki.Protocol;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public class RequirementPayload : Partial_RequirementPayload
{
	public RequirementPayload()
	{
		SkillId = -1;
		SkillGenres = Array.Empty<ESkillGenre>();
		BattleFlags = Array.Empty<string>();
		CalculateType = -1;
		DamageType = -1;
		DamageSubTypes = Array.Empty<int>();
		SmashType = -1;
		IsCritical = false;
		IsImmune = false;
		IsTargetKilled = false;
		ElementType = EElementType.Physical;
		WeaponType = -1;
		PartId = -1;
		PartTag = 0;
		BulletTags = Array.Empty<int>();
		SourceType = (DamageSourceType)0;
	}

	public RequirementPayload PartialAssign(Partial_RequirementPayload payload)
	{
		if (payload.SkillId.HasValue)
		{
			SkillId = payload.SkillId;
		}
		if (payload.SkillGenres != null)
		{
			SkillGenres = payload.SkillGenres;
		}
		if (payload.BattleFlags != null)
		{
			BattleFlags = payload.BattleFlags;
		}
		if (payload.CalculateType.HasValue)
		{
			CalculateType = payload.CalculateType;
		}
		if (payload.DamageType.HasValue)
		{
			DamageType = payload.DamageType;
		}
		if (payload.DamageSubTypes != null)
		{
			DamageSubTypes = payload.DamageSubTypes;
		}
		if (payload.SmashType.HasValue)
		{
			SmashType = payload.SmashType;
		}
		if (payload.BulletId.HasValue)
		{
			BulletId = payload.BulletId;
		}
		if (payload.DamageId.HasValue)
		{
			DamageId = payload.DamageId;
		}
		if (payload.BuffId.HasValue)
		{
			BuffId = payload.BuffId;
		}
		if (payload.IsCritical.HasValue)
		{
			IsCritical = payload.IsCritical;
		}
		if (payload.IsImmune.HasValue)
		{
			IsImmune = payload.IsImmune;
		}
		if (payload.IsTargetKilled.HasValue)
		{
			IsTargetKilled = payload.IsTargetKilled;
		}
		if (payload.ElementType.HasValue)
		{
			ElementType = payload.ElementType;
		}
		if (payload.WeaponType.HasValue)
		{
			WeaponType = payload.WeaponType;
		}
		if (payload.PartId.HasValue)
		{
			PartId = payload.PartId;
		}
		if (payload.PartTag.HasValue)
		{
			PartTag = payload.PartTag;
		}
		if (payload.BulletTags != null)
		{
			BulletTags = payload.BulletTags;
		}
		if (payload.SkillDamageCount.HasValue)
		{
			SkillDamageCount = payload.SkillDamageCount;
		}
		if (payload.SkillDamageCountByVictim.HasValue)
		{
			SkillDamageCountByVictim = payload.SkillDamageCountByVictim;
		}
		if (payload.BulletDamageCount.HasValue)
		{
			BulletDamageCount = payload.BulletDamageCount;
		}
		if (payload.BulletMessageId.HasValue)
		{
			BulletMessageId = payload.BulletMessageId;
		}
		if (payload.SkillMessageId.HasValue)
		{
			SkillMessageId = payload.SkillMessageId;
		}
		if (payload.CounterType.HasValue)
		{
			CounterType = payload.CounterType;
		}
		if (payload.SourceType.HasValue)
		{
			SourceType = payload.SourceType;
		}
		if (payload.ChangeWeaknessType.HasValue)
		{
			ChangeWeaknessType = payload.ChangeWeaknessType;
		}
		return this;
	}
}
