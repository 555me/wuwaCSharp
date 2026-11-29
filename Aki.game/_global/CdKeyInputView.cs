using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.InputView.Model;
using CSharpScript.Game.Module.Common.InputView.View;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;

public class CdKeyInputView : CommonInputViewBase
{
	private int MaxLimit;

	private int MinLimit;

	public CdKeyInputView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void InitExtraParam()
	{
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("CdKeyLengthLimit");
		MinLimit = intArrayConfig[0];
		MaxLimit = intArrayConfig[1];
	}

	protected override int GetMaxLimit()
	{
		return MaxLimit;
	}

	protected override int GetMinLimit()
	{
		return MinLimit;
	}

	protected override bool IsAllowMultiLine()
	{
		return false;
	}

	protected override void ExecuteInputConfirm(string inputText)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (InputData?.ConfirmFunc == null)
		{
			return;
		}
		UniTaskExtensions.ContinueWith<ErrorCode>(InputData.ConfirmFunc(inputText), (Action<ErrorCode>)((ErrorCode errorCode) =>
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			if ((int)errorCode == 0)
			{
				ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.CdKeyVerifySuccess);
				ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
				CloseMe();
			}
			else
			{
				string textByErrorId = ErrorCodeConfig.Instance.GetTextByErrorId(errorCode);
				CdKeyErrorText = textByErrorId ?? CdKeyErrorText;
				RefreshTips(ETipsType.InValidCdKey);
			}
		}));
	}

	protected override bool ExtraConfirmCheck(int count, string text)
	{
		if (CheckTimeIntervalIllegal())
		{
			return false;
		}
		if (CheckStringIllegal(text))
		{
			return false;
		}
		return true;
	}

	private bool CheckTimeIntervalIllegal()
	{
		bool flag = CdKeyInputController.Instance.CheckInCdKeyUseCd();
		if (flag)
		{
			RefreshTips(ETipsType.CdKeyInCd);
		}
		return flag;
	}

	private bool CheckStringIllegal(string text)
	{
		bool flag = StringUtils.CheckIsOnlyLettersAndNumbers(text);
		if (!flag)
		{
			RefreshTips(ETipsType.IllegalCharacters);
		}
		return !flag;
	}
}
