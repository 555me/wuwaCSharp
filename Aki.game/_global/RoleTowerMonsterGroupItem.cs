using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerMonsterGroupItem : GridProxyAbstract<RoleTowerMonsterFloorData>
{
	private static class EChildType
	{
		public const int UiItemTitle = 0;

		public const int TxtGroupTitle = 1;

		public const int PnlDescItem = 2;

		public const int TxtBuffTitle = 3;

		public const int TxtDesc = 4;

		public const int PnlMonsterGrid = 5;

		public const int UiItemMonsterInfo = 6;
	}

	private GenericLayout<RoleTowerMonsterInfoItem, RoleTowerMonsterInfoData>? MonsterLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIGridLayout)),
			(6, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		MonsterLayout = new GenericLayout<RoleTowerMonsterInfoItem, RoleTowerMonsterInfoData>((UUILayoutBase)(object)GetGridLayout(5), () => new RoleTowerMonsterInfoItem());
	}

	public override void Refresh(RoleTowerMonsterFloorData data, bool isSelected, int gridIndex)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		Nullable floorCfg = RoleTowerModel.Instance.GetFloorCfg(data.FloorId);
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(data.ShowFloorTitle);
		}
		if (data.ShowFloorTitle)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				object obj;
				if (!floorCfg.HasValue)
				{
					obj = null;
				}
				else
				{
					RoleTowerFloor valueOrDefault = floorCfg.GetValueOrDefault();
					obj = valueOrDefault.FloorName;
				}
				if (obj == null)
				{
					obj = "";
				}
				text.ShowTextNew((string)obj);
			}
		}
		bool flag = data.BranchId > 0;
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		if (flag)
		{
			Nullable branchCfg = RoleTowerModel.Instance.GetBranchCfg(data.BranchId);
			if (branchCfg.HasValue)
			{
				UUIText? text2 = GetText(3);
				RoleTowerBranch value;
				if (text2 != null)
				{
					value = branchCfg.Value;
					text2.ShowTextNew(value.BranchTitle);
				}
				LguiUtil instance = LguiUtil.Instance;
				UUIText? text3 = GetText(4);
				value = branchCfg.Value;
				string branchDes = value.BranchDes;
				value = branchCfg.Value;
				instance.SetLocalTextNew(text3, branchDes, value.BranchDesParam());
			}
		}
		List<RoleTowerMonsterInfoData> list = new List<RoleTowerMonsterInfoData>();
		if (floorCfg.HasValue)
		{
			RoleTowerFloor value2 = floorCfg.Value;
			for (int i = 0; i < value2.MonsterPreviewLength; i++)
			{
				list.Add(new RoleTowerMonsterInfoData
				{
					MonsterInfoId = value2.MonsterPreview(i)
				});
			}
		}
		MonsterLayout?.RefreshByData(list);
	}

	public override object GetKey(RoleTowerMonsterFloorData data, int displayIndex)
	{
		return data.FloorId;
	}
}
