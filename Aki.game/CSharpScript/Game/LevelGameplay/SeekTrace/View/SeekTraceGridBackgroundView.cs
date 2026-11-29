using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.LevelGamePlay.SeekTrace.View;

public class SeekTraceGridBackgroundView : UiPanelBase, IGridProxy<bool>
{
	public IScrollViewDelegate<IGridProxy<bool>, bool>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public void Refresh(bool enable, bool isSelected, int gridIndex)
	{
		if (!enable)
		{
			GetRootItem().SetAlpha(0f);
		}
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object? GetKey(bool data, int gridIndex)
	{
		return GridIndex;
	}
}
