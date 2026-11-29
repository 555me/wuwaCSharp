using System;

namespace CSharpScript.Game.Module.GameMainView.TrapDefense;

public interface ITrapDefenseCountDownTipsData
{
	float CountDownTime { get; set; }

	Action? Callback { get; set; }
}
