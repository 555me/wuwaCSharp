using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Common.InputView.View;

public class PhantomManageConfigRenameInputView : CommonInputViewBase
{
	public PhantomManageConfigRenameInputView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override int GetMaxLimit()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomSettingNameLength") ?? 20;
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
