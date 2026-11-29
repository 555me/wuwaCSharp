using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.InputView.View;

public class VisionAssembleInputView : CommonInputViewBase
{
	public VisionAssembleInputView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
	}

	protected override int GetMaxLimit()
	{
		return 20;
	}

	protected override void InitExtraParam()
	{
		RefreshUi();
	}

	protected override void RefreshDuplicateName(string inputText)
	{
		RefreshUi();
	}

	protected override bool IsAllowMultiLine()
	{
		return false;
	}

	private void RefreshUi()
	{
		bool flag = InputText.Text != InputData.InputText;
		bool flag2 = StringUtils.GetStringRealCount(InputText.Text) > GetMaxLimit();
		((UUISelectableComponent)ConfirmButton).SetSelfInteractive(flag && !flag2);
	}
}
