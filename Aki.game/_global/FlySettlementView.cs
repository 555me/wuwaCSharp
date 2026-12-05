using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FlySettlementView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private static class EViewComponent
	{
		public const int ChallengeAgainBtn = 0;

		public const int TexScore = 1;

		public const int TxtNum = 2;

		public const int ConfirmBtn = 3;

		public const int NewRecordTexture = 4;

		public const int NewRecordText = 5;
	}

	private int Result;

	private int IncId = -1;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickChallengeAgain));
		num++;
		span2[num] = (3, new Action(OnClickConfirm));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		FlySettlementViewParams flySettlementViewParams = OpenParam as FlySettlementViewParams;
		IncId = flySettlementViewParams.IncId;
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(flySettlementViewParams.Score.ToString(), true);
		}
		string resourceId;
		if (flySettlementViewParams.Score >= flySettlementViewParams.RankS)
		{
			resourceId = "T_FlyScoreS";
		}
		else
		{
			resourceId = ((flySettlementViewParams.Score < flySettlementViewParams.RankA) ? "T_FlyScoreB" : "T_FlyScoreA");
		}
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		UUITexture texture = GetTexture(1);
		SetTextureByPath(resourcePath, texture);
		bool uIActive = flySettlementViewParams.Score > flySettlementViewParams.BestRecordScore;
		UUITexture? texture2 = GetTexture(4);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(uIActive);
		}
		UUIText? text2 = GetText(5);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(uIActive);
		}
	}

	protected override void OnAfterDestroy()
	{
		OnCloseView(Result, IncId);
	}

	private void OnClickChallengeAgain()
	{
		Result = 1;
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	private void OnClickConfirm()
	{
		Result = 0;
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	private void OnCloseView(int result, int incId)
	{
		GeneralLogicTreeController.Instance.OpenSystemBoardResultRequest(result, incId);
	}
}
