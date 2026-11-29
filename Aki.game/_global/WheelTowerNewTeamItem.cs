using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerNewTeamItem : GridProxyAbstract<TeamChallengeInfo?>
{
	private int Round;

	private int NumberFirst;

	private int NumberSecond;

	private GenericLayout<WheelTowerRoleItem, RoleDataWithBranch>? RoleIconLayout;

	public Action<int>? OnToggleCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUISprite));
		num2++;
		span[num2] = (15, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (7, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(7).bLockStateOnSelect = true;
		RoleIconLayout = new GenericLayout<WheelTowerRoleItem, RoleDataWithBranch>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateRoleItem);
	}

	public override void Refresh(TeamChallengeInfo? data, bool isSelected, int gridIndex)
	{
		//IL_024c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Unknown result type (might be due to invalid IL or missing references)
		Round = gridIndex;
		int num = gridIndex + 1;
		NumberFirst = num / 10;
		NumberSecond = num % 10;
		if (NumberFirst == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "WheelTower_Team_Number", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { NumberFirst, NumberSecond }));
		}
		else
		{
			UUIText? text = GetText(0);
			if (text != null)
			{
				text.SetText($"<color=#ffffff>{NumberFirst}{NumberSecond}</color>", true);
			}
		}
		bool flag = data != null;
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIItem? item3 = GetItem(12);
		if (item3 != null)
		{
			item3.SetUIActive(!flag);
		}
		UUIItem? item4 = GetItem(13);
		if (item4 != null)
		{
			item4.SetUIActive(flag);
		}
		UUIItem? item5 = GetItem(8);
		if (item5 != null)
		{
			item5.SetUIActive(!flag);
		}
		UUIItem? item6 = GetItem(9);
		if (item6 != null)
		{
			item6.SetUIActive(flag);
		}
		List<RoleDataWithBranch> list = new List<RoleDataWithBranch>();
		bool flag2 = false;
		if (data != null)
		{
			bool endlessMode = WheelTowerModel.Instance.EndlessMode;
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(endlessMode);
			}
			LguiUtil.Instance.SetLocalTextNew(GetText(4), "WheelTower_BossProgress_Endless", new _003C_003Ez__ReadOnlySingleElementList<object>(data.LastMonsterInfoPreview.Round));
			(int, int) bossProgress = WheelTowerModel.Instance.GetBossProgress(Round);
			UUIText? text3 = GetText(5);
			if (text3 != null)
			{
				text3.SetText($"<color=#ffffff>{bossProgress.Item1}</color>/<color=#a0a0a0>{bossProgress.Item2}</color>", true);
			}
			if (data.BuffIds.Count > 0)
			{
				Nullable buffConfigById = WheelTowerConfig.Instance.GetBuffConfigById(data.BuffIds[0]);
				if (buffConfigById.HasValue)
				{
					NewTowerBuff value = buffConfigById.Value;
					SetTextureByPath(value.Icon, GetTexture(3));
				}
				flag2 = WheelTowerModel.Instance.IsSpecialBuff(data.BuffIds[0]);
			}
			UUIText? text4 = GetText(6);
			if (text4 != null)
			{
				text4.SetText($"+{data.TeamScore}", true);
			}
			foreach (RoleSaveInfo roleSaveInfo in data.RoleSaveInfos)
			{
				list.Add(new RoleDataWithBranch(roleSaveInfo.RoleId, roleSaveInfo.SkillBranchId));
			}
		}
		int teamMaxRoleCount = WheelTowerModel.Instance.GetTeamMaxRoleCount();
		while (list.Count < teamMaxRoleCount)
		{
			list.Add(new RoleDataWithBranch(0, 0));
		}
		RoleIconLayout?.RefreshByData(list);
		UUISprite? sprite = GetSprite(14);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!flag2);
		}
		UUISprite? sprite2 = GetSprite(15);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(flag2);
		}
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(7).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText($"{NumberFirst}{NumberSecond}", true);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
		if (NumberFirst == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "WheelTower_Team_Number", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { NumberFirst, NumberSecond }));
			return;
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText($"<color=#ffffff>{NumberFirst}{NumberSecond}</color>", true);
		}
	}

	private void OnToggleClick(EToggleState state)
	{
		OnToggleCallback?.Invoke(Round);
	}

	private WheelTowerRoleItem CreateRoleItem()
	{
		return new WheelTowerRoleItem
		{
			IsOnlyShowIcon = true,
			CanClick = false
		};
	}
}
