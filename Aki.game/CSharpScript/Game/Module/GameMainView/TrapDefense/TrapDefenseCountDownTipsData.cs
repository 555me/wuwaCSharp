using System;

namespace CSharpScript.Game.Module.GameMainView.TrapDefense;

public class TrapDefenseCountDownTipsData : ITrapDefenseCountDownTipsData
{
	public float CountDownTime { get; set; }

	public Action? Callback { get; set; }
}
