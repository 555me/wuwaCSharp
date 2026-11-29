using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.ItemReward;

public class RewardExploreRecord : UiPanelBase
{
	private class EChildType
	{
		public const int TitleText = 0;

		public const int RecordText = 1;

		public const int NewRecordItem = 2;
	}

	private const float ROLLING_DURATION = 2f;

	private ULTweener? ScoreTweener;

	private LevelSequencePlayer? SeqPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		DisposeTweener();
		DisposeSeqPlayer();
	}

	public void Refresh(IRewardExploreRecord record)
	{
		string titleTextId = record.TitleTextId;
		bool flag = !StringUtils.IsEmpty(titleTextId);
		if (flag)
		{
			SetTitleText(titleTextId);
		}
		SetTitleTextVisible(flag);
		SetNewRecordItemVisible(record.IsNewRecord);
		if (record.RecordRollingTo.HasValue)
		{
			SetRollingScore(record.RecordRollingTo.Value);
		}
		else
		{
			SetRecordText(record.Record);
		}
	}

	private void SetTitleText(string titleTextId)
	{
		UUIText text = GetText(0);
		if (!StringUtils.IsEmpty(titleTextId))
		{
			LguiUtil.Instance.SetLocalTextNew(text, titleTextId);
		}
	}

	private void SetTitleTextVisible(bool bVisible)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(bVisible);
		}
	}

	private void SetRecordText(string record)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(record, true);
		}
	}

	private void SetNewRecordItemVisible(bool bVisible)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(bVisible);
		}
		if (bVisible)
		{
			if (SeqPlayer == null)
			{
				SeqPlayer = new LevelSequencePlayer(RootItem);
			}
			SeqPlayer.PlayLevelSequenceByName("Start");
		}
	}

	private void SetRollingScore(int recordTo)
	{
		ScoreTweener = ULTweenBPLibrary.IntTo((UObject)(object)RootActor, DelegateUtils.ToManualReleaseDelegate<FLTweenIntSetterDynamic>((Delegate)new Action<int>(ShowRecordInTween)), 0, recordTo, 2f, 0f, (LTweenEase)2);
		ULTweener? scoreTweener = ScoreTweener;
		if (scoreTweener != null)
		{
			scoreTweener.OnCompleteCallBack.Bind((Action)DisposeTweener);
		}
	}

	private void ShowRecordInTween(int value)
	{
		SetRecordText(value.ToString());
	}

	private void DisposeTweener()
	{
		DelegateUtils.ReleaseManualReleaseDelegate((Delegate)new Action<int>(ShowRecordInTween));
		ULTweener? scoreTweener = ScoreTweener;
		if (scoreTweener != null)
		{
			scoreTweener.Kill(false);
		}
		ScoreTweener = null;
	}

	private void DisposeSeqPlayer()
	{
		SeqPlayer?.StopCurrentSequence();
		SeqPlayer = null;
	}
}
