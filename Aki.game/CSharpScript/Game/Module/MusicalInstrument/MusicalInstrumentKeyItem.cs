using System;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.MusicalInstrument;

public abstract class MusicalInstrumentKeyItem : UiPanelBase
{
	public int RowIndex;

	public int ColumnIndex;

	public Action<int, int>? OnPointerDownCallback;

	public virtual void OnQteFocus(bool isFocus)
	{
	}

	public virtual void OnQtePerformance(bool success)
	{
	}
}
