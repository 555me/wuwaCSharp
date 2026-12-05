using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class LordGymChallengeRecordView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EChallengeRecordComponents
	{
		public const int Caption = 0;

		public const int SvTabLordGym = 1;

		public const int PnlTab = 2;

		public const int BtnFunctionL = 3;

		public const int BtnFunctionR = 4;

		public const int TxtDifficult = 5;

		public const int ScrollView = 6;

		public const int PnlList = 7;

		public const int UiItemEmpty = 8;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public LordGymChallengeRecordView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_0164: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			//IL_016e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0193: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LordGymChallengeRecordView lordGymChallengeRecordView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					object openParam = lordGymChallengeRecordView.OpenParam;
					if (openParam is int defaultLordEntranceId)
					{
						lordGymChallengeRecordView.DefaultLordEntranceId = defaultLordEntranceId;
					}
					else if (openParam is ILordGymChallengeRecordViewParam lordGymChallengeRecordViewParam)
					{
						lordGymChallengeRecordView.DefaultLordEntranceId = lordGymChallengeRecordViewParam.EntranceId;
						lordGymChallengeRecordView.DefaultDifficulty = lordGymChallengeRecordViewParam.Difficulty;
					}
					List<LordGymFilterType>? obj = LordGymConfig.Instance.GetAllLordGymFilterTypeConfig() ?? new List<LordGymFilterType>();
					lordGymChallengeRecordView.FilterTypeList = new List<LordGymFilterType>();
					List<LordGymFilterType>.Enumerator enumerator = obj.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							LordGymFilterType current = enumerator.Current;
							if (Enum.IsDefined(typeof(ELordGymFilter), current.Id))
							{
								lordGymChallengeRecordView.FilterTypeList.Add(current);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					lordGymChallengeRecordView.TabScroll = new GenericScrollViewNew<LordGymFilterTypeTabItem, LordGymFilterType>(lordGymChallengeRecordView.GetScrollViewWithScrollbar(1), lordGymChallengeRecordView.CreateTabItem);
					lordGymChallengeRecordView.RecordScroll = new GenericScrollViewNew<LordGymRecordItem, LordGym>(lordGymChallengeRecordView.GetScrollViewWithScrollbar(6), lordGymChallengeRecordView.CreateRecordItem);
					lordGymChallengeRecordView.CaptionItem = new PopupCaptionItem();
					lordGymChallengeRecordView.SeqPlayer = new LevelSequencePlayer(lordGymChallengeRecordView.GetRootItem());
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						lordGymChallengeRecordView.TabScroll.RefreshByDataAsync(lordGymChallengeRecordView.FilterTypeList),
						lordGymChallengeRecordView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)lordGymChallengeRecordView.GetItem(0)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__14>(ref val2, ref this);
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
				lordGymChallengeRecordView.CaptionItem.SetCloseCallBack(lordGymChallengeRecordView.OnCloseBtnClick);
				lordGymChallengeRecordView.CaptionItem.SetTitleByTextIdAndArgNew("LordRecordTitile_01");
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

	private PopupCaptionItem? CaptionItem;

	private int DefaultLordEntranceId;

	private int DefaultDifficulty;

	private int SelectedFilterTypeId;

	private int SelectedDifficulty;

	private List<int> AvailableDifficulties = new List<int>();

	private GenericScrollViewNew<LordGymFilterTypeTabItem, LordGymFilterType>? TabScroll;

	private GenericScrollViewNew<LordGymRecordItem, LordGym>? RecordScroll;

	private List<LordGymFilterType> FilterTypeList = new List<LordGymFilterType>();

	private LevelSequencePlayer? SeqPlayer;

	private readonly string SwitchSequenceName = "switch";

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUIScrollViewWithScrollbarComponent)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnClickPrevDifficulty)),
			(4, new Action(OnClickNextDifficulty))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__14))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int defaultTabIndex = GetDefaultTabIndex();
		int selectedFilterTypeId;
		if (FilterTypeList.Count <= 0)
		{
			selectedFilterTypeId = 0;
		}
		else
		{
			LordGymFilterType val = FilterTypeList[defaultTabIndex];
			selectedFilterTypeId = val.Id;
		}
		SelectedFilterTypeId = selectedFilterTypeId;
		if (DefaultDifficulty > 0)
		{
			SelectedDifficulty = DefaultDifficulty;
		}
		RefreshAllTabToggleState();
		RefreshDifficultyState();
		UpdateRecordScrollView();
	}

	private void RefreshAllTabToggleState()
	{
		foreach (LordGymFilterTypeTabItem item in TabScroll?.GetScrollItemList() ?? new List<LordGymFilterTypeTabItem>())
		{
			item.SetToggleActive(item.GetFilterTypeId() == SelectedFilterTypeId);
		}
	}

	protected override void OnBeforeDestroy()
	{
		TabScroll = null;
		RecordScroll = null;
		CaptionItem = null;
		SeqPlayer = null;
	}

	private void PlaySwitchSequence()
	{
		SeqPlayer?.StopSequenceByKey(SwitchSequenceName);
		SeqPlayer?.PlayLevelSequenceByName(SwitchSequenceName);
	}

	private int GetDefaultTabIndex()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (FilterTypeList.Count == 0)
		{
			return 0;
		}
		if (DefaultLordEntranceId > 0)
		{
			LordGymConfig instance = LordGymConfig.Instance;
			int[] lordGymEntranceLordList = instance.GetLordGymEntranceLordList(DefaultLordEntranceId);
			if (lordGymEntranceLordList != null)
			{
				int[] array = lordGymEntranceLordList;
				foreach (int lordId in array)
				{
					Nullable lordGymConfig = instance.GetLordGymConfig(lordId);
					if (!lordGymConfig.HasValue)
					{
						continue;
					}
					LordGym value = lordGymConfig.Value;
					int filterType = value.FilterType;
					for (int j = 0; j < FilterTypeList.Count; j++)
					{
						LordGymFilterType val = FilterTypeList[j];
						if (val.Id == filterType)
						{
							return j;
						}
					}
				}
			}
		}
		return 0;
	}

	private bool MatchesSelectedFilter(LordGym config)
	{
		return config.FilterType == SelectedFilterTypeId;
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnSelectTab(int filterTypeId)
	{
		if (SelectedFilterTypeId == filterTypeId)
		{
			RefreshAllTabToggleState();
			return;
		}
		SelectedFilterTypeId = filterTypeId;
		RefreshAllTabToggleState();
		RefreshDifficultyState();
		UpdateRecordScrollView();
		PlaySwitchSequence();
	}

	private void OnClickPrevDifficulty()
	{
		int num = AvailableDifficulties.IndexOf(SelectedDifficulty);
		if (num > 0)
		{
			SelectedDifficulty = AvailableDifficulties[num - 1];
			UpdateDifficultyLabel();
			UpdateRecordScrollView();
			PlaySwitchSequence();
		}
	}

	private void OnClickNextDifficulty()
	{
		int num = AvailableDifficulties.IndexOf(SelectedDifficulty);
		if (num >= 0 && num < AvailableDifficulties.Count - 1)
		{
			SelectedDifficulty = AvailableDifficulties[num + 1];
			UpdateDifficultyLabel();
			UpdateRecordScrollView();
			PlaySwitchSequence();
		}
	}

	private void RefreshDifficultyState()
	{
		AvailableDifficulties = ComputeAvailableDifficulties();
		if (AvailableDifficulties.Count > 0)
		{
			if (!AvailableDifficulties.Contains(SelectedDifficulty))
			{
				SelectedDifficulty = AvailableDifficulties[0];
			}
		}
		else
		{
			SelectedDifficulty = 0;
		}
		UpdateDifficultyLabel();
		UpdateDifficultyButtons();
	}

	private List<int> ComputeAvailableDifficulties()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		if (SelectedFilterTypeId == 0)
		{
			return list;
		}
		IReadOnlyList<LordGym> lordGymAllConfig = LordGymConfig.Instance.GetLordGymAllConfig();
		if (lordGymAllConfig == null)
		{
			return list;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (LordGym item in lordGymAllConfig)
		{
			LordGym current = item;
			if (!current.IsDebug && MatchesSelectedFilter(current) && LordGymModel.Instance.GetLordGymIsUnLock(current.Id))
			{
				hashSet.Add(current.Difficulty);
			}
		}
		list.AddRange(hashSet);
		list.Sort((int a, int b) => a - b);
		return list;
	}

	private void UpdateDifficultyLabel()
	{
		UUIText text = GetText(5);
		if (text != null)
		{
			if (SelectedDifficulty == 0)
			{
				((UUIItem)text).SetUIActive(false);
				return;
			}
			((UUIItem)text).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text, "LordGymDifficulty", new _003C_003Ez__ReadOnlySingleElementList<object>(SelectedDifficulty));
		}
	}

	private void UpdateDifficultyButtons()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = AvailableDifficulties.Count > 1;
		UUIButtonComponent? button = GetButton(3);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(uIActive);
		}
		UUIButtonComponent? button2 = GetButton(4);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(uIActive);
		}
	}

	private List<LordGym> GetLordList()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		List<LordGym> list = new List<LordGym>();
		if (SelectedFilterTypeId == 0 || SelectedDifficulty == 0)
		{
			return list;
		}
		IReadOnlyList<LordGym> lordGymAllConfig = LordGymConfig.Instance.GetLordGymAllConfig();
		if (lordGymAllConfig == null)
		{
			return list;
		}
		foreach (LordGym item in lordGymAllConfig)
		{
			LordGym current = item;
			if (!current.IsDebug && MatchesSelectedFilter(current) && current.Difficulty == SelectedDifficulty && LordGymModel.Instance.GetLordGymIsUnLock(current.Id))
			{
				list.Add(current);
			}
		}
		list.Sort((LordGym a, LordGym b) => a.Id - b.Id);
		return list;
	}

	private void UpdateRecordScrollView()
	{
		List<LordGym> lordList = GetLordList();
		RecordScroll.RefreshByData(lordList);
		UUIItem? item = GetItem(8);
		if (item != null)
		{
			item.SetUIActive(lordList.Count == 0);
		}
		RecordScroll.SetActive(lordList.Count > 0);
	}

	private LordGymFilterTypeTabItem CreateTabItem()
	{
		return new LordGymFilterTypeTabItem(OnSelectTab);
	}

	private LordGymRecordItem CreateRecordItem()
	{
		return new LordGymRecordItem();
	}
}
