using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public class TDamageParam : DamageEventInfo
{
	public Damage DamageData
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public Entity DirectTarget { get; set; }

	public int SkillLevel { get; set; }

	public bool IsAddEnergy { get; set; }

	public bool IsCounterAttack { get; set; }

	public bool ForceCritical { get; set; }

	public bool IsBlocked { get; set; }

	public int PartId { get; set; }

	public float ExtraRate { get; set; }

	public DamageSourceType SourceType
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
		[CompilerGenerated]
		set
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			field = value;
		}
	}

	public float Accumulation { get; set; }

	public EElementType Element { get; set; }

	public int RandomSeed { get; set; }

	public long ContextId { get; set; }

	public long? SkillContextId { get; set; }

	public long? CounterSkillMessageId { get; set; }
}
