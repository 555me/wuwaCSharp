using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.InputView.View;

public class DeckRenameInputView : CommonInputViewBase
{
	public DeckRenameInputView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override int GetMinLimit()
	{
		return ConfigCommonParamById.GetIntArrayConfig("GroupNameLimit")[0];
	}

	protected override int GetMaxLimit()
	{
		return ConfigCommonParamById.GetIntArrayConfig("GroupNameLimit")[1];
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
