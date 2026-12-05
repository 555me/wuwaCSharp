using UnrealEngine;

namespace CSharpScript.Game.Effect;

public class EffectAudioContext : EffectContext
{
	public bool FromPrimaryRole;

	public override void ToKuroEffectContext(FKuroEffectContext context)
	{
		base.ToKuroEffectContext(context);
		FKuroEffectAudioContext val = (FKuroEffectAudioContext)(object)((context is FKuroEffectAudioContext) ? context : null);
		if (val != null)
		{
			val.FromPrimaryRole = FromPrimaryRole;
		}
	}
}
