using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Item;

public class TuningStandGridBase : UiPanelBase
{
	protected Nullable GridType;

	protected bool CurSelected;

	protected TuningGridData Data { get; set; }

	public TuningStandGridBase(TuningGridData data)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		GridType = data.GridType;
	}

	public virtual void OnRefreshGrid()
	{
	}

	protected virtual void OnResetGrid()
	{
	}

	public void ResetGrid(TuningGridData data)
	{
		Data = data;
		CurSelected = false;
		OnResetGrid();
	}

	protected virtual void InitGrid()
	{
	}

	protected virtual void OnToggleHover()
	{
	}

	protected virtual void OnToggleUnHover()
	{
	}

	protected virtual void OnTogglePress()
	{
	}

	protected virtual void OnToggleRelease()
	{
	}

	protected virtual void OnToggleCancel()
	{
	}

	public virtual void PlayInAnim(float dist)
	{
	}

	public virtual void OnLinkMiss(bool isEnd)
	{
	}

	protected ETuningStandPrevDirect GetPrevDirection()
	{
		ITuningStateData curGridState = Data.GetCurGridState();
		int index = Data.Index;
		if (!curGridState.Prev.HasValue)
		{
			return ETuningStandPrevDirect.None;
		}
		int value = curGridState.Prev.Value;
		if (value == index - 1)
		{
			return ETuningStandPrevDirect.Left;
		}
		if (value == index + 1)
		{
			return ETuningStandPrevDirect.Right;
		}
		if (value <= index)
		{
			return ETuningStandPrevDirect.Top;
		}
		return ETuningStandPrevDirect.Bottom;
	}

	public virtual void StartRevolving()
	{
	}
}
