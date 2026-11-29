using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal abstract class DiceGameEntryGrid<T> : UiPanelBase, IGridProxy<T>
{
	public IScrollViewDelegate<IGridProxy<T>, T>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public abstract void Refresh(T data, bool isSelected, int gridIndex);

	public virtual void Clear()
	{
	}

	public virtual void OnSelected(bool fireEvent)
	{
	}

	public virtual void OnDeselected(bool fireEvent)
	{
	}

	public virtual object GetKey(T data, int gridIndex)
	{
		return gridIndex;
	}

	protected static void SetToggleChecked(UUIExtendToggle? toggle, bool isChecked)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (toggle != null)
		{
			toggle.SetToggleState((EToggleState)(isChecked ? 1 : 0), false, false, false);
		}
	}
}
