using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerBossHandBookButtonItem : UiPanelBase
{
	private int JumpWaveConfigId;

	private int JumpTeamRound;

	private bool JumpEndless;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBossHandBookBtnClick));
		BtnBindInfo = list2;
	}

	public void RefreshRedDot()
	{
		bool uIActive = WheelTowerModel.Instance.ActivityData.HasBossHandBookRedDot();
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(uIActive);
		}
	}

	public void SetJumpInfo(int waveId, int teamRound, bool isEndless)
	{
		JumpWaveConfigId = waveId;
		JumpTeamRound = teamRound;
		JumpEndless = isEndless;
	}

	private void OnBossHandBookBtnClick()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable waveConfigById = WheelTowerConfig.Instance.GetWaveConfigById(JumpWaveConfigId);
		if (waveConfigById.HasValue)
		{
			WheelTowerBossHandBookViewData wheelTowerBossHandBookViewData = new WheelTowerBossHandBookViewData
			{
				IsEndless = JumpEndless
			};
			NewTowerWave value = waveConfigById.Value;
			wheelTowerBossHandBookViewData.BossId = value.MonsterId;
			value = waveConfigById.Value;
			wheelTowerBossHandBookViewData.BossRound = value.Round;
			wheelTowerBossHandBookViewData.TeamRound = (JumpEndless ? JumpTeamRound : 0);
			WheelTowerBossHandBookViewData param = wheelTowerBossHandBookViewData;
			UiManager.Instance.OpenView(EUiViewName.WheelTowerBossHandBookView, param);
			WheelTowerModel.Instance.ActivityData.RecordOpenBossHandBook();
			RefreshRedDot();
		}
	}
}
