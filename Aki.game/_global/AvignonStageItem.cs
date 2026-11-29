using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class AvignonStageItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnRoot = 0;

		public const int ItemLock = 1;

		public const int TxtUnlockCondition = 2;

		public const int TxtStageName = 3;

		public const int TxtFinishPercent = 4;

		public const int SpriteFinish = 5;

		public const int TextureIcon = 6;

		public const int SpriteRoma = 7;

		public const int ItemRedDot = 8;
	}

	private int StageId;

	private Nullable AvignonStageConf;

	private AvignonStageInfo? AvignonStageInfo;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClicked));
		BtnBindInfo = list2;
	}

	protected override void OnBeforeShow()
	{
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, RefreshProgressAndRedDot);
		StageId = (int)OpenParam;
		AvignonStageConf = AvignonConfig.Instance.GetStageConfigById(StageId);
		AvignonStageInfo = AvignonModel.Instance.GetAvignonStageInfo(StageId);
		if (AvignonStageConf.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			AvignonStage value = AvignonStageConf.Value;
			instance.SetLocalTextNew(text, value.Title);
			value = AvignonStageConf.Value;
			string path = value.Icon;
			if (PlayerInfoModel.Instance.GetPlayerGender() == EPlayerGender.Female)
			{
				value = AvignonStageConf.Value;
				path = value.FemaleIcon;
			}
			SetTextureByPath(path, GetTexture(6));
			value = AvignonStageConf.Value;
			SetSpriteByPath(value.RomaIcon, GetSprite(7), setSize: false);
			RefreshUI();
		}
	}

	protected override void OnBeforeHide()
	{
		EventSystem.Instance.Remove(EEventName.RefreshCommonActivityRedDot, (Delegate)new _003C_003Ef__AnonymousDelegate2<int>(RefreshProgressAndRedDot));
	}

	private void RefreshUI()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		EStageState stageState = AvignonStageInfo.StageState;
		GetItem(1).SetUIActive(stageState == EStageState.Lock);
		RefreshProgressAndRedDot();
		if (stageState == EStageState.Lock)
		{
			AvignonStage value = AvignonStageConf.Value;
			string textStringId = LevelGeneralCommons.GetConditionGroupHintText(value.OpenConditionId) ?? string.Empty;
			LguiUtil.Instance.SetLocalTextNew(GetText(2), textStringId);
		}
	}

	private void RefreshProgressAndRedDot(int i = 0)
	{
		AvignonStageInfo = AvignonModel.Instance.GetAvignonStageInfo(StageId);
		int taskProgress = AvignonStageInfo.GetTaskProgress();
		GetText(4).SetText($"{taskProgress}<size=-18>%</size>", true);
		EStageState stageState = AvignonStageInfo.StageState;
		((UUIItem)GetSprite(5)).SetUIActive(stageState == EStageState.Finished);
		bool uIActive = AvignonStageInfo.GetRewardState() || AvignonStageInfo.HasNewStageFlag();
		GetItem(8).SetUIActive(uIActive);
	}

	private void OnClicked()
	{
		if (AvignonStageInfo != null)
		{
			if (AvignonStageInfo.IsUnlock)
			{
				UiManager.Instance.OpenView(EUiViewName.AvignonStageTaskView, StageId);
			}
			else
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(AvignonStageInfo.GetLockConditionText());
			}
		}
	}
}
