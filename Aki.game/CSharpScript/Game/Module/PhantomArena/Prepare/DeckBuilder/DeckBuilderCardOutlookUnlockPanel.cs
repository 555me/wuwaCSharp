using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.PhantomArena.Common.CardItem.Item;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;

public class DeckBuilderCardOutlookUnlockPanel : UiPanelBase, IDeckBuilderCardInfoViewPanelSequencePlayer
{
	private static class EComponents
	{
		public const int CardItem = 0;

		public const int UnlockTipText = 1;

		public const int UnlockBtnItem = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DeckBuilderCardOutlookUnlockPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DeckBuilderCardOutlookUnlockPanel deckBuilderCardOutlookUnlockPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					deckBuilderCardOutlookUnlockPanel.CardItem = new CardOutlookPreviewItem();
					deckBuilderCardOutlookUnlockPanel.UnlockBtnItem = new ButtonItem();
					deckBuilderCardOutlookUnlockPanel.SequencePlayer = new LevelSequencePlayer(deckBuilderCardOutlookUnlockPanel.GetRootItem());
					UniTask val = UniTask.WhenAll(new UniTask[2]
					{
						deckBuilderCardOutlookUnlockPanel.CardItem.CreateThenShowByActorAsync(((UActorComponent)deckBuilderCardOutlookUnlockPanel.GetItem(0)).GetOwner()),
						deckBuilderCardOutlookUnlockPanel.UnlockBtnItem.CreateThenShowByActorAsync(((UActorComponent)deckBuilderCardOutlookUnlockPanel.GetItem(2)).GetOwner())
					});
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val2, ref this);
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
				deckBuilderCardOutlookUnlockPanel.UnlockBtnItem.SetFunction(deckBuilderCardOutlookUnlockPanel.OnUnlockBtnClick);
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

	private IDeckBuilderCardOutlookUnlockPanelData? Data;

	private CardOutlookPreviewItem? CardItem;

	private ButtonItem? UnlockBtnItem;

	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Refresh(IDeckBuilderCardOutlookUnlockPanelData data)
	{
		Data = data;
		CardItem.Refresh(data.CardId);
		RefreshOutlookUnlockedState();
	}

	public void RefreshOutlookUnlockedState()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		bool flag = PhantomArenaModel.Instance.IsCardOutlookUnlock(Data.CardId);
		UnlockBtnItem.SetActive(!flag);
		((UUIItem)GetText(1)).SetUIActive(!flag);
		if (!flag)
		{
			PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(Data.CardId);
			int itemId = phantomBattleCardConfig.UpOutLookConsumeItems()[0].ItemId;
			int count = phantomBattleCardConfig.UpOutLookConsumeItems()[0].Count;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(itemId);
			bool flag2 = FunctionModel.Instance.IsOpen(EFunctionType.PhantomArenaCardOutlookUnlock);
			bool flag3 = PhantomArenaModel.Instance.IsCardUnlock(Data.CardId);
			bool flag4 = flag2 & flag3;
			bool flag5 = itemCountByConfigId >= count;
			ItemInfo value = ItemConfig.Instance.GetConfig(itemId).Value;
			string iconSmall = value.IconSmall;
			string textStringId = (flag5 ? "PhantomBattle_1012" : "PhantomBattle_1011");
			LguiUtil.Instance.SetLocalTextNew(GetText(1), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { iconSmall, count }));
			((UUIItem)GetText(1)).SetUIActive(flag4);
			string textId = ((!flag4) ? "GenericPrompt_Unlocked_TipsText" : "PhantomBattle_1131");
			UnlockBtnItem.SetEnableClick(flag4 & flag5);
			UnlockBtnItem.SetLocalTextNew(textId);
		}
	}

	private void OnUnlockBtnClick(int _)
	{
		PhantomArenaController.Instance.CardOutLookUpRequest(Data.CardId);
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
