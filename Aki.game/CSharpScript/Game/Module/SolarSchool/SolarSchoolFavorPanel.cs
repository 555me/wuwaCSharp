using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolFavorPanel : UiPanelBase
{
	private class EComponents
	{
		public const int BtnHelp = 0;

		public const int TxtName = 1;

		public const int PnlBar = 2;

		public const int SldFavor = 3;

		public const int TxtValue = 4;

		public const int PnlLock = 5;

		public const int PnlAffinityRedPoint = 6;

		public const int PnlUnlock = 7;

		public const int TextureFavorLevelIcon = 8;
	}

	private Action<int>? HelpCallback;

	private int RoleId;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISliderComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnHelpClick));
		BtnBindInfo = list2;
	}

	public void SetHelpCallback(Action<int> callback)
	{
		HelpCallback = callback;
	}

	public void SetRole(int roleId, bool showAffinityRedPoint)
	{
		RoleId = roleId;
		SetUiActive(roleId != 0);
		if (roleId != 0)
		{
			UUIItem? item = GetItem(6);
			if (item != null)
			{
				item.SetUIActive(showAffinityRedPoint);
			}
			SolarSchoolFriendData friendData = SolarSchoolGamePlayModel.Instance.FriendData;
			bool flag = friendData.IsRoleUnlocked(roleId);
			bool flag2 = flag && friendData.IsFavorFrozen(roleId);
			bool flag3 = !flag | flag2;
			UUIItem? item2 = GetItem(5);
			if (item2 != null)
			{
				item2.SetUIActive(flag3);
			}
			UUIItem? item3 = GetItem(7);
			if (item3 != null)
			{
				item3.SetUIActive(!flag3);
			}
			UUIItem? item4 = GetItem(2);
			if (item4 != null)
			{
				item4.SetUIActive(!friendData.IsFavorLevelMaxed(roleId));
			}
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText(friendData.GetFavorLevelText(roleId), true);
			}
			int favor = friendData.GetFavor(roleId);
			int currentLevelFavorCap = friendData.GetCurrentLevelFavorCap(roleId);
			LguiUtil.Instance.TrySetLocalTextNew(GetText(4), "SolarSchool_HaoganNum", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { favor, currentLevelFavorCap }));
			UUISliderComponent? slider = GetSlider(3);
			if (slider != null)
			{
				slider.SetValue((currentLevelFavorCap <= 0) ? 0f : ((float)favor / (float)currentLevelFavorCap), false);
			}
			SetFavorStateIcon(roleId);
			SetFavorLevelIcon(roleId);
		}
	}

	private void SetFavorStateIcon(int roleId)
	{
		int favorLevel = SolarSchoolGamePlayModel.Instance.FriendData.GetFavorLevel(roleId);
		string text = ((favorLevel > 0) ? SolarSchoolPopupData.GetFavorLevelIcon(favorLevel, ESolarSchoolFavorIconSize.Small) : string.Empty);
		if (!string.IsNullOrEmpty(text))
		{
			SetTextureByPath(text, GetTexture(8));
		}
	}

	private void SetFavorLevelIcon(int roleId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		int favorLevel = SolarSchoolGamePlayModel.Instance.FriendData.GetFavorLevel(roleId);
		Nullable roleFavorLevel = SolarSchoolConfig.Instance.GetRoleFavorLevel(roleId, favorLevel);
		object obj;
		if (!roleFavorLevel.HasValue)
		{
			obj = null;
		}
		else
		{
			SolarSchoolRoleFavorLevel valueOrDefault = roleFavorLevel.GetValueOrDefault();
			obj = valueOrDefault.IconPath;
		}
		string text = (string)obj;
		bool flag = !string.IsNullOrEmpty(text);
		UUITexture? texture = GetTexture(8);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(flag);
		}
		if (flag)
		{
			SetTextureByPath(text, GetTexture(8));
		}
	}

	private void OnHelpClick()
	{
		if (RoleId != 0)
		{
			HelpCallback?.Invoke(RoleId);
		}
	}
}
