using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter;

public class HitContext
{
	public bool HasBeHitAnim;

	public EHitAnim BeHitAnim;

	public int VisionCounterAttackId;

	public ECounterAttackType CounterAttackType;

	public int SkillId;

	public int? SkillHitCount;

	public int? SkillHitCountByVictim;

	public int? BulletHitCount;

	public int? BulletHitCountByVictim;

	public IReadOnlyList<ESkillGenre> SkillGenres = Array.Empty<ESkillGenre>();

	public string[] BattleFlags = Array.Empty<string>();

	public Entity? Attacker;

	public required Entity Target;

	public long BulletId;
}
