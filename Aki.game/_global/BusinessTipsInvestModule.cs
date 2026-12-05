using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BusinessTipsInvestModule : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int SuccessProbability = 0;

		public const int ReturnRatio = 1;

		public const int NumberSelectItem = 2;

		public const int CancelBtn = 3;

		public const int ConfirmBtn = 4;

		public const int CostIcon = 5;

		public const int CostNum = 6;
	}

	protected NumberSelectComponent NumberSelect;

	private UUIText? CostNum;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnCancel)),
			(4, new Action(OnConfirm))
		};
	}

	protected override void OnStart()
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		int coinItemId = BusinessConfig.Instance.GetCoinItemId();
		SetItemIcon(GetTexture(5), coinItemId);
		CostNum = GetText(6);
		DelegationResultData resultData = MoonChasingBusinessModel.Instance.GetResultData();
		TrackMoonEntrust delegationConfig = BusinessConfig.Instance.GetDelegationConfig(resultData.EntrustId);
		int coinValue = MoonChasingModel.Instance.GetCoinValue();
		int num = ((coinValue > delegationConfig.InvestLimit) ? delegationConfig.InvestLimit : coinValue);
		NumberSelect = new NumberSelectComponent(GetItem(2));
		NumberSelect.SetLimitMaxValueForce(num);
		INumberSelectData data = new INumberSelectData
		{
			MaxNumber = num,
			ValueChangeFunction = ValueChangeFunction
		};
		NumberSelect.Init(data);
	}

	private void ValueChangeFunction(int invest)
	{
		IInvestData investData = MoonChasingBusinessModel.Instance.GetInvestData(invest);
		GetText(0).SetText(investData.SuccessProbability.ToString(), true);
		GetText(1).SetText(investData.Ratio.ToString(), true);
		UUIText? costNum = CostNum;
		if (costNum != null)
		{
			costNum.SetText(invest.ToString(), true);
		}
	}

	private void OnCancel()
	{
		IInvestData investData = MoonChasingBusinessModel.Instance.GetInvestData(0);
		DelegationResultData resultData = MoonChasingBusinessModel.Instance.GetResultData();
		MoonChasingController.Instance.InvestRequest(resultData.EntrustId, 0, investData.Ratio, investData.Ratio);
	}

	private void OnConfirm()
	{
		DelegationResultData resultData = MoonChasingBusinessModel.Instance.GetResultData();
		int selectNumber = NumberSelect.GetSelectNumber();
		IInvestData investData = MoonChasingBusinessModel.Instance.GetInvestData(selectNumber);
		IInvestData investData2 = MoonChasingBusinessModel.Instance.GetInvestData(0);
		MoonChasingController.Instance.InvestRequest(resultData.EntrustId, selectNumber, investData.Ratio, investData2.Ratio);
	}
}
