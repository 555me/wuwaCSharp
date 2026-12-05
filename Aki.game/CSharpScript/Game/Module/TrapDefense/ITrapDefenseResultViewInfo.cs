using Aki.Protocol;

namespace CSharpScript.Game.Module.TrapDefense;

public interface ITrapDefenseResultViewInfo
{
	TrapDefenseChallengeResultNotify Notify { get; set; }

	bool NeedShowViewAnim { get; set; }
}
