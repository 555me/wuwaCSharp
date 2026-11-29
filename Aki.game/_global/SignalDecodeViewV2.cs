using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SignalDecodeViewV2(UiViewInfo viewInfo) : UiTickViewBase(viewInfo)
{
	private enum EGameplayStep
	{
		None,
		CountDown,
		Gameplay,
		Pause,
		SuccessFinish,
		FailedFinish
	}

	public static class EChildComponent
	{
		public const int CountDownNode = 0;

		public const int GamePlayRoot = 1;

		public const int CountDownText = 2;

		public const int PauseBtn = 3;

		public const int HelpBtn = 4;

		public const int SignalMoveNode = 5;

		public const int CatchButton = 6;

		public const int DecisionSprite = 7;

		public const int ProgressText = 8;

		public const int BottomBg = 9;

		public const int GameplayProgressSprite = 10;

		public const int BurstNiagara = 11;

		public const int PressNiagara = 12;

		public const int BtnClickNiagara = 13;

		public const int MatchText = 14;

		public const int DescribeText = 15;

		public const int BottomBgNiagaraL = 16;

		public const int BottomBgNiagaraR = 17;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__39 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SignalDecodeViewV2 _003C_003E4__this;

		private bool _003CbSignalSend_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<UNiagaraSystem?> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0385: Unknown result type (might be due to invalid IL or missing references)
			//IL_038a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0392: Unknown result type (might be due to invalid IL or missing references)
			//IL_041d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0422: Unknown result type (might be due to invalid IL or missing references)
			//IL_042a: Unknown result type (might be due to invalid IL or missing references)
			//IL_048e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0493: Unknown result type (might be due to invalid IL or missing references)
			//IL_049b: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0504: Unknown result type (might be due to invalid IL or missing references)
			//IL_050c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0450: Unknown result type (might be due to invalid IL or missing references)
			//IL_0455: Unknown result type (might be due to invalid IL or missing references)
			//IL_0459: Unknown result type (might be due to invalid IL or missing references)
			//IL_045e: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_04ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_04cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_0473: Unknown result type (might be due to invalid IL or missing references)
			//IL_0475: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_04e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0347: Unknown result type (might be due to invalid IL or missing references)
			//IL_034c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0350: Unknown result type (might be due to invalid IL or missing references)
			//IL_0355: Unknown result type (might be due to invalid IL or missing references)
			//IL_03df: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_036a: Unknown result type (might be due to invalid IL or missing references)
			//IL_036c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0402: Unknown result type (might be due to invalid IL or missing references)
			//IL_0404: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0252: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0270: Unknown result type (might be due to invalid IL or missing references)
			//IL_027d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_0287: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012a: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SignalDecodeViewV2 signalDecodeViewV = _003C_003E4__this;
			try
			{
				Awaiter val2;
				Awaiter<UNiagaraSystem> val;
				string pathKey;
				string pathKey2;
				UNiagaraSystem result;
				switch (num)
				{
				default:
				{
					signalDecodeViewV.GetItem(1).SetUIActive(false);
					signalDecodeViewV.GetItem(0).SetUIActive(true);
					signalDecodeViewV.GetText(8).SetText("0%", true);
					ESignalGameplayType currentGameplayType = SignalDecodeModel.Instance.CurrentGameplayType;
					string text = ((currentGameplayType == ESignalGameplayType.Send) ? "054522" : "6b5a25");
					UUITexture? texture = signalDecodeViewV.GetTexture(9);
					if (texture != null)
					{
						((UUIItem)texture).SetColor(FColor.FromHex(text));
					}
					signalDecodeViewV.LevelSequencePlayer = new LevelSequencePlayer(signalDecodeViewV.RootItem);
					signalDecodeViewV.LevelSequencePlayer.BindSequenceCloseEvent(signalDecodeViewV.OnSequenceClose);
					UUIText? text2 = signalDecodeViewV.GetText(2);
					AActor obj = ((text2 != null) ? ((UActorComponent)text2).GetOwner() : null);
					AActor obj2 = ((obj is AUIBaseActor) ? obj : null);
					if (obj2 != null)
					{
						((AUIBaseActor)obj2).OnSequencePlayEvent.Bind((Action<string, string>)signalDecodeViewV.SequenceEvent);
					}
					UUINiagara? uiNiagara = signalDecodeViewV.GetUiNiagara(12);
					if (uiNiagara != null)
					{
						uiNiagara.SetNiagaraUIActive(false, false);
					}
					UUINiagara? uiNiagara2 = signalDecodeViewV.GetUiNiagara(11);
					if (uiNiagara2 != null)
					{
						uiNiagara2.SetNiagaraUIActive(false, false);
					}
					if (SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.DrawSword)
					{
						FColor val3 = FColor.FromHex("FF400FFF");
						FLinearColor val4 = new FLinearColor(ref val3);
						UUINiagara? uiNiagara3 = signalDecodeViewV.GetUiNiagara(16);
						if (uiNiagara3 != null)
						{
							uiNiagara3.SetNiagaraUIActive(true, false);
						}
						UUINiagara? uiNiagara4 = signalDecodeViewV.GetUiNiagara(16);
						if (uiNiagara4 != null)
						{
							uiNiagara4.SetNiagaraVarLinearColor("Color", val4);
						}
						UUINiagara? uiNiagara5 = signalDecodeViewV.GetUiNiagara(17);
						if (uiNiagara5 != null)
						{
							uiNiagara5.SetNiagaraUIActive(true, false);
						}
						UUINiagara? uiNiagara6 = signalDecodeViewV.GetUiNiagara(17);
						if (uiNiagara6 != null)
						{
							uiNiagara6.SetNiagaraVarLinearColor("Color", val4);
						}
						UUINiagara? uiNiagara7 = signalDecodeViewV.GetUiNiagara(16);
						if (uiNiagara7 != null)
						{
							((UUIItem)uiNiagara7).SetUIActive(false);
						}
						UUINiagara? uiNiagara8 = signalDecodeViewV.GetUiNiagara(17);
						if (uiNiagara8 != null)
						{
							((UUIItem)uiNiagara8).SetUIActive(false);
						}
					}
					signalDecodeViewV.PausePanel = new PausePanel();
					signalDecodeViewV.SuccessFinishPanel = new SuccessFinishPanel();
					signalDecodeViewV.FailedFinishPanel = new FailedFinishPanel();
					signalDecodeViewV.MovePanel = new SignalMovePanel();
					UniTask val5 = UniTask.WhenAll(new UniTask[7]
					{
						signalDecodeViewV.PausePanel.CreateByResourceIdAsync("UiView_ComPause", signalDecodeViewV.RootItem),
						UniTask<bool>.op_Implicit(signalDecodeViewV.PausePanel.HideAsync()),
						signalDecodeViewV.SuccessFinishPanel.CreateByResourceIdAsync("UiView_SignalSuccess", signalDecodeViewV.RootItem),
						UniTask<bool>.op_Implicit(signalDecodeViewV.SuccessFinishPanel.HideAsync()),
						signalDecodeViewV.FailedFinishPanel.CreateByResourceIdAsync("UiView_SignalFail", signalDecodeViewV.RootItem),
						UniTask<bool>.op_Implicit(signalDecodeViewV.FailedFinishPanel.HideAsync()),
						signalDecodeViewV.MovePanel.Init(signalDecodeViewV.GetItem(5), currentGameplayType)
					});
					val2 = val5.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__39>(ref val2, ref this);
						return;
					}
					goto IL_0300;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0300;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_03a1;
				case 2:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0439;
				case 3:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_04aa;
				case 4:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0439:
					result = val.GetResult();
					signalDecodeViewV.SuccessBurstNiagara = result;
					val = signalDecodeViewV.WaitLoadNiagaraSystem("NS_Fx_LGUI_Send_R_Loop").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UNiagaraSystem>, _003COnBeforeStartAsync_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_04aa;
					IL_04aa:
					result = val.GetResult();
					signalDecodeViewV.FailLoopNiagara = result;
					val = signalDecodeViewV.WaitLoadNiagaraSystem("NS_Fx_LGUI_Send_R_Burst").GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 4);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UNiagaraSystem>, _003COnBeforeStartAsync_003Ed__39>(ref val, ref this);
						return;
					}
					break;
					IL_03a1:
					result = val.GetResult();
					signalDecodeViewV.SuccessLoopNiagara = result;
					pathKey = (_003CbSignalSend_003E5__2 ? "NS_Fx_LGUI_Send_G_Burst" : "NS_Fx_LGUI_Send_Y_Burst");
					if (SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.DrawSword)
					{
						pathKey = "NS_Fx_LGUI_Send_O_Burst";
					}
					val = signalDecodeViewV.WaitLoadNiagaraSystem(pathKey).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UNiagaraSystem>, _003COnBeforeStartAsync_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_0439;
					IL_0300:
					val2.GetResult();
					_003CbSignalSend_003E5__2 = SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.Send;
					pathKey2 = (_003CbSignalSend_003E5__2 ? "NS_Fx_LGUI_Send_G_Loop" : "NS_Fx_LGUI_Send_Y_Loop");
					if (SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.DrawSword)
					{
						pathKey2 = "NS_Fx_LGUI_Send_O_Loop";
					}
					val = signalDecodeViewV.WaitLoadNiagaraSystem(pathKey2).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UNiagaraSystem>, _003COnBeforeStartAsync_003Ed__39>(ref val, ref this);
						return;
					}
					goto IL_03a1;
				}
				result = val.GetResult();
				signalDecodeViewV.FailBurstNiagara = result;
				string textTableId = (_003CbSignalSend_003E5__2 ? "SignalSendProcess" : "SignalReceiveProcess");
				LguiUtil.Instance.SetLocalText(signalDecodeViewV.GetText(14), textTableId);
				string textTableId2 = (_003CbSignalSend_003E5__2 ? "SignalSendTips" : "SignalReceiveTips");
				if (SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.DrawSword)
				{
					textTableId2 = "SignalMusicTips";
				}
				LguiUtil.Instance.SetLocalText(signalDecodeViewV.GetText(15), textTableId2);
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
	private struct _003CWaitLoadNiagaraSystem_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<UNiagaraSystem> _003C_003Et__builder;

		public SignalDecodeViewV2 _003C_003E4__this;

		public string pathKey;

		private Awaiter<UNiagaraSystem?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SignalDecodeViewV2 signalDecodeViewV = _003C_003E4__this;
			UNiagaraSystem result;
			try
			{
				Awaiter<UNiagaraSystem> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d1;
				}
				SignalDecodeViewV2 signalDecodeViewV2 = _003C_003E4__this;
				string resourcePath = UiResourceConfig.Instance.GetResourcePath(pathKey);
				if (!string.IsNullOrEmpty(resourcePath))
				{
					CustomPromise<UNiagaraSystem?> customPromise = new CustomPromise<UNiagaraSystem>();
					ResourceSystem.Instance.LoadAsync<UNiagaraSystem>(resourcePath, (Action<UNiagaraSystem, string>)((UNiagaraSystem? niagaraSystem, string _) =>
					{
						if (niagaraSystem == null || signalDecodeViewV2.RootItem == null)
						{
							customPromise.SetResult((UNiagaraSystem)null);
						}
						else
						{
							customPromise.SetResult(niagaraSystem);
						}
					}), (EResourceLoadPriority)100, signalDecodeViewV.MemoryTag);
					val = customPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<UNiagaraSystem>, _003CWaitLoadNiagaraSystem_003Ed__40>(ref val, ref this);
						return;
					}
					goto IL_00d1;
				}
				result = null;
				goto end_IL_000e;
				IL_00d1:
				result = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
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

	private const string COUNTDOWN_SEQUENCENAME = "Counter";

	private const string NIAGARA_ORANGE_COLOR = "FF400FFF";

	private const string COUNTDOWN_AUDIO_EVENTNAME = "SignalDecodeGame_count_down";

	private const string COUNTDOWNEND_AUDIO_EVENTNAME = "SignalDecodeGame_count_down_End";

	private const string BG_NOISE_AUDIO_EVENTNAME = "SignalDecodeGame_play_base_noise";

	private const string BG_NOISE_STOP_AUDIO_EVENTNAME = "SignalDecodeGame_stop_base_noise";

	private const string BG_BGM_AUDIO_EVENTNAME = "SignalDecodeGame_music_play_BGM";

	private const string BG_BGM_AUDIO_PAUSE_EVENTNAME = "SignalDecodeGame_music_pause_BGM";

	private const string BG_BGM_AUDIO_RESUME_EVENTNAME = "SignalDecodeGame_music_resume_BGM";

	private const string BG_BGM_STOP_AUDIO_EVENTNAME = "SignalDecodeGame_music_stop_BGM";

	private const string PLAYER_CATCHDOWN_AUDIO_EVENTNAME = "SignalDecodeGame_play_press_loop";

	private const string PLAYER_CATCHUP_AUDIO_EVENTNAME = "SignalDecodeGame_stop_press_loop";

	private const string PLAYER_CATCHSUCCESS_AUDIO_EVENTNAME = "SignalDecodeGame_release_correct";

	private const string PLAYER_CATCHFAILED_AUDIO_EVENTNAME = "SignalDecodeGame_release_error";

	private const string PLAYER_CATCHFAILED2_AUDIO_EVENTNAME = "SignalDecodeGame_music_play_presserror";

	private SignalMovePanel? MovePanel;

	private PausePanel? PausePanel;

	private SuccessFinishPanel? SuccessFinishPanel;

	private FailedFinishPanel? FailedFinishPanel;

	private UNiagaraSystem? SuccessBurstNiagara;

	private UNiagaraSystem? SuccessLoopNiagara;

	private UNiagaraSystem? FailBurstNiagara;

	private UNiagaraSystem? FailLoopNiagara;

	private readonly PlayResult CountDownPlayResult = new PlayResult();

	private readonly PlayResult CountDownEndPlayResult = new PlayResult();

	private readonly PlayResult BgNoisePlayResult = new PlayResult();

	private readonly PlayResult BgStopNoisePlayResult = new PlayResult();

	private readonly PlayResult CatchDownPlayResult = new PlayResult();

	private readonly PlayResult CatchUpPlayResult = new PlayResult();

	private readonly PlayResult CatchSuccessPlayResult = new PlayResult();

	private readonly PlayResult CatchFailedPlayResult = new PlayResult();

	protected LevelSequencePlayer? LevelSequencePlayer;

	private EGameplayStep CurrentStep;

	private bool LockChange;

	private bool BlockFlag;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIText)),
			(9, typeof(UUITexture)),
			(10, typeof(UUISprite)),
			(11, typeof(UUINiagara)),
			(12, typeof(UUINiagara)),
			(13, typeof(UUINiagara)),
			(14, typeof(UUIText)),
			(15, typeof(UUIText)),
			(16, typeof(UUINiagara)),
			(17, typeof(UUINiagara))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(3, new Action(OnPauseBtnClick)),
			(4, new Action(OnHelpBtnClick))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__39))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__39 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__39>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitLoadNiagaraSystem_003Ed__40))]
	private UniTask<UNiagaraSystem?> WaitLoadNiagaraSystem(string pathKey)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitLoadNiagaraSystem_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<UNiagaraSystem>.Create();
		obj._003C_003E4__this = this;
		obj.pathKey = pathKey;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitLoadNiagaraSystem_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		UUIButtonComponent? button = GetButton(6);
		button.OnPointDownCallBack.Bind((Action)OnCatchBtnDown);
		button.OnPointUpCallBack.Bind((Action)OnCatchBtnUp);
	}

	protected override void OnAfterShow()
	{
		UpdateByStep(EGameplayStep.CountDown);
	}

	protected override void OnBeforeDestroy()
	{
		StopAllAudio();
		SuccessLoopNiagara = null;
		SuccessBurstNiagara = null;
		FailLoopNiagara = null;
		FailBurstNiagara = null;
	}

	private void StopAllAudio()
	{
		AudioController.Instance.StopEvent(CountDownPlayResult, true, (int?)null);
		AudioController.Instance.StopEvent(CountDownEndPlayResult, true, (int?)null);
		AudioController.Instance.StopEvent(BgNoisePlayResult, true, (int?)null);
		AudioController.Instance.StopEvent(BgStopNoisePlayResult, true, (int?)null);
		AudioController.Instance.StopEvent(CatchDownPlayResult, true, (int?)null);
		AudioController.Instance.StopEvent(CatchSuccessPlayResult, true, (int?)null);
		AudioController.Instance.StopEvent(CatchFailedPlayResult, true, (int?)null);
	}

	private void DisableAllNiagara()
	{
		UUINiagara? uiNiagara = GetUiNiagara(13);
		if (uiNiagara != null)
		{
			uiNiagara.SetNiagaraUIActive(false, false);
		}
		UUINiagara? uiNiagara2 = GetUiNiagara(12);
		if (uiNiagara2 != null)
		{
			uiNiagara2.SetNiagaraUIActive(false, false);
		}
		UUINiagara? uiNiagara3 = GetUiNiagara(11);
		if (uiNiagara3 != null)
		{
			uiNiagara3.SetNiagaraUIActive(false, false);
		}
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnSignalCatchStart, (Action)OnSignalCatchStart);
		EventSystem.Instance.Add(EEventName.OnSignalCatchSuccess, (Action)OnSignalCatchSuccess);
		EventSystem.Instance.Add(EEventName.OnSignalCatchFailed, (Action)OnSignalCatchFailed);
		EventSystem.Instance.Add(EEventName.OnSignalCatchContinue, (Action)OnSignalCatchContinue);
		EventSystem.Instance.Add(EEventName.OnSignalCatchStartAgain, (Action)OnSignalCatchStartAgain);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnSignalCatchStart, (Action)OnSignalCatchStart);
		EventSystem.Instance.Remove(EEventName.OnSignalCatchSuccess, (Action)OnSignalCatchSuccess);
		EventSystem.Instance.Remove(EEventName.OnSignalCatchFailed, (Action)OnSignalCatchFailed);
		EventSystem.Instance.Remove(EEventName.OnSignalCatchContinue, (Action)OnSignalCatchContinue);
		EventSystem.Instance.Remove(EEventName.OnSignalCatchStartAgain, (Action)OnSignalCatchStartAgain);
	}

	private void OnSignalCatchStart()
	{
		UUINiagara? uiNiagara = GetUiNiagara(12);
		uiNiagara.SetNiagaraSystem(SuccessLoopNiagara);
		uiNiagara.SetNiagaraUIActive(true, false);
		uiNiagara.ActivateSystem(true);
	}

	private void OnSignalCatchSuccess()
	{
		DecisionSpriteToNormal();
		UUINiagara? uiNiagara = GetUiNiagara(12);
		uiNiagara.SetNiagaraSystem(SuccessLoopNiagara);
		uiNiagara.SetNiagaraUIActive(false, false);
		uiNiagara.DeactivateSystem();
		UUINiagara? uiNiagara2 = GetUiNiagara(11);
		uiNiagara2.SetNiagaraSystem(SuccessBurstNiagara);
		uiNiagara2.SetNiagaraUIActive(true, false);
		uiNiagara2.ActivateSystem(true);
		PlayAudio("SignalDecodeGame_release_correct", CatchSuccessPlayResult);
	}

	private void OnSignalCatchFailed()
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Expected Obj, but got Unknown
		DecisionSpriteToRed();
		LockChange = true;
		UUINiagara? uiNiagara = GetUiNiagara(12);
		uiNiagara.SetNiagaraSystem(FailLoopNiagara);
		uiNiagara.SetNiagaraUIActive(false, false);
		uiNiagara.DeactivateSystem();
		UUINiagara? uiNiagara2 = GetUiNiagara(11);
		uiNiagara2.SetNiagaraSystem(FailBurstNiagara);
		uiNiagara2.SetNiagaraUIActive(true, false);
		uiNiagara2.ActivateSystem(true);
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			LockChange = false;
			DecisionSpriteToNormal();
		}), 1000f, (Stat)null, (string)null, true, 1f);
		string name = "SignalDecodeGame_release_error";
		if (SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.DrawSword)
		{
			name = "SignalDecodeGame_music_play_presserror";
		}
		PlayAudio(name, CatchFailedPlayResult);
	}

	private void OnSignalCatchContinue()
	{
		PausePanel.Hide();
		UpdateByStep(EGameplayStep.Gameplay);
	}

	private void OnSignalCatchStartAgain()
	{
		PausePanel.Hide();
		MovePanel.StartAgain();
		UpdateByStep(EGameplayStep.Gameplay, reStart: true);
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Counter")
		{
			UpdateByStep(EGameplayStep.Gameplay, reStart: true);
		}
	}

	private void SequenceEvent(string sequenceName, string eventName)
	{
		if (!(sequenceName != "Counter"))
		{
			UUIText text = GetText(2);
			if (eventName == "开始")
			{
				string textById = TextConfig.Instance.GetTextById("Start");
				text.SetText(textById, true);
				PlayAudio("SignalDecodeGame_count_down_End", CountDownEndPlayResult);
			}
			else
			{
				text.SetText(eventName, true);
				PlayAudio("SignalDecodeGame_count_down", CountDownPlayResult);
			}
		}
	}

	protected override void OnTick(float delta)
	{
		if (CurrentStep == EGameplayStep.Gameplay)
		{
			UpdateGameplay(delta);
		}
	}

	private void UpdateGameplay(float delta)
	{
		MovePanel.UpdateMove(delta);
		UpdateProgress();
	}

	private void UpdateProgress()
	{
		float completeness = MovePanel.GetCompleteness();
		completeness = (float)Math.Floor(completeness * 100f);
		GetText(8).SetText($"{(int)completeness}%", true);
		float progress = MovePanel.GetProgress();
		GetSprite(10).SetFillAmount(progress);
		if (progress >= 1f)
		{
			GameOver((int)completeness);
		}
	}

	private void GameOver(int completeness)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected Obj, but got Unknown
		if (!BlockFlag)
		{
			BlockFlag = true;
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				EGameplayStep step = ((completeness >= SignalDecodeModel.Instance.TargetCompletion) ? EGameplayStep.SuccessFinish : EGameplayStep.FailedFinish);
				UpdateByStep(step);
				BlockFlag = false;
			}), 1000f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void UpdateByStep(EGameplayStep step, bool reStart = false)
	{
		if (CurrentStep == step)
		{
			return;
		}
		switch (step)
		{
		case EGameplayStep.CountDown:
		{
			GetItem(1).SetUIActive(false);
			GetItem(0).SetUIActive(true);
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText("3", true);
			}
			LevelSequencePlayer?.PlayLevelSequenceByName("Counter");
			break;
		}
		case EGameplayStep.Gameplay:
		{
			DisableAllNiagara();
			GetItem(0).SetUIActive(false);
			GetItem(1).SetUIActive(true);
			if (reStart)
			{
				InitMoveNode();
			}
			string name = "SignalDecodeGame_play_base_noise";
			if (SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.DrawSword)
			{
				name = (reStart ? "SignalDecodeGame_music_play_BGM" : "SignalDecodeGame_music_resume_BGM");
				Log.Instance.Error((ELogModule)34, (ELogAuthor)19, "BGM事件", new ReadOnlySpan<(string, object)>(("eventName", (object)name)));
			}
			PlayAudio(name, BgNoisePlayResult);
			break;
		}
		case EGameplayStep.Pause:
		{
			StopAllAudio();
			GetItem(1).SetUIActive(false);
			PausePanel.Show();
			string name = "SignalDecodeGame_stop_base_noise";
			if (SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.DrawSword)
			{
				name = "SignalDecodeGame_music_pause_BGM";
			}
			PlayAudio(name, BgStopNoisePlayResult);
			break;
		}
		case EGameplayStep.SuccessFinish:
		{
			StopAllAudio();
			GetItem(1).SetUIActive(false);
			SuccessFinishPanel.Open();
			string name = "SignalDecodeGame_stop_base_noise";
			if (SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.DrawSword)
			{
				name = "SignalDecodeGame_music_stop_BGM";
			}
			PlayAudio(name, BgStopNoisePlayResult);
			break;
		}
		case EGameplayStep.FailedFinish:
		{
			StopAllAudio();
			GetItem(1).SetUIActive(false);
			FailedFinishPanel.Open();
			string name = "SignalDecodeGame_stop_base_noise";
			if (SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.DrawSword)
			{
				name = "SignalDecodeGame_music_stop_BGM";
			}
			PlayAudio(name, BgStopNoisePlayResult);
			break;
		}
		}
		CurrentStep = step;
	}

	private void InitMoveNode()
	{
		MovePanel.InitMoveNode();
	}

	private void PlayAudio(string name, PlayResult result)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Nullable audioPath = AudioConfig.Instance.GetAudioPath(name);
		if (audioPath.HasValue)
		{
			Audio value = audioPath.Value;
			if (!string.IsNullOrEmpty(value.Path))
			{
				AudioController instance = AudioController.Instance;
				value = audioPath.Value;
				instance.PostEventByUi(value.Path, result, (int?)null, (FOnAkPostEventCallback)null);
				return;
			}
		}
		Log.Instance.Error((ELogModule)34, (ELogAuthor)19, "获取Audio配表信息错误！请检查Audio的配置是否存在！", new ReadOnlySpan<(string, object)>(("name", (object)name)));
	}

	private void OnCatchBtnDown()
	{
		MovePanel.OnCatchBtnDown();
		UUINiagara? uiNiagara = GetUiNiagara(13);
		if (uiNiagara != null)
		{
			uiNiagara.SetNiagaraUIActive(true, false);
		}
		if (uiNiagara != null)
		{
			uiNiagara.ActivateSystem(true);
		}
		DecisionSpriteOnPress();
		AudioController.Instance.PostEventByUi("SignalDecodeGame_play_press_loop", CatchDownPlayResult, (int?)null, (FOnAkPostEventCallback)null);
	}

	private void OnCatchBtnUp()
	{
		MovePanel.OnCatchBtnUp();
		DecisionSpriteToNormal();
		AudioController.Instance.PostEventByUi("SignalDecodeGame_stop_press_loop", CatchUpPlayResult, (int?)null, (FOnAkPostEventCallback)null);
	}

	private void OnPauseBtnClick()
	{
		UpdateByStep(EGameplayStep.Pause);
	}

	private void OnHelpBtnClick()
	{
	}

	private void DecisionSpriteOnPress()
	{
		string key = ((SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.Send) ? "SP_SignalPointerGreen" : "SP_SignalPointerYellow");
		DecisionSpriteChange(key);
	}

	private void DecisionSpriteToNormal()
	{
		DecisionSpriteChange("SP_SignalPointerNor");
	}

	private void DecisionSpriteToRed()
	{
		DecisionSpriteChange("SP_SignalPointerRed");
	}

	private void DecisionSpriteChange(string key)
	{
		if (!LockChange)
		{
			UUISprite sprite = GetSprite(7);
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(key);
			SetSpriteByPath(resourcePath, sprite, setSize: false);
		}
	}
}
