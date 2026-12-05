using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUp37RewardItem : UiPanelBase
{
	private class ENode
	{
		public const int BtnItem = 0;

		public const int PnlBg = 1;

		public const int PnlCost = 2;

		public const int TextScore = 3;

		public const int PnlDone = 4;

		public const int PnlSelected = 5;

		public const int TextSelectedScore = 6;

		public const int ItemRedDot = 7;

		public const int EffectItem = 8;

		public const int TxtNum = 9;
	}

	private const string CLAIMED_BG_COLOR = "C3C3C3";

	private const string NORMAL_BG_COLOR = "FFFFFF";

	private TotalTopUpPageRewardViewModel? ViewModel;

	public int RewardConfigId => ViewModel?.RewardConfigId ?? 0;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickItem)) };
	}

	protected override void OnStart()
	{
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void Refresh(TotalTopUpPageRewardViewModel viewModel)
	{
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		ViewModel = viewModel;
		string text = $"{viewModel.Score}";
		UUIText? text2 = GetText(3);
		if (text2 != null)
		{
			text2.SetText(text, true);
		}
		UUIText? text3 = GetText(6);
		if (text3 != null)
		{
			text3.SetText(text, true);
		}
		bool flag = viewModel.ShowRewardCount != 0;
		UUIText? text4 = GetText(9);
		if (text4 != null)
		{
			((UUIItem)text4).SetUIActive(flag);
		}
		if (flag)
		{
			UUIText? text5 = GetText(9);
			if (text5 != null)
			{
				text5.SetText($"x{viewModel.ShowRewardCount}", true);
			}
		}
		bool uIActive = viewModel.State == ETotalTopUpRewardState.CanClaim;
		bool flag2 = viewModel.State == ETotalTopUpRewardState.Claimed;
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
		UUIItem? item3 = GetItem(8);
		if (item3 != null)
		{
			item3.SetUIActive(uIActive);
		}
		FColor color = FColor.FromHex(flag2 ? "C3C3C3" : "FFFFFF");
		UUIItem? item4 = GetItem(1);
		if (item4 != null)
		{
			item4.SetColor(color);
		}
		SetSelected(isSelected: false);
	}

	public void SetPreviewMark(bool isPreviewing)
	{
		SetSelected(isPreviewing);
	}

	private void SetSelected(bool isSelected)
	{
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(isSelected);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!isSelected);
		}
	}

	private void OnClickItem()
	{
		if (ViewModel != null)
		{
			if (ViewModel.State == ETotalTopUpRewardState.CanClaim)
			{
				ViewModel.Claim();
			}
			else
			{
				ViewModel.PreviewReward();
			}
		}
	}
}
