using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RacingBets.Data;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RacingBetsHistoryItem : GridProxyAbstract<RacingBetsLegMatchData>
{
	private class EItemComponents
	{
		public const int DateText = 0;

		public const int LegNameText = 1;

		public const int DangoTexture = 2;

		public const int DangoName = 3;

		public const int RankText = 4;

		public const int EarnText = 5;

		public const int ReplayButton = 6;
	}

	private RacingBetsLegMatchData? LegMatchData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)> { (6, new Action(OnClickReplayBtn)) };
	}

	public override void Refresh(RacingBetsLegMatchData data, bool isSelected, int gridIndex)
	{
		LegMatchData = data;
		UpdateItem();
	}

	private void UpdateItem()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		if (LegMatchData == null)
		{
			return;
		}
		bool flag = LegMatchData.IsLegMatchFinished();
		int betDangoId = LegMatchData.BetDangoId;
		bool flag2 = betDangoId != 0;
		if (flag2)
		{
			Nullable val = DangoConfig.Instance?.GetDangoById(betDangoId);
			object obj;
			Dango valueOrDefault;
			if (!val.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = val.GetValueOrDefault();
				obj = valueOrDefault.Icon;
			}
			if (obj == null)
			{
				obj = "";
			}
			string path = (string)obj;
			SetTextureByPath(path, GetTexture(2));
			UUITexture? texture = GetTexture(2);
			if (texture != null)
			{
				((UUIItem)texture).SetUIActive(true);
			}
			UUIText? text = GetText(3);
			object obj2;
			if (!val.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = val.GetValueOrDefault();
				obj2 = valueOrDefault.Name;
			}
			if (obj2 == null)
			{
				obj2 = "";
			}
			text.ShowTextNew((string)obj2);
		}
		else
		{
			UUITexture? texture2 = GetTexture(2);
			if (texture2 != null)
			{
				((UUIItem)texture2).SetUIActive(false);
			}
			GetText(3).SetText("-", true);
		}
		GetText(0).SetText(TimeUtil.Instance.DateFormat6String(LegMatchData.MatchStartTime), true);
		GetText(1).ShowTextNew(LegMatchData.Name);
		if (flag & flag2)
		{
			GetText(4).SetText($"{LegMatchData.GetBetDangoRank()}", true);
			GetText(5).SetText($"{LegMatchData.OddsReward}", true);
		}
		else
		{
			GetText(4).SetText("-", true);
			GetText(5).SetText("-", true);
		}
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(flag);
	}

	private void OnClickReplayBtn()
	{
		if (LegMatchData == null)
		{
			Log.Instance.Error((ELogModule)239, (ELogAuthor)79, "投注历史界面 item LegMatchData undefined", default(ReadOnlySpan<(string, object)>));
			return;
		}
		RacingBetsSeasonData racingBetsSeasonData = RacingBetsModel.Instance.GetRacingBetsSeasonData();
		if (racingBetsSeasonData != null)
		{
			RacingBetsController.Instance.RacingBetMatchActionRequest(racingBetsSeasonData.Id, LegMatchData.Id);
		}
	}
}
