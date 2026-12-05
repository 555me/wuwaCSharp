using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Sheriff.View.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Sheriff.View;

public class SheriffShowClueViewPanel : UiPanelBase
{
	private static class EPanelDefine
	{
		public const int BtnPageArrowRight = 0;

		public const int BtnPageArrowLeft = 1;

		public const int TexIcon = 2;

		public const int TxtLock = 3;

		public const int PanelPage = 4;

		public const int ItemPoint = 5;

		public const int TxtName = 6;

		public const int TxtInfo = 7;

		public const int BtnBackB2 = 8;
	}

	public Action? CloseCallBack;

	protected int CurIndex;

	protected LevelSequencePlayer LevelSequencePlayer;

	private GenericLayout<SheriffMainCluePagePoint, bool>? PagePointLayout;

	protected List<int> DataList;

	public SheriffShowClueViewPanel(List<int> dataList, int? inputClue = null)
	{
		DataList = dataList;
		if (inputClue.HasValue && inputClue.Value != 0)
		{
			CurIndex = DataList.IndexOf(inputClue.Value);
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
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
		span[num2] = (4, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 3;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtnPageRight));
		num++;
		span2[num] = (1, new Action(OnClickBtnPageLeft));
		num++;
		span2[num] = (8, new Action(OnClickBtnBackB2));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		PagePointLayout = new GenericLayout<SheriffMainCluePagePoint, bool>((UUILayoutBase)(object)GetHorizontalLayout(4), CreatePagePointItem);
	}

	protected override void OnBeforeShow()
	{
		LevelSequencePlayer.PlayOrReplaySequenceByName("Start");
		if (CurIndex <= 0)
		{
			for (int i = 0; i < DataList.Count; i++)
			{
				if (DataList[i] != 0)
				{
					CurIndex = i;
					break;
				}
			}
		}
		List<bool> list = new List<bool>();
		for (int j = 0; j < DataList.Count; j++)
		{
			list.Add(j == CurIndex);
		}
		PagePointLayout.RefreshByData(list);
		RefreshClueDetail();
	}

	protected void RefreshClueDetail()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		if (DataList.Count != 0)
		{
			LevelSequencePlayer.PlayOrReplaySequenceByName("Switch");
			bool uIActive = CurIndex > 0;
			bool uIActive2 = CurIndex < DataList.Count - 1;
			UUIButtonComponent? button = GetButton(0);
			if (button != null)
			{
				((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive2);
			}
			UUIButtonComponent? button2 = GetButton(1);
			if (button2 != null)
			{
				((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(uIActive);
			}
			int num = DataList[CurIndex];
			((UUIItem)GetTexture(2)).SetUIActive(num != 0);
			((UUIItem)GetText(3)).SetUIActive(num == 0);
			FColor changeColor = ((UUIItem)GetText(6)).changeColor;
			UUIText? text = GetText(6);
			bool flag = num != 0;
			Nullable val = changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
			if (num == 0)
			{
				GetText(6).ShowTextNew("Inference_Desc_6");
				GetText(7).ShowTextNew("Inference_Desc_7");
				return;
			}
			SheriffClue value = SheriffConfig.Instance.GetClueConfigById(DataList[CurIndex]).Value;
			SetTextureByPath(value.Icon, GetTexture(2));
			GetText(6).ShowTextNew(value.Name);
			GetText(7).ShowTextNew(value.Desc);
		}
	}

	private SheriffMainCluePagePoint CreatePagePointItem()
	{
		return new SheriffMainCluePagePoint();
	}

	private void OnClickBtnPageRight()
	{
		if (CurIndex < DataList.Count - 1)
		{
			CurIndex++;
			List<bool> list = new List<bool>();
			for (int i = 0; i < DataList.Count; i++)
			{
				list.Add(i == CurIndex);
			}
			PagePointLayout.RefreshByData(list);
			RefreshClueDetail();
		}
	}

	private void OnClickBtnPageLeft()
	{
		if (CurIndex > 0)
		{
			CurIndex--;
			List<bool> list = new List<bool>();
			for (int i = 0; i < DataList.Count; i++)
			{
				list.Add(i == CurIndex);
			}
			PagePointLayout.RefreshByData(list);
			RefreshClueDetail();
		}
	}

	private void OnClickBtnBackB2()
	{
		CloseCallBack?.Invoke();
	}
}
