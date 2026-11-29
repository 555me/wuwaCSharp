using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryQuestItemChildItem : UiPanelBase, IGridProxy<HonamiStoryQuestDataBase>
{
	private enum EHonamiStoryQuestItemChildItemComponent
	{
		TraceItem,
		LockItem,
		NameText,
		DistanceText,
		Toggle,
		QualityColorItem,
		RedDotItem,
		CircleSprite,
		LockText,
		FinishItem
	}

	private const string RICHTXT_SELECTED = "<color=#5988a5>{0}</color>";

	private const string RICHTXT_DESELECTED = "<color=#b3dffa>{0}</color>";

	private HonamiStoryActivityData? ActivityData;

	private HonamiStoryQuestDataBase? TaskData;

	private Action<HonamiStoryQuestItemChildItem>? OnClickTask;

	public HonamiStoryQuestDataBase? Data => TaskData;

	public IScrollViewDelegate<IGridProxy<HonamiStoryQuestDataBase>, HonamiStoryQuestDataBase>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUISprite));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Add((Action<EToggleState>)OnToggleStateChange);
		}
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(4);
		if (extendToggle != null)
		{
			extendToggle.OnStateChange.Remove((Action<EToggleState>)OnToggleStateChange);
		}
	}

	public void Refresh(HonamiStoryQuestDataBase data, bool isSelected, int gridIndex)
	{
		if (ActivityData == null)
		{
			ActivityData = HonamiStoryModel.Instance.GetActivityData();
		}
		TaskData = data;
		RefreshTaskInfo();
		((UUIItem)GetText(3)).SetUIActive(false);
		((UUIItem)GetText(8)).SetUIActive(false);
	}

	private void RefreshTaskInfo()
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Invalid comparison between Unknown and I4
		string text = ConfigMultiTextLang.GetLocalTextNew(TaskData.GetNameKey(), (string)null) ?? TaskData.GetNameKey();
		UUIText text2 = GetText(2);
		string text3;
		if (TaskData.TaskType == EHonamiStoryQuestType.Main)
		{
			text3 = StringUtils.Format(((int)GetExtendToggle(4).GetToggleState() == 1) ? "<color=#5988a5>{0}</color>" : "<color=#b3dffa>{0}</color>", new string[1] { text });
			if (text2 != null)
			{
				text2.SetRichText(true);
			}
		}
		else
		{
			HonamiStoryAreaTask value = (TaskData as HonamiStorySubQuestData).Config.Value;
			if (value.TaskType != 1)
			{
				if (text2 != null)
				{
					text2.SetRichText(false);
				}
				text3 = text;
			}
			else
			{
				if (text2 != null)
				{
					text2.SetRichText(true);
				}
				text3 = StringUtils.Format(((int)GetExtendToggle(4).GetToggleState() == 1) ? "<color=#5988a5>{0}</color>" : "<color=#b3dffa>{0}</color>", new string[1] { text });
			}
		}
		if (text2 != null)
		{
			text2.SetText(text3, true);
		}
		GetItem(9).SetUIActive(TaskData.IsFinished());
	}

	public void BindOnClickTask(Action<HonamiStoryQuestItemChildItem> callback)
	{
		OnClickTask = callback;
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		OnClickTask?.Invoke(this);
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

	public void OnSelected()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(4).SetToggleState((EToggleState)1, false, false, false);
		RefreshTaskInfo();
	}

	public void OnDeselected()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(4).SetToggleState((EToggleState)0, false, false, false);
		RefreshTaskInfo();
	}

	public object GetKey(HonamiStoryQuestDataBase data, int gridIndex)
	{
		return GridIndex;
	}

	private void OnToggleStateChange(EToggleState _)
	{
		RefreshTaskInfo();
	}
}
