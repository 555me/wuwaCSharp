using System;

namespace Aki.Game.Module.GenericPrompt.CountDown;

public struct CountDownTipOpenReq
{
	public ECountDownTipStyle Style;

	public string? TidTip;

	public float RemainSec;

	public Action? OnClosed;
}
