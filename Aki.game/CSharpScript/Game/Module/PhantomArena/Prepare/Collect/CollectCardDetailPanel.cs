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

namespace CSharpScript.Game.Module.PhantomArena.Prepare.Collect;

public class CollectCardDetailPanel : UiPanelBase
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

		public CollectCardDetailPanel _003C_003E4__this;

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
			CollectCardDetailPanel collectCardDetailPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					collectCardDetailPanel.BtnConfirm = new ButtonItem();
					collectCardDetailPanel.BtnUnlock = new ButtonItem();
					collectCardDetailPanel.CardItem = new DetailViewCardItem();
					collectCardDetailPanel.CardItem.IsNewPhantomArenaActivity = collectCardDetailPanel.IsNewPhantomArenaActivity;
					collectCardDetailPanel.DetailItem = new CardDetailItem();
					collectCardDetailPanel.SequencePlayer = new LevelSequencePlayer(collectCardDetailPanel.GetRootItem());
					collectCardDetailPanel.EntryItem = new CardDetailEntryDescLayoutItem(collectCardDetailPanel.GetLayoutBase(2));
					UniTask val = UniTask.WhenAll(new UniTask[4]
					{
						collectCardDetailPanel.CardItem.CreateThenShowByActorAsync(((UActorComponent)collectCardDetailPanel.GetItem(0)).GetOwner()),
						collectCardDetailPanel.DetailItem.CreateThenShowByActorAsync(((UActorComponent)collectCardDetailPanel.GetItem(1)).GetOwner()),
						collectCardDetailPanel.BtnConfirm.CreateThenShowByActorAsync(((UActorComponent)collectCardDetailPanel.GetItem(3)).GetOwner()),
						collectCardDetailPanel.BtnUnlock.CreateThenShowByActorAsync(((UActorComponent)collectCardDetailPanel.GetItem(4)).GetOwner())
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

	private int CardId = -1;

	public bool IsNewPhantomArenaActivity;

	private ButtonItem BtnConfirm;

	private ButtonItem BtnUnlock;

	private DetailViewCardItem CardItem;

	private CardDetailItem DetailItem;

	private CardDetailEntryDescLayoutItem EntryItem;

	private LevelSequencePlayer SequencePlayer;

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

	protected override void OnStart()
	{
		BtnUnlock.SetFunction(OnClickUnlock);
	}

	public void Refresh(int cardId)
	{
		CardId = cardId;
		RefreshCard();
		RefreshDetail();
		RefreshEntry();
		RefreshBtn();
	}

	private void RefreshCard()
	{
		DetailViewCardItemData detailViewCardData = PhantomArenaModel.Instance.GetDetailViewCardData(CardId);
		CardItem.Refresh(detailViewCardData);
	}

	private void RefreshDetail()
	{
		CardDetailItemData detailViewDetailItemData = PhantomArenaModel.Instance.GetDetailViewDetailItemData(CardId);
		DetailItem.Refresh(detailViewDetailItemData);
	}

	private void RefreshEntry()
	{
		List<int> detailViewEntryData = PhantomArenaModel.Instance.GetDetailViewEntryData(CardId);
		EntryItem.Refresh(detailViewEntryData);
	}

	private void RefreshBtn()
	{
		UpdateCardDetailLockStateContext context = new UpdateCardDetailLockStateContext
		{
			CardId = CardId,
			LockTipItem = GetItem(6),
			LockTipText = GetText(7),
			TipText = GetText(5),
			UnlockBtnItem = BtnUnlock,
			IsUnLocked = PhantomArenaModel.Instance.IsCardUnlock(CardId),
			ShowUnlockRedDotWhenCanUnlock = false
		};
		PhantomArenaController.Instance.UpdateCardDetailLockState(context);
		BtnConfirm.SetActive(visibility: false);
	}

	private void OnClickUnlock(int _)
	{
		PhantomArenaController.Instance.CardUnlockRequest(CardId);
	}

	public void PlaySwitchSequence()
	{
		SequencePlayer.PlayOrReplaySequenceByName("Switch");
	}

	public void PlayShowSequence()
	{
		SequencePlayer.PlayOrReplaySequenceByName("Start");
	}
}
