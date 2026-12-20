using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

internal sealed class DiceGameDiceTipsPanel : UiPanelBase
{
	private static class EComponents
	{
		public const int TxtName = 0;

		public const int TxtType = 1;

		public const int TexQuality = 2;

		public const int TxtCount = 3;

		public const int TexItemIcon = 4;

		public const int TogLockB = 5;

		public const int UiItemPathLink = 6;

		public const int PnlLock = 7;

		public const int PnlAactivedB = 8;

		public const int TexDice = 9;

		public const int SvInfo = 10;

		public const int TexWeatherBg = 11;

		public const int BtnCoreItem = 12;

		public const int PnlDice = 13;

		public const int PnlBadge = 14;

		public const int PnlProp = 15;
	}

	private enum ESection
	{
		None,
		Dice,
		Badge,
		Prop
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DiceGameDiceTipsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0165: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DiceGameDiceTipsPanel diceGameDiceTipsPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					diceGameDiceTipsPanel.DefaultNameColor = ((UUIItem)diceGameDiceTipsPanel.GetText(0)).GetColor();
					diceGameDiceTipsPanel.CoreIcon = new DiceGameTipsCoreIcon();
					diceGameDiceTipsPanel.DiceSection = new DiceGameTipsDiceSection();
					diceGameDiceTipsPanel.BadgeSection = new DiceGameTipsBadgeSection();
					diceGameDiceTipsPanel.PropSection = new DiceGameTipsPropSection();
					diceGameDiceTipsPanel.PathLink = new DiceGameTipsPathLink();
					diceGameDiceTipsPanel.SourceBar = new DiceGameTipsSourceBar
					{
						Clicked = diceGameDiceTipsPanel.OnSourceClicked
					};
					UniTask val = UniTask.WhenAll(new UniTask[6]
					{
						diceGameDiceTipsPanel.CoreIcon.CreateThenShowByActorAsync(((UActorComponent)diceGameDiceTipsPanel.GetItem(12)).GetOwner()),
						diceGameDiceTipsPanel.DiceSection.CreateThenShowByActorAsync(((UActorComponent)diceGameDiceTipsPanel.GetItem(13)).GetOwner()),
						diceGameDiceTipsPanel.BadgeSection.CreateThenShowByActorAsync(((UActorComponent)diceGameDiceTipsPanel.GetItem(14)).GetOwner()),
						diceGameDiceTipsPanel.PropSection.CreateThenShowByActorAsync(((UActorComponent)diceGameDiceTipsPanel.GetItem(15)).GetOwner()),
						diceGameDiceTipsPanel.PathLink.CreateThenShowByActorAsync(((UActorComponent)diceGameDiceTipsPanel.GetItem(6)).GetOwner()),
						diceGameDiceTipsPanel.SourceBar.CreateThenShowByActorAsync(((UActorComponent)diceGameDiceTipsPanel.GetItem(8)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__17>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private FColor DefaultNameColor;

	private DiceGameTipsCoreIcon? CoreIcon;

	private DiceGameTipsDiceSection? DiceSection;

	private DiceGameTipsBadgeSection? BadgeSection;

	private DiceGameTipsPropSection? PropSection;

	private DiceGameTipsPathLink? PathLink;

	private DiceGameTipsSourceBar? SourceBar;

	private Action? SourceAction;

	private ESection Section;

	private bool CoreIconVisible;

	private bool PathLinkVisible;

	private bool SourceBarVisible;

	internal Action? CloseRequested;

	internal static string GetResourcePath()
	{
		return UiResourceConfig.Instance.GetResourcePath("UiItem_DiceTips");
	}

	protected override void OnRegisterComponent()
	{
		int num = 16;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUITexture));
		num2++;
		span[num2] = (10, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__17))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	internal void Refresh(DiceGameTipItem item)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Expected I4, but got Unknown
		DiceGameTipsRule rule = DiceGameTipsRule.Resolve(item.Source);
		bool flag = item.Unlocked == false;
		SourceAction = null;
		PathLinkVisible = false;
		SourceBarVisible = false;
		CoreIconVisible = false;
		UUITexture? texture = GetTexture(11);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		UUITexture? texture2 = GetTexture(9);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(false);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(10);
		if (scrollViewWithScrollbar != null)
		{
			UUIItem val = ((ULGUIBehaviour)scrollViewWithScrollbar).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(!flag);
			}
		}
		DiceGameMatchUnitType type = item.Type;
		switch (type - 1)
		{
		case 0:
			RefreshDice(item, rule, flag);
			break;
		case 1:
			if (item.IsCore)
			{
				RefreshCoreBadge(item, rule, flag);
			}
			else
			{
				RefreshBadge(item, rule, flag);
			}
			break;
		case 2:
			RefreshWeather(item, rule, flag);
			break;
		default:
			RefreshOrdinaryItem(item);
			break;
		}
		ApplyVisibility();
	}

	private void RefreshDice(DiceGameTipItem item, DiceGameTipsRule rule, bool locked)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_016b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0181: Unknown result type (might be due to invalid IL or missing references)
		Nullable dice = DiceGameConfig.Instance.GetDice(item.Id);
		if (!dice.HasValue)
		{
			LogMissingConfig(item);
			return;
		}
		DiceGameDice value = dice.Value;
		Nullable diceSort = DiceGameConfig.Instance.GetDiceSort(value.Type);
		string name = value.Name;
		object typeKey;
		DiceGameDiceSort valueOrDefault;
		if (!diceSort.HasValue)
		{
			typeKey = null;
		}
		else
		{
			valueOrDefault = diceSort.GetValueOrDefault();
			typeKey = valueOrDefault.SortName;
		}
		RefreshHeader(name, (string?)typeKey, value.Rarity);
		if (rule.ShowTypeIcon)
		{
			UUITexture? texture = GetTexture(9);
			object path;
			if (!diceSort.HasValue)
			{
				path = null;
			}
			else
			{
				valueOrDefault = diceSort.GetValueOrDefault();
				path = valueOrDefault.SortIcon;
			}
			SetTexture(texture, (string?)path);
		}
		SetTexture(GetTexture(4), value.DiceTips);
		UUIText text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(rule.ShowOwnedCount && !locked);
		}
		if (rule.ShowOwnedCount)
		{
			LguiUtil.Instance.SetLocalTextNew(text, "FateDice_Library_DiceNum", new _003C_003Ez__ReadOnlySingleElementList<object>(item.Count));
		}
		string[] array = new string[value.ProperValLength];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = value.ProperVal(i);
		}
		string description = DiceGameTipsText.FormatDescription(value.Desc, array);
		if (item.Source == EDiceGameTipsSource.Battle)
		{
			description = DiceGameTipEffects.Append(description, item.Entity);
		}
		DiceSection?.Refresh(BuildSuit(value, item, rule), description, BuildProbabilities(value));
		Section = ESection.Dice;
		RefreshDiceSource(item, rule, locked, value);
	}

	private void RefreshCoreBadge(DiceGameTipItem item, DiceGameTipsRule rule, bool locked)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		Nullable coreBadge = DiceGameConfig.Instance.GetCoreBadge(item.Id);
		if (!coreBadge.HasValue)
		{
			LogMissingConfig(item);
			return;
		}
		DiceGameCoreBadge value = coreBadge.Value;
		RefreshHeader(value.Name, null, value.Rarity);
		UUITexture? texture = GetTexture(4);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		CoreIconVisible = true;
		CoreIcon?.Refresh(item.Id, item.Level, locked, item.Source == EDiceGameTipsSource.Battle);
		RefreshUniqueItem(rule);
		List<DiceGameTipsLevelRowData> rows = BuildCoreLevelRows(item, value, rule, out var activeIndex);
		BadgeSection?.Refresh("FateDice_Library_CoreBadge", rows, () =>
		{
			ScrollToLevelRow(activeIndex);
		});
		Section = ESection.Badge;
		RefreshCoreSource(item, rule, locked, value);
	}

	private void ScrollToLevelRow(int index)
	{
		UUIItem val = BadgeSection?.GetRowItem(index);
		if (val != null)
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(10);
			if (scrollViewWithScrollbar != null)
			{
				scrollViewWithScrollbar.ScrollToTopLater(val, false);
			}
		}
	}

	private void RefreshBadge(DiceGameTipItem item, DiceGameTipsRule rule, bool locked)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable badge = DiceGameConfig.Instance.GetBadge(item.Id);
		if (!badge.HasValue)
		{
			LogMissingConfig(item);
			return;
		}
		DiceGameBadge value = badge.Value;
		RefreshHeader(value.Name, null, value.Rarity);
		SetTexture(GetTexture(4), DiceGamePresentationConfig.GetBadgeAssemblyIcon(item.Id));
		RefreshUniqueItem(rule);
		string[] array = new string[value.ProperValLength];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = value.ProperVal(i);
		}
		string description = DiceGameTipsText.FormatDescription(value.Desc, array);
		if (item.Source == EDiceGameTipsSource.Battle)
		{
			description = DiceGameTipEffects.Append(description, item.Entity);
		}
		BadgeSection?.Refresh("FateDice_Library_RegularBadge", new _003C_003Ez__ReadOnlySingleElementList<DiceGameTipsLevelRowData>(new DiceGameTipsLevelRowData(string.Empty, string.Empty, description)));
		Section = ESection.Badge;
		RefreshSource(item, rule, locked, value.Source, value.Id);
	}

	private void RefreshWeather(DiceGameTipItem item, DiceGameTipsRule rule, bool locked)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable weather = DiceGameConfig.Instance.GetWeather(item.Id);
		if (!weather.HasValue)
		{
			LogMissingConfig(item);
			return;
		}
		DiceGameWeather value = weather.Value;
		RefreshHeader(value.Name, value.TargetDesc, value.Rarity);
		SetTexture(GetTexture(9), value.TargetIcon);
		UUITexture? texture = GetTexture(11);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		SetTexture(GetTexture(4), value.Icon);
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		string[] array = new string[value.ProperValLength];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = value.ProperVal(i);
		}
		PropSection?.Refresh("FateDice_Library_Weather", DiceGameTipsText.FormatDescription(value.RuleDesc, array), string.Empty);
		Section = ESection.Prop;
		SourceBarVisible = locked && rule.ShowLockedSource;
		SourceBar?.Refresh("PrefabTextItem_449717476_Text", false);
	}

	private void RefreshOrdinaryItem(DiceGameTipItem item)
	{
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(item.Id);
		if (itemConfigData == null)
		{
			LogMissingConfig(item);
			return;
		}
		RefreshHeader(itemConfigData.Name, itemConfigData.TypeDescription, itemConfigData.QualityId);
		UUIText? text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		SetTexture(GetTexture(4), itemConfigData.Icon);
		string description = DiceGameTipsText.FormatDescription(itemConfigData.AttributesDescription, itemConfigData.AttributesDescriptionArgs);
		PropSection?.Refresh(null, description, ConfigMultiTextLang.GetLocalTextNew(itemConfigData.BgDescription ?? string.Empty, (string)null) ?? string.Empty);
		Section = ESection.Prop;
	}

	private void RefreshHeader(string? nameKey, string? typeKey, int rarity)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		LguiUtil.Instance.SetLocalTextNew(GetText(0), nameKey ?? string.Empty);
		UUIText text = GetText(1);
		bool flag = string.IsNullOrEmpty(typeKey);
		if (!flag)
		{
			LguiUtil.Instance.SetLocalTextNew(text, typeKey);
		}
		if (text != null)
		{
			((UUIItem)text).SetUIActive(!flag);
		}
		UUIText? text2 = GetText(0);
		if (text2 != null)
		{
			((UUIItem)text2).SetColor(DefaultNameColor);
		}
		UUITexture? texture = GetTexture(2);
		Nullable rarity2 = DiceGameConfig.Instance.GetRarity(rarity);
		object path;
		if (!rarity2.HasValue)
		{
			path = null;
		}
		else
		{
			DiceGameRarity valueOrDefault = rarity2.GetValueOrDefault();
			path = valueOrDefault.CollectDetailBg;
		}
		SetTexture(texture, (string?)path);
	}

	private void RefreshUniqueItem(DiceGameTipsRule rule)
	{
		UUIText text = GetText(3);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(rule.ShowUniqueItem);
		}
		LguiUtil.Instance.SetLocalTextNew(text, "PrefabTextItem_2170391820_Text");
	}

	private DiceGameTipsSuitData? BuildSuit(DiceGameDice dice, DiceGameTipItem item, DiceGameTipsRule rule)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (dice.SuitId <= 0)
		{
			return null;
		}
		Nullable suit = DiceGameConfig.Instance.GetSuit(dice.SuitId);
		if (!suit.HasValue)
		{
			return null;
		}
		DiceGameSuit value = suit.Value;
		string name = ConfigMultiTextLang.GetLocalTextNew(value.Name ?? string.Empty, (string)null) ?? string.Empty;
		int? num = (rule.ShowSuitProgress ? CountCarriedDice(value.Id, item) : ((int?)null));
		if (!num.HasValue)
		{
			string count = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("FateDice_Library_DiceSuitNum", (string)null) ?? string.Empty, new string[1] { value.NeedNum.ToString() });
			return new DiceGameTipsSuitData(name, count, "FFFFFF");
		}
		bool flag = value.NeedNum > 0 && num.Value >= value.NeedNum;
		string count2 = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("FateDice_Library_DiceSuitCount", (string)null) ?? string.Empty, new string[2]
		{
			num.Value.ToString(),
			value.NeedNum.ToString()
		});
		return new DiceGameTipsSuitData(name, count2, flag ? "73AF97" : "FFFFFF");
	}

	private static List<DiceGameProbability> BuildProbabilities(DiceGameDice dice)
	{
		SortedDictionary<int, long> sortedDictionary = new SortedDictionary<int, long>();
		long num = 0L;
		for (int i = 0; i < Math.Min(dice.FacePointLength, dice.FaceProbLength); i++)
		{
			int num2 = Math.Max(0, dice.FaceProb(i));
			int key = dice.FacePoint(i);
			sortedDictionary.TryGetValue(key, out var value);
			sortedDictionary[key] = value + num2;
			num += num2;
		}
		long num3 = 0L;
		foreach (long value3 in sortedDictionary.Values)
		{
			num3 = Math.Max(num3, value3);
		}
		List<DiceGameProbability> list = new List<DiceGameProbability>();
		for (int j = 1; j <= 6; j++)
		{
			sortedDictionary.TryGetValue(j, out var value2);
			double probability = ((num > 0) ? ((double)value2 / (double)num) : 0.0);
			list.Add(new DiceGameProbability(j, probability, num3 > 0 && value2 == num3, GetProbabilityBarRatio(value2, num3)));
		}
		return list;
	}

	internal static double GetProbabilityBarRatio(long weight, long maximum)
	{
		if (maximum <= 0)
		{
			return 0.0;
		}
		return Math.Clamp((double)weight / (double)maximum, 0.0, 1.0);
	}

	private List<DiceGameTipsLevelRowData> BuildCoreLevelRows(DiceGameTipItem item, DiceGameCoreBadge core, DiceGameTipsRule rule, out int activeIndex)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		activeIndex = -1;
		IEnumerable<DiceGameCoreBadgeLevel> enumerable = NoLinq.OrderBy<DiceGameCoreBadgeLevel, int>((IEnumerable<DiceGameCoreBadgeLevel>)DiceGameConfig.Instance.GetCoreBadgeLevels(item.Id), (Func<DiceGameCoreBadgeLevel, int>)((DiceGameCoreBadgeLevel level) => level.Level));
		List<DiceGameTipsLevelRowData> list = new List<DiceGameTipsLevelRowData>();
		int num = ((rule.CoreLevelMode != EDiceGameTipsCoreLevelMode.AllInactive) ? ResolveHeldLevel(item, enumerable, ResolveRankLevel(core.ActivityId)) : 0);
		foreach (DiceGameCoreBadgeLevel item2 in enumerable)
		{
			DiceGameCoreBadgeLevel current = item2;
			bool flag = current.Level == num;
			if (rule.CoreLevelMode != EDiceGameTipsCoreLevelMode.EffectiveOnly || flag)
			{
				string title = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("PrefabTextItem_26098518_Text", (string)null) ?? string.Empty, new string[1] { current.Level.ToString() });
				string state = string.Empty;
				if ((rule.CoreLevelMode == EDiceGameTipsCoreLevelMode.AllWithEffective) & flag)
				{
					state = ConfigMultiTextLang.GetLocalTextNew("FateDice_Library_CoreUnlock", (string)null) ?? string.Empty;
				}
				else if (rule.CoreLevelMode != EDiceGameTipsCoreLevelMode.EffectiveOnly && current.Level > num)
				{
					state = ConfigMultiTextLang.GetLocalTextNew(current.UnLockDesc ?? string.Empty, (string)null) ?? string.Empty;
				}
				string description = DiceGameTipsText.BuildCoreLevelDescription(current);
				if (item.Source == EDiceGameTipsSource.Battle)
				{
					description = DiceGameTipEffects.Append(description, item.Entity);
				}
				if (flag)
				{
					activeIndex = list.Count;
				}
				list.Add(flag ? new DiceGameTipsLevelRowData(title, state, description, "73AF97") : new DiceGameTipsLevelRowData(title, state, description, "8E8E8E", "8E8E8E"));
			}
		}
		return list;
	}

	private static int ResolveHeldLevel(DiceGameTipItem item, IEnumerable<DiceGameCoreBadgeLevel> levels, int rank)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		if (item.Unlocked == false)
		{
			return 0;
		}
		if (item.Level > 0)
		{
			return item.Level;
		}
		int num = 0;
		int num2 = int.MaxValue;
		foreach (DiceGameCoreBadgeLevel level in levels)
		{
			DiceGameCoreBadgeLevel current = level;
			num2 = Math.Min(num2, current.Level);
			if (current.NeedRankLevel <= rank)
			{
				num = Math.Max(num, current.Level);
			}
		}
		if (num > 0)
		{
			return num;
		}
		if (num2 != int.MaxValue)
		{
			return num2;
		}
		return 0;
	}

	private static int ResolveRankLevel(int activityId)
	{
		DiceGameEntryContext current = DiceGameEntryState.Current;
		int activityId2 = current?.ActivityId ?? activityId;
		return DiceGameModel.Instance.GetViewData(activityId2)?.RankInfo?.RankLevel ?? current?.RankLevel ?? 0;
	}

	private static int? CountCarriedDice(int suitId, DiceGameTipItem item)
	{
		if (item.Entity != null)
		{
			if (DiceGameMatchController.Instance.GetCurrentMatch() == null || item.Entity.OwnerIncId <= 0)
			{
				return null;
			}
			DiceGamePlayerDataComponent ownerPlayer = item.Entity.OwnerPlayer;
			if (ownerPlayer == null)
			{
				return 0;
			}
			return NoLinq.Count<DiceGameDiceDataComponent>((IEnumerable<DiceGameDiceDataComponent>)ownerPlayer.Dice, (Func<DiceGameDiceDataComponent, bool>)((DiceGameDiceDataComponent dice) =>
			{
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				Nullable dice2 = DiceGameConfig.Instance.GetDice(dice.ConfId);
				if (!dice2.HasValue)
				{
					return false;
				}
				DiceGameDice valueOrDefault = dice2.GetValueOrDefault();
				return valueOrDefault.SuitId == suitId;
			}));
		}
		if (item.Loadout == null)
		{
			return null;
		}
		return NoLinq.Count<int>((IEnumerable<int>)item.Loadout.DiceConfIds, (Func<int, bool>)((int id) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			Nullable dice = DiceGameConfig.Instance.GetDice(id);
			if (!dice.HasValue)
			{
				return false;
			}
			DiceGameDice valueOrDefault = dice.GetValueOrDefault();
			return valueOrDefault.SuitId == suitId;
		}));
	}

	private void RefreshDiceSource(DiceGameTipItem item, DiceGameTipsRule rule, bool locked, DiceGameDice dice)
	{
		List<DiceGameTipsPathLinkData> list = new List<DiceGameTipsPathLinkData>();
		for (int i = 0; i < dice.SourceListLength; i++)
		{
			DiceGameTipsPathLinkData diceGameTipsPathLinkData = BuildAccessSource(dice.SourceList(i), dice.Id);
			if (diceGameTipsPathLinkData != null)
			{
				list.Add(diceGameTipsPathLinkData);
			}
		}
		ApplySource(item, rule, locked, list);
	}

	private void RefreshSource(DiceGameTipItem item, DiceGameTipsRule rule, bool locked, int accessId, int itemId)
	{
		DiceGameTipsPathLinkData diceGameTipsPathLinkData = BuildAccessSource(accessId, itemId);
		if (diceGameTipsPathLinkData != null)
		{
			ApplySource(item, rule, locked, new _003C_003Ez__ReadOnlySingleElementList<DiceGameTipsPathLinkData>(diceGameTipsPathLinkData));
		}
	}

	private DiceGameTipsPathLinkData? BuildAccessSource(int accessId, int itemId)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (accessId <= 0)
		{
			return null;
		}
		Nullable configById = GetWayConfig.Instance.GetConfigById(accessId);
		object obj;
		if (!configById.HasValue)
		{
			obj = null;
		}
		else
		{
			AccessPath valueOrDefault = configById.GetValueOrDefault();
			obj = valueOrDefault.Description;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		bool available = SkipInterfaceModel.Instance.CheckAccessPathCondition(accessId);
		return BuildSource(text, available, () =>
		{
			SkipTaskManager.RunByConfigId(accessId, itemId);
		});
	}

	private DiceGameTipsPathLinkData BuildSource(string textKey, bool available, Action action)
	{
		return new DiceGameTipsPathLinkData(textKey, available, () =>
		{
			RunSource(action);
		});
	}

	private void RefreshCoreSource(DiceGameTipItem item, DiceGameTipsRule rule, bool locked, DiceGameCoreBadge core)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		if (core.ObtainNpcId <= 0)
		{
			return;
		}
		Nullable npc = DiceGameConfig.Instance.GetNpc(core.ObtainNpcId);
		if (!npc.HasValue)
		{
			return;
		}
		DiceGameNpc value = npc.Value;
		if (!string.IsNullOrEmpty(value.NpcName))
		{
			int activityId = core.ActivityId;
			value = npc.Value;
			int npcId = value.Id;
			value = npc.Value;
			string npcName = value.NpcName;
			ApplySource(item, rule, locked, new _003C_003Ez__ReadOnlySingleElementList<DiceGameTipsPathLinkData>(BuildSource(npcName, available: true, () =>
			{
				DiceGameEntryController.OpenNpcMap(activityId, npcId, EDiceGameMapOpenSource.Skip);
			})));
			SourceBar?.Refresh("FateDice_Library_CoreBadgeSource", available: true, new _003C_003Ez__ReadOnlySingleElementList<object>(new TableTextArgNew(npcName)));
		}
	}

	private void ApplySource(DiceGameTipItem item, DiceGameTipsRule rule, bool locked, IReadOnlyList<DiceGameTipsPathLinkData> sources)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Invalid comparison between Unknown and I4
		if (sources.Count != 0)
		{
			DiceGameTipsPathLinkData diceGameTipsPathLinkData = sources[0];
			SourceAction = diceGameTipsPathLinkData.Clicked;
			SourceBarVisible = locked && rule.ShowLockedSource;
			PathLinkVisible = !locked && rule.ShowPathLink && (!rule.PathLinkDiceOnly || (int)item.Type == 1);
			PathLink?.Refresh(sources);
			SourceBar?.Refresh(diceGameTipsPathLinkData.TextKey, diceGameTipsPathLinkData.Available);
		}
	}

	private void ApplyVisibility()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(5);
		if (extendToggle != null)
		{
			UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(CoreIconVisible);
		}
		UUIItem? item2 = GetItem(13);
		if (item2 != null)
		{
			item2.SetUIActive(Section == ESection.Dice);
		}
		UUIItem? item3 = GetItem(14);
		if (item3 != null)
		{
			item3.SetUIActive(Section == ESection.Badge);
		}
		UUIItem? item4 = GetItem(15);
		if (item4 != null)
		{
			item4.SetUIActive(Section == ESection.Prop);
		}
		UUIItem? item5 = GetItem(6);
		if (item5 != null)
		{
			item5.SetUIActive(PathLinkVisible);
		}
		UUIItem? item6 = GetItem(8);
		if (item6 != null)
		{
			item6.SetUIActive(SourceBarVisible);
		}
	}

	private void OnSourceClicked()
	{
		SourceAction?.Invoke();
	}

	private void RunSource(Action action)
	{
		CloseRequested?.Invoke();
		action();
	}

	private void LogMissingConfig(DiceGameTipItem item)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Section = ESection.None;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Id", item.Id);
		buffer[1] = ("Type", item.Type);
		buffer[2] = ("Source", item.Source);
		instance.Error((ELogModule)202, (ELogAuthor)59, "[DiceGameDiceTipsPanel] 道具配置不存在", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void SetTexture(UUITexture? texture, string? path)
	{
		if (texture != null && !string.IsNullOrEmpty(path))
		{
			SetTextureShowUntilLoaded(path, texture);
		}
	}
}
