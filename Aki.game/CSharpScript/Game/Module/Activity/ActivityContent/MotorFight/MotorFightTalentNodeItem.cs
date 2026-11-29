using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightTalentNodeItem : UiPanelBase
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int PrePos1 = 1;

		public const int PrePos2 = 2;

		public const int PrePos3 = 3;

		public const int OutPos1 = 4;

		public const int OutPos2 = 5;

		public const int OutPos3 = 6;

		public const int SpriteLock = 7;

		public const int SpriteCanUnlock = 8;

		public const int SpriteUnlock = 9;

		public const int SpriteIcon = 10;

		public const int SpriteUp = 11;
	}

	public MotorFightTalentData? Data;

	public UUIItem? PreItem;

	public List<MotorFightTalentLine> LineComponentList = new List<MotorFightTalentLine>();

	public UUIItem? GridPanelItem;

	public Action<MotorFightTalentNodeItem> OnClickCallback = (MotorFightTalentNodeItem motorFightTalentNodeItem) =>
	{
	};

	public MotorFightTalentNodeItem(UUIItem parent, MotorFightTalentData data, UUIItem gridPanelItem)
	{
		Data = data;
		PreItem = parent;
		GridPanelItem = gridPanelItem;
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (0, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	public void Refresh(MotorFightTalentData? data = null)
	{
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		Data = data ?? Data;
		MotorFightActivityData motorFightActivityData = MotorFightController.Instance.GetMotorFightActivityData();
		Span<int> preNode = Data.PreNode;
		int i;
		for (i = 0; i < preNode.Length; i++)
		{
			int offset = motorFightActivityData.GetMotorFightTalentData(preNode[i]).Row - Data.Row;
			UUIItem prePosItem = GetPrePosItem(offset);
			if (LineComponentList.Count <= i || LineComponentList[i] == null)
			{
				UniTaskExtensions.ContinueWith<AActor>(LguiUtil.Instance.LoadPrefabByResourceIdAsync("UiItem_MotorFightTogLine", prePosItem, null, (EResourceLoadPriority)100), (Action<AActor>)((AActor prefab) =>
				{
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_0036: Unknown result type (might be due to invalid IL or missing references)
					if (prefab != null)
					{
						MotorFightTalentLine component = new MotorFightTalentLine();
						UniTaskExtensions.ContinueWith(component.CreateThenShowByActorAsync(prefab), (Action)(() =>
						{
							component.Refresh(Data.IsUnLock);
						}));
						if (LineComponentList.Count <= i)
						{
							int num = i - LineComponentList.Count + 1;
							for (int num2 = 0; num2 < num; num2++)
							{
								LineComponentList.Add(null);
							}
						}
						LineComponentList[i] = component;
					}
				}));
			}
			else
			{
				LineComponentList[i].Refresh(Data.IsUnLock);
			}
		}
		bool flag = motorFightActivityData.GetTalentCoinNum() >= Data.Cost;
		bool flag2 = motorFightActivityData.IsPreNodeAllUnlock(Data);
		UUISprite sprite = GetSprite(10);
		SetSpriteByPath(Data.Icon, sprite, setSize: false);
		bool flag3 = !Data.IsUnLock;
		Nullable val = ((UUIItem)sprite).changeColor;
		((UUIItem)sprite).SetChangeColor(flag3, ref val);
		bool flag4 = (flag2 && Data.IsFinishPreCondition) & flag;
		((UUIItem)GetSprite(7)).SetUIActive(!flag4 && !Data.IsUnLock);
		((UUIItem)GetSprite(8)).SetUIActive(flag4 && !Data.IsUnLock);
		((UUIItem)GetSprite(11)).SetUIActive(flag4 && !Data.IsUnLock);
		((UUIItem)GetSprite(9)).SetUIActive(Data.IsUnLock);
		if (motorFightActivityData.SelectedTalentNodeId == Data.Id)
		{
			OnClickCallback(this);
		}
	}

	public UUIItem GetPrePosItem(int offset)
	{
		if (offset > 0)
		{
			return GetItem(3);
		}
		if (offset < 0)
		{
			return GetItem(1);
		}
		return GetItem(2);
	}

	private void OnToggleClick(EToggleState _)
	{
		if (OnClickCallback != null)
		{
			OnClickCallback(this);
		}
	}

	public void SetToggleState(EToggleState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState(state, false, false, false);
	}
}
