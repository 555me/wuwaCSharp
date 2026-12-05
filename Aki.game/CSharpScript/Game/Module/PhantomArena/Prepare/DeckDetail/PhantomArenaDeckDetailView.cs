using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PhantomArena.Common.CardDetail;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckDetail;

public class PhantomArenaDeckDetailView : UiViewBase
{
	private static class EComponents
	{
		public const int CaptionItem = 0;

		public const int DeckSlotsPanelItem = 1;

		public const int CardItem = 2;

		public const int DetailItem = 3;

		public const int EntryRootItem = 4;

		public const int EntryDescLayout = 5;

		public const int EntryDescLayoutItem = 6;

		public const int UnlockBtnItem = 7;

		public const int ConfirmBtnItem = 8;

		public const int TipText = 9;

		public const int EntryBgItem = 10;

		public const int EntryLineItem = 11;

		public const int CardDescBtn = 12;

		public const int CardAndDetailRootItem = 13;

		public const int LockTipItem = 14;

		public const int LockTipText = 15;

		public const int MaskButton = 16;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PhantomArenaDeckDetailView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0285: Unknown result type (might be due to invalid IL or missing references)
			//IL_028a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0291: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_014b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_0257: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_026c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PhantomArenaDeckDetailView CS_0024_003C_003E8__locals51 = _003C_003E4__this;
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
						goto IL_02a0;
					}
					CS_0024_003C_003E8__locals51.Data = CS_0024_003C_003E8__locals51.OpenParam as IPhantomArenaDeckDetailViewData;
					CS_0024_003C_003E8__locals51.CaptionItem = new PopupCaptionItem();
					CS_0024_003C_003E8__locals51.CardItem = new DetailViewCardItem();
					CS_0024_003C_003E8__locals51.CardItem.IsNewPhantomArenaActivity = PhantomArenaModel.Instance.IsNewPhantomArenaActivity(CS_0024_003C_003E8__locals51.Data.ActivityId);
					CS_0024_003C_003E8__locals51.DetailItem = new CardDetailItem();
					CS_0024_003C_003E8__locals51.EntryDescLayoutItem = new CardDetailEntryDescLayoutItem(CS_0024_003C_003E8__locals51.GetLayoutBase(5));
					CS_0024_003C_003E8__locals51.UnlockBtnItem = new ButtonItem();
					CS_0024_003C_003E8__locals51.ConfirmBtnItem = new ButtonItem();
					CS_0024_003C_003E8__locals51.DeckSlotsPanel = new DeckBuilderDeckSlotsPanel();
					CS_0024_003C_003E8__locals51.TipLevelSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals51.GetItem(13));
					CS_0024_003C_003E8__locals51.TipLevelSequencePlayer.BindSequenceCloseEvent(CS_0024_003C_003E8__locals51.OnSeqEnd);
					val2 = UniTask.WhenAll(new UniTask[6]
					{
						CS_0024_003C_003E8__locals51.CardItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(2)).GetOwner()),
						CS_0024_003C_003E8__locals51.DetailItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(3)).GetOwner()),
						CS_0024_003C_003E8__locals51.UnlockBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(7)).GetOwner()),
						CS_0024_003C_003E8__locals51.DeckSlotsPanel.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(1)).GetOwner()),
						CS_0024_003C_003E8__locals51.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(0)).GetOwner()),
						CS_0024_003C_003E8__locals51.ConfirmBtnItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals51.GetItem(8)).GetOwner())
					});
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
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
				if (CS_0024_003C_003E8__locals51.Data.ShowLocked)
				{
					CS_0024_003C_003E8__locals51.Data.CurrencyId = PhantomArenaModel.Instance.GetDustItemId(CS_0024_003C_003E8__locals51.Data.ActivityId);
					val2 = CS_0024_003C_003E8__locals51.CaptionItem.SetCurrencyItemList(new int[1] { CS_0024_003C_003E8__locals51.Data.CurrencyId.Value });
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_02a0;
				}
				goto IL_02a7;
				IL_02a0:
				val.GetResult();
				goto IL_02a7;
				IL_02a7:
				CS_0024_003C_003E8__locals51.UnlockBtnItem.SetFunction(CS_0024_003C_003E8__locals51.OnUnlockCardBtnClick);
				if (CS_0024_003C_003E8__locals51.Data.IsRecommend == true)
				{
					CS_0024_003C_003E8__locals51.ConfirmBtnItem.SetLocalTextNew("PhantomBattle_1136");
					CS_0024_003C_003E8__locals51.ConfirmBtnItem.SetFunction(CS_0024_003C_003E8__locals51.OnConfirmBtnClick);
				}
				else
				{
					CS_0024_003C_003E8__locals51.ConfirmBtnItem.SetLocalTextNew("PrefabTextItem_1418254434_Text");
					CS_0024_003C_003E8__locals51.ConfirmBtnItem.SetFunction((int _) =>
					{
						CS_0024_003C_003E8__locals51.OnCloseBtnClick();
					});
				}
				CS_0024_003C_003E8__locals51.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals51.OnCloseBtnClick);
				CS_0024_003C_003E8__locals51.CaptionItem.SetHelpBtnActive(state: false);
				CS_0024_003C_003E8__locals51.DeckSlotsPanel.SetMaskAreaEnabled(EPhantomArenaDeckSlotType.Core, enabled: false);
				CS_0024_003C_003E8__locals51.DeckSlotsPanel.SetMaskAreaEnabled(EPhantomArenaDeckSlotType.Normal, enabled: false);
				CS_0024_003C_003E8__locals51.RefreshDeckSlotsPanel();
				CS_0024_003C_003E8__locals51.SelectFirstCardSlot();
				CS_0024_003C_003E8__locals51.IsEntryShow = false;
				CS_0024_003C_003E8__locals51.RefreshEntryShowState();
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

	private IPhantomArenaDeckDetailViewData Data;

	private PopupCaptionItem CaptionItem;

	private DetailViewCardItem CardItem;

	private CardDetailItem DetailItem;

	private CardDetailEntryDescLayoutItem EntryDescLayoutItem;

	private DeckBuilderDeckSlotsPanel DeckSlotsPanel;

	private ButtonItem UnlockBtnItem;

	private ButtonItem ConfirmBtnItem;

	private LevelSequencePlayer TipLevelSequencePlayer;

	private bool IsEntryShow;

	public PhantomArenaDeckDetailView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUILayoutBase)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIText)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIButtonComponent)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIItem)),
			(15, typeof(UUIText)),
			(16, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(12, new Action(OnCardDescBtnClick)),
			(16, new Action(OnMaskBtnClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__12))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnPhantomArenaCardUnlock));
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnPhantomArenaCardUnlock, (Delegate)new Action<int>(OnPhantomArenaCardUnlock));
	}

	public void RefreshDeckSlotsPanel()
	{
		bool isNeedFieldCard = PhantomArenaModel.Instance.IsNewPhantomArenaActivity(Data.ActivityId);
		DeckBuilderDeckSlotsPanelData data = new DeckBuilderDeckSlotsPanelData
		{
			DeckInfo = Data.DeckInfo,
			OnCoreSlotItemToggleStateChange = OnCoreSlotItemToggleStateChange,
			CanCoreSlotItemToggleChange = CanCoreSlotItemToggleChange,
			OnNormalSlotItemToggleStateChange = OnNormalSlotItemToggleStateChange,
			CanNormalSlotItemToggleChange = CanNormalSlotItemToggleChange,
			OnFieldSlotItemToggleStateChange = OnFieldSlotItemToggleStateChange,
			CanFieldSlotItemToggleChange = CanFieldSlotItemToggleChange,
			SortContext = new CardSlotSortContext
			{
				SortType = ECardSlotSortType.Cost,
				IsAscending = true
			},
			ShowLocked = Data.ShowLocked,
			ShowOutlook = Data.ShowLocked,
			IsNeedFieldCard = isNeedFieldCard,
			IsNeedRequestCheckCardSkillUnlock = true
		};
		DeckSlotsPanel?.RefreshByData(data);
	}

	public void SelectFirstCardSlot()
	{
		if (!SelectCoreCardSlot())
		{
			SelectNormalCardSlotByIndex(0);
		}
	}

	public bool SelectFieldCardSlot()
	{
		if (!DeckSlotsPanel.SelectFieldCardSlot())
		{
			return false;
		}
		Data.CurCardId = DeckSlotsPanel.GetSelectedCardId();
		RefreshCardDetail();
		return true;
	}

	public bool SelectCoreCardSlot()
	{
		if (!DeckSlotsPanel.SelectCoreCardSlot())
		{
			return false;
		}
		Data.CurCardId = DeckSlotsPanel.GetSelectedCardId();
		RefreshCardDetail();
		return true;
	}

	public void SelectNormalCardSlotByIndex(int index)
	{
		DeckSlotsPanel.SelectNormalCardSlotByIndex(index);
		Data.CurCardId = DeckSlotsPanel.GetSelectedCardId();
		RefreshCardDetail();
	}

	public void RefreshCardDetail()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		int value = Data.CurCardId.Value;
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(value);
		Dictionary<int, int> dictionary = phantomBattleCardConfig.InitAttack();
		int attack = (dictionary.ContainsKey(0) ? dictionary[0] : 0);
		int life = (dictionary.ContainsKey(1) ? dictionary[1] : 0);
		int cost = phantomBattleCardConfig.Cost;
		Data.IsUnlock = IsCardUnlock(value);
		RefreshDetailLockState();
		bool flag = Data.ShowLocked && PhantomArenaModel.Instance.IsCardOutlookUnlock(value);
		ECardFaceType cardFaceType = ((flag && PhantomArenaModel.Instance.CheckCardSpineConfigValid(value)) ? ECardFaceType.Spine : ECardFaceType.Texture);
		DetailViewCardItemData detailViewCardItemData = new DetailViewCardItemData
		{
			IsLock = !Data.IsUnlock.Value,
			CardId = value,
			Cost = cost,
			Attack = attack,
			Life = life,
			Element = phantomBattleCardConfig.Element,
			CardFaceTexturePath = phantomBattleCardConfig.CardFaceTexture,
			CardSpineData = PhantomArenaModel.Instance.CreateCardSpineData(value),
			OutlookUnlocked = flag,
			CardFaceType = cardFaceType,
			CardType = (ECardType)phantomBattleCardConfig.Type
		};
		Data.CardItemData = detailViewCardItemData;
		CardItem.Refresh(detailViewCardItemData);
		int[] array = phantomBattleCardConfig.CardFactorId();
		CardDetailItemData detailViewDetailItemData = PhantomArenaModel.Instance.GetDetailViewDetailItemData(value, Data.DeckInfo);
		Data.DetailItemData = detailViewDetailItemData;
		DetailItem.Refresh(detailViewDetailItemData);
		List<int> list = new List<int>();
		list.AddRange(phantomBattleCardConfig.GetEntryIdListBytes());
		int[] array2 = array;
		foreach (int factorConfigId in array2)
		{
			PhantomBattleFactor phantomBattleFactorConfig = PhantomArenaConfig.Instance.GetPhantomBattleFactorConfig(factorConfigId);
			int entryId = phantomBattleFactorConfig.EntryId;
			if (entryId > 0 && !list.Contains(entryId))
			{
				list.Add(entryId);
			}
		}
		Data.EntryList = list;
		EntryDescLayoutItem.Refresh(list);
	}

	protected bool IsCardUnlock(int cardId)
	{
		if (Data.ShowLocked)
		{
			return PhantomArenaModel.Instance.IsCardUnlock(cardId);
		}
		return true;
	}

	protected void RefreshDetailLockState()
	{
		UpdateCardDetailLockStateContext context = new UpdateCardDetailLockStateContext
		{
			CardId = Data.CurCardId.Value,
			LockTipItem = GetItem(14),
			LockTipText = GetText(15),
			TipText = GetText(9),
			UnlockBtnItem = UnlockBtnItem,
			IsUnLocked = IsCardUnlock(Data.CurCardId.Value),
			ShowUnlockRedDotWhenCanUnlock = true
		};
		PhantomArenaController.Instance.UpdateCardDetailLockState(context);
	}

	protected void RefreshCardItemLockState()
	{
		CardItem.RefreshIsLocked();
	}

	public void RefreshLockState()
	{
		int? curCardId = Data.CurCardId;
		if (curCardId.HasValue)
		{
			Data.IsUnlock = IsCardUnlock(curCardId.Value);
			Data.CardItemData.IsLock = !Data.IsUnlock.Value;
			RefreshDetailLockState();
			RefreshCardItemLockState();
			RefreshDeckSlotsPanel();
		}
	}

	private void OnUnlockCardBtnClick(int _)
	{
		PhantomArenaController.Instance.CardUnlockRequest(Data.CurCardId.Value);
	}

	private void OnCoreSlotItemToggleStateChange(DeckBuilderCardSlotItem item, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectCoreCardSlot();
		}
	}

	private bool CanCoreSlotItemToggleChange(DeckBuilderCardSlotItem item)
	{
		return true;
	}

	private void OnFieldSlotItemToggleStateChange(DeckBuilderCardSlotItem item, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectFieldCardSlot();
		}
	}

	private bool CanFieldSlotItemToggleChange(DeckBuilderCardSlotItem item)
	{
		return true;
	}

	private void OnNormalSlotItemToggleStateChange(DeckBuilderCardSlotItem item, EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectNormalCardSlotByIndex(item.GridIndex);
		}
	}

	private bool CanNormalSlotItemToggleChange(DeckBuilderCardSlotItem item)
	{
		return true;
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}

	private void OnConfirmBtnClick(int _)
	{
		bool flag = false;
		DeckInfo deckInfo = Data.DeckInfo.DeepCopy();
		deckInfo.RemoveAllCard();
		foreach (DeckCardSlotInfo cardSlot in Data.DeckInfo.GetCardSlotList())
		{
			if (!PhantomArenaModel.Instance.IsCardUnlock(cardSlot.CardId))
			{
				flag = true;
				continue;
			}
			AddCardContext context = new AddCardContext
			{
				CardId = cardSlot.CardId,
				Cost = cardSlot.Cost,
				Element = cardSlot.Element,
				MaxCount = cardSlot.Count,
				AddCount = cardSlot.Count,
				CardType = cardSlot.CardType
			};
			deckInfo.AddCard(context);
		}
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(flag ? EConfirmBoxConfigId.PhantomArenaRecommendDeckCardInsufficientConfirm : EConfirmBoxConfigId.PhantomArenaApplyRecommendDeckConfirm);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			Data.SaveRecommendDeckCallback(deckInfo);
			CloseMe();
		};
		bool isNew = PhantomArenaModel.Instance.IsNewPhantomArenaActivity(Data.ActivityId);
		PhantomArenaController.Instance.OpenPhantomArenaConfirmBoxView(confirmBoxDataNew, isNew);
	}

	private void OnPhantomArenaCardUnlock(int cardId)
	{
		RefreshLockState();
	}

	public void ShowEntry()
	{
		if (!IsEntryShow)
		{
			IsEntryShow = true;
			TipLevelSequencePlayer?.PlayOrReplaySequenceByName("TipsShow");
			RefreshEntryShowState();
		}
	}

	public void HideEntry()
	{
		if (IsEntryShow)
		{
			IsEntryShow = false;
			TipLevelSequencePlayer?.PlayOrReplaySequenceByName("TipsHide");
		}
	}

	public void RefreshEntryShowState()
	{
		GetItem(4).SetUIActive(IsEntryShow);
		GetItem(10).SetUIActive(IsEntryShow);
		GetItem(11).SetUIActive(IsEntryShow);
	}

	private void OnSeqEnd(string seqName)
	{
		if (seqName == "TipsHide".ToString())
		{
			RefreshEntryShowState();
		}
	}

	private void ShowMaskButton()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(16)).RootUIComp.Get().SetUIActive(true);
	}

	private void HideMaskButton()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(16)).RootUIComp.Get().SetUIActive(false);
	}

	private void OnCardDescBtnClick()
	{
		ShowEntry();
		ShowMaskButton();
	}

	private void OnMaskBtnClick()
	{
		HideEntry();
		HideMaskButton();
	}
}
