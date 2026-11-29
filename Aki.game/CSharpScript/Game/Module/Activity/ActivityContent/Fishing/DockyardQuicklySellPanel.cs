using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardQuicklySellPanel : UiPanelBase
{
	private class EComponentDefine
	{
		public const int PriceText = 0;

		public const int PriceIcon = 1;

		public const int ConfirmBtn = 2;

		public const int ConditionItem = 3;

		public const int ConditionText = 4;

		public const int CloseBtn = 5;
	}

	public Action ConfirmBtnClick;

	public Action CloseBtnClick;

	protected LevelSequencePlayer SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, ConfirmBtnClick);
		num++;
		span2[num] = (5, CloseBtnClick);
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer.BindSequenceCloseEvent((string eventName) =>
		{
			if (eventName == "Close")
			{
				SetActive(visibility: false);
			}
		});
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer.Clear();
	}

	public void SetPanelVisible(bool bVisible)
	{
		if (bVisible)
		{
			SequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
			SequencePlayer.PlaySequencePurely("Start");
			SetActive(visibility: true);
		}
		else
		{
			SequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
			SequencePlayer.PlaySequencePurely("Close");
		}
	}

	public void RefreshPanel(int price, EBackpackQuicklySellType sellType)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		bool flag = sellType == EBackpackQuicklySellType.Full;
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(flag);
		}
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(price.ToString(), true);
		}
		SetItemIcon(GetTexture(1), 27);
		if (!flag)
		{
			switch (sellType)
			{
			case EBackpackQuicklySellType.RangeError:
				LguiUtil.Instance.SetLocalTextNew(GetText(4), "Fishing_ShapeNotMatch");
				break;
			case EBackpackQuicklySellType.ItemError:
				LguiUtil.Instance.SetLocalTextNew(GetText(4), "Fishing_ShapeCantSell");
				break;
			}
		}
	}
}
