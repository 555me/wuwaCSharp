using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightRoleItem : GridProxyAbstract<MotorFightRoleData>
{
	private class EComponents
	{
		public const int ToggleRoot = 0;

		public const int ItemBgLockPanel = 1;

		public const int ItemLockPanel = 2;

		public const int ItemBgUnlockPanel = 3;

		public const int ItemUnlockPanel = 4;

		public const int TextureRole = 5;

		public const int SpriteSelected = 6;

		public const int TextureLock = 7;

		public const int SpriteRecommend = 8;

		public const int SpriteNumber = 9;

		public const int ItemRedDot = 10;
	}

	public readonly List<string> numberList = new List<string> { "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity31/MotorcycleBattle/SelectRole/SP_SelectRoleNum01.SP_SelectRoleNum01", "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity31/MotorcycleBattle/SelectRole/SP_SelectRoleNum02.SP_SelectRoleNum02", "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity31/MotorcycleBattle/SelectRole/SP_SelectRoleNum03.SP_SelectRoleNum03", "/Game/Aki/UI/UIResources/UiActivity/Atlas/Activity31/MotorcycleBattle/SelectRole/SP_SelectRoleNum04.SP_SelectRoleNum04" };

	private MotorFightRoleData Data;

	public List<int> RecommendRoleIds = new List<int>();

	public Action<MotorFightRoleData> OnToggleClickCallback = (MotorFightRoleData data) =>
	{
	};

	public Func<int, bool> IsSelected = (int roleId) => false;

	protected override void OnRegisterComponent()
	{
		int num = 11;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUISprite));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(MotorFightRoleData data, bool isSelected, int gridIndex)
	{
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!data.IsUnLock);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(!data.IsUnLock);
		}
		UUITexture? texture = GetTexture(7);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!data.IsUnLock);
		}
		UUIItem? item3 = GetItem(3);
		if (item3 != null)
		{
			item3.SetUIActive(data.IsUnLock);
		}
		UUIItem? item4 = GetItem(4);
		if (item4 != null)
		{
			item4.SetUIActive(data.IsUnLock);
		}
		string text = (data.IsUnLock ? "ffffffff" : "2e403c7f");
		UUITexture? texture2 = GetTexture(5);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetColor(FColor.FromHex(text));
		}
		SetTextureByPath(data.RoleTexture, GetTexture(5));
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(IsSelected(data.Id));
		}
		bool uIActive = false;
		foreach (int recommendRoleId in RecommendRoleIds)
		{
			if (recommendRoleId == data.Id)
			{
				uIActive = true;
				break;
			}
		}
		UUISprite? sprite2 = GetSprite(8);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(uIActive);
		}
		SetSpriteByPath(numberList[gridIndex], GetSprite(9), setSize: false);
		UUIItem? item5 = GetItem(10);
		if (item5 != null)
		{
			item5.SetUIActive(data.HasRedDot);
		}
	}

	public void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		Data.ReadRedDot();
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		string text = (Data.IsUnLock ? "ffffffff" : "2e403cff");
		UUITexture? texture = GetTexture(5);
		if (texture != null)
		{
			((UUIItem)texture).SetColor(FColor.FromHex(text));
		}
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		string text = (Data.IsUnLock ? "ffffffff" : "2e403c7f");
		UUITexture? texture = GetTexture(5);
		if (texture != null)
		{
			((UUIItem)texture).SetColor(FColor.FromHex(text));
		}
		SetToggleState(state: false);
	}

	private void OnToggleClick(EToggleState _)
	{
		OnToggleClickCallback(Data);
	}

	public override object GetKey(MotorFightRoleData data, int displayIndex)
	{
		return data.Id;
	}
}
