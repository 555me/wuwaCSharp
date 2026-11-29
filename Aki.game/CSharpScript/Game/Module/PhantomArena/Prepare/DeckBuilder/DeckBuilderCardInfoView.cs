using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderCardInfoView : UiViewBase
{
	private static class EComponents
	{
		public const int TabLayout = 0;

		public const int CaptionItem = 1;

		public const int LeftArrowButton = 2;

		public const int RightArrowButton = 3;

		public const int ContentItem = 4;

		public const int ItemTabPanel = 5;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeckBuilderCardInfoView _003C_003E4__this;

		private DeckBuilderCardInfoViewData _003Cdata_003E5__2;

		private bool _003CisNewPhantomArenaActivity_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_02ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_0382: Unknown result type (might be due to invalid IL or missing references)
			//IL_0387: Unknown result type (might be due to invalid IL or missing references)
			//IL_038f: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03be: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03da: Unknown result type (might be due to invalid IL or missing references)
			//IL_0344: Unknown result type (might be due to invalid IL or missing references)
			//IL_0349: Unknown result type (might be due to invalid IL or missing references)
			//IL_034d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0352: Unknown result type (might be due to invalid IL or missing references)
			//IL_0367: Unknown result type (might be due to invalid IL or missing references)
			//IL_0369: Unknown result type (might be due to invalid IL or missing references)
			//IL_0241: Unknown result type (might be due to invalid IL or missing references)
			//IL_0260: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeckBuilderCardInfoView deckBuilderCardInfoView = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_039e;
					}
					_003Cdata_003E5__2 = deckBuilderCardInfoView.OpenParam as DeckBuilderCardInfoViewData;
					deckBuilderCardInfoView.Data = _003Cdata_003E5__2;
					deckBuilderCardInfoView.CaptionItem = new PopupCaptionItem();
					deckBuilderCardInfoView.CaptionItem.SetCloseCallBack(deckBuilderCardInfoView.OnCloseBtnClick);
					PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(_003Cdata_003E5__2.CurCardId);
					int activityId = phantomBattleCardConfig.ActivityId;
					_003CisNewPhantomArenaActivity_003E5__3 = PhantomArenaModel.Instance.IsNewPhantomArenaActivity(activityId);
					deckBuilderCardInfoView.DetailPanel = new DeckBuilderCardDetailPanel();
					deckBuilderCardInfoView.DetailPanel.IsNewPhantomArenaActivity = _003CisNewPhantomArenaActivity_003E5__3;
					deckBuilderCardInfoView.OutlookUnlockPanel = new DeckBuilderCardOutlookUnlockPanel();
					deckBuilderCardInfoView.TabLayout = new GenericLayout<DeckBuilderCardInfoTabItem, DeckBuilderCardInfoTabItemData>(deckBuilderCardInfoView.GetLayoutBase(0), deckBuilderCardInfoView.CreateTabItem);
					deckBuilderCardInfoView.TabDataList = new List<TabData>();
					TabData item = new TabData
					{
						TabNameTextId = "PhantomBattle_1013",
						Panel = deckBuilderCardInfoView.DetailPanel,
						SequencePlayer = deckBuilderCardInfoView.DetailPanel,
						OnShow = deckBuilderCardInfoView.OnDetailPanelShow
					};
					deckBuilderCardInfoView.TabDataList.Add(item);
					if (_003Cdata_003E5__2.NeedOutlookTab)
					{
						TabData item2 = new TabData
						{
							TabNameTextId = "PhantomBattle_1014",
							Panel = deckBuilderCardInfoView.OutlookUnlockPanel,
							SequencePlayer = deckBuilderCardInfoView.OutlookUnlockPanel,
							OnShow = deckBuilderCardInfoView.OnOutLookPanelShow
						};
						deckBuilderCardInfoView.TabDataList.Add(item2);
					}
					deckBuilderCardInfoView.TabItemDataList = new DeckBuilderCardInfoTabItemData[deckBuilderCardInfoView.TabDataList.Count];
					for (int i = 0; i < deckBuilderCardInfoView.TabDataList.Count; i++)
					{
						TabData tabData = deckBuilderCardInfoView.TabDataList[i];
						tabData.TabIndex = i;
						DeckBuilderCardInfoTabItemData deckBuilderCardInfoTabItemData = new DeckBuilderCardInfoTabItemData
						{
							TabIndex = i,
							TabNameTextId = tabData.TabNameTextId,
							OnSelect = deckBuilderCardInfoView.OnToggleSelect
						};
						deckBuilderCardInfoView.TabItemDataList[i] = deckBuilderCardInfoTabItemData;
					}
					List<UniTask> list = new List<UniTask>();
					if (_003CisNewPhantomArenaActivity_003E5__3)
					{
						list.Add(deckBuilderCardInfoView.DetailPanel.CreateByResourceIdAsync("UiItem_CardDetailNew", deckBuilderCardInfoView.GetItem(4)));
					}
					else
					{
						list.Add(deckBuilderCardInfoView.DetailPanel.CreateByResourceIdAsync("UiItem_CardDetail", deckBuilderCardInfoView.GetItem(4)));
						list.Add(deckBuilderCardInfoView.OutlookUnlockPanel.CreateByResourceIdAsync("UiItem_CardLevelUp", deckBuilderCardInfoView.GetItem(4)));
					}
					list.Add(deckBuilderCardInfoView.TabLayout.RefreshByDataAsync(deckBuilderCardInfoView.TabItemDataList));
					list.Add(deckBuilderCardInfoView.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)deckBuilderCardInfoView.GetItem(1)).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val.GetResult();
				if (_003Cdata_003E5__2.CurrencyId.HasValue)
				{
					val2 = deckBuilderCardInfoView.CaptionItem.SetCurrencyItemList(new int[1] { _003Cdata_003E5__2.CurrencyId.Value });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_039e;
				}
				goto IL_03a5;
				IL_03a5:
				bool needOutlookTab = _003Cdata_003E5__2.NeedOutlookTab;
				((ULGUIBehaviour)deckBuilderCardInfoView.GetButton(2)).RootUIComp.Get().SetUIActive(needOutlookTab);
				((ULGUIBehaviour)deckBuilderCardInfoView.GetButton(3)).RootUIComp.Get().SetUIActive(needOutlookTab);
				UUIItem? item3 = deckBuilderCardInfoView.GetItem(5);
				if (item3 != null)
				{
					item3.SetUIActive(!_003CisNewPhantomArenaActivity_003E5__3);
				}
				goto end_IL_000e;
				IL_039e:
				val.GetResult();
				goto IL_03a5;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdata_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdata_003E5__2 = null;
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

	protected DeckBuilderCardInfoViewData? Data;

	protected DeckBuilderCardInfoTabItemData[]? TabItemDataList;

	protected List<TabData>? TabDataList;

	protected IDeckBuilderCardDetailPanelData? DetailPanelData;

	protected IDeckBuilderCardOutlookUnlockPanelData? OutlookUnlockPanelData;

	private DeckBuilderCardDetailPanel? DetailPanel;

	private DeckBuilderCardOutlookUnlockPanel? OutlookUnlockPanel;

	private GenericLayout<DeckBuilderCardInfoTabItem, DeckBuilderCardInfoTabItemData>? TabLayout;

	private PopupCaptionItem? CaptionItem;

	public DeckBuilderCardInfoView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUILayoutBase)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIButtonComponent)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(2, new Action(OnLeftArrowButtonClick)),
			(3, new Action(OnRightArrowButtonClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__11))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		RefreshView();
		SelectToggleByIndex(0, bPlayAnim: false);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnPhantomArenaCardUnlock));
		EventSystem.Instance.Add(EEventName.OnPhantomArenaCardOutlookUnlock, (Delegate)new Action<int>(OnPhantomArenaCardOutlookUnlock));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnPhantomArenaCardUnlock));
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaCardOutlookUnlock, (Delegate)new Action<int>(OnPhantomArenaCardOutlookUnlock));
	}

	protected override void OnBeforeShow()
	{
		int? selectedTabIndex = Data.SelectedTabIndex;
		if (selectedTabIndex.HasValue && selectedTabIndex.Value >= 0)
		{
			TabDataList[selectedTabIndex.Value].SequencePlayer?.PlayShowSequence();
		}
	}

	public void RefreshView()
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		if (Data == null)
		{
			return;
		}
		int curCardId = 0;
		DeckBuilderCardItemData deckBuilderCardItemData = null;
		if (Data.CardList != null && Data.CurCardIndex.HasValue)
		{
			deckBuilderCardItemData = Data.CardList[Data.CurCardIndex.Value];
			curCardId = deckBuilderCardItemData.CardId;
			Data.CurCardId = curCardId;
		}
		else
		{
			curCardId = Data.CurCardId;
		}
		DeckBuilderCardDetailPanelData deckBuilderCardDetailPanelData = new DeckBuilderCardDetailPanelData
		{
			DeckInfo = Data.DeckInfo,
			CardItemData = PhantomArenaModel.Instance.GetDetailViewCardData(curCardId),
			EntryIdList = PhantomArenaModel.Instance.GetDetailViewEntryData(curCardId).ToArray(),
			DetailItemData = PhantomArenaModel.Instance.GetDetailViewDetailItemData(curCardId, Data.DeckInfo),
			IsCardUnlocked = PhantomArenaModel.Instance.IsCardUnlock(curCardId)
		};
		if (Data.DeckInfo != null)
		{
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(curCardId);
			deckBuilderCardDetailPanelData.CurrencyId = phantomBattleCardConfig.UnlockConsumeItems()[0].ItemId;
			deckBuilderCardDetailPanelData.UnlockCost = phantomBattleCardConfig.UnlockConsumeItems()[0].Count;
			deckBuilderCardDetailPanelData.CardLimit = phantomBattleCardConfig.CardGroupNum;
		}
		if (Data.AddCardToDeck != null)
		{
			deckBuilderCardDetailPanelData.AddCardToDeck = () =>
			{
				Data?.AddCardToDeck?.Invoke(curCardId, 1);
			};
		}
		if (Data.RemoveCardFromDeck != null)
		{
			deckBuilderCardDetailPanelData.RemoveCardFromDeck = () =>
			{
				Data?.RemoveCardFromDeck?.Invoke(curCardId, 1);
			};
		}
		DetailPanelData = deckBuilderCardDetailPanelData;
		DetailPanel?.Refresh(deckBuilderCardDetailPanelData);
		if (Data.NeedOutlookTab)
		{
			DeckBuilderCardOutlookUnlockPanelData data = (DeckBuilderCardOutlookUnlockPanelData)(OutlookUnlockPanelData = new DeckBuilderCardOutlookUnlockPanelData
			{
				CardId = curCardId
			});
			OutlookUnlockPanel?.Refresh(data);
		}
	}

	private DeckBuilderCardInfoTabItem CreateTabItem()
	{
		return new DeckBuilderCardInfoTabItem();
	}

	private void OnToggleSelect(int newTabIndex)
	{
		SelectToggleByIndex(newTabIndex, bPlayAnim: true);
	}

	private void SelectToggleByIndex(int newTabIndex, bool bPlayAnim)
	{
		int? selectedTabIndex = Data.SelectedTabIndex;
		if (selectedTabIndex.HasValue && selectedTabIndex.Value >= 0)
		{
			TabDataList[selectedTabIndex.Value].Panel?.SetActive(visibility: false);
		}
		Data.SelectedTabIndex = newTabIndex;
		TabLayout?.SelectGridProxy(newTabIndex);
		TabData tabData = TabDataList[newTabIndex];
		tabData.Panel.SetActive(visibility: true);
		tabData.OnShow?.Invoke();
		if (bPlayAnim)
		{
			tabData.SequencePlayer?.PlayShowSequence();
		}
	}

	private void PlaySwitchSequence()
	{
		if (Data.SelectedTabIndex.HasValue)
		{
			TabDataList[Data.SelectedTabIndex.Value].SequencePlayer?.PlaySwitchSequence();
		}
	}

	private void OnDetailPanelShow()
	{
	}

	private void OnOutLookPanelShow()
	{
	}

	private void OnLeftArrowButtonClick()
	{
		if (Data != null && Data.CardList != null && Data.CurCardIndex.HasValue)
		{
			int value = ((Data.CurCardIndex.Value == 0) ? (Data.CardList.Length - 1) : (Data.CurCardIndex.Value - 1));
			Data.CurCardIndex = value;
			RefreshView();
			PlaySwitchSequence();
		}
	}

	private void OnRightArrowButtonClick()
	{
		if (Data != null && Data.CardList != null && Data.CurCardIndex.HasValue)
		{
			int value = ((Data.CurCardIndex.Value != Data.CardList.Length - 1) ? (Data.CurCardIndex.Value + 1) : 0);
			Data.CurCardIndex = value;
			RefreshView();
			PlaySwitchSequence();
		}
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnPhantomArenaCardUnlock(int cardId)
	{
		if (cardId == Data.CurCardId)
		{
			RefreshView();
		}
	}

	private void OnPhantomArenaCardOutlookUnlock(int cardId)
	{
		if (cardId == Data.CurCardId)
		{
			RefreshView();
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "UnlockCard")
		{
			return DetailPanel?.GetGuideUiItemAndUiItemForShowEx(configParams);
		}
		return null;
	}
}
