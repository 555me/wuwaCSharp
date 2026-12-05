using System;

namespace CSharpScript.Game.Module.GameMainView.TrapDefense;

public interface ITrapDefenseRoundTipsData
{
	int Round { get; set; }

	Action? Callback { get; set; }
}
