using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PnlTeam : UiPanelBase
{
	private readonly List<PnlHeadBox> HeadBoxItemList = new List<PnlHeadBox>();

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnTeamBtnClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		InitBoxList();
		RefreshView();
	}

	private void InitBoxList()
	{
		UUIItem item = GetItem(3);
		UUIItem item2 = GetItem(4);
		UUIItem val = null;
		for (int i = 0; i < 3; i++)
		{
			val = ((i != 0) ? LguiUtil.Instance.CopyItem(item2, (USceneComponent?)(object)item) : item2);
			PnlHeadBox pnlHeadBox = new PnlHeadBox();
			pnlHeadBox.CreateThenShowByActor(((UActorComponent)val).GetOwner());
			HeadBoxItemList.Add(pnlHeadBox);
		}
	}

	public void RefreshView()
	{
		int powerLevel = HonamiStoryModel.Instance.GetPlayerData().PowerLevel;
		GetText(1).SetText(powerLevel.ToString(), true);
		bool uIActive = HonamiStoryModel.Instance.QuickAllCheck(needVirtual: false);
		((UUIItem)GetSprite(2)).SetUIActive(uIActive);
		GetItem(5).SetUIActive(uIActive);
		int[] allRoleIdList = HonamiStoryModel.Instance.GetAllRoleIdList();
		if (allRoleIdList == null)
		{
			return;
		}
		for (int i = 0; i < HeadBoxItemList.Count; i++)
		{
			if (i < allRoleIdList.Length)
			{
				HeadBoxItemList[i].RefreshView(allRoleIdList[i]);
			}
			else
			{
				HeadBoxItemList[i].RefreshView(0);
			}
		}
	}

	private void OnTeamBtnClick()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		HonamiStoryController.Instance.OpenHonamiStoryBag();
	}
}
