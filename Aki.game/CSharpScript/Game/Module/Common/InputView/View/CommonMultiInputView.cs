using CSharpScript.Core.Common;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Common.InputView.View;

public class CommonMultiInputView : CommonInputViewBase
{
	public CommonMultiInputView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override int GetMaxLimit()
	{
		return 40;
	}

	protected override bool IsAllowMultiLine()
	{
		if (Info.Instance.IsIosPlatform())
		{
			return false;
		}
		return true;
	}
}
