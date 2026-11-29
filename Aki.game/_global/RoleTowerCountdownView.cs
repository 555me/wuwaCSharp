using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleTowerCountdownView(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private static class EChildType
	{
		public const int TxtTime = 0;

		public const int PnlAddTimeItem = 1;

		public const int TxtTimeDelta = 2;

		public const int PauseItem = 3;

		public const int AddTimeEffectItem = 4;
	}

	private readonly Queue<long> DeltaQueue = new Queue<long>();

	private bool IsShowingDelta;

	private UiSequencePlayer? AddTimeSeqPlayer;

	private const string SubTimeSeqName = "Start2";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.RoleTowerBattleTimeUpdate, (Action)OnTimeUpdate);
		EventSystem.Instance.Add(EEventName.RoleTowerBattleTimeDeltaUpdate, (Action)OnTimeDeltaUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RoleTowerBattleTimeUpdate, (Action)OnTimeUpdate);
		EventSystem.Instance.Remove(EEventName.RoleTowerBattleTimeDeltaUpdate, (Action)OnTimeDeltaUpdate);
	}

	protected override void OnStart()
	{
		UUIItem item = GetItem(1);
		if (item != null)
		{
			AddTimeSeqPlayer = new UiSequencePlayer(item);
			AddTimeSeqPlayer.BindOnEndSequenceEvent(OnAddTimeSeqEnd);
		}
	}

	protected override void OnBeforeShow()
	{
		RefreshTime();
		RefreshPauseState();
		DeltaQueue.Clear();
		IsShowingDelta = false;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected override void OnTick(float delta)
	{
		RoleTowerModel.Instance.TickDungeonTimer();
		RefreshTime();
		RefreshPauseState();
	}

	private void RefreshTime()
	{
		long dungeonRemainTime = RoleTowerModel.Instance.GetDungeonRemainTime();
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(RoleTowerTimeUtil.FormatHudZero(dungeonRemainTime), true);
		}
	}

	private void RefreshPauseState()
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(RoleTowerModel.Instance.IsDungeonTimePaused());
		}
	}

	private void OnTimeUpdate()
	{
		RefreshTime();
	}

	private void OnTimeDeltaUpdate()
	{
		long lastTimeDelta = RoleTowerModel.Instance.GetLastTimeDelta();
		if (lastTimeDelta != 0L)
		{
			RefreshTime();
			DeltaQueue.Enqueue(lastTimeDelta);
			if (!IsShowingDelta)
			{
				PlayNextDelta();
			}
		}
	}

	private void PlayNextDelta()
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		if (DeltaQueue.Count == 0)
		{
			IsShowingDelta = false;
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			return;
		}
		IsShowingDelta = true;
		long num = DeltaQueue.Dequeue();
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(num > 0);
		}
		UUIText text = GetText(2);
		if (text != null)
		{
			bool flag = num > 0;
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
			text.SetText(RoleTowerTimeUtil.FormatDeltaHud(num), true);
		}
		AddTimeSeqPlayer?.PlaySequence((num > 0) ? "Start" : "Start2");
	}

	private void OnAddTimeSeqEnd(string sequenceName)
	{
		if (!(sequenceName != "Start") || !(sequenceName != "Start2"))
		{
			PlayNextDelta();
		}
	}

	protected override void OnBeforeDestroy()
	{
		AddTimeSeqPlayer = null;
		DeltaQueue.Clear();
		IsShowingDelta = false;
	}
}
