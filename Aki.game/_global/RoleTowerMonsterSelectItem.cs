using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerMonsterSelectItem : GridProxyAbstract<RoleTowerMonsterSelectData>
{
	private static class EChildType
	{
		public const int TxtCardTitle = 0;

		public const int PnlStrengthenState = 1;

		public const int TxtDesc = 2;

		public const int PnlMonsterItemLayout = 3;

		public const int UiItemItemBaseA = 4;

		public const int TxtInfoDesc = 5;

		public const int TxtTime = 6;

		public const int PnlRewardItem = 7;

		public const int UiItemItemBaseB = 8;

		public const int BtnConfirmB = 9;

		public const int SprSel = 10;

		public const int PnlAddTime = 11;

		public const int TexBgRed = 12;

		public const int SprTitleBgDeco = 13;

		public const int PnlRewardItemRoot = 15;
	}

	private int BranchId;

	private Action<int>? ConfirmCallback;

	private GenericLayout<RoleTowerMonsterPreviewGridItem, RoleTowerMonsterInfoData>? MonsterLayout;

	private GenericLayout<RoleTowerMonsterSelectGridItem, RoleTowerMonsterInfoData>? RewardLayout;

	public void SetConfirmCallback(Action<int> callback)
	{
		ConfirmCallback = callback;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIHorizontalLayout)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIHorizontalLayout)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUITexture)),
			(13, typeof(UUISprite)),
			(15, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action(OnClickConfirm)) };
	}

	protected override void OnStart()
	{
		MonsterLayout = new GenericLayout<RoleTowerMonsterPreviewGridItem, RoleTowerMonsterInfoData>((UUILayoutBase)(object)GetHorizontalLayout(3), () => new RoleTowerMonsterPreviewGridItem());
		RewardLayout = new GenericLayout<RoleTowerMonsterSelectGridItem, RoleTowerMonsterInfoData>((UUILayoutBase)(object)GetHorizontalLayout(7), () => new RoleTowerMonsterSelectGridItem());
	}

	public override void Refresh(RoleTowerMonsterSelectData data, bool isSelected, int gridIndex)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
		BranchId = data.BranchId;
		Nullable branchCfg = RoleTowerModel.Instance.GetBranchCfg(data.BranchId);
		if (!branchCfg.HasValue)
		{
			return;
		}
		RoleTowerBranch value = branchCfg.Value;
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.ShowTextNew(value.BranchTitle);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(5), value.BranchDes, value.BranchDesParam());
		bool flag = value.Type == 1;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		UUITexture? texture = GetTexture(12);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		UUISprite? sprite = GetSprite(13);
		if (sprite != null)
		{
			bool flag2 = flag;
			Nullable val = null;
			((UUIItem)sprite).SetChangeColor(flag2, ref val);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(value.AddTime > 0);
		}
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			text2.SetText(RoleTowerTimeUtil.Format(value.AddTime), true);
		}
		List<RoleTowerMonsterInfoData> list = new List<RoleTowerMonsterInfoData>();
		Nullable floorCfg = RoleTowerModel.Instance.GetFloorCfg(data.FloorId);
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
		List<RoleTowerMonsterInfoData> list2 = new List<RoleTowerMonsterInfoData>();
		for (int j = 0; j < value.BranchTokenListLength; j++)
		{
			Nullable val2 = value.BranchTokenList(j);
			if (val2.HasValue)
			{
				RoleTowerMonsterInfoData roleTowerMonsterInfoData = new RoleTowerMonsterInfoData();
				DicIntInt value3 = val2.Value;
				roleTowerMonsterInfoData.TokenId = value3.Key;
				value3 = val2.Value;
				roleTowerMonsterInfoData.TokenCount = value3.Value;
				list2.Add(roleTowerMonsterInfoData);
			}
		}
		UUIItem? item3 = GetItem(15);
		if (item3 != null)
		{
			item3.SetUIActive(list2.Count > 0);
		}
		RewardLayout?.RefreshByData(list2);
	}

	private void OnClickConfirm()
	{
		ConfirmCallback?.Invoke(BranchId);
	}

	public override object GetKey(RoleTowerMonsterSelectData data, int displayIndex)
	{
		return data.BranchId;
	}
}
