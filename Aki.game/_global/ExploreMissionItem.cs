using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ExploreMissionItem : UiPanelBase, IGridProxy<ExploreAreaMissionData>
{
	private enum EChildType
	{
		BlueBgSprite,
		GreenBgSprite,
		MissionNameText,
		JumpToButton,
		JumpToButtonItem,
		DoneSprite,
		UnDoneText
	}

	private ExploreAreaMissionData? ExploreAreaMissionData;

	public IScrollViewDelegate<IGridProxy<ExploreAreaMissionData>, ExploreAreaMissionData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClickJumpToButton));
		BtnBindInfo = list2;
	}

	private void OnClickJumpToButton()
	{
		if (ExploreAreaMissionData != null)
		{
			SkipTaskManager.Run(ESkipName.SkipToQuest, ExploreAreaMissionData.QuestId);
			UiManager.Instance.CloseView(EUiViewName.ExploreMissionView);
		}
	}

	public void Refresh(ExploreAreaMissionData data, bool isSelected, int gridIndex)
	{
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Invalid comparison between Unknown and I4
		ExploreAreaMissionData = data;
		bool flag = data.IsBranchQuest();
		bool flag2 = data.IsQuestVisible();
		LguiUtil.Instance.SetLocalTextNew(GetText(2), data.QuestNameId);
		UUISprite? sprite = GetSprite(1);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!flag);
		}
		UUISprite? sprite2 = GetSprite(0);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(flag);
		}
		if (flag2)
		{
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			UUIText? text = GetText(6);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			UUISprite? sprite3 = GetSprite(5);
			if (sprite3 != null)
			{
				((UUIItem)sprite3).SetUIActive(false);
			}
		}
		else if ((int)data.QuestStatus.GetValueOrDefault() == 3)
		{
			UUIItem? item2 = GetItem(4);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			UUIText? text2 = GetText(6);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(false);
			}
			UUISprite? sprite4 = GetSprite(5);
			if (sprite4 != null)
			{
				((UUIItem)sprite4).SetUIActive(true);
			}
		}
		else
		{
			UUIItem? item3 = GetItem(4);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIText? text3 = GetText(6);
			if (text3 != null)
			{
				((UUIItem)text3).SetUIActive(true);
			}
			UUISprite? sprite5 = GetSprite(5);
			if (sprite5 != null)
			{
				((UUIItem)sprite5).SetUIActive(false);
			}
		}
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(ExploreAreaMissionData data, int gridIndex)
	{
		return GridIndex;
	}
}
