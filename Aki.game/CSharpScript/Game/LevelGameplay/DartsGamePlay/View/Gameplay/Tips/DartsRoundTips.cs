using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View.Gameplay.Tips;

public class DartsRoundTips : UiPanelBase
{
	private enum EComponent
	{
		DartDecoration,
		PointDecoration,
		Frame,
		Round,
		Tip
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayInternal_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsRoundTips _003C_003E4__this;

		public int generation;

		public DartsPresentationTask task;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0157: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsRoundTips dartsRoundTips = _003C_003E4__this;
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
						goto IL_0123;
					}
					if (dartsRoundTips.SequencePlayer == null)
					{
						goto IL_012a;
					}
					val2 = dartsRoundTips.SequencePlayer.PlaySequenceAsync("Start", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayInternal_003Ed__17>(ref val, ref this);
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
				if (generation == dartsRoundTips.PlaybackGeneration)
				{
					val2 = dartsRoundTips.SequencePlayer.PlaySequenceAsync("Close", new CustomPromise<bool>());
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPlayInternal_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0123;
				}
				goto end_IL_000e;
				IL_0123:
				val.GetResult();
				goto IL_012a;
				IL_012a:
				if (generation == dartsRoundTips.PlaybackGeneration)
				{
					dartsRoundTips.SetUiActive(visibility: false);
					dartsRoundTips.ActiveTask = null;
					task.TryComplete(EDartsPresentationCompletionReason.Completed);
				}
				end_IL_000e:;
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
	private struct _003CWatchPlaybackCompletion_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPresentationTask task;

		public int generation;

		public DartsRoundTips _003C_003E4__this;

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
			DartsRoundTips dartsRoundTips = _003C_003E4__this;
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
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UniTaskVoid>>, _003CWatchPlaybackCompletion_003Ed__18>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult().Reason != EDartsPresentationCompletionReason.Completed && generation == dartsRoundTips.PlaybackGeneration)
				{
					dartsRoundTips.HideFeedback();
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

	private const string PLAYER_FRAME_PATH = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/Dart/T_DartTipsBlue.T_DartTipsBlue";

	private const string OPPONENT_FRAME_PATH = "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/Dart/T_DartTipsRed.T_DartTipsRed";

	private const string PLAYER_ROUND_COLOR = "#324974";

	private const string OPPONENT_ROUND_COLOR = "#752332";

	private const string ROUND_TEXT_KEY = "Dart_TrunNum";

	private const string START_SEQUENCE = "Start";

	private const string CLOSE_SEQUENCE = "Close";

	private LevelSequencePlayer? SequencePlayer;

	private DartsPresentationTask? ActiveTask;

	private int PlaybackGeneration;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		HideFeedback();
	}

	protected override void OnAfterShow()
	{
		SetUiActive(visibility: false);
	}

	protected override void OnBeforeDestroy()
	{
		HideFeedback();
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public DartsPresentationTask Play(int round, EDartsSide side, float timeoutSeconds)
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		HideFeedback();
		DartsPresentationTask dartsPresentationTask = (ActiveTask = new DartsPresentationTask(timeoutSeconds));
		int playbackGeneration = PlaybackGeneration;
		SetUiActive(visibility: true);
		string value = ConfigMultiTextLang.GetLocalTextNew("Dart_TrunNum", (string)null) ?? string.Empty;
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText($"{value}  {round}", true);
		}
		UUIText? text2 = GetText(4);
		if (text2 != null)
		{
			text2.ShowTextNew((side == EDartsSide.Player) ? "Dart_PlayerTurn" : "Dart_EnemyTurn");
		}
		ApplyTheme(side);
		UniTaskExtensions.Forget(PlayInternal(dartsPresentationTask, playbackGeneration));
		UniTaskExtensions.Forget(WatchPlaybackCompletion(dartsPresentationTask, playbackGeneration));
		return dartsPresentationTask;
	}

	public void HideFeedback()
	{
		PlaybackGeneration++;
		ActiveTask?.Cancel();
		ActiveTask = null;
		SequencePlayer?.StopPlayingSequence();
		SetUiActive(visibility: false);
	}

	[AsyncStateMachine(typeof(_003CPlayInternal_003Ed__17))]
	private UniTask PlayInternal(DartsPresentationTask task, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayInternal_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.task = task;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayInternal_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWatchPlaybackCompletion_003Ed__18))]
	private UniTask WatchPlaybackCompletion(DartsPresentationTask task, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWatchPlaybackCompletion_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.task = task;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWatchPlaybackCompletion_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ApplyTheme(EDartsSide side)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		bool flag = side == EDartsSide.Player;
		bool flag2 = !flag;
		SetTextureByPath(flag ? "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/Dart/T_DartTipsBlue.T_DartTipsBlue" : "/Game/Aki/UI/UIResources/UiActivity/Image/Activity40/Dart/T_DartTipsRed.T_DartTipsRed", GetTexture(2));
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetFontOutlineColor(FColor.FromHex(flag ? "#324974" : "#752332"));
		}
		UUITexture texture = GetTexture(0);
		if (texture != null)
		{
			bool flag3 = flag2;
			Nullable val = ((UUIItem)texture).changeColor;
			((UUIItem)texture).SetChangeColor(flag3, ref val);
		}
		UUISprite sprite = GetSprite(1);
		if (sprite != null)
		{
			bool flag4 = flag2;
			Nullable val = ((UUIItem)sprite).changeColor;
			((UUIItem)sprite).SetChangeColor(flag4, ref val);
		}
		UUIText text2 = GetText(4);
		if (text2 != null)
		{
			bool flag5 = flag2;
			Nullable val = ((UUIItem)text2).changeColor;
			((UUIItem)text2).SetChangeColor(flag5, ref val);
		}
	}
}
