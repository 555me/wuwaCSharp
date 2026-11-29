using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AdventureGuide.Views;

public class PeriodicityChallengeView : UiTabViewBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PeriodicityChallengeView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PeriodicityChallengeView periodicityChallengeView = _003C_003E4__this;
			try
			{
				Awaiter val;
				Awaiter<bool> val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_011c;
					}
					val2 = TowerController.Instance.RefreshTower().GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnBeforeStartAsync_003Ed__18>(ref val2, ref this);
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
				if (AdventureGuideModel.Instance.GetAllCanShowDungeonTypeList(EUiTabViewName.PeriodicityChallengeView).Contains(61))
				{
					periodicityChallengeView.LordGymContent = new NewSoundAreaView();
					periodicityChallengeView.LordGymContent.SetAsLordGymContent();
					UniTask val3 = periodicityChallengeView.LordGymContent.CreateByResourceIdAsync("UiView_NewSoundArea", periodicityChallengeView.RootItem);
					val = val3.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__18>(ref val, ref this);
						return;
					}
					goto IL_011c;
				}
				goto end_IL_000e;
				IL_011c:
				val.GetResult();
				periodicityChallengeView.LordGymContent.SetUiActive(visibility: false);
				periodicityChallengeView.LordGymContent.GetOriginalItem().SetHierarchyIndex(0);
				end_IL_000e:;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnDestroyAsyncImplementImplement_003Ed__23 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PeriodicityChallengeView _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PeriodicityChallengeView periodicityChallengeView = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0072;
				}
				if (periodicityChallengeView.LordGymContent != null)
				{
					val = periodicityChallengeView.LordGymContent.DestroyAsync().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COnDestroyAsyncImplementImplement_003Ed__23>(ref val, ref this);
						return;
					}
					goto IL_0072;
				}
				goto end_IL_000e;
				IL_0072:
				val.GetResult();
				periodicityChallengeView.LordGymContent = null;
				end_IL_000e:;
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

	private AdventureGuideViewOpenData? CurrentData;

	private EDungeonType CurrentType = EDungeonType.Mat;

	private UUIExtendToggle? CurrentSelectedToggle;

	private List<int> TypeList = new List<int>();

	private LoopScrollView<PeriodicityChallengeTypeItem, EDungeonType>? TypeScroll;

	private GenericScrollViewNew<PeriodicityChallengeItem, IPeriodicityChallengeItem>? PlayScroll;

	private NewSoundAreaView? LordGymContent;

	private LevelSequencePlayer? StartLevelSequencePlayer;

	private LevelSequencePlayer? SwitchLevelSequencePlayer;

	private TimerHandle? RefreshTimer;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	private PeriodicityChallengeTypeItem InitTypeItem()
	{
		PeriodicityChallengeTypeItem periodicityChallengeTypeItem = new PeriodicityChallengeTypeItem();
		periodicityChallengeTypeItem.BindOnToggleFunc(OnClickTypeItem);
		periodicityChallengeTypeItem.BindCanToggleExecuteChange(CanClickTypeItem);
		return periodicityChallengeTypeItem;
	}

	private PeriodicityChallengeItem InitPlayItem()
	{
		return new PeriodicityChallengeItem();
	}

	private void OnClickTypeItem(int currentType, UUIExtendToggle toggle)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		CurrentType = (EDungeonType)currentType;
		UUIExtendToggle? currentSelectedToggle = CurrentSelectedToggle;
		if (currentSelectedToggle != null)
		{
			currentSelectedToggle.SetToggleState((EToggleState)0, false, false, false);
		}
		CurrentSelectedToggle = toggle;
		int num = TypeList.IndexOf(currentType);
		if (num >= 0)
		{
			TypeScroll.SelectGridProxy(num);
		}
		Nullable secondaryGuideDataConf = AdventureGuideConfig.Instance.GetSecondaryGuideDataConf(currentType);
		EventSystem instance = EventSystem.Instance;
		SecondaryGuideData value = secondaryGuideDataConf.Value;
		instance.Emit(EEventName.AdventureHelpBtn, value.HelpGroupId);
		bool flag = CurrentType == EDungeonType.LordGym;
		LordGymContent?.SetUiActive(flag);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(3)).RootUIComp.Get().SetUIActive(!flag);
		if (flag)
		{
			EUiTabViewName? eUiTabViewName = CurrentData?.OpenTabViewName;
			EUiTabViewName periodicityChallengeView = EUiTabViewName.PeriodicityChallengeView;
			AdventureGuideViewOpenData openData = ((eUiTabViewName.HasValue && eUiTabViewName.GetValueOrDefault() == periodicityChallengeView && CurrentData.OpenParam == 61) ? CurrentData : null);
			LordGymContent?.RefreshLordGymContent(openData);
			AdventureGuideModel.Instance.RecordAllDetectionBySecondary(EDungeonType.LordGym);
			EventSystem.Instance.Emit(EEventName.RedDotAdventurePeriodicityTabUpdate);
			CurrentData = null;
		}
		else
		{
			RefreshPlayScrollView();
		}
		if (SwitchLevelSequencePlayer?.GetCurrentSequence() == null)
		{
			SwitchLevelSequencePlayer?.PlayLevelSequenceByName("Switch");
		}
		else
		{
			SwitchLevelSequencePlayer?.ReplaySequenceByKey("Switch");
		}
	}

	private void RefreshPlayScrollView()
	{
		if (CurrentType != EDungeonType.LordGym)
		{
			List<SoundAreaDetectionRecord> item = AdventureGuideModel.Instance.GetCanShowDungeonRecordsByType(CurrentType).Item2;
			PlayScroll?.RefreshByData(GetPeriodicityChallengeItemDataList(item));
		}
	}

	private void RefreshTypeScrollView()
	{
		int index = TypeList.IndexOf((int)CurrentType);
		TypeScroll.RefreshByData(BuildTypeItemDataList(), keepContentPosition: false, () =>
		{
			TypeScroll.UnsafeGetGridProxy(index)?.OnlySetSelectToggle((EToggleState)1);
		});
	}

	private List<EDungeonType> BuildTypeItemDataList()
	{
		int count = TypeList.Count;
		List<EDungeonType> list = new List<EDungeonType>();
		for (int i = 0; i < count; i++)
		{
			int cycleId = WeeklyRogueModel.Instance.CycleId;
			if (TypeList[i] != 29 || cycleId != 0)
			{
				list.Add((EDungeonType)TypeList[i]);
			}
		}
		return list;
	}

	private List<IPeriodicityChallengeItem> GetPeriodicityChallengeItemDataList(IEnumerable<SoundAreaDetectionRecord> list)
	{
		List<IPeriodicityChallengeItem> list2 = new List<IPeriodicityChallengeItem>();
		Dictionary<int, List<SoundAreaDetectionRecord>> dictionary = new Dictionary<int, List<SoundAreaDetectionRecord>>();
		foreach (SoundAreaDetectionRecord item in list)
		{
			if (!dictionary.TryGetValue(item.DetectionTitlePanel, out var value))
			{
				value = new List<SoundAreaDetectionRecord>();
				dictionary[item.DetectionTitlePanel] = value;
			}
			value.Add(item);
		}
		foreach (KeyValuePair<int, List<SoundAreaDetectionRecord>> item2 in dictionary)
		{
			List<SoundAreaDetectionRecord> value2 = item2.Value;
			if (AdventureGuideModel.Instance.IsTowerType((EPeriodicityChallengeType)value2[0].PeriodicityChallengeType))
			{
				value2.Sort((SoundAreaDetectionRecord a, SoundAreaDetectionRecord b) =>
				{
					int targetTowerIsUnlock = (a.GetTargetTowerIsUnlock() ? 1 : 0);
					int targetTowerIsUnlock2 = (b.GetTargetTowerIsUnlock() ? 1 : 0);
					if (targetTowerIsUnlock != targetTowerIsUnlock2)
					{
						return targetTowerIsUnlock2 - targetTowerIsUnlock;
					}
					int targetTowerDifficulty = a.GetTargetTowerDifficulty();
					int targetTowerDifficulty2 = b.GetTargetTowerDifficulty();
					return (targetTowerIsUnlock != 0) ? (targetTowerDifficulty2 - targetTowerDifficulty) : (targetTowerDifficulty - targetTowerDifficulty2);
				});
			}
			for (int num = 0; num < value2.Count; num++)
			{
				IPeriodicityChallengeItem periodicityChallengeItem = new IPeriodicityChallengeItem
				{
					Data = value2[num],
					Title = (value2[num].DetectionTitlePanel > 0 && num < 1)
				};
				if (CurrentType == EDungeonType.WeeklyRogue)
				{
					WeeklyRogueData? activityDataNew = WeeklyRogueModel.Instance.ActivityDataNew;
					int freeCount = activityDataNew.FreeCount;
					int freeCountMax = activityDataNew.FreeCountMax;
					PeriodicityChallengeTopTipsData topTips = new PeriodicityChallengeTopTipsData
					{
						TitleTips = "Text_WeeklyRogue_FreeTime_Title",
						Args = Array.Empty<string>(),
						TxtNum = $"{freeCount}/{freeCountMax}"
					};
					periodicityChallengeItem.TopTips = topTips;
				}
				list2.Add(periodicityChallengeItem);
			}
		}
		return list2;
	}

	private bool CanClickTypeItem(int currentType)
	{
		return CurrentType != (EDungeonType)currentType;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__18))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		PlayScroll = new GenericScrollViewNew<PeriodicityChallengeItem, IPeriodicityChallengeItem>(GetScrollViewWithScrollbar(3), InitPlayItem);
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(0);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		TypeScroll = new LoopScrollView<PeriodicityChallengeTypeItem, EDungeonType>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), InitTypeItem);
		List<int> allCanShowDungeonTypeList = AdventureGuideModel.Instance.GetAllCanShowDungeonTypeList(EUiTabViewName.PeriodicityChallengeView);
		TypeList = new List<int>(allCanShowDungeonTypeList);
		StartLevelSequencePlayer = new LevelSequencePlayer(RootItem);
		SwitchLevelSequencePlayer = new LevelSequencePlayer(RootItem);
		TryAddTimer();
	}

	protected override void OnBeforeShow()
	{
		CurrentData = ExtraParams as AdventureGuideViewOpenData;
		AdventureGuideViewOpenData currentData = CurrentData;
		int? num = ((!(currentData?.OpenTabViewName == EUiTabViewName.PeriodicityChallengeView)) ? new int?((int)CurrentType) : currentData?.OpenParam);
		int dungeonIndex = 0;
		if (num.HasValue && num != 0)
		{
			int num2 = TypeList.IndexOf(num.Value);
			if (num2 >= 0)
			{
				dungeonIndex = num2;
			}
		}
		List<EDungeonType> data = BuildTypeItemDataList();
		TypeScroll.RefreshByData(data, keepContentPosition: false, () =>
		{
			TypeScroll.SelectGridProxy(dungeonIndex);
			TypeScroll.ScrollToGridIndex(dungeonIndex);
			TypeScroll.UnsafeGetGridProxy(dungeonIndex)?.SetSelectToggle((EToggleState)1);
		});
		StartLevelSequencePlayer?.PlayLevelSequenceByName("Start");
	}

	protected override void OnBeforeHide()
	{
		LordGymContent?.SetUiActive(visibility: false);
		CurrentData = null;
		ExtraParams = null;
	}

	protected override void OnBeforeDestroy()
	{
		StartLevelSequencePlayer?.Clear();
		StartLevelSequencePlayer = null;
		SwitchLevelSequencePlayer?.Clear();
		SwitchLevelSequencePlayer = null;
		TryRemoveTimer();
	}

	[AsyncStateMachine(typeof(_003COnDestroyAsyncImplementImplement_003Ed__23))]
	protected override UniTask OnDestroyAsyncImplementImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnDestroyAsyncImplementImplement_003Ed__23 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnDestroyAsyncImplementImplement_003Ed__23>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool TryAddTimer()
	{
		if (RefreshTimer != null)
		{
			return false;
		}
		AddTimer();
		return true;
	}

	private bool TryRemoveTimer()
	{
		if (RefreshTimer == null)
		{
			return false;
		}
		RemoveTimer();
		return true;
	}

	private void AddTimer()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnTimerRefresh, (float)TimeUtil.Instance.InverseMillisecond, 1f, (Stat)null, (string)null, true);
	}

	private void RemoveTimer()
	{
		TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
		RefreshTimer = null;
	}

	private void OnTimerRefresh(float delta)
	{
		RefreshTypeScrollView();
		RefreshPlayScrollView();
	}
}
