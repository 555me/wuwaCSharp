using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public abstract class GridAppearAnimationBase
{
	protected readonly IGridPreserver? GridPreserver;

	private UUIInturnAnimController? AnimController;

	protected int DisplayGridNum;

	private int TickId = -1;

	protected bool IsInGridAppearAnimation;

	protected bool HasShowFirstGrid;

	private readonly Dictionary<UUIItem, LevelSequencePlayer> ItemLevelSequenceMap = new Dictionary<UUIItem, LevelSequencePlayer>();

	public GridAppearAnimationBase(IGridPreserver? gridPreserver)
	{
		if (gridPreserver == null)
		{
			Log.Instance.Error((ELogModule)89, (ELogAuthor)25, "设置错误，gridPreserver为空!", default(ReadOnlySpan<(string, object)>));
		}
		GridPreserver = gridPreserver;
	}

	public bool IsGridControlValid()
	{
		return !IsInGridAppearAnimation;
	}

	public void PlayGridAnim(int showLength, bool isScrollViewItem = false)
	{
		if (AnimController != null)
		{
			GridPreserver.NotifyAnimationStart();
			AnimController.Play("", showLength, isScrollViewItem);
		}
		else if (GridPreserver.GetGridAnimationInterval() <= 0f && GridPreserver.GetGridAnimationStartTime() <= 0f)
		{
			GridPreserver.NotifyAnimationEnd();
		}
		else
		{
			Interrupt();
			Start();
		}
	}

	public void Clear()
	{
		if (AnimController != null)
		{
			((FScriptDelegate)AnimController.OnFinish).Unbind();
			GridPreserver.NotifyAnimationEnd();
		}
		else if (!(GridPreserver.GetGridAnimationInterval() <= 0f) || !(GridPreserver.GetGridAnimationStartTime() <= 0f))
		{
			Interrupt();
		}
	}

	public void RegisterAnimController()
	{
		AnimController = GridPreserver.GetUiAnimController();
		if (AnimController != null)
		{
			((UActorComponent)AnimController).SetTickableWhenPaused(true);
			AnimController.OnFinish.Bind((Action)OnAnimFinish);
		}
	}

	private void OnAnimFinish()
	{
		GridPreserver.NotifyAnimationEnd();
	}

	private void Interrupt()
	{
		GridPreserver.NotifyAnimationEnd();
		RemoveTimer();
		OnInterrupt();
	}

	private void Start()
	{
		DisplayGridNum = GridPreserver.GetDisplayGridNum();
		StartTimer();
		OnStart();
	}

	protected virtual void OnStart()
	{
	}

	public void Tick(float deltaTimeMilliseconds)
	{
		OnUpdate(deltaTimeMilliseconds);
	}

	protected virtual void OnUpdate(float deltaTimeMilliseconds)
	{
	}

	protected void GridsForEach(Action<int, UUIItem?> gridUpdateCallback)
	{
		int num = GridPreserver.GetPreservedGridNum() - 1;
		for (int i = 0; i <= num; i++)
		{
			UUIItem gridByDisplayIndex = GridPreserver.GetGridByDisplayIndex(i);
			gridUpdateCallback(i, gridByDisplayIndex);
		}
	}

	protected void End()
	{
		RemoveTimer();
		OnEnd();
	}

	protected virtual void OnEnd()
	{
	}

	protected virtual void OnInterrupt()
	{
		foreach (LevelSequencePlayer value in ItemLevelSequenceMap.Values)
		{
			value.StopSequenceByKey("Start".ToString());
			value.Clear();
		}
		ItemLevelSequenceMap.Clear();
	}

	protected void ShowGrid(UUIItem grid, int gridIndex)
	{
		grid.SetUIActive(true);
		if (!ItemLevelSequenceMap.TryGetValue(grid, out LevelSequencePlayer value))
		{
			value = new LevelSequencePlayer(grid);
			ItemLevelSequenceMap[grid] = value;
		}
		value.StopSequenceByKey("Start".ToString());
		value.PlayLevelSequenceByName("Start".ToString());
		EventSystem.Instance.Emit<int, UUIItem>(EEventName.OnShowGridAnimation, gridIndex, grid);
	}

	private void StartTimer()
	{
		if (TickId == -1)
		{
			TickId = TickSystem.Instance.Add((Action<float>)Tick, "GridAppearAnimation", (ETickingGroup)0, true, 0, true).Id;
		}
	}

	protected void RemoveTimer()
	{
		if (TickId != -1)
		{
			TickSystem.Instance.Remove(TickId);
			TickId = -1;
		}
	}
}
