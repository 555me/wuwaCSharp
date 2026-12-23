using System;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

internal sealed class DiceGameAssemblyGridItem : MediumItemGrid, IGridProxy<DiceGameAssemblyItemEntry>, IGridProxy
{
	private DiceGameAssemblyItemEntry? ItemData;

	private bool ShowingLongPressTips;

	public IScrollViewDelegate? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnStart()
	{
		UseFixedAsync = true;
		BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		BindOnExtendTogglePress((MediumItemGridExtendCallback _) =>
		{
			ShowingLongPressTips = false;
		});
		BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
		{
			ClickItem();
		});
		BindLongPress(LongPressButtonItem.ELongPressConfigId.LongPressOne, (bool shortPress, ItemGridBase _, object? _) =>
		{
			if (!shortPress && !ShowingLongPressTips)
			{
				DiceGameAssemblyItemEntry? itemData = ItemData;
				if (itemData.HasValue)
				{
					DiceGameAssemblyItemEntry valueOrDefault = itemData.GetValueOrDefault();
					if (valueOrDefault.Interactive)
					{
						ShowingLongPressTips = true;
						valueOrDefault.OnShowTips(valueOrDefault.Type, valueOrDefault.Id);
					}
				}
			}
		});
	}

	protected override void OnAddEvents()
	{
		UUIExtendToggle? itemGridExtendToggle = GetItemGridExtendToggle();
		if (itemGridExtendToggle != null)
		{
			itemGridExtendToggle.OnHover.Add((Action)HoverItem);
		}
		if (itemGridExtendToggle != null)
		{
			itemGridExtendToggle.OnUnHover.Add((Action)UnHoverItem);
		}
	}

	protected override void OnRemoveEvents()
	{
		UUIExtendToggle? itemGridExtendToggle = GetItemGridExtendToggle();
		if (itemGridExtendToggle != null)
		{
			itemGridExtendToggle.OnHover.Remove((Action)HoverItem);
		}
		if (itemGridExtendToggle != null)
		{
			itemGridExtendToggle.OnUnHover.Remove((Action)UnHoverItem);
		}
	}

	private void HoverItem()
	{
		if (Info.Instance.IsInTouch())
		{
			return;
		}
		DiceGameAssemblyItemEntry? itemData = ItemData;
		if (itemData.HasValue)
		{
			DiceGameAssemblyItemEntry valueOrDefault = itemData.GetValueOrDefault();
			if (valueOrDefault.Interactive)
			{
				valueOrDefault.OnShowTips(valueOrDefault.Type, valueOrDefault.Id);
			}
		}
	}

	private void UnHoverItem()
	{
		if (Info.Instance.IsInTouch())
		{
			return;
		}
		DiceGameAssemblyItemEntry? itemData = ItemData;
		if (itemData.HasValue)
		{
			DiceGameAssemblyItemEntry valueOrDefault = itemData.GetValueOrDefault();
			if (valueOrDefault.Interactive)
			{
				valueOrDefault.OnHideTips(valueOrDefault.Type, valueOrDefault.Id);
			}
		}
	}

	private void ClickItem()
	{
		if (ShowingLongPressTips)
		{
			return;
		}
		DiceGameAssemblyItemEntry? itemData = ItemData;
		if (!itemData.HasValue)
		{
			return;
		}
		DiceGameAssemblyItemEntry valueOrDefault = itemData.GetValueOrDefault();
		if (valueOrDefault.Interactive)
		{
			MarkItemRead(valueOrDefault);
			if (!valueOrDefault.ReadOnly && valueOrDefault.EquippedCount == 0)
			{
				valueOrDefault.OnAdd(valueOrDefault.Type, valueOrDefault.Id);
			}
			valueOrDefault.OnShowTips(valueOrDefault.Type, valueOrDefault.Id);
		}
	}

	private void MarkItemRead(DiceGameAssemblyItemEntry data)
	{
		if (!data.ReadOnly && data.ActivityId > 0 && IsItemNew(data))
		{
			DiceGameModel.Instance.MarkItemRead(data.ActivityId, data.Id);
			SetNewVisible(false);
		}
	}

	private static bool IsItemNew(DiceGameAssemblyItemEntry data)
	{
		if (data.Type != EDiceGameAssemblyItemType.Dice)
		{
			return DiceGameModel.Instance.IsBadgeNew(data.ActivityId, data.Id);
		}
		return DiceGameModel.Instance.IsDiceNew(data.ActivityId, data.Id);
	}

	public void Refresh(DiceGameAssemblyItemEntry data, bool isSelected, int gridIndex)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		ItemData = data;
		GridIndex = gridIndex;
		bool flag = data.Type == EDiceGameAssemblyItemType.Dice;
		Nullable val = (flag ? DiceGameConfig.Instance.GetDice(data.Id) : ((Nullable)null));
		Nullable val2 = ((!flag) ? DiceGameConfig.Instance.GetBadge(data.Id) : ((Nullable)null));
		int num;
		DiceGameBadge valueOrDefault;
		DiceGameDice valueOrDefault2;
		if (!val.HasValue)
		{
			if (!val2.HasValue)
			{
				num = 0;
			}
			else
			{
				valueOrDefault = val2.GetValueOrDefault();
				num = valueOrDefault.Rarity;
			}
		}
		else
		{
			valueOrDefault2 = val.GetValueOrDefault();
			num = valueOrDefault2.Rarity;
		}
		int id = num;
		PropMediumItemGrid propMediumItemGrid = new PropMediumItemGrid
		{
			Data = data,
			IconPath = (flag ? DiceGamePresentationConfig.GetDiceDetailedIcon(data.Id) : DiceGamePresentationConfig.GetBadgeAssemblyIcon(data.Id))
		};
		Nullable rarity = DiceGameConfig.Instance.GetRarity(id);
		object qualityIcon;
		if (!rarity.HasValue)
		{
			qualityIcon = null;
		}
		else
		{
			DiceGameRarity valueOrDefault3 = rarity.GetValueOrDefault();
			qualityIcon = valueOrDefault3.CollectItemBg;
		}
		propMediumItemGrid.QualityIcon = (string?)qualityIcon;
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			valueOrDefault2 = val.GetValueOrDefault();
			obj = valueOrDefault2.Name;
		}
		if (obj == null)
		{
			if (!val2.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = val2.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
		}
		propMediumItemGrid.BottomText = ConfigMultiTextLang.GetLocalTextNew((string)obj, (string)null) ?? string.Empty;
		propMediumItemGrid.IsOmitBottomText = true;
		propMediumItemGrid.IsCheckTick = false;
		propMediumItemGrid.IsBanVisible = data.Disabled;
		propMediumItemGrid.IsNewVisible = !data.ReadOnly && data.EquippedCount == 0 && data.ActivityId > 0 && IsItemNew(data);
		propMediumItemGrid.ReduceButtonInfo = ((!data.ReadOnly && data.EquippedCount > 0) ? new CSharpScript.Game.Module.Common.MediumItemGrid.LongPressButton
		{
			IsVisible = true
		} : null);
		Apply(propMediumItemGrid);
		SetRoleRightBottomTagVisible(data.Recommended ? new MediumRoleRightBottomTag
		{
			IsTrialRole = false,
			IsRecommendRole = true
		} : null);
		BindReduceButtonCallback((MediumItemGridButtonCallback _) =>
		{
			DiceGameAssemblyItemEntry? itemData = ItemData;
			if (itemData.HasValue)
			{
				DiceGameAssemblyItemEntry valueOrDefault4 = itemData.GetValueOrDefault();
				if (valueOrDefault4.Interactive && !valueOrDefault4.ReadOnly)
				{
					MarkItemRead(valueOrDefault4);
					valueOrDefault4.OnRemove(valueOrDefault4.Type, valueOrDefault4.Id);
				}
			}
		});
		SetSelected(data.EquippedCount > 0, bForce: true);
		SetToggleInteractive(data.Interactive);
	}

	public UniTask RefreshAsync(DiceGameAssemblyItemEntry data, bool isSelected, int gridIndex)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Refresh(data, isSelected, gridIndex);
		return UniTask.CompletedTask;
	}

	public void Clear()
	{
		ItemData = null;
		Data = null;
		ShowingLongPressTips = false;
		UnBindReduceButtonCallback();
		ClearVisibleComponent();
		RefreshComponentVisible();
		SetSelected(bSelected: false, bForce: true);
		SetToggleInteractive(state: false);
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(DiceGameAssemblyItemEntry data, int gridIndex)
	{
		return (data.Type, data.Id, data.CopyIndex);
	}
}
