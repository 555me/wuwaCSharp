using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorRaceSettlementView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EComponents
	{
		public const int ItemFirstBg = 0;

		public const int ItemSecondBg = 1;

		public const int ItemThirdBg = 2;

		public const int BtnReChallenge = 3;

		public const int BtnExit = 4;

		public const int ItemFirstNum = 5;

		public const int ItemSecondNum = 6;

		public const int ItemThirdNum = 7;

		public const int TextMyScore = 8;

		public const int ItemNewRecord = 9;

		public const int TextBestRecordTime = 10;

		public const int TextFirstScore = 11;

		public const int TextSecondScore = 12;

		public const int TextThirdTimeScore = 13;
	}

	private int Result;

	private int IncId = -1;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIText)),
			(11, typeof(UUIText)),
			(12, typeof(UUIText)),
			(13, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnReChallengeBtnClick)),
			(4, new Action(OnExitBtnClick))
		};
	}

	protected override void OnBeforeShow()
	{
		MotorSettlementViewParams motorSettlementViewParams = OpenParam as MotorSettlementViewParams;
		IncId = (int)motorSettlementViewParams.IncId;
		ELevel eLevel = ELevel.B;
		if (motorSettlementViewParams.Score >= motorSettlementViewParams.RankS)
		{
			eLevel = ELevel.S;
			AudioSystem.Instance.PostEvent("play_ui_moto_parkour_settlement_level_s");
		}
		else if (motorSettlementViewParams.Score >= motorSettlementViewParams.RankB)
		{
			eLevel = ELevel.A;
			AudioSystem.Instance.PostEvent("play_ui_moto_parkour_settlement_level_a");
		}
		else
		{
			AudioSystem.Instance.PostEvent("play_ui_moto_parkour_settlement_level_others");
		}
		GetItem(0).SetUIActive(eLevel == ELevel.S);
		GetItem(1).SetUIActive(eLevel == ELevel.A);
		GetItem(2).SetUIActive(eLevel == ELevel.B);
		GetItem(5).SetUIActive(eLevel == ELevel.S);
		GetItem(6).SetUIActive(eLevel == ELevel.A);
		GetItem(7).SetUIActive(eLevel == ELevel.B);
		GetText(11).SetText(motorSettlementViewParams.RankS.ToString(), true);
		GetText(12).SetText(motorSettlementViewParams.RankA.ToString(), true);
		GetText(13).SetText(motorSettlementViewParams.RankB.ToString(), true);
		UUIText? text = GetText(8);
		if (text != null)
		{
			text.SetText(motorSettlementViewParams.Score.ToString(), true);
		}
	}

	protected override void OnAfterDestroy()
	{
		OnCloseView(Result, IncId);
	}

	private void OnReChallengeBtnClick()
	{
		Result = 1;
		CloseMe();
	}

	private void OnExitBtnClick()
	{
		Result = 0;
		CloseMe();
	}

	private void OnCloseView(int result, int incId)
	{
		GeneralLogicTreeController.Instance.OpenSystemBoardResultRequest(result, incId);
	}
}
