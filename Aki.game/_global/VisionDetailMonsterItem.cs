using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class VisionDetailMonsterItem : LoopScrollSmallItemGrid<VisionDetailMonsterItemData>
{
	private int MonsterId;

	protected override void OnStart()
	{
		BindOnExtendToggleClicked(OnClickEvent);
		SetUseFixedAsync(bUseFixedAsync: true);
	}

	private void OnClickEvent(MediumItemGridExtendCallback data)
	{
	}

	protected override void OnExtendToggleClicked()
	{
		ClickButton();
	}

	protected override void OnExtendToggleStateChanged(EToggleState state)
	{
		SetSelected(bSelected: false);
	}

	private void ClickButton()
	{
		AdventureGuideController.Instance.TryJumpToTargetViewByMonsterId(MonsterId);
	}

	protected override void OnRefresh(VisionDetailMonsterItemData data, bool isSelected, int gridIndex)
	{
		Refresh(data, isSelected, gridIndex);
	}

	public override void Refresh(VisionDetailMonsterItemData data, bool isSelected, int gridIndex)
	{
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		MonsterId = data.MonsterId;
		HandBookEntry handBookInfo = HandBookModel.Instance.GetHandBookInfo(EHandBookTabType.Phantom, MonsterId);
		RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(data.RoleId);
		Dictionary<int, PhantomDataBase> dictionary = roleInstanceById?.GetPhantomData()?.GetDataMap();
		int? visionRoleHeadInfo = 0;
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, PhantomDataBase> item in dictionary)
			{
				PhantomDataBase value = item.Value;
				int? num;
				if (value == null)
				{
					num = null;
				}
				else
				{
					PhantomItem config = value.GetConfig();
					num = config.MonsterId;
				}
				if (num == MonsterId)
				{
					visionRoleHeadInfo = roleInstanceById?.GetRoleId();
					break;
				}
			}
		}
		Nullable calabashDevelopRewardByMonsterId = CalabashConfig.Instance.GetCalabashDevelopRewardByMonsterId(MonsterId);
		if (calabashDevelopRewardByMonsterId.HasValue)
		{
			bool flag = handBookInfo != null;
			int? itemConfigId = null;
			if (data.QualityId > 0)
			{
				int[] phantomItemIdArrayByMonsterId = PhantomBattleModel.Instance.GetPhantomItemIdArrayByMonsterId(MonsterId);
				itemConfigId = phantomItemIdArrayByMonsterId[data.QualityId - 1];
			}
			PhantomSmallItemGrid phantomSmallItemGrid = new PhantomSmallItemGrid
			{
				Data = data,
				ItemConfigId = itemConfigId,
				BottomText = "",
				IsNotFoundVisible = !flag
			};
			CalabashDevelopReward value2 = calabashDevelopRewardByMonsterId.Value;
			phantomSmallItemGrid.MonsterId = value2.MonsterInfoId;
			phantomSmallItemGrid.IconHidden = !flag;
			PhantomSmallItemGrid phantomSmallItemGrid2 = phantomSmallItemGrid;
			phantomSmallItemGrid2.VisionRoleHeadInfo = visionRoleHeadInfo;
			Apply(phantomSmallItemGrid2);
		}
	}
}
