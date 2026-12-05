using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeTalentTreeNodeItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int SprDashedLineUp = 0;

		public const int SprDashedLineDown = 1;

		public const int SprSolidLineUp = 2;

		public const int SprSolidLineDown = 3;

		public const int TogSkill = 4;

		public const int PnlLock = 5;

		public const int SprUnlock = 6;

		public const int SprIcon = 7;

		public const int PnlTog = 8;

		public const int SprMidLineDashed = 9;

		public const int SprMidLineSolid = 10;

		public const int SprUpgradeHint = 11;

		public const int PnlAni = 12;

		public const int TexIcon = 13;

		public const int TxtLevel = 14;

		public const int TexIcon1 = 15;

		public const int SprIcon1 = 16;
	}

	private RoverlikeTalentNodeData? Data;

	private RoverlikeTalentTreeData? TreeData => RoverlikeActivityController.Instance.GetCurrentActivityData()?.TalentTreeData;

	protected override void OnRegisterComponent()
	{
		int num = 17;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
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
		span[num2] = (13, typeof(UUITexture));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetItem(2).SetUIActive(true);
		GetItem(0).SetUIActive(false);
		GetItem(3).SetUIActive(true);
		GetItem(1).SetUIActive(false);
		GetItem(10).SetUIActive(true);
		GetItem(9).SetUIActive(false);
	}

	protected override void OnBeforeDestroy()
	{
		if (Data != null)
		{
			Data.SetNodeToggleState = null;
		}
	}

	public void Refresh(RoverlikeTalentNodeData data)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Data.SetNodeToggleState = SetToggleState;
		bool flag = data.State == ERoverlikeTalentNodeState.Lock;
		bool uIActive = TreeData?.IsTalentCanUnlock(data) ?? false;
		GetItem(5).SetUIActive(flag);
		GetItem(6).SetUIActive(!flag);
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(12);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive);
		}
		UUIText text = GetText(14);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!flag);
		}
		if (!flag && text != null)
		{
			text.SetText($"{data.CurLevel}/{data.MaxLevel}", true);
		}
		Nullable currentLevelConfig = data.CurrentLevelConfig;
		object obj;
		RoverRogueTalentTree val;
		if (!currentLevelConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			val = currentLevelConfig.GetValueOrDefault();
			obj = val.Icon;
		}
		if (obj == null)
		{
			val = data.HeadConfig;
			obj = val.Icon;
		}
		string iconPath = (string)obj;
		RefreshIcon(iconPath, flag, 13, 7);
		RefreshIcon(iconPath, flag, 15, 16);
	}

	private void RefreshIcon(string iconPath, bool isLock, int texIndex, int sprIndex)
	{
		bool flag = iconPath.Contains("Atlas");
		UUITexture texture = GetTexture(texIndex);
		((UUIItem)texture).SetUIActive(!flag);
		UUISprite sprite = GetSprite(sprIndex);
		((UUIItem)sprite).SetUIActive(flag);
		if (flag)
		{
			SetSpriteByPath(iconPath, sprite, setSize: false);
		}
		else
		{
			SetTextureByPath(iconPath, texture);
		}
	}

	public UUIItem GetUpSolidLine()
	{
		return GetItem(2);
	}

	public UUIItem GetUpDashedLine()
	{
		return GetItem(0);
	}

	public UUIItem GetDownSolidLine()
	{
		return GetItem(3);
	}

	public UUIItem GetDownDashedLine()
	{
		return GetItem(1);
	}

	public UUIItem GetMidSolidLine()
	{
		return GetItem(10);
	}

	public UUIItem GetMidDashedLine()
	{
		return GetItem(9);
	}

	public List<UUIItem> GetAllLines()
	{
		return new List<UUIItem>
		{
			GetItem(2),
			GetItem(0),
			GetItem(3),
			GetItem(1),
			GetItem(10),
			GetItem(9)
		};
	}

	public void SetNodeActive(bool isActive)
	{
		GetItem(8).SetUIActive(isActive);
	}

	public void SetItemVisible(bool visible)
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(visible);
		}
	}

	private void OnClick(EToggleState toggleState)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		if (Data != null)
		{
			TreeData?.OnClickNode?.Invoke((int)toggleState == 1, Data);
		}
	}

	private void SetToggleState(bool isSelected, bool bFireEvent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(4).SetToggleState((EToggleState)(isSelected ? 1 : 0), bFireEvent, false, false);
	}
}
