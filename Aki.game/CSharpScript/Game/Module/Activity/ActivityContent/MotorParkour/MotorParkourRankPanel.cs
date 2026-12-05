using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourRankPanel : UiPanelBase
{
	private class EComponents
	{
		public const int TextTitle = 0;

		public const int LayoutRank = 1;

		public const int ItemRank = 2;
	}

	private GenericLayout<MotorParkourGameRankItem, MotorParkourRankData> RankLayout;

	private int DuringTime;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		RankLayout = new GenericLayout<MotorParkourGameRankItem, MotorParkourRankData>((UUILayoutBase)(object)GetVerticalLayout(1), CreateRankItem);
		DuringTime = ConfigCommonParamById.GetIntConfig("MotorRacingRoundTime") ?? 3000;
	}

	public void RefreshRankList(List<MotorParkourRankData> rankDataList)
	{
		RankLayout.RefreshByData(rankDataList, () =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected Obj, but got Unknown
			SetActive(visibility: true);
			TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
			{
				SetActive(visibility: false);
			}), (float)DuringTime, (Stat)null, (string)null, true, 1f);
		}, playGridAnim: true);
	}

	private MotorParkourGameRankItem CreateRankItem()
	{
		return new MotorParkourGameRankItem();
	}
}
