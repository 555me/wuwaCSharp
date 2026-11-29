using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Item;

public abstract class PinballItemGridView<TData> : PinballItemView, IGridProxy<TData>
{
	public IScrollViewDelegate<IGridProxy<TData>, TData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public abstract UniTask RefreshAsync(TData data, bool isSelected, int gridIndex);

	public abstract void Refresh(TData data, bool isSelected, int gridIndex);

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(TData data, int gridIndex)
	{
		return GridIndex;
	}
}
