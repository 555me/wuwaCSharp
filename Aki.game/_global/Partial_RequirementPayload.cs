using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public class Partial_RequirementPayload
{
	public const int DEFAULT_WEAPON_TYPE_NOT_PASS = -2;

	public int? SkillId;

	public IReadOnlyList<ESkillGenre>? SkillGenres;

	public IReadOnlyList<string>? BattleFlags;

	public int? CalculateType;

	public int? DamageType;

	public IReadOnlyList<int>? DamageSubTypes;

	public int? SmashType;

	public long? BulletId;

	public long? DamageId;

	public long? BuffId;

	public bool? IsCritical;

	public bool? IsImmune;

	public bool? IsTargetKilled;

	public EElementType? ElementType;

	public int? WeaponType;

	public int? PartId;

	public int? PartTag;

	public IReadOnlyList<int>? BulletTags;

	public int? SkillDamageCount;

	public int? SkillDamageCountByVictim;

	public int? BulletDamageCount;

	public long? BulletMessageId;

	public long? SkillMessageId;

	public ECounterAttackType? CounterType;

	public Nullable SourceType;

	public EChangeWeaknessType? ChangeWeaknessType;
}
