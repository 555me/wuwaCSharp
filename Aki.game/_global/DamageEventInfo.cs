using System.Runtime.CompilerServices;
using UnrealEngine;

public class DamageEventInfo
{
	public BaseDamageComponent? Attacker { get; set; }

	public FVectorDouble HitPosition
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
}
