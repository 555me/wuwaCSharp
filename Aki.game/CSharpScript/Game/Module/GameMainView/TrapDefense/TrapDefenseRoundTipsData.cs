using System;

namespace CSharpScript.Game.Module.GameMainView.TrapDefense;

public class TrapDefenseRoundTipsData : ITrapDefenseRoundTipsData
{
	public int Round { get; set; }

	public Action? Callback { get; set; }
}
