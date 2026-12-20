using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay.Aim;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay.Hud;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay.Input;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay.Tips;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay;

public class DartsMainView : UiTickViewBase
{
	private enum EComponent
	{
		Caption,
		RoundNum,
		PlayerRole,
		OpponentRole,
		Dialogue,
		DialogueRoleIcon,
		DialogueText,
		BustWarning,
		BustWarningText,
		DartOne,
		DartTwo,
		DartThree,
		RoundList,
		RoundTemplate,
		TrickGold,
		TrickPurple,
		ThrowButton,
		ScorePopup,
		ScorePopupValue,
		ScorePopupTip,
		RoundTotalNum,
		Joystick,
		ScorePopupB,
		ScorePopupValueB,
		ScorePopupTipB,
		BtnSkill
	}

	[Serializable]
	[CompilerGenerated]
	private sealed class _003C_003Ec
	{
		public static readonly _003C_003Ec _003C_003E9 = new _003C_003Ec();

		public static Func<DartsThrowRecordPanel> _003C_003E9__38_0;

		public static TTimerAction _003C_003E9__68_0;

		public static Action _003C_003E9__89_1;

		internal DartsThrowRecordPanel _003COnBeforeStartAsync_003Eb__38_0()
		{
			return new DartsThrowRecordPanel();
		}

		internal void _003COnInputControllerChange_003Eb__68_0(float _)
		{
			DartsController.Instance.ResumeGameplayInput(EDartsPlayerInputPauseReason.InputControllerChange);
		}

		internal void _003COnExit_003Eb__89_1()
		{
			DartsController.Instance.StopMatch(EDartsStopReason.Exit);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsMainView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0177: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_01df: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0204: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsMainView dartsMainView = _003C_003E4__this;
			try
			{
				Awaiter val7;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					UUIItem? item = dartsMainView.GetItem(21);
					if (item != null)
					{
						item.SetUIActive(false);
					}
					AActor val = ((item != null) ? ((UActorComponent)item).GetOwner() : null);
					if (Info.Instance.IsInTouch() && val != null)
					{
						dartsMainView.MobileJoystick = new DartsJoystick();
						list.Add(dartsMainView.MobileJoystick.OnlyCreateByActorAsync(val, dartsMainView.RootItem));
					}
					UUIItem? item2 = dartsMainView.GetItem(0);
					AActor val2 = ((item2 != null) ? ((UActorComponent)item2).GetOwner() : null);
					if (val2 != null)
					{
						dartsMainView.CaptionItem = new PopupCaptionItem();
						list.Add(dartsMainView.CaptionItem.OnlyCreateByActorAsync(val2));
					}
					UUIItem? item3 = dartsMainView.GetItem(2);
					AActor val3 = ((item3 != null) ? ((UActorComponent)item3).GetOwner() : null);
					if (val3 != null)
					{
						dartsMainView.PlayerScorePanel = new DartsScorePanel(EDartsSide.Player);
						list.Add(dartsMainView.PlayerScorePanel.OnlyCreateByActorAsync(val3));
					}
					UUIItem? item4 = dartsMainView.GetItem(3);
					AActor val4 = ((item4 != null) ? ((UActorComponent)item4).GetOwner() : null);
					if (val4 != null)
					{
						dartsMainView.OpponentScorePanel = new DartsScorePanel(EDartsSide.Opponent);
						list.Add(dartsMainView.OpponentScorePanel.OnlyCreateByActorAsync(val4));
					}
					dartsMainView.AimQtePanel = new DartsAimPanel();
					dartsMainView.RoundTips = new DartsRoundTips();
					list.Add(dartsMainView.AimQtePanel.OnlyCreateByPathAsync(UiResourceConfig.Instance.GetResourcePath("UiItem_DartQte"), dartsMainView.GetRootItem()));
					list.Add(dartsMainView.RoundTips.OnlyCreateByPathAsync(UiResourceConfig.Instance.GetResourcePath("UiItem_DartRoundTips"), dartsMainView.GetRootItem()));
					UUILayoutBase layoutBase = dartsMainView.GetLayoutBase(12);
					UUIItem? item5 = dartsMainView.GetItem(13);
					AActor obj = ((item5 != null) ? ((UActorComponent)item5).GetOwner() : null);
					AUIBaseActor val5 = (AUIBaseActor)(object)((obj is AUIBaseActor) ? obj : null);
					if (layoutBase != null && val5 != null)
					{
						dartsMainView.RecordLayout = new GenericLayout<DartsThrowRecordPanel, DartsThrowRecord>(layoutBase, () => new DartsThrowRecordPanel(), val5);
					}
					UniTask val6 = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val7 = val6.GetAwaiter();
					if (!val7.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val7;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__38>(ref val7, ref this);
						return;
					}
				}
				else
				{
					val7 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val7.GetResult();
				dartsMainView.AddCreatedChild(dartsMainView.CaptionItem);
				dartsMainView.AddCreatedChild(dartsMainView.PlayerScorePanel);
				dartsMainView.AddCreatedChild(dartsMainView.OpponentScorePanel);
				dartsMainView.AddCreatedChild(dartsMainView.AimQtePanel);
				dartsMainView.AddCreatedChild(dartsMainView.RoundTips);
				dartsMainView.AddCreatedChild(dartsMainView.MobileJoystick);
				dartsMainView.MobileJoystick?.RegisterOnAxisInput(dartsMainView.OnMobileAim);
				dartsMainView.CaptionItem?.SetCloseCallBack(dartsMainView.OnExit);
				dartsMainView.CaptionItem?.SetCloseBtnActive(state: true);
				dartsMainView.CaptionItem?.SetHelpBtnActive(state: true);
				dartsMainView.CaptionItem?.SetTitleTextActive(value: false);
				dartsMainView.CaptionItem?.SetTitleIconVisible(bVisible: false);
				dartsMainView.CaptionItem?.SetHelpCallBack(dartsMainView.OnOpenRule);
				UUIText? text = dartsMainView.GetText(8);
				if (text != null)
				{
					text.ShowTextNew("PrefabTextItem_1402997650_Text");
				}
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
	private struct _003CPlayDialogueOutInternal_003Ed__83 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsMainView _003C_003E4__this;

		public int generation;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsMainView dartsMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					dartsMainView.RootSequencePlayer?.StopSequenceByKey("Speak");
					if (dartsMainView.RootSequencePlayer == null)
					{
						goto IL_00a8;
					}
					UniTask val = dartsMainView.RootSequencePlayer.PlaySequenceAsync("SpeakOut", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayDialogueOutInternal_003Ed__83>(ref val2, ref this);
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
				goto IL_00a8;
				IL_00a8:
				if (generation == dartsMainView.DialogueGeneration)
				{
					UUIItem? item = dartsMainView.GetItem(4);
					if (item != null)
					{
						item.SetUIActive(false);
					}
				}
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
	private struct _003CPlaySpecialScoreTipsInternal_003Ed__79 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsMainView _003C_003E4__this;

		public int generation;

		public DartsPresentationTask task;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsMainView dartsMainView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					if (dartsMainView.RootSequencePlayer == null)
					{
						goto IL_0093;
					}
					UniTask val = dartsMainView.RootSequencePlayer.PlaySequenceAsync("Trick", new CustomPromise<bool>());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlaySpecialScoreTipsInternal_003Ed__79>(ref val2, ref this);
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
				goto IL_0093;
				IL_0093:
				if (generation == dartsMainView.SpecialScoreGeneration)
				{
					dartsMainView.HideSpecialScoreFeedback();
					dartsMainView.ActiveSpecialScoreTask = null;
					task.TryComplete(EDartsPresentationCompletionReason.Completed);
				}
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
	private struct _003CWatchSpecialScoreCompletion_003Ed__81 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPresentationTask task;

		public int generation;

		public DartsMainView _003C_003E4__this;

		private Awaiter<DartsPresentationTaskResult<UniTaskVoid>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsMainView dartsMainView = _003C_003E4__this;
			try
			{
				Awaiter<DartsPresentationTaskResult<UniTaskVoid>> val;
				if (num != 0)
				{
					val = task.Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CWatchSpecialScoreCompletion_003Ed__81>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult().Reason != EDartsPresentationCompletionReason.Completed && generation == dartsMainView.SpecialScoreGeneration)
				{
					dartsMainView.CancelSpecialScoreFeedback();
				}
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

	private const string SCORE_SEQUENCE = "Score";

	private const string TRICK_SEQUENCE = "Trick";

	private const string SPEAK_SEQUENCE = "Speak";

	private const string SPEAK_OUT_SEQUENCE = "SpeakOut";

	private const string AIM_PANEL_RESOURCE_ID = "UiItem_DartQte";

	private const string ROUND_TIPS_RESOURCE_ID = "UiItem_DartRoundTips";

	private const string CONSUME_ONE_SEQUENCE = "Consume1";

	private const string CONSUME_TWO_SEQUENCE = "Consume2";

	private const string CONSUME_THREE_SEQUENCE = "Consume3";

	private const string SCORE_AUDIO_EVENT = "play_ui_dart40_score";

	private const string BUST_AUDIO_EVENT = "play_ui_dart40_bust";

	private const string MISS_AUDIO_EVENT = "play_ui_dart40_miss";

	private const string LOCK_AUDIO_EVENT = "play_ui_dart40_lock";

	private const string BustWarningTextId = "PrefabTextItem_1402997650_Text";

	private const int EXIT_CONFIRM_BUTTON_INDEX = 2;

	private const int FIRST_DART_INDEX = 0;

	private const int SECOND_DART_INDEX = 1;

	private const int THIRD_DART_INDEX = 2;

	private const float DART_VISIBLE_ALPHA = 1f;

	private PopupCaptionItem? CaptionItem;

	private DartsScorePanel? PlayerScorePanel;

	private DartsScorePanel? OpponentScorePanel;

	private DartsAimPanel? AimQtePanel;

	private DartsRoundTips? RoundTips;

	private DartsJoystick? MobileJoystick;

	private GenericLayout<DartsThrowRecordPanel, DartsThrowRecord?>? RecordLayout;

	private LevelSequencePlayer? RootSequencePlayer;

	private DartsPresentationTask? ActiveSpecialScoreTask;

	private readonly List<DartsThrowRecord?> TurnRecords;

	private readonly HashSet<string> CommittedThrowIds;

	private EDartsSide ActingSide;

	private int MatchGeneration;

	private int SpecialScoreGeneration;

	private int DialogueGeneration;

	private bool ExitConfirmOpen;

	public DartsMainView(UiViewInfo viewInfo)
	{
		int num = 3;
		List<DartsThrowRecord> list = new List<DartsThrowRecord>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<DartsThrowRecord> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = null;
		num2++;
		span[num2] = null;
		span[num2 + 1] = null;
		TurnRecords = list;
		CommittedThrowIds = new HashSet<string>();
		base._002Ector(viewInfo);
	}

	protected override void OnRegisterComponent()
	{
		int num = 26;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUISprite));
		num2++;
		span[num2] = (10, typeof(UUISprite));
		num2++;
		span[num2] = (11, typeof(UUISprite));
		num2++;
		span[num2] = (12, typeof(UUILayoutBase));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIText));
		num2++;
		span[num2] = (19, typeof(UUIText));
		num2++;
		span[num2] = (20, typeof(UUIText));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUIText));
		num2++;
		span[num2] = (24, typeof(UUIText));
		num2++;
		span[num2] = (25, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (16, new Action(OnThrow));
		num++;
		span2[num] = (25, new Action(OnOpenSkill));
		BtnBindInfo = list2;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__38))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<EDartsStage, EDartsStage, int>(EEventName.DartsStageChanged, OnStageChanged);
		EventSystem.Instance.Add<DartsAimState, EDartsInputDevice>(EEventName.DartsAimUpdated, OnAimUpdated);
		EventSystem.Instance.Add<DartsPendingThrowResult>(EEventName.DartsPendingThrowCreated, OnPendingThrowCreated);
		EventSystem.Instance.Add<DartsThrowRecord, int>(EEventName.DartsThrowCommitted, OnThrowCommitted);
		EventSystem.Instance.Add<string, EDartsSide, int, int>(EEventName.DartsBust, OnBust);
		EventSystem.Instance.Add<EDartsSide, EDartsSide, int>(EEventName.DartsTurnChanged, OnTurnChanged);
		EventSystem.Instance.Add<EDartsSide, EDartsSettlementReason, DartsFinishPayload>(EEventName.DartsMatchFinished, OnMatchFinished);
		EventSystem.Instance.Add<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnStart()
	{
		RootSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<EDartsStage, EDartsStage, int>(EEventName.DartsStageChanged, OnStageChanged);
		EventSystem.Instance.Remove<DartsAimState, EDartsInputDevice>(EEventName.DartsAimUpdated, OnAimUpdated);
		EventSystem.Instance.Remove<DartsPendingThrowResult>(EEventName.DartsPendingThrowCreated, OnPendingThrowCreated);
		EventSystem.Instance.Remove<DartsThrowRecord, int>(EEventName.DartsThrowCommitted, OnThrowCommitted);
		EventSystem.Instance.Remove<string, EDartsSide, int, int>(EEventName.DartsBust, OnBust);
		EventSystem.Instance.Remove<EDartsSide, EDartsSide, int>(EEventName.DartsTurnChanged, OnTurnChanged);
		EventSystem.Instance.Remove<EDartsSide, EDartsSettlementReason, DartsFinishPayload>(EEventName.DartsMatchFinished, OnMatchFinished);
		EventSystem.Instance.Remove<EInputControllerType, EInputControllerType>(EEventName.InputControllerChange, OnInputControllerChange);
	}

	protected override void OnBeforeShow()
	{
		ResetStaticFeedback();
		RefreshFromModel();
		RefreshInputDevice();
	}

	protected override void OnBeforeDestroy()
	{
		CancelFeedback();
		RootSequencePlayer?.Clear();
		RootSequencePlayer = null;
		CommittedThrowIds.Clear();
		MobileJoystick?.ReleaseInput();
		MobileJoystick = null;
		DartsController.Instance.FeedMobileAim(0f, 0f);
	}

	protected override void OnBeforeHide()
	{
		MobileJoystick?.SetVisible(visible: false);
		DartsController.Instance.FeedMobileAim(0f, 0f);
	}

	protected override void OnTick(float deltaMilliseconds)
	{
		AimQtePanel?.TickVisual(deltaMilliseconds);
		MobileJoystick?.Tick();
	}

	public DartsPresentationTask? PlayRoundTips(int round, EDartsSide side, float timeoutSeconds)
	{
		CancelSpecialScoreFeedback();
		return RoundTips?.Play(round, side, timeoutSeconds);
	}

	public DartsPresentationTask PlayThrowFeedback(DartsPendingThrowResult pending, float timeoutSeconds)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (AimQtePanel != null)
		{
			return AimQtePanel.PlayResult(pending, timeoutSeconds);
		}
		DartsPresentationTask dartsPresentationTask = new DartsPresentationTask();
		dartsPresentationTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
		return dartsPresentationTask;
	}

	public void CancelThrowFeedback()
	{
		AimQtePanel?.CancelFeedback();
	}

	public void SetPlayerThrowUiVisible(bool visible)
	{
		if (!visible)
		{
			AimQtePanel?.HideAim();
			return;
		}
		AimQtePanel?.Reset();
		AimQtePanel?.ShowAim();
	}

	public DartsPresentationTask PlaySpecialScoreTips(EDartsSide side, int total, EDartsSpecialTurnScore type, float timeoutSeconds)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		CancelSpecialScoreFeedback();
		if (type == EDartsSpecialTurnScore.None)
		{
			return DartsPresentationTask.CompletedTask();
		}
		DartsPresentationTask dartsPresentationTask = (ActiveSpecialScoreTask = new DartsPresentationTask(timeoutSeconds));
		int specialScoreGeneration = SpecialScoreGeneration;
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(type == EDartsSpecialTurnScore.HatTrick);
		}
		UUIItem? item2 = GetItem(15);
		if (item2 != null)
		{
			item2.SetUIActive(type == EDartsSpecialTurnScore.LowTon);
		}
		UniTaskExtensions.Forget(PlaySpecialScoreTipsInternal(dartsPresentationTask, specialScoreGeneration));
		UniTaskExtensions.Forget(WatchSpecialScoreCompletion(dartsPresentationTask, specialScoreGeneration));
		return dartsPresentationTask;
	}

	public void ApplyCommittedFeedback(DartsThrowRecord record)
	{
		if (record.MatchGeneration != MatchGeneration || !CommittedThrowIds.Add(record.ThrowId))
		{
			return;
		}
		if (record.ThrowIndex >= 0 && record.ThrowIndex < TurnRecords.Count)
		{
			TurnRecords[record.ThrowIndex] = record;
			RecordLayout?.RefreshByData(TurnRecords, () =>
			{
				RecordLayout?.GetLayoutItemByIndex(record.ThrowIndex)?.PlaySweep();
			});
		}
		SetRemain(record.Owner, record.CommittedRemain);
		PlayCommittedScoreAudio(record);
		ShowScorePopup(record.ScoreBlockedByRegion ? record.AppliedScore : record.RawScore, DartsThrowRecordPanel.FormatRegion(record), record.Result == EDartsThrowResult.Bust);
		string consumeSequence = GetConsumeSequence(record.ThrowIndex);
		if (consumeSequence != null)
		{
			RootSequencePlayer?.PlayOrReplaySequenceByName(consumeSequence);
		}
	}

	public void CancelFeedback()
	{
		RoundTips?.HideFeedback();
		AimQtePanel?.CancelFeedback();
		CancelSpecialScoreFeedback();
		CancelDialogue();
		RootSequencePlayer?.StopPlayingSequence();
		HideScorePopup();
	}

	public void ShowDialogue(DartsBubbleDisplayData data)
	{
		DialogueGeneration++;
		UUITexture texture = GetTexture(5);
		UTexture? portrait = data.Portrait;
		if (portrait != null && ((UnrealObject)portrait).IsValid() && texture != null)
		{
			((UUITextureBase)texture).SetTexture(data.Portrait);
		}
		if (texture != null)
		{
			UTexture? portrait2 = data.Portrait;
			((UUIItem)texture).SetUIActive(portrait2 != null && ((UnrealObject)portrait2).IsValid());
		}
		RootSequencePlayer?.StopSequenceByKey("SpeakOut");
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.SetText(data.Text, true);
		}
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		RootSequencePlayer?.PlayOrReplaySequenceByName("Speak");
	}

	public void HideDialogue()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget(PlayDialogueOutInternal(++DialogueGeneration));
	}

	public void HideDialogueImmediately()
	{
		CancelDialogue();
	}

	private void RefreshFromModel()
	{
		DartsMatchState dartsMatchState = DartsModel.Instance?.MatchState;
		if (dartsMatchState != null && dartsMatchState.MatchGeneration > 0)
		{
			MatchGeneration = dartsMatchState.MatchGeneration;
			ActingSide = dartsMatchState.ActingSide;
			RefreshRound(dartsMatchState.Round, dartsMatchState.RoundLimit);
			PlayerScorePanel?.Refresh(dartsMatchState.PlayerRemain, dartsMatchState.ActingSide, isWinner: false);
			OpponentScorePanel?.Refresh(dartsMatchState.OpponentRemain, dartsMatchState.ActingSide, isWinner: false);
			RefreshTurnRecords(dartsMatchState.ActingSide, dartsMatchState.TurnRecords);
			RefreshBustWarning(dartsMatchState.ActingSide, dartsMatchState.PlayerRemain);
			if (dartsMatchState.Aim != null)
			{
				RefreshAimAndWarning(dartsMatchState.Aim, dartsMatchState.ActingSide);
			}
			if (dartsMatchState.Qte != null)
			{
				AimQtePanel?.RefreshQte(dartsMatchState.Qte);
			}
			if (dartsMatchState.PendingThrow != null)
			{
				AimQtePanel?.ShowPending(dartsMatchState.PendingThrow);
			}
		}
	}

	private void RefreshTurnRecords(EDartsSide side, List<DartsThrowRecord> records)
	{
		ActingSide = side;
		CommittedThrowIds.Clear();
		ResetDartAlphaAndScale();
		for (int i = 0; i < TurnRecords.Count; i++)
		{
			TurnRecords[i] = null;
		}
		foreach (DartsThrowRecord record in records)
		{
			if (record.Owner == side && record.ThrowIndex >= 0 && record.ThrowIndex < TurnRecords.Count)
			{
				TurnRecords[record.ThrowIndex] = record;
				CommittedThrowIds.Add(record.ThrowId);
			}
		}
		RecordLayout?.RefreshByData(TurnRecords);
	}

	private bool IsCurrentGeneration()
	{
		return DartsModel.Instance?.MatchState.MatchGeneration == MatchGeneration;
	}

	private void RefreshInputDevice()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		bool flag = Info.Instance.IsInTouch();
		UUIButtonComponent? button = GetButton(16);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(true);
			}
		}
		if (MobileJoystick != null)
		{
			MobileJoystick.SetVisible(flag);
		}
		else
		{
			UUIItem? item = GetItem(21);
			if (item != null)
			{
				item.SetUIActive(false);
			}
		}
		if (!flag)
		{
			DartsController.Instance.FeedMobileAim(0f, 0f);
		}
	}

	private void OnStageChanged(EDartsStage previous, EDartsStage current, int generation)
	{
		if (generation == MatchGeneration)
		{
			switch (current)
			{
			case EDartsStage.PlayerThrow:
				RoundTips?.HideFeedback();
				SetPlayerThrowUiVisible(visible: false);
				break;
			case EDartsStage.AiTurn:
				RoundTips?.HideFeedback();
				AimQtePanel?.HideAim();
				break;
			case EDartsStage.Settlement:
			case EDartsStage.Error:
				CancelFeedback();
				break;
			}
		}
	}

	private void OnAimUpdated(DartsAimState aim, EDartsInputDevice device)
	{
		if (!IsCurrentGeneration())
		{
			return;
		}
		DartsMatchState dartsMatchState = DartsModel.Instance?.MatchState;
		if (dartsMatchState != null)
		{
			RefreshAimAndWarning(aim, dartsMatchState.ActingSide);
			if (dartsMatchState.Qte != null)
			{
				AimQtePanel?.RefreshQte(dartsMatchState.Qte);
			}
		}
	}

	private void RefreshAimAndWarning(DartsAimState aim, EDartsSide side)
	{
		DartsRuntimeConfig dartsRuntimeConfig = DartsModel.Instance?.RuntimeConfig;
		DartsMatchState dartsMatchState = DartsModel.Instance?.MatchState;
		if (dartsRuntimeConfig != null && dartsMatchState != null)
		{
			DartsHitResult hit = DartsScoreUtil.ScoreBoardLocal(aim.CurrentLocal, dartsRuntimeConfig.Rule.BoardGeometry);
			int num = ((side == EDartsSide.Player) ? dartsMatchState.PlayerRemain : dartsMatchState.OpponentRemain);
			bool flag = side == EDartsSide.Player && DartsScoreUtil.IsScoreBlocked(hit, dartsMatchState.PlayerScoreBlockedRegions);
			bool bustWarning = side == EDartsSide.Player && !flag && hit.RawScore > num;
			int displayedScore = (flag ? DartsScoreUtil.JudgeBlockedThrow(num).AppliedScore : hit.RawScore);
			AimQtePanel?.SetBustWarning(bustWarning);
			AimQtePanel?.RefreshAim(aim, side, displayedScore);
		}
	}

	private void OnPendingThrowCreated(DartsPendingThrowResult pending)
	{
		if (pending.MatchGeneration == MatchGeneration)
		{
			AimQtePanel?.SetBustWarning(isBust: false);
			AimQtePanel?.SetFrozen(frozen: true);
			AimQtePanel?.SetLocked(locked: true);
			AimQtePanel?.ShowPending(pending);
		}
	}

	private void OnThrowCommitted(DartsThrowRecord record, int nextRemain)
	{
		ApplyCommittedFeedback(record);
	}

	private void OnBust(string throwId, EDartsSide side, int rawScore, int remain)
	{
		if (IsCurrentGeneration())
		{
			ShowScorePopup(rawScore, ConfigMultiTextLang.GetLocalTextNew("Dart_Bust", (string)null) ?? string.Empty, isBust: true);
		}
	}

	private void OnTurnChanged(EDartsSide previousSide, EDartsSide currentSide, int round)
	{
		if (IsCurrentGeneration())
		{
			DartsMatchState dartsMatchState = DartsModel.Instance?.MatchState;
			if (dartsMatchState != null)
			{
				ActingSide = currentSide;
				RefreshRound(round, dartsMatchState.RoundLimit);
				PlayerScorePanel?.SetActingSide(currentSide);
				OpponentScorePanel?.SetActingSide(currentSide);
				RefreshTurnRecords(currentSide, dartsMatchState.TurnRecords);
				AimQtePanel?.Reset();
				RefreshBustWarning(currentSide, dartsMatchState.PlayerRemain);
				HideScorePopup();
			}
		}
	}

	private void OnMatchFinished(EDartsSide winner, EDartsSettlementReason reason, DartsFinishPayload payload)
	{
		if (payload.MatchGeneration == MatchGeneration)
		{
			PlayerScorePanel?.SetWinner(winner);
			OpponentScorePanel?.SetWinner(winner);
		}
	}

	private void OnInputControllerChange(EInputControllerType last, EInputControllerType now)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected Obj, but got Unknown
		DartsController.Instance.PauseGameplayInput(EDartsPlayerInputPauseReason.InputControllerChange);
		DartsController.Instance.FeedMobileAim(0f, 0f);
		RefreshInputDevice();
		TimerSystemInstance instance = TimerSystem.Instance;
		TTimerAction val = _003C_003Ec._003C_003E9__68_0;
		if (val == null)
		{
			TTimerAction val2 = (float _) =>
			{
				DartsController.Instance.ResumeGameplayInput(EDartsPlayerInputPauseReason.InputControllerChange);
			};
			_003C_003Ec._003C_003E9__68_0 = val2;
			val = val2;
		}
		instance.Next(val, (Stat)null, (string)null);
	}

	private void RefreshRound(int round, int roundLimit)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"{round}", true);
		}
		UUIText? text2 = GetText(20);
		if (text2 != null)
		{
			text2.SetText($"/{roundLimit}", true);
		}
	}

	private void SetRemain(EDartsSide side, int remain)
	{
		if (side == EDartsSide.Player)
		{
			PlayerScorePanel?.SetRemain(remain, animate: true);
			RefreshBustWarning(side, remain);
		}
		else
		{
			OpponentScorePanel?.SetRemain(remain, animate: true);
		}
	}

	private void RefreshBustWarning(EDartsSide side, int remain)
	{
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(side == EDartsSide.Player && IsCheckoutTurn(remain));
		}
	}

	private static bool IsCheckoutTurn(int remain)
	{
		if (remain > 0)
		{
			return remain <= 60;
		}
		return false;
	}

	private void ResetDartAlphaAndScale()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		UUISprite? sprite = GetSprite(9);
		if (sprite != null)
		{
			((UUIItem)sprite).SetAlpha(1f);
		}
		UUISprite? sprite2 = GetSprite(9);
		if (sprite2 != null)
		{
			((USceneComponent)sprite2).SetWorldScale3D(FVector.OneVector);
		}
		UUISprite? sprite3 = GetSprite(10);
		if (sprite3 != null)
		{
			((UUIItem)sprite3).SetAlpha(1f);
		}
		UUISprite? sprite4 = GetSprite(10);
		if (sprite4 != null)
		{
			((USceneComponent)sprite4).SetWorldScale3D(FVector.OneVector);
		}
		UUISprite? sprite5 = GetSprite(11);
		if (sprite5 != null)
		{
			((UUIItem)sprite5).SetAlpha(1f);
		}
		UUISprite? sprite6 = GetSprite(11);
		if (sprite6 != null)
		{
			((USceneComponent)sprite6).SetWorldScale3D(FVector.OneVector);
		}
	}

	private static string? GetConsumeSequence(int index)
	{
		return index switch
		{
			0 => "Consume3", 
			1 => "Consume2", 
			2 => "Consume1", 
			_ => null, 
		};
	}

	private static void PlayCommittedScoreAudio(DartsThrowRecord record)
	{
		if (record.Result == EDartsThrowResult.Bust)
		{
			AudioSystem.Instance.PostEvent("play_ui_dart40_bust");
		}
		else if (record.Region == EDartsRegion.Miss)
		{
			AudioSystem.Instance.PostEvent("play_ui_dart40_miss");
		}
		else if (record.ScoreBlockedByRegion)
		{
			AudioSystem.Instance.PostEvent("play_ui_dart40_lock");
		}
		else if (record.AppliedScore > 0)
		{
			AudioSystem.Instance.PostEvent("play_ui_dart40_score");
		}
	}

	private void ShowScorePopup(int score, string tip, bool isBust)
	{
		bool flag = isBust || score <= 0;
		string text = (flag ? "0" : $"{score}");
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(!flag);
		}
		UUIItem? item2 = GetItem(22);
		if (item2 != null)
		{
			item2.SetUIActive(flag);
		}
		if (flag)
		{
			UUIText? text2 = GetText(23);
			if (text2 != null)
			{
				text2.SetText(text, true);
			}
			UUIText? text3 = GetText(24);
			if (text3 != null)
			{
				text3.SetText(tip, true);
			}
		}
		else
		{
			UUIText? text4 = GetText(18);
			if (text4 != null)
			{
				text4.SetText(text, true);
			}
			UUIText? text5 = GetText(19);
			if (text5 != null)
			{
				text5.SetText(tip, true);
			}
		}
		RootSequencePlayer?.PlayOrReplaySequenceByName("Score");
	}

	private void HideScorePopup()
	{
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(22);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	private void ResetStaticFeedback()
	{
		CancelDialogue();
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		CancelSpecialScoreFeedback();
		HideScorePopup();
		RoundTips?.HideFeedback();
	}

	[AsyncStateMachine(typeof(_003CPlaySpecialScoreTipsInternal_003Ed__79))]
	private UniTask PlaySpecialScoreTipsInternal(DartsPresentationTask task, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlaySpecialScoreTipsInternal_003Ed__79 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.task = task;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlaySpecialScoreTipsInternal_003Ed__79>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelSpecialScoreFeedback()
	{
		SpecialScoreGeneration++;
		ActiveSpecialScoreTask?.Cancel();
		ActiveSpecialScoreTask = null;
		RootSequencePlayer?.StopSequenceByKey("Trick");
		HideSpecialScoreFeedback();
	}

	[AsyncStateMachine(typeof(_003CWatchSpecialScoreCompletion_003Ed__81))]
	private UniTask WatchSpecialScoreCompletion(DartsPresentationTask task, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWatchSpecialScoreCompletion_003Ed__81 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.task = task;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWatchSpecialScoreCompletion_003Ed__81>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HideSpecialScoreFeedback()
	{
		UUIItem? item = GetItem(14);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(15);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	[AsyncStateMachine(typeof(_003CPlayDialogueOutInternal_003Ed__83))]
	private UniTask PlayDialogueOutInternal(int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayDialogueOutInternal_003Ed__83 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayDialogueOutInternal_003Ed__83>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelDialogue()
	{
		DialogueGeneration++;
		RootSequencePlayer?.StopSequenceByKey("Speak");
		RootSequencePlayer?.StopSequenceByKey("SpeakOut");
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	private void AddCreatedChild(UiPanelBase? panel)
	{
		if (panel?.GetRootItem() != null)
		{
			AddChild(panel);
		}
	}

	private void OnThrow()
	{
		if (ActingSide == EDartsSide.Player)
		{
			DartsController.Instance.RequestThrow();
		}
	}

	private void OnMobileAim(float x, float y)
	{
		DartsController.Instance.FeedMobileAim(x, y);
	}

	private void OnOpenSkill()
	{
		UiManager.Instance.OpenView(EUiViewName.DartsSkillShowView);
	}

	private void OnExit()
	{
		if (ExitConfirmOpen)
		{
			return;
		}
		ExitConfirmOpen = true;
		DartsController.Instance.PauseGameplayInput(EDartsPlayerInputPauseReason.ExitConfirm);
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.DartsGameExitConfirm);
		confirmBoxDataNew.FinishOpenFunction = (bool success, int _) =>
		{
			if (!success)
			{
				OnExitConfirmClosed();
			}
		};
		confirmBoxDataNew.DestroyFunction = OnExitConfirmClosed;
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			DartsController.Instance.StopMatch(EDartsStopReason.Exit);
		};
		if (!ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew))
		{
			OnExitConfirmClosed();
		}
	}

	private void OnExitConfirmClosed()
	{
		if (ExitConfirmOpen)
		{
			ExitConfirmOpen = false;
			DartsController.Instance.ResumeGameplayInput(EDartsPlayerInputPauseReason.ExitConfirm);
		}
	}

	private void OnOpenRule()
	{
		DartsRuntimeConfig dartsRuntimeConfig = DartsModel.Instance?.RuntimeConfig;
		if (dartsRuntimeConfig != null)
		{
			HelpController.Instance.OpenHelpById(dartsRuntimeConfig.HelpId);
		}
	}
}
