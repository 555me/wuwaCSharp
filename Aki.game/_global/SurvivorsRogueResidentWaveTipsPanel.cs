using System;
using System.Collections.Generic;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using UnrealEngine;

public class SurvivorsRogueResidentWaveTipsPanel : SurvivorsRogueTipsPanelBase
{
	private static class EComponentDefine
	{
		public const int WaveTitle = 0;

		public const int WaveNum = 1;
	}

	private UUIText WaveTitleText;

	private UUIText WaveNumText;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		base.OnStart();
		WaveTitleText = GetText(0);
		WaveNumText = GetText(1);
	}

	protected override void OnAddEventListener()
	{
		SurvivorsRogueModel.Instance.BattleData.BehaviorDelegate.AddTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)1), EventRefreshWave);
		SurvivorsRogueModel.Instance.BattleData.BehaviorDelegate.AddTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)3), EventRefreshWave);
	}

	protected override void OnRemoveEventListener()
	{
		SurvivorsRogueModel.Instance.BattleData.BehaviorDelegate.RemoveTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)1), EventRefreshWave);
		SurvivorsRogueModel.Instance.BattleData.BehaviorDelegate.RemoveTreeVarUpdateDelegate(ESurvivorsRougeSystemVarTypeExtensions.ToEnumString((ESurvivorsRougeSystemVarType)3), EventRefreshWave);
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		RefreshWave();
	}

	private void EventRefreshWave(VarDefinePb lastVarDefine, VarDefinePb newVarDefine)
	{
		RefreshWave();
	}

	private void RefreshWave()
	{
		bool isEndlessWave = SurvivorsRogueModel.Instance.IsEndlessWave;
		LguiUtil.Instance.SetLocalTextNew(WaveTitleText, isEndlessWave ? "SurvivorsCombat_EndlessMode" : "SurvivorsCombat_WavePeriod");
		if (isEndlessWave)
		{
			((UUIItem)WaveNumText).SetUIActive(false);
			return;
		}
		((UUIItem)WaveNumText).SetUIActive(true);
		WaveNumText.SetText(SurvivorsRogueModel.Instance.BattleData.GetBatch() + "/" + SurvivorsRogueModel.Instance.MaxWaveNum, true);
	}
}
