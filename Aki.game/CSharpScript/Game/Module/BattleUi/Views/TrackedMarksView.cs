using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks;
using CSharpScript.Game.Module.Map.Misc;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class TrackedMarksView : BattleChildView
{
	[StaticVariableRuleIgnore]
	private static readonly Stat TickStatsObject = Stat.Create("(BattleView)UpdateTrackDistance", "", "");

	private readonly Dictionary<int, Dictionary<int, TrackedMark>> TrackedMarks = new Dictionary<int, Dictionary<int, TrackedMark>>();

	private bool TrackedMarksDirty;

	public override void Initialize(object? param = null)
	{
		base.Initialize(param);
		BindEvents();
		foreach (Dictionary<int, ITrackData> value in BattleUiModel.Instance.TrackDatas.Values)
		{
			foreach (ITrackData value2 in value.Values)
			{
				TrackMark(value2);
			}
		}
	}

	public override void Reset()
	{
		base.Reset();
		UnbindEvents();
		foreach (Dictionary<int, TrackedMark> value in TrackedMarks.Values)
		{
			foreach (TrackedMark value2 in value.Values)
			{
				value2.Destroy();
			}
		}
		TrackedMarks.Clear();
	}

	public void OnShowBattleChildViewPanel()
	{
		foreach (Dictionary<int, TrackedMark> value in TrackedMarks.Values)
		{
			foreach (TrackedMark value2 in value.Values)
			{
				value2.OnUiShow();
			}
		}
	}

	public void Update(float delta)
	{
		TrackModel.Instance.ClearGroupMinDistance();
		foreach (Dictionary<int, TrackedMark> value in TrackedMarks.Values)
		{
			foreach (TrackedMark value2 in value.Values)
			{
				value2.UpdateTrackDistance();
			}
		}
		foreach (var (inSourceId, dictionary2) in TrackedMarks)
		{
			foreach (TrackedMark value3 in dictionary2.Values)
			{
				if (TrackedMarksDirty)
				{
					if (IsTrackTargetRepeat(value3, (ETrackSource)inSourceId))
					{
						value3.ShouldShowTrackMark = false;
					}
					else
					{
						value3.ShouldShowTrackMark = true;
					}
				}
				value3.Update(delta);
			}
		}
		TrackedMarksDirty = false;
	}

	public bool IsTrackTargetRepeat(TrackedMark item, ETrackSource inSourceId)
	{
		foreach (var (num2, dictionary2) in TrackedMarks)
		{
			foreach (TrackedMark value in dictionary2.Values)
			{
				if (item.TrackTarget == value.TrackTarget && (int)inSourceId < num2)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void OnHideBattleChildViewPanel()
	{
		foreach (Dictionary<int, TrackedMark> value in TrackedMarks.Values)
		{
			foreach (TrackedMark value2 in value.Values)
			{
				value2.OnUiHide();
			}
		}
	}

	private void TrackMark(ITrackData trackData)
	{
		if (!MarkItemUtil.CanShowTrackMark(trackData))
		{
			MapLogger.Debug((ELogAuthor)87, "标记系统-追踪->TackedMarksView.TrackMark,追踪标记不满足显示条件", ("trackData", (object)trackData));
		}
		else
		{
			if (trackData.TrackTarget is TTrackTarget_AActor tTrackTarget_AActor && !((UnrealObject)tTrackTarget_AActor.Value).IsValid())
			{
				return;
			}
			if (!TrackedMarks.TryGetValue((int)trackData.TrackSource, out Dictionary<int, TrackedMark> value))
			{
				value = new Dictionary<int, TrackedMark>();
				TrackedMarks[(int)trackData.TrackSource] = value;
			}
			if (!value.ContainsKey(trackData.Id))
			{
				TrackedMark trackedMark = null;
				trackedMark = ((!TowerDefenseController.Instance.CheckIsTowerEntity(trackData)) ? new TrackedMark(trackData) : new TrackedMarkForTower(trackData));
				value[trackData.Id] = trackedMark;
				trackedMark.Initialize(RootItem);
				if (!BattleUiModel.Instance.TrackDatas.TryGetValue((int)trackData.TrackSource, out Dictionary<int, ITrackData> value2))
				{
					value2 = new Dictionary<int, ITrackData>();
					BattleUiModel.Instance.TrackDatas[(int)trackData.TrackSource] = value2;
				}
				value2[trackData.Id] = trackData;
			}
			TrackedMarksDirty = true;
		}
	}

	private void UnTrackMark(ITrackData trackData)
	{
		if (!TrackedMarks.TryGetValue((int)trackData.TrackSource, out Dictionary<int, TrackedMark> value))
		{
			return;
		}
		if (value.TryGetValue(trackData.Id, out var value2))
		{
			value2.Destroy();
			value.Remove(trackData.Id);
			if (BattleUiModel.Instance.TrackDatas.TryGetValue((int)trackData.TrackSource, out Dictionary<int, ITrackData> value3))
			{
				value3.Remove(trackData.Id);
			}
		}
		TrackedMarksDirty = true;
	}

	private void UpdateTrackTarget(ETrackSource trackSource, int id, TTrackTarget trackTarget)
	{
		if (TrackedMarks.TryGetValue((int)trackSource, out Dictionary<int, TrackedMark> value) && value.TryGetValue(id, out var value2))
		{
			value2.UpdateTrackTarget(in trackTarget);
		}
	}

	private void SetTrackMarkOccupied(ETrackSource trackSource, int id, bool bOccupied)
	{
		if (TrackedMarks.TryGetValue((int)trackSource, out Dictionary<int, TrackedMark> value) && value.TryGetValue(id, out var value2))
		{
			value2.SetVisibleByOccupied(bOccupied);
		}
	}

	private void SetInteractSpotOccupied(ETrackSource trackSource, int id, bool bOccupied)
	{
		if (TrackedMarks.TryGetValue((int)trackSource, out Dictionary<int, TrackedMark> value) && value.TryGetValue(id, out var value2))
		{
			value2.SetVisibleByInteractionSpotOccupied(bOccupied);
		}
	}

	private void OnWorldMapSubMapChanged(int floor)
	{
		foreach (Dictionary<int, TrackedMark> value in TrackedMarks.Values)
		{
			foreach (TrackedMark value2 in value.Values)
			{
				value2.UpdateDownStateSprite();
			}
		}
	}

	private void OnMarkItemShowStateChange(int markId)
	{
		foreach (Dictionary<int, TrackedMark> value2 in TrackedMarks.Values)
		{
			if (value2.TryGetValue(markId, out var value))
			{
				value.UpdateUpStateSprite();
			}
		}
	}

	private void OnMarkItemUpdateMarkHideInfo()
	{
		foreach (Dictionary<int, TrackedMark> value in TrackedMarks.Values)
		{
			foreach (TrackedMark value2 in value.Values)
			{
				value2.UpdateUpStateSprite();
			}
		}
	}

	private void OnLevelPlayStateChange()
	{
		foreach (Dictionary<int, TrackedMark> value in TrackedMarks.Values)
		{
			foreach (TrackedMark value2 in value.Values)
			{
				value2.UpdateUpStateSprite();
			}
		}
	}

	private void OnLevelPlayStateChange(int levelId, ELevelPlayState state)
	{
		foreach (Dictionary<int, TrackedMark> value in TrackedMarks.Values)
		{
			foreach (TrackedMark value2 in value.Values)
			{
				value2.UpdateUpStateSprite();
			}
		}
	}

	private void BindEvents()
	{
		EventSystem.Instance.Add<ITrackData>(EEventName.TrackMark, TrackMark);
		EventSystem.Instance.Add<ITrackData>(EEventName.UnTrackMark, UnTrackMark);
		EventSystem.Instance.Add<ETrackSource, int, TTrackTarget>(EEventName.UpdateTrackTarget, UpdateTrackTarget);
		EventSystem.Instance.Add<ETrackSource, int, bool>(EEventName.SetTrackMarkOccupied, SetTrackMarkOccupied);
		EventSystem.Instance.Add<ETrackSource, int, bool>(EEventName.SetInteractSpotOccupied, SetInteractSpotOccupied);
		EventSystem.Instance.Add<int>(EEventName.WorldMapSubMapChanged, OnWorldMapSubMapChanged);
		EventSystem.Instance.Add<int>(EEventName.OnMarkItemShowStateChange, OnMarkItemShowStateChange);
		EventSystem.Instance.Add(EEventName.OnMarkItemUpdateMarkHideInfo, (Action)OnMarkItemUpdateMarkHideInfo);
		EventSystem.Instance.Add(EEventName.LevelPlayStateDetailUpdate, (Action)OnLevelPlayStateChange);
		EventSystem.Instance.Add<int, ELevelPlayState>(EEventName.OnLevelPlayStateChange, OnLevelPlayStateChange);
		EventSystem.Instance.Add(EEventName.LevelPlayRewardDetailUpdate, (Action)OnLevelPlayStateChange);
	}

	private void UnbindEvents()
	{
		EventSystem.Instance.Remove(EEventName.TrackMark, (Delegate)new Action<ITrackData>(TrackMark));
		EventSystem.Instance.Remove(EEventName.UnTrackMark, (Delegate)new Action<ITrackData>(UnTrackMark));
		EventSystem.Instance.Remove(EEventName.UpdateTrackTarget, (Delegate)new Action<ETrackSource, int, TTrackTarget>(UpdateTrackTarget));
		EventSystem.Instance.Remove(EEventName.SetTrackMarkOccupied, (Delegate)new Action<ETrackSource, int, bool>(SetTrackMarkOccupied));
		EventSystem.Instance.Remove(EEventName.SetInteractSpotOccupied, (Delegate)new Action<ETrackSource, int, bool>(SetInteractSpotOccupied));
		EventSystem.Instance.Remove(EEventName.WorldMapSubMapChanged, (Delegate)new Action<int>(OnWorldMapSubMapChanged));
		EventSystem.Instance.Remove(EEventName.OnMarkItemShowStateChange, (Delegate)new Action<int>(OnMarkItemShowStateChange));
		EventSystem.Instance.Remove(EEventName.OnMarkItemUpdateMarkHideInfo, (Action)OnMarkItemUpdateMarkHideInfo);
		EventSystem.Instance.Remove(EEventName.LevelPlayStateDetailUpdate, (Action)OnLevelPlayStateChange);
		EventSystem.Instance.Remove<int, ELevelPlayState>(EEventName.OnLevelPlayStateChange, OnLevelPlayStateChange);
		EventSystem.Instance.Remove(EEventName.LevelPlayRewardDetailUpdate, (Action)OnLevelPlayStateChange);
	}

	protected override bool DestroyOverride()
	{
		return true;
	}
}
