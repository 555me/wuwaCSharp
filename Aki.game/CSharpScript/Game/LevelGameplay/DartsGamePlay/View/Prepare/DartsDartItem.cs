using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Prepare;

public class DartsDartItem : LoopScrollMediumItemGrid<DartsDartDisplayData>
{
	private DartsDartDisplayData? DartData;

	private Func<int, bool>? IsEquippedCallback;

	private Action<int>? SelectCallback;

	protected override void OnRefresh(DartsDartDisplayData data, bool isSelected, int gridIndex)
	{
		DartData = data;
		Apply(new PropMediumItemGrid
		{
			Data = data,
			ItemConfigId = data.RelatedItemId,
			IconPath = data.IconPath,
			QualityId = data.QualityId,
			BottomTextId = data.NameTextId,
			IsCheckTick = (IsEquippedCallback?.Invoke(data.DartItemId) ?? false),
			IsLockVisible = !data.IsUnlocked,
			IsDisable = !data.IsUnlocked,
			IsNewVisible = data.IsNew,
			IsNewOverRedDot = true
		});
		SetSelected(isSelected, bForce: true);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
		if (fireEvent && DartData != null)
		{
			SelectCallback?.Invoke(DartData.DartItemId);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: true);
		}
	}

	protected override bool OnCanExecuteChange()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		UUIExtendToggle? itemGridExtendToggle = GetItemGridExtendToggle();
		if (itemGridExtendToggle == null)
		{
			return true;
		}
		return (int)itemGridExtendToggle.GetToggleState() != 1;
	}

	public void SetIsEquippedCallback(Func<int, bool> callback)
	{
		IsEquippedCallback = callback;
	}

	public void SetSelectCallback(Action<int> callback)
	{
		SelectCallback = callback;
	}

	public override object GetKey(DartsDartDisplayData data, int gridIndex)
	{
		return data.DartItemId;
	}
}
