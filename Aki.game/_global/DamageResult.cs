using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public class DamageResult
{
	public Damage DamageData;

	public float Damage;

	public float ChangeLife;

	public float ShieldCoverDamage;

	public bool IsCounterAttack;

	public bool IsCritical;

	public bool IsTargetKilled;

	public long KillerEntityId;

	public bool IsBlocked;

	public DamageSourceType SourceType;

	public bool IsImmune;

	public EElementType Element;
}
