using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerSmallBuffItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnBtnClick));
		BtnBindInfo = list2;
	}

	public void Refresh(int buffId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		bool flag = buffId > 0;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(2);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		RefreshBuffBg(WheelTowerModel.Instance.IsSpecialBuff(buffId));
		if (flag)
		{
			Nullable buffConfigById = WheelTowerConfig.Instance.GetBuffConfigById(buffId);
			if (buffConfigById.HasValue)
			{
				NewTowerBuff value = buffConfigById.Value;
				SetTextureByPath(value.Icon, GetTexture(3));
			}
		}
	}

	private void RefreshBuffBg(bool isAssistance)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(4);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!isAssistance);
		}
		UUISprite? sprite = GetSprite(5);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isAssistance);
		}
		UUITexture texture2 = GetTexture(3);
		if (texture2 != null)
		{
			bool flag = isAssistance;
			Nullable val = ((UUIItem)texture2).changeColor;
			((UUIItem)texture2).SetChangeColor(flag, ref val);
		}
	}

	private void OnBtnClick()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerBuffSelectView, 32);
	}
}
