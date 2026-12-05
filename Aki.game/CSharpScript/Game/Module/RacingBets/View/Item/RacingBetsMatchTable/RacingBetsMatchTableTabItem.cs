using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RacingBets.View.Item.RacingBetsMatchTable;

public class RacingBetsMatchTableTabItem : GridProxyAbstract<ERacingBetsMatchTableType>
{
	private class EComponent
	{
		public const int ToggleRoot = 0;

		public const int TextName = 1;

		public const int TextDate = 2;

		public const int ItemRacing = 3;
	}

	private ERacingBetsMatchTableType MatchTableType = ERacingBetsMatchTableType.GroupMatch;

	public Action<ERacingBetsMatchTableType>? OnToggleCallBack;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickToggle)) };
	}

	public override void Refresh(ERacingBetsMatchTableType data, bool isSelected, int gridIndex)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		MatchTableType = data;
		Nullable matchTableConfigById = RacingBetsConfig.Instance.GetMatchTableConfigById((int)data);
		LguiUtil instance = LguiUtil.Instance;
		UUIText? text = GetText(1);
		RacingBetsMatch value = matchTableConfigById.Value;
		instance.SetLocalTextNew(text, value.Name);
		value = matchTableConfigById.Value;
		int[] groupMatchListArray = value.GetGroupMatchListArray();
		long num = 0L;
		long num2 = 0L;
		int[] array = groupMatchListArray;
		foreach (int matchId in array)
		{
			var (num3, num4) = RacingBetsModel.Instance.GetRacingBetsGroupMatchData(matchId).GetTimeRange();
			if (num == 0L || num3 < num)
			{
				num = num3;
			}
			if (num2 == 0L || num4 > num2)
			{
				num2 = num4;
			}
		}
		string text2 = TimeUtil.Instance.DateFormat6String(num);
		string text3 = TimeUtil.Instance.DateFormat6String(num2);
		if (text2 == text3)
		{
			UUIText? text4 = GetText(2);
			if (text4 != null)
			{
				text4.SetText(text2, true);
			}
		}
		else
		{
			UUIText? text5 = GetText(2);
			if (text5 != null)
			{
				text5.SetText(text2 + "-" + text3, true);
			}
		}
		RacingBetsLegMatchData curLegMatchData = RacingBetsModel.Instance.GetRacingBetsSeasonData().GetCurLegMatchData();
		if (curLegMatchData == null)
		{
			return;
		}
		List<int> list = new List<int>();
		array = groupMatchListArray;
		foreach (int matchId2 in array)
		{
			foreach (RacingBetsLegMatchData legMatch in RacingBetsModel.Instance.GetRacingBetsGroupMatchData(matchId2).GetLegMatchList())
			{
				list.Add(legMatch.Id);
			}
		}
		bool uIActive = list.Contains(curLegMatchData.Id);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}

	public override object GetKey(ERacingBetsMatchTableType data, int displayIndex)
	{
		return data;
	}

	private void OnClickToggle(EToggleState state)
	{
		OnToggleCallBack?.Invoke(MatchTableType);
	}
}
