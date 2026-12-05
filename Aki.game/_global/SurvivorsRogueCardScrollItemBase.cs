using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;

public abstract class SurvivorsRogueCardScrollItemBase<TData> : SurvivorsRogueCardBase, IGridProxy<TData>
{
	public IScrollViewDelegate<IGridProxy<TData>, TData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public void Clear()
	{
	}

	public abstract UniTask RefreshAsync(TData data, bool isSelected, int gridIndex);

	public virtual void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, fireEvent);
	}

	public virtual void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, fireEvent);
	}

	public virtual void OnForceSelected(bool bSelected, bool fireEvent)
	{
		SetSelected(bSelected, fireEvent, bForce: true);
	}

	public virtual object GetKey(TData data, int gridIndex)
	{
		return GridIndex;
	}
}
