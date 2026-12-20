using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.UniversalComponents;

public class CommonConditionView : UiViewBase
{
	internal class EComponents
	{
		public const int Title = 0;

		public const int TxtTips = 1;

		public const int ConditionLayout = 2;

		public const int ConditionItem = 3;

		public const int ConditionItemSmall = 4;
	}

	protected ConditionGroupData? ConditionGroupData;

	private MultiTemplateScrollView? ConditionLayout;

	protected Dictionary<string, string> TextIdMap = new Dictionary<string, string>();

	public CommonConditionView(UiViewInfo info)
		: base(info)
	{
		TextIdMap.Add("FinishAllConditionOpen", "TaskNotOpen_Tips01");
		TextIdMap.Add("FinishAnyConditionOpen", "TaskNotOpen_Tips02");
		TextIdMap.Add("FinishAllConditionPreOpen", "TaskNotPreOpen_Tips01");
		TextIdMap.Add("FinishAnyConditionPreOpen", "TaskNotPreOpen_Tips02");
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ConditionGroupData = OpenParam as ConditionGroupData;
		CreateConditionLayout();
		UUIItem? item = GetItem(3);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(4);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected override void OnBeforeShow()
	{
		if (ConditionGroupData == null)
		{
			return;
		}
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		foreach (IActivityConditionData data in ConditionGroupData.DataList)
		{
			list.Add(new ConditionGridData(data));
			if (data.ChildDataList == null)
			{
				continue;
			}
			foreach (IActivityConditionData childData in data.ChildDataList)
			{
				list.Add(new ConditionGridData(childData));
			}
		}
		ConditionLayout?.RefreshByData(new MultiTemplateScrollViewRefreshContext(list));
		SetDescription();
	}

	protected void CreateConditionLayout()
	{
		UUIMultiTemplateScrollViewComponent multiTemplateScrollViewComponent = GetMultiTemplateScrollViewComponent(2);
		ConditionLayout = new MultiTemplateScrollView(multiTemplateScrollViewComponent);
	}

	private void SetDescription()
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		ConditionGroupData conditionGroupData = ConditionGroupData;
		if (conditionGroupData == null)
		{
			return;
		}
		Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(conditionGroupData.ConditionGroupId);
		string empty = string.Empty;
		ConditionGroup valueOrDefault;
		string text;
		if (!conditionGroupData.IsPreOpen)
		{
			if (conditionGroupConfig.HasValue)
			{
				valueOrDefault = conditionGroupConfig.GetValueOrDefault();
				if (valueOrDefault.Relation == 0)
				{
					text = TextIdMap["FinishAllConditionOpen"];
					goto IL_006d;
				}
			}
			text = TextIdMap["FinishAnyConditionOpen"];
			goto IL_006d;
		}
		string text2;
		if (conditionGroupConfig.HasValue)
		{
			valueOrDefault = conditionGroupConfig.GetValueOrDefault();
			if (valueOrDefault.Relation == 0)
			{
				text2 = TextIdMap["FinishAllConditionPreOpen"];
				goto IL_00b3;
			}
		}
		text2 = TextIdMap["FinishAnyConditionPreOpen"];
		goto IL_00b3;
		IL_00b4:
		string item = (StringUtils.IsEmpty(conditionGroupData.TitleId) ? string.Empty : ConfigMultiTextLang.GetLocalTextNew(conditionGroupData.TitleId, (string)null));
		LguiUtil.Instance.SetLocalTextNew(GetText(1), empty, new _003C_003Ez__ReadOnlySingleElementList<object>(item));
		return;
		IL_00b3:
		empty = text2;
		goto IL_00b4;
		IL_006d:
		empty = text;
		goto IL_00b4;
	}
}
