using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Common.InputView.View;

public class CommonSingleInputView : CommonInputViewBase
{
	public CommonSingleInputView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override int GetMaxLimit()
	{
		return 12;
	}

	protected override bool IsAllowMultiLine()
	{
		return false;
	}
}
