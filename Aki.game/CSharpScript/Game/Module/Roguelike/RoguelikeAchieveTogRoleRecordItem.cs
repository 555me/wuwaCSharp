using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveTogRoleRecordItem : GridProxyAbstract<RoguelikeAchieveSlotData>
{
	private class EComponents
	{
		public const int ToggleItem = 0;

		public const int TxtNum = 1;

		public const int RoleAvatarItem = 2;

		public const int TexRole = 3;
	}

	private RoguelikeAchieveSlotData? SlotData;

	private Action<RoguelikeAchieveSlotData, int, EToggleState>? OnToggleStateChanged;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleItemClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(RoguelikeAchieveSlotData data, bool isSelected, int gridIndex)
	{
		SlotData = data;
		RefreshSlotIndex(data);
		RefreshRoleAvatar(data);
		SetToggleState(isSelected, fireEvent: false);
	}

	protected override void OnStart()
	{
		SetRoleAvatarActive(isActive: false);
		SetToggleState(isSelected: false, fireEvent: false);
	}

	protected override void OnBeforeDestroy()
	{
		SlotData = null;
		OnToggleStateChanged = null;
	}

	public void BindOnToggleStateChanged(Action<RoguelikeAchieveSlotData, int, EToggleState> callback)
	{
		OnToggleStateChanged = callback;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(isSelected: true, fireEvent);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(isSelected: false, fireEvent);
	}

	private void OnToggleItemClick(EToggleState state)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		if (SlotData != null)
		{
			OnToggleStateChanged?.Invoke(SlotData, GridIndex, state);
		}
	}

	private void RefreshSlotIndex(RoguelikeAchieveSlotData data)
	{
		int? num = data.ArchiveInfoData?.ShowIndex;
		if (!num.HasValue || num <= 0)
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText("", true);
			}
		}
		else
		{
			UUIText? text2 = GetText(1);
			if (text2 != null)
			{
				text2.SetText(num.Value.ToString().PadLeft(2, '0'), true);
			}
		}
	}

	private void RefreshRoleAvatar(RoguelikeAchieveSlotData data)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		int valueOrDefault = (data.ArchiveInfoData?.RoguelikeInfo?.RoleEntry.ConfigId).GetValueOrDefault();
		if (valueOrDefault <= 0)
		{
			SetRoleAvatarActive(isActive: false);
			return;
		}
		RoleDataBase roguelikeRoleData = RoguelikeModel.Instance.GetRoguelikeRoleData(valueOrDefault);
		Nullable val = roguelikeRoleData?.GetRoleConfig();
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault2 = val.GetValueOrDefault();
			obj = valueOrDefault2.RoleHeadIconCircle;
		}
		string text = (string)obj;
		if (roguelikeRoleData == null || !val.HasValue || string.IsNullOrEmpty(text))
		{
			SetRoleAvatarActive(isActive: false);
			return;
		}
		int roleSkinId = roguelikeRoleData.GetRoleSkinId();
		SetRoleAvatarActive(isActive: true);
		SetRoleSkinIcon(text, GetTexture(3), roleSkinId);
	}

	private void SetToggleState(bool isSelected, bool fireEvent)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce(val, fireEvent, false, false);
		}
	}

	private void SetRoleAvatarActive(bool isActive)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(isActive);
		}
		UUITexture? texture = GetTexture(3);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(isActive);
		}
	}
}
