using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerHardLevelChoseItem : GridProxyAbstract<BabelActivityLevelInfo>
{
	private class EComponentDefine
	{
		public const int Button = 0;

		public const int BgTexture = 1;

		public const int IndexText = 2;

		public const int NameText = 3;

		public const int TimeText = 4;

		public const int DoneItem = 5;

		public const int NoneItem = 6;

		public const int StarText = 7;

		public const int RoleLayout = 8;

		public const int BuffItem1 = 9;

		public const int BuffItem2 = 10;

		public const int ResetBtn = 11;

		public const int GoItem = 12;

		public const int LockItem = 13;

		public const int OptionText = 14;

		public const int BuffTexture1 = 15;

		public const int BuffTexture2 = 16;

		public const int RedDotItem = 17;

		public const int TimeItem = 18;

		public const int FinishedItem = 19;
	}

	private bool IsUnlock;

	private bool RedDotHaveBind;

	private int LevelId;

	private GenericLayout<BabelTowerHardLevelRoleItem, int>? RoleLayout;

	public Action<int>? OnClickButtonCallBack;

	private LevelSequencePlayer? LevelPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 20;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickButton));
		num++;
		span2[num] = (11, new Action(OnClickResetButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		RoleLayout = new GenericLayout<BabelTowerHardLevelRoleItem, int>((UUILayoutBase)(object)GetHorizontalLayout(8), InitRoleItem);
		LevelPlayer = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(BabelActivityLevelInfo data, bool isSelected, int gridIndex)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0178: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		GetText(2).SetText((gridIndex + 1).ToString() ?? "", true);
		LevelId = data.LevelsId;
		bool isFinished = data.IsFinished;
		GetItem(9).SetUIActive(false);
		GetItem(10).SetUIActive(false);
		int num = 1;
		for (int i = 0; i < data.MaxPassBuffSelection.Count; i++)
		{
			int id = data.MaxPassBuffSelection[i];
			BabelTowerBuff babelTowerBuff = BabelTowerConfig.Instance.GetBabelTowerBuff(id);
			if (num == 1)
			{
				GetItem(9).SetUIActive(true);
				SetTextureByPath(babelTowerBuff.Texture, GetTexture(15));
			}
			if (num == 2)
			{
				GetItem(10).SetUIActive(true);
				SetTextureByPath(babelTowerBuff.Texture, GetTexture(16));
			}
			num++;
		}
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(data.LevelsId);
		LguiUtil.Instance.SetLocalTextNew(GetText(3), babelTowerLevelConfig.NameText);
		SetTextureByPath(babelTowerLevelConfig.Texture, GetTexture(1));
		GetItem(5).SetUIActive(isFinished);
		GetItem(19).SetUIActive(isFinished);
		GetItem(6).SetUIActive(!isFinished);
		((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(isFinished);
		if (isFinished)
		{
			GetText(7).SetText(data.PassStar.ToString() ?? "", true);
			RoleLayout?.RefreshByData(new List<int>((IEnumerable<int>)data.MaxPassRoleSelection));
			GetText(4).SetText(TimeUtil.Instance.GetTimeDataFormatWithHour(data.MaxPassUseTime), true);
		}
		else
		{
			GetText(4).SetText("", true);
		}
		long num2 = MathUtils.Instance.LongToNumber(data.UnlockTime);
		IsUnlock = (double)num2 <= TimeUtil.Instance.GetServerTimeStamp();
		GetItem(12).SetUIActive(IsUnlock);
		GetItem(13).SetUIActive(!IsUnlock);
		if (!IsUnlock)
		{
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat(((double)num2 - TimeUtil.Instance.GetServerTimeStamp()) * TimeUtil.Instance.Millisecond);
			GetText(14).SetText(remainTimeDataFormat.CountDownText ?? "", true);
		}
		if (!RedDotHaveBind)
		{
			RedDotHaveBind = true;
		}
		else
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.BabelTowerNewLevel, GetItem(17), LevelId);
		}
		RedDotController.Instance.BindRedDot(ERedDotName.BabelTowerNewLevel, GetItem(17), null, LevelId);
		if (BabelTowerModel.Instance.LevelChoseHandle == LevelId)
		{
			PlayLoopSequence();
		}
		else
		{
			StopLoopSequence();
		}
	}

	protected override void OnBeforeDestroy()
	{
		RedDotController.Instance.UnBindGivenUi(ERedDotName.BabelTowerNewLevel, GetItem(17), LevelId);
	}

	private void OnClickButton()
	{
		if (IsUnlock)
		{
			OnClickButtonCallBack?.Invoke(LevelId);
		}
		LevelPlayer.StopCurrentSequence();
	}

	private void OnClickResetButton()
	{
		UiManager.Instance.OpenView(EUiViewName.BabelTowerResetView, LevelId);
	}

	private BabelTowerHardLevelRoleItem InitRoleItem()
	{
		return new BabelTowerHardLevelRoleItem();
	}

	public void DisableButton()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(11)).RootUIComp.Get().SetUIActive(false);
		GetItem(12).SetUIActive(false);
	}

	public void PlayLoopSequence()
	{
		if (LevelPlayer.IsPlayingSequence("Loop_item"))
		{
			LevelPlayer.ReplaySequenceByKey("Loop_item");
		}
		else
		{
			LevelPlayer.PlayLevelSequenceByName("Loop_item");
		}
	}

	public void StopLoopSequence()
	{
		LevelPlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
	}

	public bool IsPlayingSequence()
	{
		return LevelPlayer.IsPlayingSequence("Loop_item");
	}
}
