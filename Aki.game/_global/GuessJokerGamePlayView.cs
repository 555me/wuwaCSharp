using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class GuessJokerGamePlayView(UiViewInfo viewInfo) : UiViewBase(viewInfo), IUiViewCameraBehavior
{
	private static class EComponentDefine
	{
		public const int CaptionItem = 0;

		public const int AiPlayerItem = 1;

		public const int MePlayerItem = 2;

		public const int RoundText = 3;

		public const int CardItem = 4;

		public const int PlayerSelectArea = 5;

		public const int AiSelectArea = 6;

		public const int WithoutBlankButton = 7;

		public const int PlayCardButton = 8;

		public const int MiddleArea = 9;

		public const int GiveUpButton = 10;

		public const int SkillInteractivePanel = 11;

		public const int UseSkillItem = 12;

		public const int GiveUpSkillItem = 13;

		public const int TimeSlider = 14;

		public const int SkillLeftTimeText = 15;

		public const int BarItem = 16;

		public const int SkillActivateItem = 17;

		public const int FlipCoinItem = 18;

		public const int NumberBackPanel1 = 19;

		public const int NumberBackPanel2 = 20;

		public const int AiRoundStartTipItem = 21;

		public const int PlayerRoundStartTipItem = 22;

		public const int DrawJokerTipItem = 23;

		public const int DrawBlankCardTipItem = 24;

		public const int PlayerDrawCardTipItem = 25;

		public const int InitialRoundTipItem = 26;

		public const int OfficialRoundTipItem = 27;

		public const int CheckItem = 28;

		public const int PlayerButtonPanel = 29;

		public const int AiProgressPanel = 30;

		public const int AiProgressSprite = 31;

		public const int BlankCardButton = 32;

		public const int AiDialogItem = 33;

		public const int AiDialogText = 34;

		public const int HideToggle = 35;

		public const int PlayButtonText = 36;

		public const int HideItem = 37;

		public const int AiSelectTipItem = 38;

		public const int AiSelectText = 39;

		public const int TipHideItem = 40;

		public const int TitlePanel = 41;

		public const int HelpButton = 42;

		public const int CloseButton = 43;

		public const int MaskButton = 44;

		public const int BadTipText = 45;

		public const int GoodTipText = 46;

		public const int PlayerSkillProgressSprite = 47;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCreateCardItem_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<GuessJokerCardItem> _003C_003Et__builder;

		public GuessJokerCardData cardData;

		public GuessJokerGamePlayView _003C_003E4__this;

		private GuessJokerCardItem _003CcardItem_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuessJokerGamePlayView guessJokerGamePlayView = _003C_003E4__this;
			GuessJokerCardItem result;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					_003CcardItem_003E5__2 = new GuessJokerCardItem(cardData);
					UniTask val = _003CcardItem_003E5__2.CreateByResourceIdAsync("UiItem_GhostCardItem", guessJokerGamePlayView.RootItem);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCreateCardItem_003Ed__41>(ref val2, ref this);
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
				_003CcardItem_003E5__2.SetUiParent(guessJokerGamePlayView.GetItem(9));
				_003CcardItem_003E5__2.BindClickCallback(guessJokerGamePlayView.OnCardItemClick);
				guessJokerGamePlayView.CardItemMap[cardData.Id] = _003CcardItem_003E5__2;
				result = _003CcardItem_003E5__2;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcardItem_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcardItem_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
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
	private struct _003CInitAllCards_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuessJokerGamePlayView _003C_003E4__this;

		private List<GuessJokerCardData> _003CcardDataList_003E5__2;

		private Awaiter<GuessJokerCardItem[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuessJokerGamePlayView guessJokerGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter<GuessJokerCardItem[]> val;
				List<GuessJokerCardData>.Enumerator enumerator;
				if (num != 0)
				{
					_003CcardDataList_003E5__2 = GuessJokerGamePlayModel.Instance.GetAllCardDataList();
					List<UniTask<GuessJokerCardItem>> list = new List<UniTask<GuessJokerCardItem>>();
					enumerator = _003CcardDataList_003E5__2.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							GuessJokerCardData current = enumerator.Current;
							list.Add(guessJokerGamePlayView.CreateCardItem(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = UniTask.WhenAll<GuessJokerCardItem>((IEnumerable<UniTask<GuessJokerCardItem>>)list).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<GuessJokerCardItem[]>, _003CInitAllCards_003Ed__36>(ref val, ref this);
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
				enumerator = _003CcardDataList_003E5__2.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						GuessJokerCardData current2 = enumerator.Current;
						GuessJokerCardItem guessJokerCardItem = guessJokerGamePlayView.CardItemMap[current2.Id];
						EGuessJokerPlayerType? belongPlayerType = current2.GetBelongPlayerType();
						if (belongPlayerType != EGuessJokerPlayerType.Ai)
						{
							_ = belongPlayerType == EGuessJokerPlayerType.Me;
						}
						guessJokerCardItem.SetClickEnable(enable: false);
						guessJokerCardItem.CardFlip(belongPlayerType == EGuessJokerPlayerType.Me, isNeedAim: false);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcardDataList_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcardDataList_003E5__2 = null;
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
	private struct _003CInitBlankCard_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuessJokerGamePlayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuessJokerGamePlayView guessJokerGamePlayView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					GuessJokerCardData blankCardData = GuessJokerGamePlayModel.Instance.GetBlankCardData();
					guessJokerGamePlayView.BlankCardItem = new GuessJokerCardItem(blankCardData);
					UniTask val = guessJokerGamePlayView.BlankCardItem.CreateThenShowByActorAsync(((UActorComponent)guessJokerGamePlayView.GetItem(4)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CInitBlankCard_003Ed__37>(ref val2, ref this);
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
				guessJokerGamePlayView.BlankCardItem.CardFlip(isCardShow: true, isNeedAim: false);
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
	private struct _003COnBeforeStartAsync_003Ed__24 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public GuessJokerGamePlayView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0272: Unknown result type (might be due to invalid IL or missing references)
			//IL_0277: Unknown result type (might be due to invalid IL or missing references)
			//IL_027e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0295: Unknown result type (might be due to invalid IL or missing references)
			//IL_029a: Unknown result type (might be due to invalid IL or missing references)
			//IL_029e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_0259: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			GuessJokerGamePlayView CS_0024_003C_003E8__locals48 = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
				{
					CS_0024_003C_003E8__locals48.NpcId = (int)CS_0024_003C_003E8__locals48.OpenParam;
					List<UniTask> list = new List<UniTask>();
					UUIItem item = CS_0024_003C_003E8__locals48.GetItem(0);
					CS_0024_003C_003E8__locals48.CaptionItem = new PopupCaptionItem();
					list.Add(CS_0024_003C_003E8__locals48.CaptionItem.CreateThenShowByActorAsync(((UActorComponent)item).GetOwner()));
					CS_0024_003C_003E8__locals48.CaptionItem.SetCloseCallBack(CS_0024_003C_003E8__locals48.OnCloseButtonClick);
					CS_0024_003C_003E8__locals48.AiPlayerItem = new GuessJokerHeadItem();
					list.Add(CS_0024_003C_003E8__locals48.AiPlayerItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals48.GetItem(1)).GetOwner()));
					CS_0024_003C_003E8__locals48.MePlayerItem = new GuessJokerHeadItem();
					list.Add(CS_0024_003C_003E8__locals48.MePlayerItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals48.GetItem(2)).GetOwner()));
					CS_0024_003C_003E8__locals48.UseSkillItem = new GuessJokerSkillItem();
					CS_0024_003C_003E8__locals48.UseSkillItem?.BindClickCallback(CS_0024_003C_003E8__locals48.OnUseSkillButtonClick);
					list.Add(CS_0024_003C_003E8__locals48.UseSkillItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals48.GetItem(12)).GetOwner()));
					CS_0024_003C_003E8__locals48.GiveUpSkillItem = new GuessJokerSkillItem();
					CS_0024_003C_003E8__locals48.GiveUpSkillItem?.BindClickCallback(CS_0024_003C_003E8__locals48.OnGiveUpSkillButtonClick);
					list.Add(CS_0024_003C_003E8__locals48.GiveUpSkillItem.CreateThenShowByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals48.GetItem(13)).GetOwner()));
					CS_0024_003C_003E8__locals48.SkillActivateItem = new GuessJokerSkillActivateItem();
					list.Add(CS_0024_003C_003E8__locals48.SkillActivateItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals48.GetItem(17)).GetOwner()));
					CS_0024_003C_003E8__locals48.FlipCoinItem = new GuessJokerCoinFlipItem();
					CS_0024_003C_003E8__locals48.FlipCoinItem.SetClickCallback(CS_0024_003C_003E8__locals48.FlipCoinClickCallback);
					CS_0024_003C_003E8__locals48.FlipCoinItem.SetClickEnable(enable: false);
					list.Add(CS_0024_003C_003E8__locals48.FlipCoinItem.CreateByActorAsync(((UActorComponent)CS_0024_003C_003E8__locals48.GetItem(18)).GetOwner()));
					val2 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_022e;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_022e;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_028d;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_028d:
					val.GetResult();
					val2 = CS_0024_003C_003E8__locals48.InitBlankCard();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
					break;
					IL_022e:
					val.GetResult();
					val2 = CS_0024_003C_003E8__locals48.InitAllCards();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__24>(ref val, ref this);
						return;
					}
					goto IL_028d;
				}
				val.GetResult();
				CS_0024_003C_003E8__locals48.GamePlayViewSequencePlayer = new LevelSequencePlayer(CS_0024_003C_003E8__locals48.RootItem);
				CS_0024_003C_003E8__locals48.GamePlayViewSequencePlayer.BindSequenceCloseEvent(CS_0024_003C_003E8__locals48.OnGamePlayViewSequenceFinish);
				CS_0024_003C_003E8__locals48.RootActor.OnSequencePlayEvent.Bind((Action<string, string>)CS_0024_003C_003E8__locals48.OnEventSequence);
				CS_0024_003C_003E8__locals48.DialogLogic = new GuessJokerDialogLogic();
				CS_0024_003C_003E8__locals48.DialogLogic.InitData(new GuessJokerDialogData
				{
					GetDialogText = (EGuessJokerPlayerType playerType) => (playerType == EGuessJokerPlayerType.Ai) ? CS_0024_003C_003E8__locals48.GetText(34) : null,
					OnDialogStart = (EGuessJokerPlayerType playerType, string textKey, Action onComplete) =>
					{
						if (playerType == EGuessJokerPlayerType.Me)
						{
							CS_0024_003C_003E8__locals48.SetDialogText(playerType, textKey);
						}
						CS_0024_003C_003E8__locals48.ShowDialog(playerType, isShow: true, onComplete);
					},
					OnDialogEnd = (EGuessJokerPlayerType playerType, Action onComplete) =>
					{
						CS_0024_003C_003E8__locals48.ShowDialog(playerType, isShow: false, onComplete);
					},
					OnCancelDialogStartAnim = (EGuessJokerPlayerType playerType) =>
					{
						if (playerType == EGuessJokerPlayerType.Ai)
						{
							CS_0024_003C_003E8__locals48.SequenceFinishCallbackMap.Remove("DialogTipShow");
							CS_0024_003C_003E8__locals48.SequenceFinishCallbackMap.Remove("DialogTipHide");
						}
					}
				});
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

	private int NpcId;

	private PopupCaptionItem? CaptionItem;

	private GuessJokerHeadItem? AiPlayerItem;

	private GuessJokerHeadItem? MePlayerItem;

	private GuessJokerCardItem? BlankCardItem;

	private GuessJokerSkillItem? UseSkillItem;

	private GuessJokerSkillItem? GiveUpSkillItem;

	private GuessJokerSkillActivateItem? SkillActivateItem;

	private GuessJokerCoinFlipItem? FlipCoinItem;

	private readonly Dictionary<ECardPositionType, GuessJokerPositionPanelBase> PositionPanelMap = new Dictionary<ECardPositionType, GuessJokerPositionPanelBase>();

	private readonly Dictionary<int, GuessJokerCardItem> CardItemMap = new Dictionary<int, GuessJokerCardItem>();

	private GuessJokerCardItem? CurChooseCardItem;

	private bool? LastSkillProgressAboveThreshold;

	private Action<int[]>? PlayerPlayCardInteractiveCallback;

	private Action<int, int, bool>? PlayerCardClickCallback;

	private int CurrentSkillRemindCount;

	private LevelSequencePlayer? GamePlayViewSequencePlayer;

	private readonly Dictionary<string, Action?> SequenceFinishCallbackMap = new Dictionary<string, Action>();

	private readonly Dictionary<int, LevelSequencePlayer> SequencePlayerMap = new Dictionary<int, LevelSequencePlayer>();

	private GuessJokerDialogLogic? DialogLogic;

	private Action<bool>? PlayerSkillRequestCallback;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(8, typeof(UUIButtonComponent)),
			(7, typeof(UUIButtonComponent)),
			(10, typeof(UUIButtonComponent)),
			(9, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUISliderComponent)),
			(15, typeof(UUIText)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIItem)),
			(20, typeof(UUIItem)),
			(21, typeof(UUIItem)),
			(22, typeof(UUIItem)),
			(23, typeof(UUIItem)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem)),
			(29, typeof(UUIItem)),
			(30, typeof(UUIItem)),
			(31, typeof(UUISprite)),
			(32, typeof(UUIButtonComponent)),
			(33, typeof(UUIItem)),
			(34, typeof(UUIText)),
			(35, typeof(UUIExtendToggle)),
			(36, typeof(UUIText)),
			(37, typeof(UUIItem)),
			(38, typeof(UUIItem)),
			(39, typeof(UUIText)),
			(40, typeof(UUIItem)),
			(41, typeof(UUIItem)),
			(42, typeof(UUIButtonComponent)),
			(43, typeof(UUIButtonComponent)),
			(44, typeof(UUIButtonComponent)),
			(45, typeof(UUIText)),
			(46, typeof(UUIText)),
			(47, typeof(UUISprite))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(8, new Action(OnPlayCardButtonClick)),
			(35, new Action<EToggleState>(OnHideToggleClick)),
			(44, new Action(OnMaskButtonClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__24))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__24 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__24>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		PauseTimeDilation();
		InitPlayer();
		InitButtons();
		InitRound();
		InitInfo();
	}

	protected override void OnAfterShow()
	{
		GuessJokerGamePlayModel.Instance?.SetActiveDialogLogic(DialogLogic);
	}

	protected override void OnBeforeHide()
	{
		GuessJokerGamePlayModel.Instance?.SetActiveDialogLogic(null);
		DialogLogic?.Clear();
		ResumeTimeDilation();
	}

	protected void PauseTimeDilation()
	{
		UiTimeDilation.Instance.AddWaitSetTimeDilationTag("GuessJokerGamePlayView");
	}

	protected void ResumeTimeDilation()
	{
		UiTimeDilation.Instance.DeleteWaitSetTimeDilationTag("GuessJokerGamePlayView");
	}

	public void PushCameraHandleByOpenView(EUiViewName viewName, int viewId, EUiCameraHandleOperationType operationType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable jokerAiConfigByEntityId = GuessJokerConfig.Instance.GetJokerAiConfigByEntityId(NpcId);
		if (jokerAiConfigByEntityId.HasValue)
		{
			GuessJokerAiConfig value = jokerAiConfigByEntityId.Value;
			string cameraNameByCameraId = GuessJokerUtils.GetCameraNameByCameraId(value.GamePlayCameraId);
			if (cameraNameByCameraId != null)
			{
				UiCameraController.Instance.PushCameraHandleByOpenView((EUiViewName)cameraNameByCameraId, viewId, operationType);
			}
		}
	}

	public void PopCameraHandleByCloseView(EUiViewName viewName, EUiViewName? nextViewName, int closeViewId, EUiCameraHandleOperationType operationType)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable jokerAiConfigByEntityId = GuessJokerConfig.Instance.GetJokerAiConfigByEntityId(NpcId);
		if (jokerAiConfigByEntityId.HasValue)
		{
			GuessJokerAiConfig value = jokerAiConfigByEntityId.Value;
			string cameraNameByCameraId = GuessJokerUtils.GetCameraNameByCameraId(value.GamePlayCameraId);
			if (cameraNameByCameraId != null)
			{
				UiCameraController.Instance.PopCameraHandleByCloseView((EUiViewName)cameraNameByCameraId, nextViewName, closeViewId, operationType);
			}
		}
	}

	private void OnGamePlayViewSequenceFinish(string sequenceName)
	{
		if (SequenceFinishCallbackMap.TryGetValue(sequenceName, out Action value) && value != null)
		{
			value();
			SequenceFinishCallbackMap.Remove(sequenceName);
		}
	}

	private void OnEventSequence(string sequenceName, string eventName)
	{
		if (sequenceName == "LevelChange" && eventName == "LevelChange")
		{
			UpdateRoundNumber();
		}
	}

	private void InitPlayer()
	{
		AiPlayerItem.SetRoleData(GuessJokerGamePlayModel.Instance.GetRoleData(EGuessJokerPlayerType.Ai));
		MePlayerItem.SetRoleData(GuessJokerGamePlayModel.Instance.GetRoleData(EGuessJokerPlayerType.Me));
	}

	private void InitButtons()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		int roleId = GuessJokerGamePlayModel.Instance.GetRoleId();
		Nullable jokerAiConfigByRoleId = GuessJokerConfig.Instance.GetJokerAiConfigByRoleId(roleId);
		if (jokerAiConfigByRoleId.HasValue)
		{
			GuessJokerAiConfig value = jokerAiConfigByRoleId.Value;
			string useSkillText = value.UseSkillText;
			if (useSkillText != null)
			{
				string text = ConfigMultiTextLang.GetLocalTextNew(useSkillText, (string)null) ?? "";
				UseSkillItem?.SetText(text);
			}
			value = jokerAiConfigByRoleId.Value;
			string giveUpSkillText = value.GiveUpSkillText;
			if (giveUpSkillText != null)
			{
				string text2 = ConfigMultiTextLang.GetLocalTextNew(giveUpSkillText, (string)null) ?? "";
				GiveUpSkillItem?.SetText(text2);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CInitAllCards_003Ed__36))]
	private UniTask InitAllCards()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitAllCards_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitAllCards_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CInitBlankCard_003Ed__37))]
	private UniTask InitBlankCard()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitBlankCard_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitBlankCard_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void InitRound()
	{
		int roundNumber = GuessJokerGamePlayModel.Instance.RoundNumber;
		GetText(3).SetText($"{((roundNumber == 0) ? 1 : roundNumber)}", true);
		BlankCardItem.RefreshCardItem();
		foreach (GuessJokerCardItem value in CardItemMap.Values)
		{
			if (value.Data.IsBlank())
			{
				value.RefreshCardItem();
			}
		}
	}

	private void InitInfo()
	{
		string playerNameByType = GuessJokerGamePlayModel.Instance.GetPlayerNameByType(EGuessJokerPlayerType.Ai);
		LguiUtil.Instance.SetLocalTextNew(GetText(39), "GuessJoker_AiSelectText", new _003C_003Ez__ReadOnlySingleElementList<object>(playerNameByType));
	}

	public void HidePlayerButtons()
	{
		PlayGamePlayViewSequence("BtnHide", () =>
		{
			GetItem(29).SetUIActive(false);
		});
	}

	[AsyncStateMachine(typeof(_003CCreateCardItem_003Ed__41))]
	private UniTask<GuessJokerCardItem> CreateCardItem(GuessJokerCardData cardData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CCreateCardItem_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<GuessJokerCardItem>.Create();
		obj._003C_003E4__this = this;
		obj.cardData = cardData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCreateCardItem_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeDestroy()
	{
		foreach (GuessJokerCardItem value in CardItemMap.Values)
		{
			value.Destroy();
		}
		CardItemMap.Clear();
	}

	public GuessJokerCardItem? GetCardItemById(int cardId)
	{
		if (!CardItemMap.TryGetValue(cardId, out GuessJokerCardItem value))
		{
			return null;
		}
		return value;
	}

	public void SwapCardItemMap(int cardId1, int cardId2)
	{
		GuessJokerCardItem guessJokerCardItem = (CardItemMap.TryGetValue(cardId1, out GuessJokerCardItem value) ? value : null);
		GuessJokerCardItem guessJokerCardItem2 = (CardItemMap.TryGetValue(cardId2, out GuessJokerCardItem value2) ? value2 : null);
		if (guessJokerCardItem != null && guessJokerCardItem2 != null)
		{
			CardItemMap[cardId1] = guessJokerCardItem2;
			CardItemMap[cardId2] = guessJokerCardItem;
		}
	}

	private LevelSequencePlayer? GetOrCreateSequencePlayer(int componentDefine)
	{
		if (!SequencePlayerMap.TryGetValue(componentDefine, out LevelSequencePlayer value))
		{
			UUIItem item = GetItem(componentDefine);
			if (item == null)
			{
				Log.Instance.Error((ELogModule)322, (ELogAuthor)79, $"Item not found, ${componentDefine}", default(ReadOnlySpan<(string, object)>));
				return null;
			}
			value = new LevelSequencePlayer(item);
			SequencePlayerMap[componentDefine] = value;
		}
		return value;
	}

	public void SetPlayerPlayCardInteractiveCallback(Action<int[]>? callback)
	{
		PlayerPlayCardInteractiveCallback = (int[] playCardList) =>
		{
			HidePlayerButtons();
			callback?.Invoke(playCardList);
		};
	}

	public void SetPlayerCardClickCallback(Action<int, int, bool>? callback)
	{
		PlayerCardClickCallback = callback;
	}

	public void SetFlipCoinClickEnable()
	{
		FlipCoinItem?.SetClickEnable(enable: true);
	}

	private void FlipCoinClickCallback()
	{
		FlipCoinItem?.SetClickEnable(enable: false);
		ShowFlipCoinEffect(isShow: false, () =>
		{
			ShowInitialRoundTip(isShow: true, () =>
			{
				GuessJokerGamePlayModel.Instance.ChangeState(EGuessJokerCardStateType.RoundPlay);
			});
		});
	}

	public void SetPlayerSkillRequestCallback(Action<bool> callback)
	{
		PlayerSkillRequestCallback = callback;
	}

	public void UpdateRoundNumber()
	{
		int roundNumber = GuessJokerGamePlayModel.Instance.RoundNumber;
		GetText(3).SetText($"{((roundNumber == 0) ? 1 : roundNumber)}", true);
	}

	public void PlayGamePlayViewSequence(string sequenceName, Action? finishCallback = null)
	{
		GamePlayViewSequencePlayer?.PlaySequencePurely(sequenceName);
		if (finishCallback != null)
		{
			SequenceFinishCallbackMap[sequenceName] = finishCallback;
		}
	}

	public void SetSkillProgress(EGuessJokerPlayerType playerType, float progress)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		UUISprite val = null;
		if (playerType == EGuessJokerPlayerType.Ai)
		{
			UUISprite? sprite = GetSprite(31);
			sprite.SetFillAmount(1f - progress);
			val = sprite;
		}
		else
		{
			GetSlider(14).SetValue(1f - progress, true);
			val = GetSprite(47);
		}
		if (val != null)
		{
			bool flag = 1f - progress > 0.3f;
			if (LastSkillProgressAboveThreshold != flag)
			{
				FColor color = (flag ? FColor.FromHex("#98edf2") : FColor.FromHex("#ec435f"));
				((UUIItem)val).SetColor(color);
				LastSkillProgressAboveThreshold = flag;
			}
		}
	}

	public void ShowAiSkillProgress(bool isShow)
	{
		PlayStartOrCloseSequence(isShow, 30);
	}

	public void ShowDialog(EGuessJokerPlayerType playerType, bool isShow, Action? onComplete = null)
	{
		if (playerType == EGuessJokerPlayerType.Ai)
		{
			if (isShow)
			{
				GetItem(33).SetUIActive(true);
				PlayGamePlayViewSequence("DialogTipShow", onComplete);
				return;
			}
			PlayGamePlayViewSequence("DialogTipHide", () =>
			{
				GetItem(33).SetUIActive(false);
				onComplete?.Invoke();
			});
		}
		else
		{
			MePlayerItem?.SetDialogueItemActive(isShow, onComplete);
		}
	}

	public void SetDialogText(EGuessJokerPlayerType playerType, string textKey)
	{
		if (playerType == EGuessJokerPlayerType.Ai)
		{
			GetText(34).ShowTextNew(textKey);
		}
		else
		{
			MePlayerItem?.SetDialogueText(textKey);
		}
	}

	public void ShowPlayerButtons(int normalCardPairCount)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(false);
		((ULGUIBehaviour)GetButton(10)).RootUIComp.Get().SetUIActive(false);
		GetText(36).ShowTextNew("GuessJoker_PlayCardConfirmText");
		GetItem(29).SetUIActive(true);
		PlayGamePlayViewSequence("BtnShow");
		if (normalCardPairCount > 0)
		{
			EventSystem.Instance.Emit(EEventName.OnGuideTriggerEvent, "GuessJokerHasPair");
		}
	}

	public void ShowSkillInteractivePanel(bool isActive)
	{
		string sequenceName = (isActive ? "SkillShow" : "SkillHide");
		if (isActive)
		{
			GetItem(11).SetUIActive(true);
			PlayGamePlayViewSequence(sequenceName);
			return;
		}
		PlayGamePlayViewSequence(sequenceName, () =>
		{
			GetItem(11).SetUIActive(false);
			PlayerSkillRequestCallback = null;
		});
	}

	public void UpdateCurrentPlayer(EGuessJokerPlayerType playerType)
	{
		AiPlayerItem.SetSelfRound(playerType == EGuessJokerPlayerType.Ai);
		MePlayerItem.SetSelfRound(playerType == EGuessJokerPlayerType.Me);
	}

	public void SetCurrentSkillInfo(int skillId, int skillRemindCount)
	{
		CurrentSkillRemindCount = skillRemindCount;
		LguiUtil.Instance.SetLocalTextNew(GetText(15), "GuessJoker_SkillChargesText", new _003C_003Ez__ReadOnlySingleElementList<object>(CurrentSkillRemindCount));
	}

	public void ShowCards(int[] cardIdList, bool isShow)
	{
		foreach (int cardId in cardIdList)
		{
			GetCardItemById(cardId)?.CardFlip(isShow);
		}
	}

	public void BlankCardAnimPlay()
	{
		GuessJokerCardData blankCardData = GuessJokerGamePlayModel.Instance.GetBlankCardData();
		if (blankCardData == null || !blankCardData.GetChange())
		{
			return;
		}
		BlankCardItem.RefreshCardChangeTexture();
		BlankCardItem.PlayCardSequence("Change");
		foreach (GuessJokerCardItem value in CardItemMap.Values)
		{
			if (value.Data.IsBlank())
			{
				value.RefreshCardChangeTexture();
				value.PlayCardSequence("Change");
			}
		}
	}

	public void RemoveCardFromMiddleArea(Action finishCallback)
	{
		GuessJokerPositionPanelBase middlePanel = GetPositionPanel(ECardPositionType.Middle);
		foreach (int cardId in middlePanel.GetCardIdList())
		{
			CardItemMap.Remove(cardId);
		}
		middlePanel.ShowCardPairNotice(() =>
		{
			middlePanel.RemoveCards(finishCallback);
		});
	}

	public void SetBlankCardDisable()
	{
		BlankCardItem.SetBlankCardDisable();
	}

	public void DealCards(Action finishCallback)
	{
		List<GuessJokerCardData> allCardDataList = GuessJokerGamePlayModel.Instance.GetAllCardDataList();
		List<GuessJokerCardItem> list = new List<GuessJokerCardItem>();
		List<GuessJokerCardItem> list2 = new List<GuessJokerCardItem>();
		foreach (GuessJokerCardData item2 in allCardDataList)
		{
			GuessJokerCardItem item = CardItemMap[item2.Id];
			EGuessJokerPlayerType? belongPlayerType = item2.GetBelongPlayerType();
			if (belongPlayerType == EGuessJokerPlayerType.Ai)
			{
				list.Add(item);
			}
			else if (belongPlayerType == EGuessJokerPlayerType.Me)
			{
				list2.Add(item);
			}
		}
		GuessJokerPositionPanelBase positionPanel = GetPositionPanel(ECardPositionType.AiInitial);
		GuessJokerPositionPanelBase positionPanel2 = GetPositionPanel(ECardPositionType.PlayerInitial);
		int completedCount = 0;
		Action finishCallback2 = () =>
		{
			completedCount++;
			if (completedCount == 2)
			{
				finishCallback();
			}
		};
		AudioSystem.Instance.PostEvent("play_ui_springfestival_ghostcard_card_deal");
		positionPanel.DealCards(list, finishCallback2);
		positionPanel2.DealCards(list2, finishCallback2);
	}

	public void SetPositionPanelCardsDark(ECardPositionType position, bool isDark, int[] excludeCardIdList = null)
	{
		if (excludeCardIdList == null)
		{
			excludeCardIdList = Array.Empty<int>();
		}
		GetPositionPanel(position).SetCardsDarkExcept(isDark, new List<int>(excludeCardIdList));
	}

	private void PlayContinuousSequence(int componentDefine, Action? completeCallback = null)
	{
		LevelSequencePlayer levelSequencePlayer = GetOrCreateSequencePlayer(componentDefine);
		if (levelSequencePlayer == null)
		{
			completeCallback?.Invoke();
			return;
		}
		levelSequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Start")
			{
				levelSequencePlayer.PlayLevelSequenceByName("Close");
			}
			else if (sequenceName == "Close")
			{
				GetItem(componentDefine).SetUIActive(false);
				completeCallback?.Invoke();
			}
		}, clear: true);
		GetItem(componentDefine).SetUIActive(true);
		levelSequencePlayer.PlayLevelSequenceByName("Start");
	}

	private void PlayStartOrCloseSequence(bool isShow, int componentDefine, Action? completeCallback = null)
	{
		LevelSequencePlayer orCreateSequencePlayer = GetOrCreateSequencePlayer(componentDefine);
		if (orCreateSequencePlayer == null)
		{
			completeCallback?.Invoke();
			return;
		}
		orCreateSequencePlayer.BindSequenceCloseEvent((string sequenceName) =>
		{
			if (sequenceName == "Close")
			{
				GetItem(componentDefine).SetUIActive(false);
			}
			completeCallback?.Invoke();
		}, clear: true);
		if (isShow)
		{
			GetItem(componentDefine).SetUIActive(true);
			orCreateSequencePlayer.PlayLevelSequenceByName("Start");
		}
		else
		{
			orCreateSequencePlayer.PlayLevelSequenceByName("Close");
		}
	}

	public void PlaySkillEffect(int skillId, Action completeCallback)
	{
		SkillActivateItem?.Refresh(skillId);
		PlayContinuousSequence(17, completeCallback);
	}

	public void ShowFlipCoinEffect(bool isShow, Action completeCallback)
	{
		if (isShow)
		{
			FlipCoinItem?.Refresh();
			PlayStartOrCloseSequence(isShow: true, 18, completeCallback);
		}
		else
		{
			PlayStartOrCloseSequence(isShow: false, 18, completeCallback);
		}
	}

	public void UpdateHp(EGuessJokerPlayerType playerType, Action completeCallback)
	{
		GuessJokerHeadItem guessJokerHeadItem = ((playerType == EGuessJokerPlayerType.Ai) ? AiPlayerItem : MePlayerItem);
		if (guessJokerHeadItem != null)
		{
			guessJokerHeadItem.UpdateHp(completeCallback);
		}
		else
		{
			completeCallback();
		}
	}

	public void UpdateSkill(EGuessJokerPlayerType playerType)
	{
		((playerType == EGuessJokerPlayerType.Ai) ? AiPlayerItem : MePlayerItem)?.SetSkillUnlock(isUnlock: true);
	}

	private void UseSkill(bool isUse)
	{
		PlayerSkillRequestCallback?.Invoke(isUse);
	}

	public void SetCardChoose(int cardId, bool isSelected)
	{
		GuessJokerCardItem cardItemById = GetCardItemById(cardId);
		if (cardItemById == null)
		{
			return;
		}
		if (isSelected)
		{
			if (CurChooseCardItem != null && CurChooseCardItem != cardItemById)
			{
				CurChooseCardItem.SetChoose(isChoose: false, isPlayAnim: true);
			}
			CurChooseCardItem = cardItemById;
		}
		else if (CurChooseCardItem == cardItemById)
		{
			CurChooseCardItem = null;
		}
		cardItemById.SetChoose(isSelected, isPlayAnim: true);
	}

	public void ClearChooseCard()
	{
		if (CurChooseCardItem != null)
		{
			CurChooseCardItem.SetChoose(isChoose: false, isPlayAnim: false);
			CurChooseCardItem = null;
		}
	}

	public void SetCardsSelect(int cardId, Action finishCallback)
	{
		GetCardItemById(cardId)?.SetSelectCardItem(finishCallback);
	}

	public void UpdateCardItemsHierarchyIndex()
	{
		List<GuessJokerCardItem> list = new List<GuessJokerCardItem>(CardItemMap.Values);
		list.Sort((GuessJokerCardItem a, GuessJokerCardItem b) => a.GetGlobalIndex() - b.GetGlobalIndex());
		for (int num = 0; num < list.Count; num++)
		{
			list[num].SetHierarchyIndex(num);
		}
	}

	public void ClearAllCardsChecking()
	{
		foreach (GuessJokerCardItem value in CardItemMap.Values)
		{
			value.ClearCheckingSign();
		}
	}

	public void ShowPlayerRoundStartTip(EGuessJokerPlayerType playerType, Action completeCallback)
	{
		int componentDefine = ((playerType == EGuessJokerPlayerType.Ai) ? 21 : 22);
		PlayContinuousSequence(componentDefine, completeCallback);
	}

	public void ShowPlayerDrawCardTip(bool isShow, Action completeCallback)
	{
		int componentDefine = 25;
		PlayStartOrCloseSequence(isShow, componentDefine, completeCallback);
	}

	public void ShowInitialRoundTip(bool isShow, Action completeCallback)
	{
		int componentDefine = 26;
		PlayStartOrCloseSequence(isShow, componentDefine, completeCallback);
	}

	public void ShowDrawSpecialTip(bool isShow, bool isGood, EGuessJokerPlayerType playerType, Action completeCallback)
	{
		int componentDefine = (isGood ? 24 : 23);
		int name = (isGood ? 46 : 45);
		string text = (isGood ? "GuessJoker_DrawBlankCardTipText" : "GuessJoker_DrawJokerTipText");
		string playerNameByType = GuessJokerGamePlayModel.Instance.GetPlayerNameByType(playerType);
		LguiUtil.Instance.SetLocalTextNew(GetText(name), text.ToString(), new _003C_003Ez__ReadOnlySingleElementList<object>(playerNameByType));
		PlayStartOrCloseSequence(isShow, componentDefine, completeCallback);
	}

	public void ShowWinLoseReasonTip(EGuessJokerPlayerType playerType, string textKey, bool isGood, Action completeCallback)
	{
		int name = (isGood ? 46 : 45);
		string playerNameByType = GuessJokerGamePlayModel.Instance.GetPlayerNameByType(playerType);
		LguiUtil.Instance.SetLocalTextNew(GetText(name), textKey, new _003C_003Ez__ReadOnlySingleElementList<object>(playerNameByType));
		GetText(name).ShowTextNew(textKey);
		int componentDefine = (isGood ? 24 : 23);
		PlayContinuousSequence(componentDefine, completeCallback);
	}

	public void ShowOfficialRoundStartTip(Action completeCallback)
	{
		PlayContinuousSequence(27, completeCallback);
	}

	public void ShowAiSelectCardTip(bool isShow, Action completeCallback)
	{
		int componentDefine = 38;
		PlayStartOrCloseSequence(isShow, componentDefine, completeCallback);
	}

	public GuessJokerPositionPanelBase GetPositionPanel(ECardPositionType position)
	{
		if (!PositionPanelMap.TryGetValue(position, out GuessJokerPositionPanelBase value))
		{
			value = new GuessJokerPositionPanelBase(position, this);
			PositionPanelMap[position] = value;
		}
		return value;
	}

	private void OnCardItemClick(GuessJokerCardItem cardItem)
	{
		GuessJokerCardData? data = cardItem.Data;
		bool choose = cardItem.GetChoose();
		int id = data.Id;
		int valueOrDefault = (CurChooseCardItem?.Data?.Id).GetValueOrDefault();
		PlayerCardClickCallback?.Invoke(id, valueOrDefault, choose);
	}

	private void OnCloseButtonClick()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.GuessJokerExitConfirm);
		confirmBoxDataNew.IsEscViewTriggerCallBack = false;
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			GuessJokerGamePlayModel.Instance.GuessJokerExitSaveReport();
			GuessJokerGamePlayModel.Instance.ExitGame();
			bool flag = false;
			int levelId = GuessJokerGamePlayModel.Instance.GetLevelId();
			bool firstPass = SpringManorModel.Instance.ActivityData.GetGuessJokerGameData(levelId).FirstPass;
			if (!GuessJokerGamePlayModel.Instance.IsFinish & firstPass)
			{
				flag = true;
			}
			if (flag && levelId == 1010)
			{
				GuessJokerGamePlayModel.Instance?.HideAllGuessJokerNpc();
			}
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnPlayCardButtonClick()
	{
		List<IPlayCardInfo> playerPlayCardIdList = GuessJokerGamePlayModel.Instance.GetPlayerPlayCardIdList();
		List<int> list = new List<int>();
		foreach (IPlayCardInfo item2 in playerPlayCardIdList)
		{
			int[] cardIdList = item2.CardIdList;
			foreach (int item in cardIdList)
			{
				list.Add(item);
			}
		}
		Log.Instance.Info((ELogModule)322, (ELogAuthor)79, "玩家出牌, $" + string.Join(",", list), default(ReadOnlySpan<(string, object)>));
		PlayerPlayCardInteractiveCallback?.Invoke(list.ToArray());
	}

	private void OnUseSkillButtonClick()
	{
		UseSkill(isUse: true);
	}

	private void OnGiveUpSkillButtonClick()
	{
		UseSkill(isUse: false);
	}

	private void OnHideToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		bool uIActive = (int)state != 1;
		GetItem(37).SetUIActive(uIActive);
		GetItem(40).SetUIActive(uIActive);
		GetItem(41).SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(42)).RootUIComp.Get().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(43)).RootUIComp.Get().SetUIActive(uIActive);
	}

	private void OnMaskButtonClick()
	{
		AiPlayerItem?.ShowLockSkillTips(active: false);
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		if (configParams[0] == "CardById")
		{
			int cardId = int.Parse(configParams[1]);
			UUIItem val = GetCardItemById(cardId)?.GetRootItem();
			if (val == null)
			{
				return null;
			}
			return new UUIItem[2] { val, val };
		}
		return null;
	}
}
