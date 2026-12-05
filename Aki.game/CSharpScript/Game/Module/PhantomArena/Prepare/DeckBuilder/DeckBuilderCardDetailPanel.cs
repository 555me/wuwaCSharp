using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.PhantomArena.Common.CardDetail;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderCardDetailPanel : UiPanelBase, IDeckBuilderCardInfoViewPanelSequencePlayer
{
	private static class EComponents
	{
		public const int CardItem = 0;

		public const int DetailItem = 1;

		public const int EntryDescLayout = 2;

		public const int LeftBtnItem = 3;

		public const int RightBtnItem = 4;

		public const int TipText = 5;

		public const int LockTipItem = 6;

		public const int LockTipText = 7;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeckBuilderCardDetailPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeckBuilderCardDetailPanel deckBuilderCardDetailPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deckBuilderCardDetailPanel.CardItem = new DetailViewCardItem();
					deckBuilderCardDetailPanel.CardItem.IsNewPhantomArenaActivity = deckBuilderCardDetailPanel.IsNewPhantomArenaActivity;
					deckBuilderCardDetailPanel.DetailItem = new CardDetailItem();
					deckBuilderCardDetailPanel.EntryDescLayoutItem = new CardDetailEntryDescLayoutItem(deckBuilderCardDetailPanel.GetLayoutBase(2));
					deckBuilderCardDetailPanel.LeftBtnItem = new ButtonItem();
					deckBuilderCardDetailPanel.RightBtnItem = new ButtonItem();
					deckBuilderCardDetailPanel.SequencePlayer = new LevelSequencePlayer(deckBuilderCardDetailPanel.GetRootItem());
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						deckBuilderCardDetailPanel.CardItem.CreateThenShowByActorAsync(((UActorComponent)deckBuilderCardDetailPanel.GetItem(0)).GetOwner()),
						deckBuilderCardDetailPanel.DetailItem.CreateThenShowByActorAsync(((UActorComponent)deckBuilderCardDetailPanel.GetItem(1)).GetOwner()),
						deckBuilderCardDetailPanel.LeftBtnItem.CreateThenShowByActorAsync(((UActorComponent)deckBuilderCardDetailPanel.GetItem(3)).GetOwner()),
						deckBuilderCardDetailPanel.RightBtnItem.CreateThenShowByActorAsync(((UActorComponent)deckBuilderCardDetailPanel.GetItem(4)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__9>(ref val2, ref this);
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

	private IDeckBuilderCardDetailPanelData? Data;

	public bool IsNewPhantomArenaActivity;

	private DetailViewCardItem? CardItem;

	private CardDetailItem? DetailItem;

	private CardDetailEntryDescLayoutItem? EntryDescLayoutItem;

	private ButtonItem? LeftBtnItem;

	private ButtonItem? RightBtnItem;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUILayoutBase)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIText))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__9))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(IDeckBuilderCardDetailPanelData data)
	{
		Data = data;
		RefreshDetailLockState();
		CardItem.Refresh(data.CardItemData);
		DetailItem.Refresh(Data.DetailItemData);
		EntryDescLayoutItem.Refresh(Data.EntryIdList);
	}

	protected void RefreshDetailLockState()
	{
		if (Data?.DeckInfo == null)
		{
			LeftBtnItem.SetActive(visibility: false);
			RightBtnItem.SetActive(visibility: false);
			((UUIItem)GetText(5)).SetUIActive(false);
			GetItem(6).SetUIActive(false);
		}
		else if (Data.IsCardUnlocked)
		{
			LeftBtnItem.SetActive(visibility: true);
			LeftBtnItem.SetFunction(OnRemoveCardBtnClick);
			LeftBtnItem.SetLocalTextNew("PhantomBattle_1007");
			RightBtnItem.SetActive(visibility: true);
			RightBtnItem.SetFunction(OnAddCardBtnClick);
			RightBtnItem.SetLocalTextNew("PhantomBattle_1008");
			((UUIItem)GetText(5)).SetUIActive(true);
			GetItem(6).SetUIActive(false);
			DeckInfo? deckInfo = Data.DeckInfo;
			int cardId = GetCardId();
			int cardCount = deckInfo.GetCardCount(cardId);
			int num = Data.CardLimit.Value - cardCount;
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "PhantomBattle_1009", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
			bool enableClick = cardCount > 0;
			LeftBtnItem.SetEnableClick(enableClick);
			bool enableClick2 = num > 0;
			RightBtnItem.SetEnableClick(enableClick2);
		}
		else
		{
			RightBtnItem.SetFunction(OnUnlockCardBtnClick);
			LeftBtnItem.SetActive(visibility: false);
			UpdateCardDetailLockStateContext context = new UpdateCardDetailLockStateContext
			{
				CardId = GetCardId(),
				LockTipItem = GetItem(6),
				LockTipText = GetText(7),
				TipText = GetText(5),
				UnlockBtnItem = RightBtnItem,
				IsUnLocked = PhantomArenaModel.Instance.IsCardUnlock(GetCardId()),
				ShowUnlockRedDotWhenCanUnlock = false
			};
			PhantomArenaController.Instance.UpdateCardDetailLockState(context);
		}
	}

	protected void RefreshCardItemLockState()
	{
		CardItem.RefreshIsLocked();
	}

	public void RefreshLockState()
	{
		RefreshDetailLockState();
		RefreshCardItemLockState();
	}

	private void OnAddCardBtnClick(int _)
	{
		if (Data != null && Data.AddCardToDeck != null)
		{
			Data.AddCardToDeck();
			RefreshDetailLockState();
		}
	}

	private void OnRemoveCardBtnClick(int _)
	{
		if (Data != null && Data.RemoveCardFromDeck != null)
		{
			Data.RemoveCardFromDeck?.Invoke();
			RefreshDetailLockState();
		}
	}

	private void OnUnlockCardBtnClick(int _)
	{
		PhantomArenaController.Instance.CardUnlockRequest(GetCardId());
	}

	public void PlaySwitchSequence()
	{
		SequencePlayer.PlayOrReplaySequenceByName("Switch");
	}

	public void PlayShowSequence()
	{
		SequencePlayer.PlayOrReplaySequenceByName("Start");
	}

	public int GetCardId()
	{
		return Data.CardItemData.CardId;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams == null || configParams.Length == 0)
		{
			return null;
		}
		if (configParams[0] == "UnlockCard")
		{
			UUIItem guideUiItem = GetGuideUiItem("0");
			if (guideUiItem == null)
			{
				return null;
			}
			return new UUIItem[2] { guideUiItem, guideUiItem };
		}
		return null;
	}
}
