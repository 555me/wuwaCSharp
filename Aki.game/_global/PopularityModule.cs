using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PopularityModule : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int RatingText = 0;

		public const int ValueText = 1;

		public const int Progress = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUISprite))
		};
	}

	protected override void OnBeforeShow()
	{
		RefreshPopularity();
	}

	public void RefreshPopularity()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		Popularity currentPopularityConfig = MoonChasingBusinessModel.Instance.GetCurrentPopularityConfig();
		int popularityValue = MoonChasingModel.Instance.GetPopularityValue();
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText("<color=#ffd52b>" + popularityValue + "</color>/" + currentPopularityConfig.PopularityValue, true);
		}
		GetSprite(2).SetFillAmount((currentPopularityConfig.PopularityValue > 0) ? ((float)popularityValue / (float)currentPopularityConfig.PopularityValue) : 0f);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), currentPopularityConfig.PopularityRating);
	}
}
