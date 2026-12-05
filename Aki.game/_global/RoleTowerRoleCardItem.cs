using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerRoleCardItem : GridProxyAbstract<RoleTowerRoleCardData>
{
	private static class EChildType
	{
		public const int TogItem = 0;

		public const int TexRoleAvatar = 1;

		public const int TexRoleAvatarShadow = 2;

		public const int PnlWinState = 3;

		public const int PnlRecordState = 4;

		public const int PnlLockState = 5;

		public const int TexRoleAvatar2 = 6;

		public const int PnlRedDot = 7;

		public const int SprNor = 8;

		public const int SprHold = 9;

		public const int SprPress = 10;
	}

	private int LevelId;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIExtendToggle)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIItem)),
			(8, typeof(UUISprite)),
			(9, typeof(UUISprite)),
			(10, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action<EToggleState>(OnClickTog)) };
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	public override void Refresh(RoleTowerRoleCardData data, bool isSelected, int gridIndex)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		LevelId = data.LevelId;
		Nullable levelCfg = RoleTowerModel.Instance.GetLevelCfg(LevelId);
		RoleTowerLevelData? levelState = RoleTowerModel.Instance.GetLevelState(LevelId);
		bool flag = levelState?.IsUnlock ?? false;
		bool uIActive = levelState?.IsAllPass ?? false;
		bool uIActive2 = levelState?.HasSave ?? false;
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
		RefreshAvatar(levelCfg, flag);
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive2);
		}
		UUIItem? item3 = GetItem(5);
		if (item3 != null)
		{
			item3.SetUIActive(!flag);
		}
		UUIItem? item4 = GetItem(7);
		if (item4 != null)
		{
			item4.SetUIActive(ActivityRoleTowerController.Instance.Data?.HasNewLevelRedDot(LevelId) ?? false);
		}
		RefreshLockColor(!flag);
	}

	private void RefreshLockColor(bool isLock)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			bool flag = isLock;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag, ref val);
		}
		UUISprite sprite = GetSprite(8);
		if (sprite != null)
		{
			bool flag2 = isLock;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag2, ref val);
		}
		UUISprite sprite2 = GetSprite(9);
		if (sprite2 != null)
		{
			bool flag3 = isLock;
			Nullable val = ((UUIItem)sprite2).changeColor;
			((UUIItem)sprite2).SetChangeColor(flag3, ref val);
		}
		UUISprite sprite3 = GetSprite(10);
		if (sprite3 != null)
		{
			bool flag4 = isLock;
			Nullable val = ((UUIItem)sprite3).changeColor;
			((UUIItem)sprite3).SetChangeColor(flag4, ref val);
		}
	}

	private void RefreshAvatar(Nullable levelCfg, bool isUnlock)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		UUITexture texture2 = GetTexture(6);
		UUITexture texture3 = GetTexture(2);
		if (!levelCfg.HasValue || texture == null || texture2 == null)
		{
			return;
		}
		RoleTowerLevel value = levelCfg.Value;
		string roleTowerLevelIcon = value.RoleTowerLevelIcon;
		if (string.IsNullOrEmpty(roleTowerLevelIcon))
		{
			((UUIItem)texture).SetUIActive(false);
			((UUIItem)texture2).SetUIActive(false);
			if (texture3 != null)
			{
				((UUIItem)texture3).SetUIActive(false);
			}
			return;
		}
		((UUIItem)texture).SetUIActive(true);
		((UUIItem)texture2).SetUIActive(true);
		SetTextureByPath(roleTowerLevelIcon, texture);
		SetTextureByPath(roleTowerLevelIcon, texture2);
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(true);
			SetTextureByPath(roleTowerLevelIcon, texture3);
		}
	}

	private void OnClickTog(EToggleState check)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)check == 1)
		{
			ScrollViewDelegate?.SelectGridProxy(GridIndex, DisplayIndex, fireEvent: false);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		ActivityRoleTowerController.Instance.Data?.MarkNewLevelRead(LevelId);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		RoleTowerModel.Instance.SelectLevel(LevelId);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public override object GetKey(RoleTowerRoleCardData data, int displayIndex)
	{
		return data.LevelId;
	}
}
