using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;

public class CommonGridCardItem<TItemData> : CommonBaseCardItem<TItemData>, IGridProxy<TItemData>
{
	public IScrollViewDelegate<IGridProxy<TItemData>, TItemData> ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public override void Refresh(TItemData data)
	{
	}

	public virtual void Refresh(TItemData data, bool isSelected, int gridIndex)
	{
	}

	public virtual UniTask RefreshAsync(TItemData data, bool isSelected, int gridIndex)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UniTask.CompletedTask;
	}

	public void Clear()
	{
	}

	public virtual void OnSelected(bool fireEvent)
	{
	}

	public virtual void OnDeselected(bool fireEvent)
	{
	}

	public virtual object GetKey(TItemData data, int gridIndex)
	{
		return GridIndex;
	}
}
