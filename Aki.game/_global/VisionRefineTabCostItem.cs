using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class VisionRefineTabCostItem : UiPanelBase, IGridProxy<VisionRefineTabCostItemData>
{
	private enum EComponent
	{
		Toggle,
		Text
	}

	private VisionRefineTabCostItemData? DataCache;

	public int DisplayIndex { get; set; }

	public int GridIndex { get; set; }

	public IScrollViewDelegate<IGridProxy<VisionRefineTabCostItemData>, VisionRefineTabCostItemData>? ScrollViewDelegate { get; set; }

	public void Clear()
	{
		DataCache = null;
		DisplayIndex = 0;
		GridIndex = 0;
	}

	public object? GetKey(VisionRefineTabCostItemData data, int gridIndex)
	{
		return data.CostType;
	}

	public void OnDeselected(bool fireEvent)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (DataCache != null)
		{
			DataCache.IsChosen = false;
		}
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, fireEvent, false, false);
		}
	}

	public void OnSelected(bool fireEvent)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (DataCache != null)
		{
			DataCache.IsChosen = true;
		}
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, fireEvent, false, false);
		}
	}

	public void Refresh(VisionRefineTabCostItemData data, bool isSelected, int gridIndex)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		DataCache = data;
		if (data.TabTextId != null)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TabTextId);
		}
		UUIExtendToggle extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(data.IsChosen ? 1 : 0), false, false, false);
		}
	}

	public UniTask RefreshAsync(VisionRefineTabCostItemData data, bool isSelected, int gridIndex)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Refresh(data, isSelected, gridIndex);
		return UniTask.CompletedTask;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClick)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	private void OnClick(EToggleState toggleState)
	{
		DataCache?.OnClick?.Invoke();
	}

	public bool CheckChosen(EVisionRefineCostType currentChosen)
	{
		return currentChosen == DataCache?.CostType;
	}
}
