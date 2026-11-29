using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerBuffItem : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(ClickAction));
		num++;
		span2[num] = (1, new Action(ClickAction));
		BtnBindInfo = list2;
	}

	public void Refresh(int buffId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		bool flag = buffId > 0;
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(flag);
			}
		}
		UUIButtonComponent? button2 = GetButton(0);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(!flag);
			}
		}
		if (!flag)
		{
			return;
		}
		Nullable buffConfigById = WheelTowerConfig.Instance.GetBuffConfigById(buffId);
		if (buffConfigById.HasValue)
		{
			UUIText? text = GetText(3);
			NewTowerBuff value;
			if (text != null)
			{
				value = buffConfigById.Value;
				text.ShowTextNew(value.Name);
			}
			value = buffConfigById.Value;
			SetTextureByPath(value.Icon, GetTexture(2));
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text2 = GetText(4);
			value = buffConfigById.Value;
			string desc = value.Desc;
			value = buffConfigById.Value;
			instance.SetLocalTextNew(text2, desc, value.DescParam());
		}
	}

	private void ClickAction()
	{
		UiManager.Instance.OpenView(EUiViewName.WheelTowerBuffSelectView);
	}
}
