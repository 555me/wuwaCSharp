using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RacingBetsRankView : UiTickViewBase
{
	private class EComponent
	{
		public const int RankLoopView = 0;

		public const int RankViewItem = 1;

		public const int SelfRankPanel = 2;

		public const int SelfNoRankPanel = 3;

		public const int SelfRankNumArtText = 4;

		public const int SelfHeadIcon = 5;

		public const int SelfNameText = 6;

		public const int SelfHitNum = 7;

		public const int SelfTotalMoney = 8;

		public const int CloseBtn = 9;

		public const int EmptyItem = 10;

		public const int SelfPercentRankText = 11;

		public const int RankUpdateTimeText = 12;
	}

	private LoopScrollView<RacingBetsRankItem, IRacingBetsRankData>? RankLoopView;

	private UUIItem? RankLoopViewRoot;

	private bool CrossDayRefresh;

	private double NextUpdateTime;

	public RacingBetsRankView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILoopScrollViewComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIArtText)),
			(5, typeof(UUITexture)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIText)),
			(12, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnClickCloseBtn)) };
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		RankLoopViewRoot = ((ULGUIBehaviour)GetLoopScrollViewComponent(0)).RootUIComp.Get();
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		RankLoopView = new LoopScrollView<RacingBetsRankItem, IRacingBetsRankData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), CreateRankItem);
	}

	protected override void OnBeforeShow()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		RefreshView();
		UActorComponent componentByClass = ((AActor)((UUIScrollViewComponent)GetLoopScrollViewComponent(0)).Content.Get()).GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIInturnAnimController.StaticClass()));
		UActorComponent obj = ((componentByClass is UUIInturnAnimController) ? componentByClass : null);
		if (obj != null)
		{
			((UUIInturnAnimController)obj).Play("", -1, false);
		}
		NextUpdateTime = RacingBetsModel.Instance.GetRacingBetsSeasonData().GetNextRankUpdateTime();
	}

	protected override void OnTick(float delta)
	{
		if (NextUpdateTime < 0.0)
		{
			UUIText? text = GetText(12);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		RacingBetsSeasonData seasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (NextUpdateTime - serverTime >= 0.0)
		{
			CrossDayRefresh = false;
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3(NextUpdateTime - serverTime);
			LguiUtil.Instance.SetLocalTextNew(GetText(12), "Dango_RankPage_Countdown", new _003C_003Ez__ReadOnlySingleElementList<object>(((remainTimeDataFormat != null) ? remainTimeDataFormat.CountDownText : null) ?? ""));
		}
		else if (!CrossDayRefresh)
		{
			RacingBetsController.Instance.RacingBetsRankRequest(seasonData.Id, () =>
			{
				RefreshView();
				NextUpdateTime = seasonData.GetNextRankUpdateTime();
			});
			CrossDayRefresh = true;
		}
		UUIText? text2 = GetText(12);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
	}

	private RacingBetsRankItem CreateRankItem()
	{
		return new RacingBetsRankItem();
	}

	private void RefreshView()
	{
		List<IRacingBetsRankData> rankData = RacingBetsModel.Instance.GetRankData();
		int count = rankData.Count;
		GetItem(10).SetUIActive(count == 0);
		UUIItem? rankLoopViewRoot = RankLoopViewRoot;
		if (rankLoopViewRoot != null)
		{
			rankLoopViewRoot.SetUIActive(count > 0);
		}
		if (count > 0)
		{
			RankLoopView.RefreshByData(rankData);
		}
		RefreshSelfData();
	}

	private void RefreshSelfData()
	{
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Invalid comparison between Unknown and I4
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Invalid comparison between Unknown and I4
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Invalid comparison between Unknown and I4
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Invalid comparison between Unknown and I4
		//IL_0191: Unknown result type (might be due to invalid IL or missing references)
		IRacingBetsSelfRankData selfRank = RacingBetsModel.Instance.GetSelfRank();
		if (selfRank == null)
		{
			UUIItem? item = GetItem(2);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(3);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			UUIText? text = GetText(11);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		GetText(6).SetText(selfRank.Name, true);
		GetText(7).SetText($"{selfRank.HitNum}", true);
		GetText(8).SetText($"{selfRank.CashNum}", true);
		UUITexture texture = GetTexture(5);
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(selfRank.HeadIcon);
		if (playerHeadData != null)
		{
			SetTextureShowUntilLoaded(playerHeadData.GetRoleHeadIconCircle(), texture);
		}
		RacingBetsRankStatus rankStatus = selfRank.RankStatus;
		UUIItem? item3 = GetItem(2);
		if (item3 != null)
		{
			item3.SetUIActive((int)rankStatus == 0);
		}
		UUIItem? item4 = GetItem(3);
		if (item4 != null)
		{
			item4.SetUIActive((int)rankStatus == 3);
		}
		UUIText? text2 = GetText(11);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
		if ((int)rankStatus == 1)
		{
			UUIText? text3 = GetText(11);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(true);
			}
			UUIText? text4 = GetText(11);
			if (text4 != null)
			{
				text4.ShowTextNew("Dango_RankPage_Top1Percent");
			}
		}
		else if ((int)rankStatus == 2)
		{
			UUIText? text5 = GetText(11);
			if (text5 != null)
			{
				((UUIItem)text5).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(11), "Dango_RankPage_Top50Percent", new _003C_003Ez__ReadOnlySingleElementList<object>(selfRank.RankNum));
		}
		else if ((int)rankStatus == 0)
		{
			UUIText? text6 = GetText(11);
			if (text6 != null)
			{
				((UUIItem)text6).SetUIActive(false);
			}
			UUIArtText? artText = GetArtText(4);
			if (artText != null)
			{
				artText.SetText(selfRank.RankNum.ToString());
			}
		}
	}

	private void OnClickCloseBtn()
	{
		CloseMe();
	}
}
