using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Item;

public class TuningStandGridStartItem : TuningStandGridBase
{
	private LongPressButtonItem? LongPress;

	protected LevelSequencePlayer? SequencePlayer;

	public TuningStandGridStartItem(TuningGridData data)
		: base(data)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIExtendToggle)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		GetItem(2).SetUIActive(false);
		GetItem(3).SetUIActive(false);
		InitLongPress();
		InitGrid();
	}

	protected override void OnResetGrid()
	{
		StopAllAnim();
	}

	protected override void InitGrid()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		CurSelected = false;
		bool flag = (int)GridType.GetValueOrDefault() == 1;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
	}

	public override void OnRefreshGrid()
	{
		if (TuningStandModel.Instance.GetIsPressing())
		{
			int? curIndex = TuningStandModel.Instance.GetCurIndex();
			if (TuningStandModel.Instance.GetGridList()[curIndex.Value].GetCurGridState().State == Data.StaticState.State && !CurSelected)
			{
				CurSelected = true;
				StopAllAnim();
				SequencePlayer.PlayOrReplaySequenceByName("Drag");
			}
		}
		else if (!CurSelected && Data.StaticState.Next.HasValue)
		{
			CurSelected = true;
			StopAllAnim();
			SequencePlayer.PlayOrReplaySequenceByName("Drag");
		}
		else if (CurSelected && !Data.StaticState.Next.HasValue)
		{
			CurSelected = false;
			StopAllAnim();
			SequencePlayer.PlayOrReplaySequenceByName("Unfold");
		}
	}

	protected override void OnToggleHover()
	{
		if (TuningStandModel.Instance.OnHover(Data) == EGridCheckReturnState.Error)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			TuningStandModel.Instance.TryStartBubbleFlow((ETuningStandBubbleTriggerType)2);
		}
	}

	protected override void OnToggleUnHover()
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	protected override void OnTogglePress()
	{
		TuningStandModel.Instance.OnPress(Data);
		OnRefreshGrid();
	}

	protected override void OnToggleRelease()
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		TuningStandModel.Instance.OnRelease(Data);
	}

	protected override void OnToggleCancel()
	{
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		TuningStandModel.Instance.OnRelease(Data);
	}

	protected void InitLongPress()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		LongPress = new LongPressButtonItem(null, LongPressButtonItem.ELongPressConfigId.LongPressOne);
		LongPress.Initialize(OneOf<UUIButtonComponent, UUIExtendToggle>.op_Implicit(GetExtendToggle(5)), null, OnTogglePress, OnToggleRelease, OnToggleCancel);
		GetExtendToggle(5).OnHover.Add((Action)OnToggleHover);
		GetExtendToggle(5).OnUnHover.Add((Action)OnToggleUnHover);
	}

	private void StopAllAnim()
	{
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsPlayingSequence("Drag"))
		{
			SequencePlayer.StopSequenceByKey("Drag");
		}
		LevelSequencePlayer? sequencePlayer2 = SequencePlayer;
		if (sequencePlayer2 != null && sequencePlayer2.IsPlayingSequence("Unfold"))
		{
			SequencePlayer.StopSequenceByKey("Unfold");
		}
		LevelSequencePlayer? sequencePlayer3 = SequencePlayer;
		if (sequencePlayer3 != null && sequencePlayer3.IsPlayingSequence("UnLoop"))
		{
			SequencePlayer.StopSequenceByKey("UnLoop");
		}
		LevelSequencePlayer? sequencePlayer4 = SequencePlayer;
		if (sequencePlayer4 != null && sequencePlayer4.IsPlayingSequence("Loop"))
		{
			SequencePlayer.StopSequenceByKey("Loop");
		}
	}

	public override void PlayInAnim(float dist)
	{
		SequencePlayer?.PlayOrReplaySequenceByName("In", blockClick: true, dist / 10f + 1f);
	}

	public override void StartRevolving()
	{
		StopAllAnim();
		SequencePlayer?.PlayLevelSequenceByName("Up");
	}
}
