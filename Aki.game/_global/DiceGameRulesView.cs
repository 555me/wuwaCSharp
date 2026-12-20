using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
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
			if (currentMatch.IsSelfTurn && currentMatch.Fsm.DicePhase == DiceGameDicePhase.Selecting)
			{
				foreach (DiceGameDiceThrowResult diceThrowResult in currentMatch.GetDiceThrowResults())
				{
					if (NoLinq.Contains<int>((IEnumerable<int>)currentMatch.LockedDiceIncIds, diceThrowResult.DiceUnitIncId))
					{
						continue;
					}
					DiceGameDiceDataComponent diceGameDiceDataComponent = currentMatch.GetEntity(diceThrowResult.DiceUnitIncId)?.GetComponent<DiceGameDiceDataComponent>();
					if (diceGameDiceDataComponent != null)
					{
						DiceGamePlayerDataComponent? ownerPlayer = diceGameDiceDataComponent.OwnerPlayer;
						if ((ownerPlayer == null || !ownerPlayer.IsNpc()) && diceGameDiceDataComponent.State == DiceGameDiceState.OnTable && currentMatch.TryGetDicePoint(diceThrowResult.DiceUnitIncId, out var point))
						{
							dictionary.TryGetValue(point, out var value);
							dictionary[point] = value + 1;
						}
					}
				}
			}
			int coreBadgeId = 0;
			DiceGameBadgeDataComponent diceGameBadgeDataComponent = currentMatch.SelfPlayer?.CoreBadge;
			if (diceGameBadgeDataComponent != null)
			{
				coreBadgeId = diceGameBadgeDataComponent.ConfId;
			}
			foreach (DiceGameRuleGroup item in BuildRuleGroups(currentMatch.LegalGrabs, coreBadgeId, dictionary))
			{
				list.Add(new DiceGameRuleTitleData(new DiceGameRuleTitle(item.NameKey)));
				foreach (DiceGameRuleDisplay row in item.Rows)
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

	private IReadOnlyList<DiceGameRuleGroup> BuildRuleGroups(IReadOnlyList<DiceGameLegalGrab> rules, int coreBadgeId, IReadOnlyDictionary<int, int> tablePoints)
	{
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		List<DiceGameRuleGroup> list = new List<DiceGameRuleGroup>();
		if (rules.Count == 0)
		{
			return list;
		}
		IReadOnlyList<DiceGamePointGroupType> pointGroupTypes = DiceGamePointConfig.Instance.GetPointGroupTypes();
		if (pointGroupTypes == null)
		{
			return list;
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		foreach (DiceGameLegalGrab rule in rules)
		{
			string ruleKey = GetRuleKey((IReadOnlyList<int>)rule.PointList);
			if (!dictionary.TryAdd(ruleKey, rule.Score) && dictionary[ruleKey] != rule.Score)
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGame][Rules] conflicting server scores Points=" + ruleKey, default(ReadOnlySpan<(string, object)>));
			}
		}
		List<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool)> list2 = new List<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool)>();
		foreach (DiceGamePointGroupType item2 in NoLinq.OrderBy<DiceGamePointGroupType, int>((IEnumerable<DiceGamePointGroupType>)pointGroupTypes, (Func<DiceGamePointGroupType, int>)((DiceGamePointGroupType row) => row.Id)))
		{
			DiceGamePointGroupType current2 = item2;
			int[] specificCoreBadgeEquippedArray = current2.GetSpecificCoreBadgeEquippedArray();
			if (specificCoreBadgeEquippedArray.Length != 0 && !NoLinq.Contains<int>(specificCoreBadgeEquippedArray, coreBadgeId))
			{
				continue;
			}
			int[] pointsArray = current2.GetPointsArray();
			string ruleKey2 = GetRuleKey(pointsArray);
			if (dictionary.TryGetValue(ruleKey2, out var value))
			{
				if (!Enum.IsDefined((EDiceGameRuleShowType)current2.ShowType))
				{
					Log.Instance.Error((ELogModule)202, (ELogAuthor)59, $"[DiceGame][Rules] unsupported display type ConfigId={current2.Id} ShowType={current2.ShowType}", default(ReadOnlySpan<(string, object)>));
				}
				else
				{
					bool item = IsRuleAvailable(pointsArray, tablePoints);
					list2.Add((current2, pointsArray, value, item));
				}
			}
		}
		foreach (Group<int, (DiceGamePointGroupType, IReadOnlyList<int>, int, bool)> item3 in NoLinq.GroupBy<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool), int>((IEnumerable<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool)>)list2, (Func<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool), int>)(((DiceGamePointGroupType Config, IReadOnlyList<int> Points, int Score, bool Available) row) => row.Config.PointsType)))
		{
			List<DiceGameRuleDisplay> list3 = new List<DiceGameRuleDisplay>();
			foreach (Group<int, (DiceGamePointGroupType, IReadOnlyList<int>, int, bool)> item4 in NoLinq.GroupBy<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool), int>((IEnumerable<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool)>)item3, (Func<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool), int>)(((DiceGamePointGroupType Config, IReadOnlyList<int> Points, int Score, bool Available) row) => row.Config.CombineID)))
			{
				(DiceGamePointGroupType, IReadOnlyList<int>, int, bool) tuple = item4[0];
				bool available = NoLinq.Any<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool)>((IEnumerable<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool)>)item4, (Func<(DiceGamePointGroupType, IReadOnlyList<int>, int, bool), bool>)(((DiceGamePointGroupType Config, IReadOnlyList<int> Points, int Score, bool Available) row) => row.Available));
				list3.Add(new DiceGameRuleDisplay(tuple.Item2, tuple.Item3, available, (EDiceGameRuleShowType)tuple.Item1.ShowType, tuple.Item1.DicePointName ?? string.Empty, tuple.Item1.PointName ?? string.Empty));
			}
			int key = item3.Key;
			(DiceGamePointGroupType, IReadOnlyList<int>, int, bool) tuple2 = item3[0];
			list.Add(new DiceGameRuleGroup(key, tuple2.Item1.PointsName ?? string.Empty, list3));
		}
		return list;
	}

	private string GetRuleKey(IReadOnlyList<int> points)
	{
		return string.Join(",", NoLinq.OrderBy<int, int>((IEnumerable<int>)points, (Func<int, int>)((int point) => point)));
	}

	private bool IsRuleAvailable(IReadOnlyList<int> points, IReadOnlyDictionary<int, int> tablePoints)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int point in points)
		{
			dictionary.TryGetValue(point, out var value);
			dictionary[point] = value + 1;
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (!tablePoints.TryGetValue(item.Key, out var value2) || value2 < item.Value)
			{
				return false;
			}
		}
		return true;
	}
}
