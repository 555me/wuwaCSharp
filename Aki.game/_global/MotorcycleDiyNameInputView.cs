using Aki.Config;
using CSharpScript.Game.Module.Common.InputView.Model;
using CSharpScript.Game.Module.Common.InputView.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleDiyNameInputView : CommonInputViewBase
{
	private const int DEFAULT_TEXT_COMPONENT_INDEX = 6;

	public MotorcycleDiyNameInputView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override int GetMaxLimit()
	{
		return ConfigCommonParamById.GetIntConfig("MotorOutlookPresetNameLength").GetValueOrDefault();
	}

	protected override void InitExtraParam()
	{
		RefreshUi();
	}

	protected override void RefreshDuplicateName(string inputText)
	{
		RefreshUi();
	}

	protected override void RefreshTips(ETipsType type)
	{
		base.RefreshTips(type);
		if (type == ETipsType.Normal)
		{
			RefreshUi();
		}
	}

	protected override bool IsAllowMultiLine()
	{
		return false;
	}

	private void RefreshUi()
	{
		string text = InputText.Text;
		int stringRealCount = StringUtils.GetStringRealCount(text);
		if (stringRealCount > GetMaxLimit())
		{
			((UUISelectableComponent)ConfirmButton).SetSelfInteractive(false);
			return;
		}
		bool flag = InputData.NeedCheckBlank == true && text.Length > 0 && StringUtils.CheckIsOnlyBlank(text);
		if (InputData.IsCheckNone && ((stringRealCount == 0) | flag))
		{
			if (stringRealCount == 0)
			{
				UUIText text2 = GetText(6);
				LguiUtil.Instance.SetLocalTextNew(text2, "DIYProjectTips01");
			}
			base.RefreshTips((!flag) ? ETipsType.NoneText : ETipsType.Blank);
			((UUISelectableComponent)ConfirmButton).SetSelfInteractive(false);
		}
		else
		{
			base.RefreshTips(ETipsType.Normal);
			((UUISelectableComponent)ConfirmButton).SetSelfInteractive(true);
		}
	}
}
