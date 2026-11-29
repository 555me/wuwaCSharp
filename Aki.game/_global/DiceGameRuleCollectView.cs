using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal sealed class DiceGameRuleCollectView : UiTabViewBase
{
	private enum EComponents
	{
		RuleScroll,
		RuleTemplate,
		DescriptionText,
		GroupLayout
	}

	private GenericLayout<DiceGamePointGroupPanel, DiceGamePointGroupData>? Groups;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout? verticalLayout = GetVerticalLayout(3);
		Func<DiceGamePointGroupPanel> gridProxyCreateFunction = CreateGroupPanel;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		Groups = new GenericLayout<DiceGamePointGroupPanel, DiceGamePointGroupData>((UUILayoutBase)(object)verticalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), isRefreshAsync: true);
	}

	protected override void OnAfterShow()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		int activityId = ((ExtraParams is int num) ? num : 0);
		IReadOnlyList<DiceGamePointGroupData> collectGroups = DiceGamePointConfig.Instance.GetCollectGroups(activityId);
		Groups?.RefreshByData(collectGroups);
		UiViewSequence?.PlaySequence("Start");
		bool flag = collectGroups.Count > 0;
		((ULGUIBehaviour)GetScrollViewWithScrollbar(0)).RootUIComp.Get().SetUIActive(true);
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!flag);
		}
		if (!flag)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(2), "FateDice_Collect_RuleConfigPending");
		}
	}

	protected override void OnBeforeDestroy()
	{
		Groups = null;
	}

	private DiceGamePointGroupPanel CreateGroupPanel()
	{
		return new DiceGamePointGroupPanel();
	}
}
