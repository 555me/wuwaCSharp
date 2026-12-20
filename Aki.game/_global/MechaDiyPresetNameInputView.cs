using Aki.Config;
using CSharpScript.Game.Module.Common.InputView.Model;
using CSharpScript.Game.Module.Common.InputView.View;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MechaDiyPresetNameInputView : CommonInputViewBase
{
	private const int TIPS_TEXT_COMPONENT_INDEX = 2;

	private const int CANCEL_BUTTON_COMPONENT_INDEX = 3;

	private const int CONFIRM_BUTTON_COMPONENT_INDEX = 4;

	private const int DEFAULT_TEXT_COMPONENT_INDEX = 6;

	public MechaDiyPresetNameInputView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override int GetMaxLimit()
	{
		return ConfigCommonParamById.GetIntConfig("MechaPresetNameMaxLen").GetValueOrDefault();
	}

	protected override void InitExtraParam()
	{
		RefreshButtonText(3, "Mecha_NamingPopup_Btn_Cancel_Name");
		RefreshButtonText(4, "Mecha_NamingPopup_Btn_Confirm_Name");
		RefreshUi();
	}

	protected override void RefreshDuplicateName(string inputText)
	{
		RefreshUi();
	}

	protected override void RefreshTips(ETipsType type)
	{
		base.RefreshTips(type);
		RefreshTipsText(type);
		if (type == ETipsType.Normal)
		{
			RefreshUi();
		}
	}

	protected override bool IsAllowMultiLine()
	{
		return false;
	}

	private void RefreshButtonText(int componentIndex, string textId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentInChildren = ULGUIBPLibrary.GetComponentInChildren(((UActorComponent)GetButton(componentIndex)).GetOwner(), TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()), false);
		UUIText uiText = (UUIText)(object)((componentInChildren is UUIText) ? componentInChildren : null);
		LguiUtil.Instance.SetLocalTextNew(uiText, textId);
	}

	private void RefreshTipsText(ETipsType type)
	{
		string text;
		switch (type)
		{
		case ETipsType.NoneText:
		case ETipsType.Blank:
			text = "Mecha_NamingPopup_ErrorBar_Empty_Tips";
			break;
		case ETipsType.MsgTooLong:
			text = "Mecha_NamingPopup_ErrorBar_TooLong_Tips";
			break;
		case ETipsType.IllegalCharacters:
			text = "Mecha_NamingPopup_ErrorBar_ForbiddenWord_Tips";
			break;
		default:
			text = null;
			break;
		}
		string text2 = text;
		if (text2 != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), text2);
		}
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
				LguiUtil.Instance.SetLocalTextNew(text2, "Mecha_NamingPopup_Input_Empty_Placeholder");
			}
			ETipsType type = ((!flag) ? ETipsType.NoneText : ETipsType.Blank);
			base.RefreshTips(type);
			RefreshTipsText(type);
			((UUISelectableComponent)ConfirmButton).SetSelfInteractive(false);
		}
		else
		{
			base.RefreshTips(ETipsType.Normal);
			((UUISelectableComponent)ConfirmButton).SetSelfInteractive(true);
		}
	}
}
