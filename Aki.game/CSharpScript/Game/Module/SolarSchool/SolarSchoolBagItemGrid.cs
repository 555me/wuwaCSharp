using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolBagItemGrid : GridProxyAbstract<SolarSchoolBagItemData>
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int TexIcon = 1;

		public const int TxtNum = 2;

		public const int PnlRecommend = 3;
	}

	private SolarSchoolBagItemData? Data;

	private LevelSequencePlayer? LevelSequencePlayer;

	private float DefaultWidth;

	private int CollapsedItemId;

	public Action<SolarSchoolBagItemData>? ClickCallback { get; set; }

	public int GiftRoleId { get; set; }

	public bool IsPlayingUsedSequence { get; private set; }

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleStateChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIItem? rootItem = RootItem;
		DefaultWidth = ((rootItem != null) ? rootItem.GetWidth() : 0f);
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	public void PlayUsedSequence()
	{
		CollapsedItemId = Data?.ItemId ?? 0;
		IsPlayingUsedSequence = true;
		LevelSequencePlayer?.PlayOrReplaySequenceByName("Use");
	}

	public override void Refresh(SolarSchoolBagItemData data, bool isSelected, int gridIndex)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		RestoreCollapsedWidth(data.ItemId);
		Data = data;
		SolarSchoolItem val = data.Config;
		SetTextureByPath(val.Icon, GetTexture(1));
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.SetText(data.Count.ToString(), true);
		}
		Nullable val2 = ((GiftRoleId > 0) ? SolarSchoolConfig.Instance.GetItem(data.ItemId) : ((Nullable)null));
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			int uIActive;
			if (val2.HasValue)
			{
				val = val2.Value;
				uIActive = ((Array.IndexOf(val.GetFavorRoleListArray(), GiftRoleId) >= 0) ? 1 : 0);
			}
			else
			{
				uIActive = 0;
			}
			item.SetUIActive((byte)uIActive != 0);
		}
		SetSelectedState(isSelected);
	}

	public override void Clear()
	{
		Data = null;
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public override object GetKey(SolarSchoolBagItemData data, int displayIndex)
	{
		return data.ItemId;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetSelectedState(selected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetSelectedState(selected: false);
	}

	private void OnToggleStateChanged(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1 && Data.HasValue)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
			ClickCallback?.Invoke(Data.Value);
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

	private void RestoreCollapsedWidth(int newItemId)
	{
		if (CollapsedItemId != 0 && CollapsedItemId != newItemId)
		{
			CollapsedItemId = 0;
			UUIItem? rootItem = RootItem;
			if (rootItem != null)
			{
				rootItem.SetWidth(DefaultWidth);
			}
		}
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (!(sequenceName != "Use") && IsPlayingUsedSequence)
		{
			IsPlayingUsedSequence = false;
			EventSystem.Instance.Emit(EEventName.SolarSchoolBagGridSequenceEnd);
		}
	}
}
