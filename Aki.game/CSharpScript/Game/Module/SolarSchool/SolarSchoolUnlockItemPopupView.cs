using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.ActivityCondition;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolUnlockItemPopupView : UiViewBase
{
	private class EComponent
	{
		public const int TxtTitle = 0;

		public const int TxtTips = 1;

		public const int ConditionLayout = 2;

		public const int ConditionItem = 3;
	}

	private ConditionGroupData? GroupData;

	private LoopScrollView<SolarSchoolUnlockConditionItem, IActivityConditionData>? ConditionLayout;

	public SolarSchoolUnlockItemPopupView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GroupData = OpenParam as ConditionGroupData;
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(2);
		UUIItem item = GetItem(3);
		AActor owner = ((UActorComponent)item).GetOwner();
		ConditionLayout = new LoopScrollView<SolarSchoolUnlockConditionItem, IActivityConditionData>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), () => new SolarSchoolUnlockConditionItem());
	}

	protected override void OnBeforeDestroy()
	{
		ConditionLayout = null;
		GroupData = null;
		if (!(OpenParam is SolarSchoolUnlockItemPopupParam solarSchoolUnlockItemPopupParam))
		{
			return;
		}
		Action closeCallback = solarSchoolUnlockItemPopupParam.CloseCallback;
		solarSchoolUnlockItemPopupParam.CloseCallback = null;
		try
		{
			closeCallback?.Invoke();
		}
		catch (Exception item)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 解锁条件弹窗关闭回调异常", new ReadOnlySpan<(string, object)>(("exception", (object)item)));
		}
	}

	protected override void OnBeforeShow()
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		if (GroupData != null)
		{
			ConditionLayout?.RefreshByData(GroupData.DataList);
			LguiUtil.Instance.SetLocalTextNew(GetText(0), GroupData.TitleId ?? string.Empty);
			Nullable conditionGroupConfig = ActivityConditionConfig.Instance.GetConditionGroupConfig(GroupData.ConditionGroupId);
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			object obj;
			if (!conditionGroupConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				ActivityConditionGroup valueOrDefault = conditionGroupConfig.GetValueOrDefault();
				obj = valueOrDefault.HintText;
			}
			if (obj == null)
			{
				obj = string.Empty;
			}
			instance.SetLocalTextNew(text, (string?)obj);
		}
	}
}
