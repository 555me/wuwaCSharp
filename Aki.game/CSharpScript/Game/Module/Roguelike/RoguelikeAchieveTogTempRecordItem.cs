using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeAchieveTogTempRecordItem : UiPanelBase
{
	private class EComponents
	{
		public const int ToggleItem = 0;

		public const int SprStateIcon = 1;

		public const int TxtRoleName = 2;

		public const int RoleAvatarItem = 3;

		public const int TexRole = 4;
	}

	private TTempRecordToggleStateChanged? OnToggleStateChanged;

	protected override void OnRegisterComponent()
	{
		int num = 5;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleItemClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SetUiActive(visibility: false);
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		SetRoleAvatarActive(isActive: false);
		SetToggleState(isSelected: false, fireEvent: false);
	}

	protected override void OnBeforeDestroy()
	{
		OnToggleStateChanged = null;
	}

	public void Refresh(RogueArchiveInfoData? archiveInfoData, bool isSaved)
	{
		if (archiveInfoData == null)
		{
			SetUiActive(visibility: false);
			SetToggleState(isSelected: false, fireEvent: false);
		}
		else
		{
			SetUiActive(visibility: true);
			RefreshStateIcon(isSaved);
			RefreshRoleAvatar(archiveInfoData);
		}
	}

	public void BindOnToggleStateChanged(TTempRecordToggleStateChanged callback)
	{
		OnToggleStateChanged = callback;
	}

	public void SetToggleState(bool isSelected, bool fireEvent)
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

	private void OnToggleItemClick(EToggleState state)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		OnToggleStateChanged?.Invoke(state);
	}

	private void RefreshStateIcon(bool isSaved)
	{
		string path = (isSaved ? RoguelikeAchieveDefine.RoguelikeAchieveUnSavedStateIconPath : RoguelikeAchieveDefine.RoguelikeAchieveSavedStateIconPath);
		SetSpriteByPath(path, GetSprite(1), setSize: false);
	}

	private void RefreshRoleAvatar(RogueArchiveInfoData archiveInfoData)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		int num = archiveInfoData.RoguelikeInfo?.RoleEntry.ConfigId ?? 0;
		if (num <= 0)
		{
			SetRoleAvatarActive(isActive: false);
			return;
		}
		RoleDataBase roguelikeRoleData = RoguelikeModel.Instance.GetRoguelikeRoleData(num);
		Nullable val = roguelikeRoleData?.GetRoleConfig();
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.RoleHeadIconCircle;
		}
		string text = (string)obj;
		if (roguelikeRoleData == null || !val.HasValue || string.IsNullOrEmpty(text))
		{
			SetRoleAvatarActive(isActive: false);
			return;
		}
		int roleSkinId = roguelikeRoleData.GetRoleSkinId();
		SetRoleAvatarActive(isActive: true);
		SetRoleSkinIcon(text, GetTexture(4), roleSkinId);
	}

	private void SetRoleAvatarActive(bool isActive)
	{
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(isActive);
		}
		UUITexture? texture = GetTexture(4);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(isActive);
		}
	}
}
