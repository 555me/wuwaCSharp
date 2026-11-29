using CSharpScript.Game.Ui;
using UnrealEngine;

public abstract class AutoAttachExhibitionItemAbstract : UiPanelBase, IAutoAttachExhibitionItem
{
	public int CurrentShowItemIndex;

	protected AutoAttachExhibitionItem? AttachItem;

	public AutoAttachExhibitionItemAbstract(AActor uiItem)
	{
		CreateThenShowByActor(uiItem);
	}

	public void SetShowItemIndex(int showIndex)
	{
		CurrentShowItemIndex = showIndex;
	}

	public int GetShowItemIndex()
	{
		return CurrentShowItemIndex;
	}

	public void OnChangeDirection(int direction)
	{
	}

	public virtual void RefreshItem(int showItemIndex)
	{
	}

	public virtual void SetData(object param)
	{
	}

	public virtual void OnMoveItem(float offset)
	{
	}

	public virtual void OnUnSelect()
	{
	}

	public virtual void OnSelect()
	{
	}

	public void SetAttachItem(AutoAttachExhibitionItem item)
	{
		AttachItem = item;
	}

	public AutoAttachExhibitionItem? GetAttachItem()
	{
		return AttachItem;
	}

	public virtual void Clear()
	{
	}
}
