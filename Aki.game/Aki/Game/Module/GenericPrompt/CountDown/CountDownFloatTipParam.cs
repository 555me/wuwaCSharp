namespace Aki.Game.Module.GenericPrompt.CountDown;

public class CountDownFloatTipParam
{
	public required ECountDownTipStyle Style { get; init; }

	public string? TidTip { get; init; }

	public float RemainSec { get; init; }

	public CountDownTipHandle Handle { get; init; }
}
