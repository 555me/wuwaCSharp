using UnrealEngine;

namespace CSharpScript.Game.Module.Util;

public class InTurnGridAppearAnimation(IGridPreserver? gridPreserver) : GridAppearAnimationBase(gridPreserver)
{
	private float GridAppearLastTime;

	private float GridAppearCurrentTime;

	private int CurrentAppearGridIndex;

	private readonly float MillisecondToSecond = 1000f;

	protected override void OnStart()
	{
		if (!IsInGridAppearAnimation)
		{
			StartPlayGridAppearAnimation();
		}
	}

	protected override void OnEnd()
	{
		IsInGridAppearAnimation = false;
		GridAppearLastTime = 0f;
		GridAppearCurrentTime = 0f;
		CurrentAppearGridIndex = 0;
	}

	protected override void OnInterrupt()
	{
		base.OnInterrupt();
		IsInGridAppearAnimation = false;
		GridAppearLastTime = 0f;
		GridAppearCurrentTime = 0f;
		CurrentAppearGridIndex = 0;
	}

	protected override void OnUpdate(float deltaTimeMilliseconds)
	{
		if (IsInGridAppearAnimation)
		{
			UpdatePlayGridAppearAnimation(deltaTimeMilliseconds);
		}
	}

	private void StartPlayGridAppearAnimation()
	{
		if ((GridPreserver.GetGridAnimationInterval() <= 0f && GridPreserver.GetGridAnimationStartTime() <= 0f) || DisplayGridNum <= 0)
		{
			RemoveTimer();
			return;
		}
		GridPreserver.NotifyAnimationStart();
		IsInGridAppearAnimation = true;
		GridAppearLastTime = 0f;
		GridAppearCurrentTime = 0f;
		HasShowFirstGrid = false;
		CurrentAppearGridIndex = GridPreserver.GetDisplayGridStartIndex();
		GridsForEach(HideGrid);
	}

	private void ResetAnim()
	{
		GridAppearLastTime = 0f;
		GridAppearCurrentTime = 0f;
		HasShowFirstGrid = false;
		CurrentAppearGridIndex = GridPreserver.GetDisplayGridStartIndex();
	}

	private void HideGrid(int index, UUIItem? grid)
	{
		grid.SetUIActive(false);
	}

	private void UpdatePlayGridAppearAnimation(float deltaTimeMilliseconds)
	{
		USequencerManager sequencerManager = ALGUIManagerActor.GetSequencerManager((UObject)(object)GlobalData.World);
		float? num = ((sequencerManager != null) ? new float?(sequencerManager.GetGlobalPlayRate()) : ((float?)null));
		if (num.HasValue && num.Value != 0f)
		{
			deltaTimeMilliseconds *= num.Value;
		}
		GridAppearCurrentTime += deltaTimeMilliseconds / MillisecondToSecond;
		if ((HasShowFirstGrid || !(GridAppearCurrentTime < GridPreserver.GetGridAnimationStartTime())) && (!HasShowFirstGrid || !(GridAppearCurrentTime - GridAppearLastTime < GridPreserver.GetGridAnimationInterval())))
		{
			HasShowFirstGrid = true;
			GridAppearLastTime = GridAppearCurrentTime;
			ShowGridByDisplayIndexAndMoveNext();
		}
	}

	private void ShowGridByDisplayIndexAndMoveNext()
	{
		if (CurrentAppearGridIndex < GridPreserver.GetDisplayGridStartIndex() || CurrentAppearGridIndex > GridPreserver.GetDisplayGridEndIndex())
		{
			ResetAnim();
			return;
		}
		UUIItem grid = GridPreserver.GetGrid(CurrentAppearGridIndex);
		if (grid == null || !((UnrealObject)grid).IsValid())
		{
			End();
			return;
		}
		ShowGrid(grid, CurrentAppearGridIndex);
		CurrentAppearGridIndex++;
		if (CurrentAppearGridIndex > GridPreserver.GetDisplayGridEndIndex())
		{
			End();
			GridPreserver.NotifyAnimationEnd();
		}
	}
}
