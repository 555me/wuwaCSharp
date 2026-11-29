using System;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class ShipTowerBuffItem : LoopScrollMediumItemGrid<ShipTowerBuffData>
{
	protected ShipTowerBuffData? BuffData;

	public Action<ShipTowerBuffData>? OnItemClickCallback;

	public Func<int?>? GetStageIdCallback;

	private bool? IsLastSelected;

	protected override void OnRefresh(ShipTowerBuffData data, bool isSelected, int gridIndex)
	{
		BuffData = data;
		UpdateBuffInfo();
		UpdateBuffSelected();
		if (data.IsSelected)
		{
			OnExtendToggleStateChanged((EToggleState)1);
		}
	}

	public void UpdateBuffInfo()
	{
		ShipTowerBuffData buffData = BuffData;
		int? stageId = GetStageIdCallback?.Invoke();
		PropMediumItemGrid parameters = new PropMediumItemGrid
		{
			ItemConfigId = buffData.ItemId,
			IsLockVisible = !buffData.IsUnlock,
			IsDisable = !buffData.IsCanUse(stageId),
			Level = (buffData.IsUnlimited(stageId) ? ((int?)null) : new int?(buffData.CanUseCount)),
			IsLevelInfinite = (buffData.IsUnlimited(stageId) ? new bool?(true) : ((bool?)null)),
			BottomTextId = buffData.ItemNameKey,
			IsNewVisible = buffData.IsFirstGet(),
			Data = buffData
		};
		Apply(parameters);
	}

	public void OnForceSelected()
	{
		SetSelected(bSelected: true, bForce: true);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false);
	}

	protected override void OnBeforeDestroy()
	{
		BuffData?.ClearSelected();
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		BuffData?.SetSelected(isSelected: true);
		ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
		OnItemClickCallback?.Invoke(BuffData);
	}

	protected override bool OnCanExecuteChange()
	{
		ShipTowerBuffData? buffData = BuffData;
		if (buffData != null && buffData.IsSelected)
		{
			return false;
		}
		return true;
	}

	public void UpdateBuffState()
	{
		UpdateBuffInfo();
	}

	public void UpdateBuffSelected()
	{
		if (BuffData?.IsSelected != IsLastSelected)
		{
			SetSelected(BuffData?.IsSelected ?? false, bForce: true);
			IsLastSelected = BuffData?.IsSelected;
		}
	}
}
