using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.PhantomArena.Common.CardDetail;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderDeckSlotsPanel : UiPanelBase
{
	private static class EComponents
	{
		public const int NameText = 0;

		public const int CoreMaskToggle = 1;

		public const int CoreMaskItem = 2;

		public const int CoreCardSlotCountText = 3;

		public const int CoreElementLayout = 4;

		public const int CoreCardSlotEmptyItem = 5;

		public const int CoreCardSlotLockedItem = 6;

		public const int CoreCardSlotItem = 7;

		public const int NormalMaskToggle = 8;

		public const int NormalMaskItem = 9;

		public const int NormalCardSlotCountText = 10;

		public const int NormalElementLayout = 11;

		public const int NormalCardSlotEmptyItem = 12;

		public const int NormalCardSlotScrollView = 13;

		public const int NormalCardSlotLayout = 14;

		public const int NormalCardSlotItem = 15;

		public const int FieldCardItem = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeckBuilderDeckSlotsPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeckBuilderDeckSlotsPanel deckBuilderDeckSlotsPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deckBuilderDeckSlotsPanel.CoreSlotItem = deckBuilderDeckSlotsPanel.CreateCoreSlotItem();
					deckBuilderDeckSlotsPanel.NormalSlotScrollLayout = new GenericScrollViewNew<DeckBuilderCardSlotItem, IDeckBuilderCardSlotItemData>(deckBuilderDeckSlotsPanel.GetScrollViewWithScrollbar(13), deckBuilderDeckSlotsPanel.CreateNormalSlotItem, null, isRefreshAsync: false, (UUILayoutBase?)(object)deckBuilderDeckSlotsPanel.GetVerticalLayout(14));
					deckBuilderDeckSlotsPanel.CoreElementLayout = new GenericLayout<CardElementItem, ECardElement>(deckBuilderDeckSlotsPanel.GetLayoutBase(4), deckBuilderDeckSlotsPanel.CreateElementItem);
					deckBuilderDeckSlotsPanel.NormalElementLayout = new GenericLayout<CardElementItem, ECardElement>(deckBuilderDeckSlotsPanel.GetLayoutBase(11), deckBuilderDeckSlotsPanel.CreateElementItem);
					List<UniTask> list = new List<UniTask>();
					if (deckBuilderDeckSlotsPanel.GetItem(16) != null)
					{
						deckBuilderDeckSlotsPanel.FieldCardItem = new DeckBuilderFieldCardItem();
						deckBuilderDeckSlotsPanel.FieldCardItem.FieldSlotItem = deckBuilderDeckSlotsPanel.CreateFieldSlotItem();
						list.Add(deckBuilderDeckSlotsPanel.FieldCardItem.CreateThenShowByActorAsync(((UActorComponent)deckBuilderDeckSlotsPanel.GetItem(16)).GetOwner()));
					}
					list.Add(deckBuilderDeckSlotsPanel.CoreSlotItem.CreateThenShowByActorAsync(((UActorComponent)deckBuilderDeckSlotsPanel.GetItem(7)).GetOwner()));
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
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
				UUIExtendToggle extendToggle = deckBuilderDeckSlotsPanel.GetExtendToggle(1);
				UUIExtendToggle extendToggle2 = deckBuilderDeckSlotsPanel.GetExtendToggle(8);
				extendToggle.SetToggleState((EToggleState)2, false, false, false);
				deckBuilderDeckSlotsPanel.SlotAreaInfoMap[EPhantomArenaDeckSlotType.Core] = new SlotAreaInfo
				{
					SlotType = EPhantomArenaDeckSlotType.Core,
					Toggle = extendToggle,
					MaskItem = deckBuilderDeckSlotsPanel.GetItem(2),
					Enabled = false
				};
				extendToggle2.SetToggleState((EToggleState)2, false, false, false);
				deckBuilderDeckSlotsPanel.SlotAreaInfoMap[EPhantomArenaDeckSlotType.Normal] = new SlotAreaInfo
				{
					SlotType = EPhantomArenaDeckSlotType.Normal,
					Toggle = extendToggle2,
					MaskItem = deckBuilderDeckSlotsPanel.GetItem(9),
					Enabled = false
				};
				extendToggle.OnStateChange.Add((Action<EToggleState>)deckBuilderDeckSlotsPanel.OnCoreMaskToggleChange);
				extendToggle2.OnStateChange.Add((Action<EToggleState>)deckBuilderDeckSlotsPanel.OnNormalMaskToggleChange);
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

	private const float ITEM_LOCATION_TOLERANCE = 0.1f;

	protected IDeckBuilderDeckSlotsPanelData? Data;

	protected IDeckBuilderCardSlotItemData? CurCoreSlotData;

	protected IDeckBuilderCardSlotItemData? CurFieldSlotData;

	protected List<IDeckBuilderCardSlotItemData> CurNormalSlotDataList = new List<IDeckBuilderCardSlotItemData>();

	private DeckBuilderCardSlotItem? CoreSlotItem;

	private DeckBuilderFieldCardItem? FieldCardItem;

	protected GenericScrollViewNew<DeckBuilderCardSlotItem, IDeckBuilderCardSlotItemData>? NormalSlotScrollLayout;

	protected GenericLayout<CardElementItem, ECardElement>? CoreElementLayout;

	protected GenericLayout<CardElementItem, ECardElement>? NormalElementLayout;

	private int SelectedCardId;

	private EPhantomArenaDeckSlotType ActiveSlotArea;

	private readonly Dictionary<EPhantomArenaDeckSlotType, SlotAreaInfo> SlotAreaInfoMap = new Dictionary<EPhantomArenaDeckSlotType, SlotAreaInfo>();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(9, typeof(UUIItem)),
			(4, typeof(UUILayoutBase)),
			(3, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(11, typeof(UUILayoutBase)),
			(10, typeof(UUIText)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIScrollViewWithScrollbarComponent)),
			(14, typeof(UUIVerticalLayout)),
			(15, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(1, typeof(UUIExtendToggle)),
			(8, typeof(UUIExtendToggle)),
			(16, typeof(UUIItem))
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

	public void RefreshByData(IDeckBuilderDeckSlotsPanelData data)
	{
		Data = data;
		if (FieldCardItem != null)
		{
			FieldCardItem.OnEffectBtnClickCallback = Data.OnFieldCardItemEffectBtnClick;
			FieldCardItem.FieldSlotItem.LongPressStartTime = (Data?.SlotLongPressStartTime).GetValueOrDefault();
			FieldCardItem.FieldSlotItem.LongPressEndTime = (Data?.SlotLongPressEndTime).GetValueOrDefault();
		}
		if (CoreSlotItem != null)
		{
			CoreSlotItem.LongPressStartTime = (Data?.SlotLongPressStartTime).GetValueOrDefault();
			CoreSlotItem.LongPressEndTime = (Data?.SlotLongPressEndTime).GetValueOrDefault();
		}
		if (data.IsNeedRequestCheckCardSkillUnlock)
		{
			PhantomArenaController.Instance.RequestCheckCardSkillUnlock(data.DeckInfo, OnRefreshFieldCardEffectUnlock);
		}
		RefreshCardSlot();
		RefreshCardSlotElements();
		RefreshNameText();
	}

	public void RefreshCardSlot(int? needPlayAddAnimCard = null, bool keepContentPosition = false)
	{
		RefreshCoreCardSlot(needPlayAddAnimCard);
		RefreshFieldCardSlot(needPlayAddAnimCard);
		RefreshNormalCardSlot(needPlayAddAnimCard, keepContentPosition);
	}

	private IDeckBuilderCardSlotItemData CreateSlotItemData(DeckCardSlotInfo slotInfo)
	{
		int cardId = slotInfo.CardId;
		bool flag = Data.ShowLocked && !PhantomArenaModel.Instance.IsCardUnlock(cardId);
		bool redDotState = flag && PhantomArenaModel.Instance.CanCardUnlock(cardId);
		bool outlookUnlocked = Data.ShowOutlook && PhantomArenaModel.Instance.IsCardOutlookUnlock(cardId);
		return new DeckBuilderCardSlotItemData
		{
			SlotInfo = slotInfo,
			Locked = flag,
			RedDotState = redDotState,
			OutlookUnlocked = outlookUnlocked,
			NeedPlayAddAnim = false
		};
	}

	public void RefreshCoreCardSlot(int? needPlayAddAnimCard = null)
	{
		DeckInfo deckInfo = Data.DeckInfo;
		DeckCardSlotInfo coreCardSlot = deckInfo.GetCoreCardSlot();
		bool flag = deckInfo.IsCoreCardSlotLocked();
		bool flag2 = coreCardSlot != null;
		CoreSlotItem.SetActive(!flag & flag2);
		GetItem(5).SetUIActive(!flag && !flag2);
		GetItem(6).SetUIActive(flag);
		int value = coreCardSlot?.Count ?? 0;
		int coreCardCountLimit = deckInfo.GetCoreCardCountLimit();
		GetText(3).SetText($"{value}/{coreCardCountLimit}", true);
		if (coreCardSlot != null)
		{
			CurCoreSlotData = CreateSlotItemData(coreCardSlot);
			if (needPlayAddAnimCard.HasValue && needPlayAddAnimCard.Value == CurCoreSlotData.SlotInfo.CardId)
			{
				CurCoreSlotData.NeedPlayAddAnim = true;
			}
			CoreSlotItem.Refresh(CurCoreSlotData, isSelected: false, 0);
		}
	}

	public void RefreshFieldCardSlot(int? needPlayAddAnimCard = null)
	{
		if (!Data.IsNeedFieldCard)
		{
			FieldCardItem?.SetUiActive(visibility: false);
			return;
		}
		FieldCardItem?.SetUiActive(visibility: true);
		DeckInfo deckInfo = Data.DeckInfo;
		FieldCardItem?.RefreshItem(deckInfo, needPlayAddAnimCard);
		DeckCardSlotInfo fieldCardSlot = deckInfo.GetFieldCardSlot();
		if (fieldCardSlot != null)
		{
			IDeckBuilderCardSlotItemData deckBuilderCardSlotItemData = CreateSlotItemData(fieldCardSlot);
			if (needPlayAddAnimCard.HasValue && needPlayAddAnimCard.Value == deckBuilderCardSlotItemData.SlotInfo.CardId)
			{
				deckBuilderCardSlotItemData.NeedPlayAddAnim = true;
			}
			FieldCardItem?.RefreshSlotItem(deckBuilderCardSlotItemData);
		}
	}

	public void RefreshNormalCardSlot(int? needPlayAddAnimCard = null, bool keepContentPosition = false, int scrollToSlotId = 0)
	{
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		DeckInfo deckInfo = Data.DeckInfo;
		List<DeckCardSlotInfo> list = new List<DeckCardSlotInfo>(deckInfo.GetNormalCardSlotList());
		PhantomArenaModel.Instance.SortCardSlotList(list, Data.SortContext);
		CurNormalSlotDataList.Clear();
		foreach (DeckCardSlotInfo item in list)
		{
			IDeckBuilderCardSlotItemData deckBuilderCardSlotItemData = CreateSlotItemData(item);
			deckBuilderCardSlotItemData.NeedPlayAddAnim = needPlayAddAnimCard.HasValue && needPlayAddAnimCard.Value == deckBuilderCardSlotItemData.SlotInfo.CardId;
			CurNormalSlotDataList.Add(deckBuilderCardSlotItemData);
		}
		NormalSlotScrollLayout?.RefreshByData(CurNormalSlotDataList, () =>
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			if (scrollToSlotId != 0)
			{
				int num = CurNormalSlotDataList.FindIndex((IDeckBuilderCardSlotItemData slot) => slot.SlotInfo.CardId == scrollToSlotId);
				if (num >= 0)
				{
					UUIItem itemByIndex = NormalSlotScrollLayout.GetItemByIndex(num);
					if (itemByIndex != null && (int)NormalSlotScrollLayout.IsItemInViewport(itemByIndex, 0.1f) != 0)
					{
						NormalSlotScrollLayout.ScrollTo(itemByIndex);
					}
				}
			}
		});
		bool flag = CurNormalSlotDataList.Count > 0;
		((ULGUIBehaviour)GetVerticalLayout(14)).RootUIComp.Get().SetUIActive(flag);
		GetItem(12).SetUIActive(!flag);
		int normalCardCount = deckInfo.GetNormalCardCount();
		int normalCardCountLimit = deckInfo.GetNormalCardCountLimit();
		GetText(10).SetText($"{normalCardCount}/{normalCardCountLimit}", true);
	}

	private void OnRefreshFieldCardEffectUnlock(PhantomBattleCheckCardSkillUnlockResponse info)
	{
		RefreshFieldCardEffectUnlock(info);
	}

	public void RefreshFieldCardEffectUnlock(PhantomBattleCheckCardSkillUnlockResponse info)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		DeckCardSlotInfo fieldCardSlot = Data.DeckInfo.GetFieldCardSlot();
		if (fieldCardSlot != null && FieldCardItem != null)
		{
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(fieldCardSlot.CardId);
			string conditionDesc = ((info.CurNum >= info.TargetNum) ? phantomBattleCardConfig.FieldConditionDesc : phantomBattleCardConfig.FieldUnlockConditionDesc);
			CardDetailConditionOutData data = new CardDetailConditionOutData
			{
				CurrentProgress = info.CurNum,
				MaxProgress = info.TargetNum,
				Icon = phantomBattleCardConfig.FieldConditionIcon,
				ConditionDesc = conditionDesc
			};
			FieldCardItem?.RefreshEffectUnlock(data);
		}
	}

	public void RefreshCardSlotElements()
	{
		RefreshCoreCardSlotElement();
		RefreshNormalCardSlotElement();
	}

	private void RefreshCoreCardSlotElement()
	{
		DeckCardSlotInfo coreCardSlot = Data.DeckInfo.GetCoreCardSlot();
		List<int> list = new List<int>();
		if (coreCardSlot != null)
		{
			list.Add(coreCardSlot.Element);
		}
		List<ECardElement> list2 = new List<ECardElement>(list.Count);
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add((ECardElement)list[i]);
		}
		CoreElementLayout?.RefreshByData(list2);
	}

	private void RefreshNormalCardSlotElement()
	{
		NormalElementLayout?.RefreshByData(Data.DeckInfo.GetElementList());
	}

	public void RefreshNameText()
	{
		GetText(0).SetText(Data.DeckInfo.GetDeckName(), true);
	}

	public void RefreshBySortContext(CardSlotSortContext sortContext)
	{
		Data.SortContext = sortContext;
		RefreshNormalCardSlot();
	}

	public bool SelectFieldCardSlot()
	{
		DeckCardSlotInfo fieldCardSlot = Data.DeckInfo.GetFieldCardSlot();
		if (fieldCardSlot == null)
		{
			return false;
		}
		NormalSlotScrollLayout?.SelectGridProxy();
		CoreSlotItem.OnDeselected(fireEvent: false);
		SelectedCardId = fieldCardSlot.CardId;
		return true;
	}

	public bool SelectCoreCardSlot()
	{
		DeckCardSlotInfo coreCardSlot = Data.DeckInfo.GetCoreCardSlot();
		if (coreCardSlot == null)
		{
			return false;
		}
		NormalSlotScrollLayout?.SelectGridProxy();
		FieldCardItem?.FieldSlotItem?.OnDeselected(fireEvent: false);
		CoreSlotItem.OnSelected(fireEvent: false);
		SelectedCardId = coreCardSlot.CardId;
		return true;
	}

	public bool SelectNormalCardSlotByIndex(int index)
	{
		CoreSlotItem.OnDeselected(fireEvent: false);
		FieldCardItem?.FieldSlotItem?.OnDeselected(fireEvent: false);
		NormalSlotScrollLayout.SelectGridProxy(index);
		if (index < 0 || index >= CurNormalSlotDataList.Count)
		{
			Log.Instance.Error((ELogModule)272, (ELogAuthor)44, "SelectNormalCardSlotByIndex Error, index out of range", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		SelectedCardId = CurNormalSlotDataList[index].SlotInfo.CardId;
		return true;
	}

	public void RefreshOutlookByCardId(int cardId)
	{
		bool outlookUnlocked = Data.ShowOutlook && PhantomArenaModel.Instance.IsCardOutlookUnlock(cardId);
		IDeckBuilderCardSlotItemData curCoreSlotData = CurCoreSlotData;
		if (curCoreSlotData != null && cardId == curCoreSlotData.SlotInfo.CardId)
		{
			curCoreSlotData.OutlookUnlocked = outlookUnlocked;
			CoreSlotItem.RefreshOutlookState();
			return;
		}
		int num = CurNormalSlotDataList.FindIndex((IDeckBuilderCardSlotItemData slot) => slot.SlotInfo.CardId == cardId);
		if (num >= 0)
		{
			CurNormalSlotDataList[num].OutlookUnlocked = outlookUnlocked;
			NormalSlotScrollLayout.GetScrollItemByIndex(num)?.RefreshOutlookState();
		}
	}

	private DeckBuilderCardSlotItem CreateNormalSlotItem()
	{
		return new DeckBuilderCardSlotItem
		{
			LongPressStartTime = (Data?.SlotLongPressStartTime).GetValueOrDefault(),
			LongPressEndTime = (Data?.SlotLongPressEndTime).GetValueOrDefault(),
			CanToggleChange = CanNormalSlotItemToggleChange,
			ShortClickCallback = (DeckBuilderCardSlotItem item) =>
			{
				Data?.OnNormalSlotItemSortClick?.Invoke(item);
			},
			LongPressCallback = (DeckBuilderCardSlotItem item, float progress) =>
			{
				Data?.OnNormalSlotItemLongPress?.Invoke(item, progress);
			},
			LongPressEndCallback = Data?.OnSlotItemLongPressEnd,
			OnToggleStateChange = (DeckBuilderCardSlotItem item, EToggleState state) =>
			{
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				Data?.OnNormalSlotItemToggleStateChange?.Invoke(item, state);
			},
			OnPointEnterCallback = (int cardId) =>
			{
				Data?.OnSlotCardPointEnterCallback?.Invoke(cardId);
			},
			OnPointExitCallback = () =>
			{
				Data?.OnSlotCardPointExitCallback?.Invoke();
			}
		};
	}

	private bool CanNormalSlotItemToggleChange(DeckBuilderCardSlotItem item)
	{
		return Data.CanNormalSlotItemToggleChange(item);
	}

	private DeckBuilderCardSlotItem CreateCoreSlotItem()
	{
		return new DeckBuilderCardSlotItem
		{
			CanToggleChange = CanCoreSlotItemToggleChange,
			ShortClickCallback = (DeckBuilderCardSlotItem item) =>
			{
				Data?.OnCoreSlotItemSortClick?.Invoke(item);
			},
			LongPressCallback = (DeckBuilderCardSlotItem item, float progress) =>
			{
				Data?.OnCoreSlotItemLongPress?.Invoke(item, progress);
			},
			LongPressEndCallback = () =>
			{
				Data?.OnSlotItemLongPressEnd?.Invoke();
			},
			OnToggleStateChange = (DeckBuilderCardSlotItem item, EToggleState state) =>
			{
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				Data?.OnCoreSlotItemToggleStateChange?.Invoke(item, state);
			},
			OnPointEnterCallback = (int cardId) =>
			{
				Data?.OnSlotCardPointEnterCallback?.Invoke(cardId);
			},
			OnPointExitCallback = () =>
			{
				Data?.OnSlotCardPointExitCallback?.Invoke();
			}
		};
	}

	private bool CanCoreSlotItemToggleChange(DeckBuilderCardSlotItem item)
	{
		return Data.CanCoreSlotItemToggleChange(item);
	}

	private DeckBuilderCardSlotItem CreateFieldSlotItem()
	{
		return new DeckBuilderCardSlotItem
		{
			CanToggleChange = CanFieldSlotItemToggleChange,
			ShortClickCallback = (DeckBuilderCardSlotItem item) =>
			{
				Data?.OnCoreSlotItemSortClick?.Invoke(item);
			},
			LongPressCallback = (DeckBuilderCardSlotItem item, float progress) =>
			{
				Data?.OnCoreSlotItemLongPress?.Invoke(item, progress);
			},
			LongPressEndCallback = () =>
			{
				Data?.OnSlotItemLongPressEnd?.Invoke();
			},
			OnToggleStateChange = (DeckBuilderCardSlotItem item, EToggleState state) =>
			{
				//IL_0016: Unknown result type (might be due to invalid IL or missing references)
				Data?.OnFieldSlotItemToggleStateChange?.Invoke(item, state);
			},
			OnPointEnterCallback = (int cardId) =>
			{
				Data?.OnSlotCardPointEnterCallback?.Invoke(cardId);
			},
			OnPointExitCallback = () =>
			{
				Data?.OnSlotCardPointExitCallback?.Invoke();
			}
		};
	}

	private bool CanFieldSlotItemToggleChange(DeckBuilderCardSlotItem item)
	{
		return Data.CanFieldSlotItemToggleChange(item);
	}

	private CardElementItem CreateElementItem()
	{
		return new CardElementItem();
	}

	public int GetSelectedCardId()
	{
		return SelectedCardId;
	}

	private void OnNormalMaskToggleChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SwitchMaskState(EPhantomArenaDeckSlotType.Normal);
		}
	}

	private void OnCoreMaskToggleChange(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SwitchMaskState(EPhantomArenaDeckSlotType.Core);
		}
	}

	public void SetMaskAreaEnabled(EPhantomArenaDeckSlotType area, bool enabled)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		if (!SlotAreaInfoMap.TryGetValue(area, out SlotAreaInfo value) || value.Enabled == enabled)
		{
			return;
		}
		value.Enabled = enabled;
		UUIExtendToggle toggle = value.Toggle;
		if (!enabled)
		{
			toggle.SetToggleState((EToggleState)2, false, false, false);
			if (ActiveSlotArea == area)
			{
				ActiveSlotArea = EPhantomArenaDeckSlotType.None;
			}
		}
		else if (ActiveSlotArea == area)
		{
			value.MaskItem.SetUIActive(false);
			toggle.SetToggleState((EToggleState)1, false, false, false);
		}
		else
		{
			value.MaskItem.SetUIActive(true);
			toggle.SetToggleState((EToggleState)0, false, false, false);
		}
	}

	public void SwitchMaskState(EPhantomArenaDeckSlotType activeSlotArea)
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		if (ActiveSlotArea != activeSlotArea && SlotAreaInfoMap.TryGetValue(activeSlotArea, out SlotAreaInfo value) && value.Enabled)
		{
			SlotAreaInfoMap.TryGetValue(ActiveSlotArea, out SlotAreaInfo value2);
			SlotAreaInfo slotAreaInfo = SlotAreaInfoMap[activeSlotArea];
			ActiveSlotArea = activeSlotArea;
			if (value2 != null && value2.Enabled)
			{
				value2.MaskItem.SetUIActive(true);
				value2.Toggle.SetToggleState((EToggleState)0, false, false, false);
			}
			if (slotAreaInfo != null && slotAreaInfo.Enabled)
			{
				slotAreaInfo.MaskItem.SetUIActive(false);
				slotAreaInfo.Toggle.SetToggleState((EToggleState)1, false, false, false);
			}
		}
	}

	public void GamepadTriggerDeckBuilderCardInfoView(UUIItem uiItem)
	{
		if (uiItem == CoreSlotItem.GetRootItem())
		{
			CoreSlotItem.TriggerLongPress();
			return;
		}
		for (int i = 0; i < CurNormalSlotDataList.Count; i++)
		{
			DeckBuilderCardSlotItem scrollItemByIndex = NormalSlotScrollLayout.GetScrollItemByIndex(i);
			if (scrollItemByIndex?.GetRootItem() == uiItem)
			{
				scrollItemByIndex.TriggerLongPress();
				break;
			}
		}
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "CardInGroup")
		{
			int index = int.Parse(configParams[1]);
			UUIItem val = NormalSlotScrollLayout?.GetItemByIndex(index);
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
