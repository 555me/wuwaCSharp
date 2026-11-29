using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolTogItem : GridProxyAbstract<SolarSchoolTogItemData>
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int SprIcon = 1;

		public const int TxtL = 2;

		public const int TxtLevel = 3;

		public const int TxtTips = 4;

		public const int ItemTag = 5;

		public const int TxtTag = 6;

		public const int PnlLevel = 7;

		public const int RecommendItem = 11;
	}

	private const int SortOrderNormal = 0;

	private const int SortOrderAboveMask = 1;

	private SolarSchoolTogItemData? Data;

	private ULGUICanvas? Canvas;

	private bool IsAboveMask;

	public Action<SolarSchoolTogItemData>? ClickCallback { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AActor? rootActor = GetRootActor();
		UActorComponent obj = ((rootActor != null) ? rootActor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(ULGUICanvas.StaticClass())) : null);
		Canvas = (ULGUICanvas?)(object)((obj is ULGUICanvas) ? obj : null);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)(() => !IsAboveMask));
		}
	}

	public override void Refresh(SolarSchoolTogItemData data, bool isSelected, int gridIndex)
	{
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		SetAboveMask(above: false);
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(data.Text, true);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.SetText(data.LockHint, true);
		}
		UUIText? text3 = GetText(4);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(!string.IsNullOrEmpty(data.LockHint));
		}
		TrySetSpriteByPath(data.IconPath, GetSprite(1), setSize: false);
		bool flag = data.Level > 0;
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(flag);
		}
		if (flag)
		{
			UUIText? text4 = GetText(3);
			if (text4 != null)
			{
				text4.SetText(data.Level.ToString(), true);
			}
		}
		string occupyTagText = SolarSchoolUtils.GetOccupyTagText(data.OccupySlot);
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(!string.IsNullOrEmpty(occupyTagText));
		}
		UUIText? text5 = GetText(6);
		if (text5 != null)
		{
			text5.SetText(occupyTagText, true);
		}
		UUIItem? item3 = GetItem(11);
		if (item3 != null)
		{
			int uIActive;
			if (data.BehaviorId != 0)
			{
				Nullable currentLevelRow = SolarSchoolGamePlayModel.Instance.PlayerData.GetCurrentLevelRow(data.BehaviorId);
				if (!currentLevelRow.HasValue)
				{
					uIActive = 0;
				}
				else
				{
					SolarSchoolBehavior valueOrDefault = currentLevelRow.GetValueOrDefault();
					uIActive = (valueOrDefault.IsRecommend ? 1 : 0);
				}
			}
			else
			{
				uIActive = 0;
			}
			item3.SetUIActive((byte)uIActive != 0);
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(data.CanClick);
		}
		SetSelectedState(isSelected);
	}

	public override void Clear()
	{
		Data = null;
		SetAboveMask(above: false);
	}

	public UUIItem? GetGuideTogItem()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return null;
		}
		return ((ULGUIBehaviour)extendToggle).GetRootComponent();
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelectedState(selected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetAboveMask(above: false);
		SetSelectedState(selected: false);
	}

	public void SetAboveMask(bool above)
	{
		IsAboveMask = above;
		ULGUICanvas? canvas = Canvas;
		if (canvas != null)
		{
			canvas.SetSortOrder(above ? 1 : 0, true);
		}
	}

	private void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data != null && Data.CanClick)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
			ClickCallback?.Invoke(Data);
		}
	}

	private void SetSelectedState(bool selected)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)(selected ? 1 : 0), false, false, false);
		}
	}
}
