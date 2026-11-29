using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Inventory;
using UnrealEngine;

internal sealed class DiceGameTipNavigationItem : LoopScrollSmallItemGrid<DiceGameTipNavigationData>
{
	private Action? OnSelect;

	protected override void OnStart()
	{
		BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		BindOnExtendToggleClicked((MediumItemGridExtendCallback _) =>
		{
			OnSelect?.Invoke();
		});
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelected(bSelected: true, bForce: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelected(bSelected: false, bForce: true);
	}

	protected override void OnRefresh(DiceGameTipNavigationData data, bool isSelected, int gridIndex)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Invalid comparison between Unknown and I4
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		GridIndex = gridIndex;
		OnSelect = data.Select;
		DiceGameTipItem item = data.Item;
		ItemConfig itemConfig = (((int)item.Type == 0) ? InventoryConfig.Instance.GetItemConfigData(item.Id) : null);
		DiceGameMatchUnitType type = item.Type;
		(string, int?) tuple;
		if ((int)type != 1)
		{
			if ((int)type == 2)
			{
				if (item.IsCore)
				{
					string coreBadgeItemIcon = DiceGamePresentationConfig.GetCoreBadgeItemIcon(item.Id);
					Nullable coreBadge = DiceGameConfig.Instance.GetCoreBadge(item.Id);
					int? item2;
					if (!coreBadge.HasValue)
					{
						item2 = null;
					}
					else
					{
						DiceGameCoreBadge valueOrDefault = coreBadge.GetValueOrDefault();
						item2 = valueOrDefault.Rarity;
					}
					tuple = (coreBadgeItemIcon, item2);
				}
				else
				{
					string badgeAssemblyIcon = DiceGamePresentationConfig.GetBadgeAssemblyIcon(item.Id);
					Nullable badge = DiceGameConfig.Instance.GetBadge(item.Id);
					int? item3;
					if (!badge.HasValue)
					{
						item3 = null;
					}
					else
					{
						DiceGameBadge valueOrDefault2 = badge.GetValueOrDefault();
						item3 = valueOrDefault2.Rarity;
					}
					tuple = (badgeAssemblyIcon, item3);
				}
			}
			else
			{
				tuple = (DiceGameUtil.GetRewardItemIcon(item.Id), itemConfig?.QualityId);
			}
		}
		else
		{
			string diceIcon = DiceGameUtil.GetDiceIcon(item.Id);
			Nullable dice = DiceGameConfig.Instance.GetDice(item.Id);
			int? item4;
			if (!dice.HasValue)
			{
				item4 = null;
			}
			else
			{
				DiceGameDice valueOrDefault3 = dice.GetValueOrDefault();
				item4 = valueOrDefault3.Rarity;
			}
			tuple = (diceIcon, item4);
		}
		var (iconPath, num) = tuple;
		Apply(new PropSmallItemGrid
		{
			ItemConfigId = ((itemConfig != null) ? new int?(item.Id) : ((int?)null)),
			Data = data,
			IconPath = iconPath,
			QualityIcon = DiceGameUtil.GetSmallGridQualityBg(num.GetValueOrDefault()),
			BottomText = string.Empty
		});
		SetSelected(isSelected, bForce: true);
	}
}
