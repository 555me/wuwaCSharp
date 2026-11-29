using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerLoadingBuffInfoPanel : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void Refresh(int buffId, int round, bool isAssistance = false)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		if (buffId <= 0)
		{
			SetUiActive(visibility: false);
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "WheelTower_TeamSelectTab", new _003C_003Ez__ReadOnlySingleElementList<object>(round + 1));
		SetUiActive(visibility: true);
		Nullable buffConfigById = WheelTowerConfig.Instance.GetBuffConfigById(buffId);
		if (buffConfigById.HasValue)
		{
			NewTowerBuff value = buffConfigById.Value;
			SetTextureShowUntilLoaded(value.Icon, GetTexture(1));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(3);
			value = buffConfigById.Value;
			instance.SetLocalTextNew(text, value.Name);
			LguiUtil.Instance.SetLocalTextNew(GetText(2), isAssistance ? "NewTower_SPBUFF" : "NewTower_NomalBUFF");
			RefreshBuffBg(isAssistance);
		}
	}

	private void RefreshBuffBg(bool isAssistance)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		UUITexture? texture = GetTexture(5);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(!isAssistance);
		}
		UUISprite? sprite = GetSprite(6);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(isAssistance);
		}
		UUITexture texture2 = GetTexture(1);
		if (texture2 != null)
		{
			bool flag = isAssistance;
			Nullable val = ((UUIItem)texture2).changeColor;
			((UUIItem)texture2).SetChangeColor(flag, ref val);
		}
	}
}
