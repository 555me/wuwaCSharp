using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class KingShipResultView : UiViewBase
{
	private class EComponentDefine
	{
		public const int TitleText = 0;

		public const int MainTitleText = 1;

		public const int StaticText = 2;

		public const int DesText = 3;

		public const int Static2Text = 4;

		public const int MaskBtn = 5;

		public const int CloseBtn = 6;
	}

	private bool IsSuccess;

	private int ReignsId;

	private int NextReignsId;

	public KingShipResultView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(6, new Action(OnClickCloseBtn)),
			(5, new Action(OnClickMaskBtn))
		};
	}

	protected override void OnStart()
	{
		IKingShipResultViewData kingShipResultViewData = (IKingShipResultViewData)OpenParam;
		IsSuccess = kingShipResultViewData.IsSuccess;
		ReignsId = kingShipResultViewData.ReignsId;
		NextReignsId = kingShipResultViewData.NextReignsId;
		int cardId = kingShipResultViewData.CardId;
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey("ReignsCard_" + cardId + "_CardDesc");
		GetText(3).SetText(configTextByKey, true);
		string configTextByKey2 = PublicUtil.Instance.GetConfigTextByKey("ReignsCard_" + cardId + "_CardTitle");
		GetText(0).SetText(configTextByKey2, true);
		string configTextByKey3 = PublicUtil.Instance.GetConfigTextByKey("ReignsCard_" + cardId + "_CardHeader");
		GetText(1).SetText(configTextByKey3, true);
	}

	private void OnClickMaskBtn()
	{
		if (IsSuccess)
		{
			GeneralLogicTreeController.Instance.RequestFinishUiGameplay((UiGamePlayType)6, ReignsId.ToString());
		}
		if (IsSuccess && NextReignsId != 0)
		{
			IKingShipMainViewOpenData kingShipOpenData = KingShipUtil.GetKingShipOpenData(NextReignsId);
			UiManager.Instance.OpenView(EUiViewName.KingShipLoadingView, kingShipOpenData, (bool _, int _) =>
			{
				CloseMe();
			});
		}
		else
		{
			CloseMe();
		}
	}

	private void OnClickCloseBtn()
	{
		if (IsSuccess)
		{
			GeneralLogicTreeController.Instance.RequestFinishUiGameplay((UiGamePlayType)6, ReignsId.ToString());
		}
		CloseMe();
	}
}
