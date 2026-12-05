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
		int num = 4;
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
		ComponentRegisterInfos = list;
	}

	public void Refresh(int buffId, int round)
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
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "WheelTower_FixedBuffDesc");
		}
	}
}
