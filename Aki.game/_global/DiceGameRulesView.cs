using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class DiceGameRulesView : UiViewBase
{
	private enum EComponents
	{
		RulesTitleText,
		RulesScrollView,
		RuleTitleTemplate,
		RuleComboTemplate
	}

	private MultiTemplateScrollView? Rules;

	public DiceGameRulesView(UiViewInfo viewInfo)
		: base(viewInfo)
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
		span[num2] = (1, typeof(UUIMultiTemplateScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		Rules = new MultiTemplateScrollView(GetMultiTemplateScrollViewComponent(1));
		return UniTask.CompletedTask;
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	protected override void OnBeforeDestroy()
	{
		UUIMultiTemplateScrollViewComponent? multiTemplateScrollViewComponent = GetMultiTemplateScrollViewComponent(1);
		if (multiTemplateScrollViewComponent != null)
		{
			((FScriptDelegate)multiTemplateScrollViewComponent.OnItemCreate).Unbind();
		}
		if (multiTemplateScrollViewComponent != null)
		{
			((FScriptDelegate)multiTemplateScrollViewComponent.OnItemRefresh).Unbind();
		}
		if (multiTemplateScrollViewComponent != null)
		{
			((FScriptDelegate)multiTemplateScrollViewComponent.OnItemClear).Unbind();
		}
		if (multiTemplateScrollViewComponent != null)
		{
			((FScriptDelegate)multiTemplateScrollViewComponent.OnCheckItemNavigable).Unbind();
		}
	}

	internal void RefreshRuntime()
	{
		Refresh(keepPosition: true);
	}

	private void Refresh(bool keepPosition = false)
	{
		DiceGameMatchModel currentMatch = DiceGameMatchController.Instance.GetCurrentMatch();
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "PrefabTextItem_3083348452_Text");
		List<IMultiTemplateGridData> list = new List<IMultiTemplateGridData>();
		if (currentMatch == null || currentMatch.LegalGrabs.Count == 0)
		{
			list.Add(new DiceGameRuleTitleData(new DiceGameRuleTitle(null)));
		}
		else
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (DiceGameDiceThrowResult diceThrowResult in currentMatch.GetDiceThrowResults())
			{
				if (!NoLinq.Contains<int>((IEnumerable<int>)currentMatch.LockedDiceIncIds, diceThrowResult.DiceUnitIncId) && currentMatch.TryGetDicePoint(diceThrowResult.DiceUnitIncId, out var point))
				{
					dictionary.TryGetValue(point, out var value);
					dictionary[point] = value + 1;
				}
			}
			int coreBadgeId = 0;
			DiceGameBadgeDataComponent diceGameBadgeDataComponent = currentMatch.SelfPlayer?.CoreBadge;
			if (diceGameBadgeDataComponent != null)
			{
				coreBadgeId = diceGameBadgeDataComponent.ConfId;
			}
			foreach (DiceGameRuleGroup ruleGroup in DiceGamePointConfig.Instance.GetRuleGroups(currentMatch.LegalGrabs, coreBadgeId, dictionary))
			{
				list.Add(new DiceGameRuleTitleData(new DiceGameRuleTitle(ruleGroup.NameKey)));
				foreach (DiceGameRuleDisplay row in ruleGroup.Rows)
				{
					list.Add(new DiceGameRuleComboData(row));
				}
			}
		}
		Rules?.RefreshByData(new MultiTemplateScrollViewRefreshContext(list)
		{
			KeepContentPosition = keepPosition
		});
	}
}
