using System;
using Aki.Config;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeShopRewardButton : RoverlikeRewardButton
{
	protected override void OnStart()
	{
		ClickCallback = () =>
		{
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			RoverlikeActivityController instance = RoverlikeActivityController.Instance;
			int? num;
			if (instance == null)
			{
				num = null;
			}
			else
			{
				RoverlikeActivityData? currentActivityData = instance.GetCurrentActivityData();
				if (currentActivityData == null)
				{
					num = null;
				}
				else
				{
					Nullable paramConfig = currentActivityData.GetParamConfig();
					if (!paramConfig.HasValue)
					{
						num = null;
					}
					else
					{
						RoverRogueActivity valueOrDefault = paramConfig.GetValueOrDefault();
						num = valueOrDefault.ShopId;
					}
				}
			}
			int? num2 = num;
			if (num2.GetValueOrDefault() > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.RoverlikeShopView);
			}
		};
	}

	public void BindRedDot()
	{
		RedDotController.Instance.BindRedDot(ERedDotName.RedDotRoverlikeShopRewardBtn, GetItem(2));
	}

	public void UnBindRedDot()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.RedDotRoverlikeShopRewardBtn, GetItem(2));
	}
}
