using System;
using CSharpScript.Game.Module.Util;

public class VisionRecoverySlotGridItem : VisionRecoverySlotItem, IGridProxy<PhantomItemData>
{
	public IScrollViewDelegate<IGridProxy<PhantomItemData>, PhantomItemData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	public VisionRecoverySlotGridItem(Action<bool, PhantomItemData?>? callBack = null, bool showRemoveBtn = true)
		: base(callBack, showRemoveBtn)
	{
	}

	public void Refresh(PhantomItemData data, bool isSelected, int gridIndex)
	{
		RefreshUi(data);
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

	public object GetKey(PhantomItemData data, int gridIndex)
	{
		return GridIndex;
	}
}
