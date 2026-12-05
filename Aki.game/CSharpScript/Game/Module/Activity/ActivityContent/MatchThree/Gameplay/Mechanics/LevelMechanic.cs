using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Mechanics;

public abstract class LevelMechanic
{
	public abstract MechanicTipEvent? CreateMountTip(int round);

	public abstract void OnRound(int round, IMechanicContext ctx);
}
