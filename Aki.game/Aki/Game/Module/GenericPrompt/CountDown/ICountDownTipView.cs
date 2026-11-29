namespace Aki.Game.Module.GenericPrompt.CountDown;

public interface ICountDownTipView
{
	void SetRemainTime(float remainSec);

	void CloseTip(bool force);
}
