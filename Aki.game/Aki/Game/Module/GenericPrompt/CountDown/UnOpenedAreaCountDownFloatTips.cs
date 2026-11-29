using CSharpScript.Game.Ui;

namespace Aki.Game.Module.GenericPrompt.CountDown;

public class UnOpenedAreaCountDownFloatTips : CountDownFloatTipViewBase
{
	protected override int CountDownTextComponent => 0;

	protected override int TipTextComponent => 1;

	protected override bool UseLoopSequence => true;

	public UnOpenedAreaCountDownFloatTips(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}
}
