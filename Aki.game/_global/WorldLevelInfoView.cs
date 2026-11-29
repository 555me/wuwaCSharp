using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WorldLevelInfoView : UiTickViewBase
{
	private bool ShowInteractCd;

	private int? ConditionLevel;

	private int? WorldLevelChangeCd;

	public bool CanShowInteractCd
	{
		get
		{
			return ShowInteractCd;
		}
		set
		{
			if (ShowInteractCd != value)
			{
				ShowInteractCd = value;
				GetItem(8).SetUIActive(!ShowInteractCd && WorldLevelModel.Instance.OriginWorldLevel >= ConditionLevel);
				GetItem(4).SetUIActive(ShowInteractCd);
			}
		}
	}

	public WorldLevelInfoView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnWorldLevelBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		WorldLevelChangeCd = WorldLevelConfig.Instance.GetCommonValue("world_level_change_cd");
		ConditionLevel = WorldLevelConfig.Instance.GetCommonValue("world_level_change_conditon_level");
		GetItem(3).SetUIActive(true);
		GetItem(8).SetUIActive(true);
		SetTitleText();
		SetDescribeText();
		InitInteractNode();
	}

	protected override void OnTick(float delta)
	{
		UpdateInteract();
	}

	private void SetTitleText()
	{
		GetText(0).SetText(WorldLevelModel.Instance.WorldLevelMultilingualText, true);
	}

	private void SetDescribeText()
	{
		string textById = TextConfig.Instance.GetTextById("WorldLevelIntro");
		GetText(2).SetText(textById, true);
	}

	private void InitInteractNode()
	{
		int interactTimeToLast = GetInteractTimeToLast();
		bool flag = Math.Max(WorldLevelChangeCd.Value - interactTimeToLast, 0) > 0;
		if ((WorldLevelModel.Instance.OriginWorldLevel < ConditionLevel) | flag)
		{
			GetItem(8).SetUIActive(false);
		}
		else
		{
			UpdateInteract();
		}
	}

	private void UpdateInteract()
	{
		int interactTimeToLast = GetInteractTimeToLast();
		int num = Math.Max(WorldLevelChangeCd.Value - interactTimeToLast, 0);
		CanShowInteractCd = num > 0;
		if (CanShowInteractCd)
		{
			GetText(6).SetText(ShopUtils.FormatTime(num), true);
			return;
		}
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		int originWorldLevel = WorldLevelModel.Instance.OriginWorldLevel;
		string text = "";
		if (curWorldLevel == originWorldLevel)
		{
			WorldLevelModel.Instance.WorldLevelChangeTarget = curWorldLevel - 1;
			text = TextConfig.Instance.GetTextById("WorldLevelDown");
		}
		else if (curWorldLevel < originWorldLevel)
		{
			WorldLevelModel.Instance.WorldLevelChangeTarget = curWorldLevel + 1;
			text = TextConfig.Instance.GetTextById("WorldLevelRestore");
		}
		GetText(7).SetText(text, true);
	}

	private int GetInteractTimeToLast()
	{
		return (int)TimeUtil.Instance.GetServerTime() - WorldLevelModel.Instance.LastChangeWorldLevelTimeStamp;
	}

	private void OnWorldLevelBtnClick()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			ScrollingTipsController.Instance.ShowTipsById("OnlineCantChangeLevel");
			return;
		}
		UiManager.Instance.CloseView(EUiViewName.WorldLevelInfoView);
		if (!UiManager.Instance.IsViewShow(EUiViewName.WorldLevelChangeConfirmView))
		{
			UiManager.Instance.OpenView(EUiViewName.WorldLevelChangeConfirmView);
		}
	}
}
