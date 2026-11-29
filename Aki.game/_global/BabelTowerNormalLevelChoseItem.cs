using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class BabelTowerNormalLevelChoseItem : GridProxyAbstract<BabelActivityLevelInfo>
{
	private class EComponentDefine
	{
		public const int Button = 0;

		public const int IndexText = 1;

		public const int NameText = 2;

		public const int DoneItem = 3;

		public const int BgTexture = 4;

		public const int OptionText = 5;

		public const int RedDotItem = 6;

		public const int GoItem = 7;

		public const int LockItem = 8;

		public const int LockText = 9;

		public const int NameDesText = 10;
	}

	private bool IsUnlock;

	private bool RedDotHaveBind;

	private int LevelId;

	public Action<int>? OnClickButtonCallBack;

	private LevelSequencePlayer? LevelPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelPlayer = new LevelSequencePlayer(RootItem);
	}

	public override void Refresh(BabelActivityLevelInfo data, bool isSelected, int gridIndex)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		GetText(1).SetText((gridIndex + 1).ToString() ?? "", true);
		LevelId = data.LevelsId;
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(data.LevelsId);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), babelTowerLevelConfig.NameText);
		if (!StringUtils.IsEmpty(babelTowerLevelConfig.DesText))
		{
			((UUIItem)GetText(10)).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(GetText(10), babelTowerLevelConfig.DesText);
		}
		else
		{
			((UUIItem)GetText(10)).SetUIActive(false);
		}
		SetTextureByPath(babelTowerLevelConfig.Texture, GetTexture(4));
		GetItem(3).SetUIActive(data.IsFinished && data.PassStar >= babelTowerLevelConfig.PassStar);
		long num = MathUtils.Instance.LongToNumber(data.UnlockTime);
		IsUnlock = (double)num <= TimeUtil.Instance.GetServerTimeStamp();
		GetItem(7).SetUIActive(IsUnlock);
		GetItem(8).SetUIActive(!IsUnlock);
		if (IsUnlock)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "BabelTowerLevelGoto");
		}
		else
		{
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat(((double)num - TimeUtil.Instance.GetServerTimeStamp()) * TimeUtil.Instance.Millisecond);
			GetText(9).SetText(remainTimeDataFormat.CountDownText ?? "", true);
		}
		if (!RedDotHaveBind)
		{
			RedDotHaveBind = true;
		}
		else
		{
			RedDotController.Instance.UnBindGivenUi(ERedDotName.BabelTowerNewLevel, GetItem(6), LevelId);
		}
		RedDotController.Instance.BindRedDot(ERedDotName.BabelTowerNewLevel, GetItem(6), null, LevelId);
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
		RedDotController.Instance.UnBindGivenUi(ERedDotName.BabelTowerNewLevel, GetItem(6), LevelId);
	}

	private void OnClickButton()
	{
		if (IsUnlock)
		{
			OnClickButtonCallBack?.Invoke(LevelId);
		}
		LevelPlayer.StopCurrentSequence();
	}

	public void PlayLoopSequence()
	{
		if (LevelPlayer.IsPlayingSequence("Loop_Diffculty"))
		{
			LevelPlayer.ReplaySequenceByKey("Loop_Diffculty");
		}
		else
		{
			LevelPlayer.PlayLevelSequenceByName("Loop_Diffculty");
		}
	}

	public void StopLoopSequence()
	{
		LevelPlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
	}

	public bool IsPlayingSequence()
	{
		return LevelPlayer.IsPlayingSequence("Loop_Diffculty");
	}
}
