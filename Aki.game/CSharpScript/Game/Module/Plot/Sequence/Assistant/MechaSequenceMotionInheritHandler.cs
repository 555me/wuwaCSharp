using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class MechaSequenceMotionInheritHandler : SequenceMotionInheritHandler
{
	public override void Apply(TsBaseCharacter target, float velocityCmPerSecond)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		target.KuroSetMovementMode(new SetMovementModeInfo
		{
			Mode = (EMovementMode)6,
			CustomMode = 17,
			Context = "[SequenceMotion] 机甲混出继承JetFlight",
			Callback = () =>
			{
				ApplyVelocity(target, velocityCmPerSecond);
			}
		});
	}
}
