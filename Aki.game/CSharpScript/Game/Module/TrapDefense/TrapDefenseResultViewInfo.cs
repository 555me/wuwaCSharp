using Aki.Protocol;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseResultViewInfo : ITrapDefenseResultViewInfo
{
	public TrapDefenseChallengeResultNotify Notify { get; set; }

	public bool NeedShowViewAnim { get; set; }
}
