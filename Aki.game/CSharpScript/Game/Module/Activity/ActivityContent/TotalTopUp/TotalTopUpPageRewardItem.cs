using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;

public class TotalTopUpPageRewardItem : UiPanelBase
{
	private class ENode
	{
		public const int BtnReward = 0;

		public const int ItemNormalPanel = 1;

		public const int ItemClaimedPanel = 2;

		public const int TextureIcon = 3;

		public const int TextScore = 4;

		public const int TextRewardCount = 5;

		public const int ItemCheckIcon = 6;

		public const int ItemRedDot = 7;
	}

	private TotalTopUpPageRewardViewModel? ViewModel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickReward)) };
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
		ViewModel = viewModel;
		UUIText? text = GetText(5);
		if (text != null)
		{
			text.SetText("x" + viewModel.RewardCount, true);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(viewModel.Score.ToString(), true);
		}
		bool flag = viewModel.State == ETotalTopUpRewardState.CanClaim;
		bool uIActive = viewModel.State == ETotalTopUpRewardState.Claimed;
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIItem? item3 = GetItem(6);
		bool uIActive2 = viewModel.ShowCheckItem && !flag;
		if (item3 != null)
		{
			item3.SetUIActive(uIActive2);
		}
	}

	private void OnClickReward()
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
