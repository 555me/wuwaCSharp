using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BabelTowerLevelBuffItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int EntryButton = 0;

		public const int NoneItem = 1;

		public const int NotNoneItem = 2;

		public const int SelectBuffTipsText = 3;

		public const int BuffTexture = 4;

		public const int BuffName = 5;

		public const int BuffDesc = 6;

		public const int SwitchButton = 7;

		public const int LockItem = 8;
	}

	private int BuffId;

	public Action<int>? OnClickBtnCallBack;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetItem(8).SetUIActive(false);
	}

	private void OnClickButton()
	{
		OnClickBtnCallBack?.Invoke(BuffId);
	}

	public void RefreshItem(bool isInactive, int buffId)
	{
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		BuffId = buffId;
		GetItem(1).SetUIActive(isInactive || buffId == 0);
		GetItem(2).SetUIActive(!isInactive && buffId != 0);
		if (isInactive)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(3), "BabelBuffDisableTips");
			((UUISelectableComponent)GetButton(0)).SetSelfInteractive(false);
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "BabelBuffSelectTips");
		if (buffId != 0)
		{
			BabelTowerBuff babelTowerBuff = BabelTowerConfig.Instance.GetBabelTowerBuff(buffId);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), babelTowerBuff.NameText);
			LguiUtil.Instance.SetLocalTextNew(GetText(6), babelTowerBuff.DesText);
			SetTextureByPath(babelTowerBuff.Texture, GetTexture(4));
		}
	}
}
