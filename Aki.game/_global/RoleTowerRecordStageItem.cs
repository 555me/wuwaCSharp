using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerRecordStageItem : GridProxyAbstract<RoleTowerStageRecordData>
{
	private static class EChildType
	{
		public const int SprNumIcon = 0;

		public const int TxtRoundTitle = 1;

		public const int TxtRemainTimeValue = 2;

		public const int PnlRoleItemLayout = 3;

		public const int PnlRoleItem = 4;

		public const int PnlChildItemInfo = 5;

		public const int UiItemMonsterBattleTime = 6;

		public const int PnlPassTime = 7;

		public const int PnlNotPassed = 8;
	}

	private GenericLayout<RoleTowerRecordRoleItem, int>? RoleLayout;

	private GenericLayout<RoleTowerRecordFloorItem, RoleTowerFloorRecordData>? FloorLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUIText)),
			(2, typeof(UUIText)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIVerticalLayout)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		UUIHorizontalLayout horizontalLayout = GetHorizontalLayout(3);
		object obj;
		if (horizontalLayout == null)
		{
			obj = null;
		}
		else
		{
			UUIItem val = ((ULGUIBehaviour)horizontalLayout).RootUIComp.Get();
			obj = ((val != null) ? val.GetAttachUIChild(0) : null);
		}
		if (obj != null)
		{
			RoleLayout = new GenericLayout<RoleTowerRecordRoleItem, int>((UUILayoutBase)(object)horizontalLayout, () => new RoleTowerRecordRoleItem());
		}
		UUIVerticalLayout verticalLayout = GetVerticalLayout(5);
		object obj2;
		if (verticalLayout == null)
		{
			obj2 = null;
		}
		else
		{
			UUIItem val2 = ((ULGUIBehaviour)verticalLayout).RootUIComp.Get();
			obj2 = ((val2 != null) ? val2.GetAttachUIChild(0) : null);
		}
		if (obj2 != null)
		{
			FloorLayout = new GenericLayout<RoleTowerRecordFloorItem, RoleTowerFloorRecordData>((UUILayoutBase)(object)verticalLayout, () => new RoleTowerRecordFloorItem());
		}
	}

	public override void Refresh(RoleTowerStageRecordData data, bool isSelected, int gridIndex)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Nullable stageCfg = RoleTowerModel.Instance.GetStageCfg(data.StageId);
		bool hasValue = stageCfg.HasValue;
		object iconPath;
		RoleTowerStage value;
		if (!hasValue)
		{
			iconPath = null;
		}
		else
		{
			value = stageCfg.Value;
			iconPath = value.RoleTowerStageIcon;
		}
		RefreshStageIcon((string?)iconPath);
		if (hasValue)
		{
			value = stageCfg.Value;
			if (!string.IsNullOrEmpty(value.RoleTowerStageName))
			{
				UUIText? text = GetText(1);
				if (text != null)
				{
					value = stageCfg.Value;
					text.ShowTextNew(value.RoleTowerStageName);
				}
				goto IL_008b;
			}
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText("", true);
		}
		goto IL_008b;
		IL_008b:
		UUIText text3 = GetText(2);
		if (data.IsPassed)
		{
			if (text3 != null)
			{
				text3.SetText(RoleTowerTimeUtil.Format(data.RemainTimeMs), true);
			}
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text3, "RoleTowerRecordNotPassed");
		}
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(data.IsPassed);
		}
		UUIItem? item2 = GetItem(8);
		if (item2 != null)
		{
			item2.SetUIActive(!data.IsPassed);
		}
		List<int> list = new List<int>(data.RoleIds);
		if (list.Count == 0)
		{
			list.AddRange(new int[3]);
		}
		RoleLayout?.RefreshByData(list);
		FloorLayout?.RefreshByData(new List<RoleTowerFloorRecordData>(data.FloorRecords));
	}

	private void RefreshStageIcon(string? iconPath)
	{
		UUISprite sprite = GetSprite(0);
		if (sprite != null)
		{
			if (string.IsNullOrEmpty(iconPath))
			{
				((UUIItem)sprite).SetUIActive(false);
				return;
			}
			((UUIItem)sprite).SetUIActive(true);
			SetSpriteByPath(iconPath, sprite, setSize: false);
		}
	}

	public override object GetKey(RoleTowerStageRecordData data, int displayIndex)
	{
		return displayIndex;
	}
}
