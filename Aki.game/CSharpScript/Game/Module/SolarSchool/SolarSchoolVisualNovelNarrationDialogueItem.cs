using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Plot.PlotView.PlotComponent;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelNarrationDialogueItem : UiPanelBase
{
	private static class EComponents
	{
		public const int DialogueScrollView = 0;

		public const int DialogueText = 1;

		public const int NextSprite = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowDialogueAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelNarrationDialogueItem _003C_003E4__this;

		public string content;

		public EVisualNovelPlaybackMode playbackMode;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelNarrationDialogueItem solarSchoolVisualNovelNarrationDialogueItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					solarSchoolVisualNovelNarrationDialogueItem.SetUiActive(visibility: true);
					UniTask val = solarSchoolVisualNovelNarrationDialogueItem.TextPlayer.PlayAsync(content, playbackMode);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowDialogueAsync_003Ed__11>(ref val2, ref this);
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

	private readonly PlotTextScrollComponent TextScroll = new PlotTextScrollComponent();

	private VisualNovelTextPlayer? TextPlayer;

	public bool IsTyping => TextPlayer?.IsTyping ?? false;

	public event Action? ContinueRequested;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIText text = GetText(1);
		TextScroll.Init(new PlotTextScrollComponentContext
		{
			TextComponent = text,
			TextScrollView = GetScrollView(0)
		});
		TextScroll.EnableManualScroll(OnTextClicked);
		TextPlayer = new VisualNovelTextPlayer(text, TextScroll);
		HideDialogue();
	}

	protected override void OnBeforeDestroy()
	{
		ContinueRequested = null;
		TextPlayer?.Destroy();
		TextPlayer = null;
		TextScroll.Clear();
	}

	[AsyncStateMachine(typeof(_003CShowDialogueAsync_003Ed__11))]
	public UniTask ShowDialogueAsync(string content, EVisualNovelPlaybackMode playbackMode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShowDialogueAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.content = content;
		obj.playbackMode = playbackMode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowDialogueAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CompleteTyping()
	{
		TextPlayer?.CompleteTyping();
	}

	public void SetPlaybackRate(float playbackRate)
	{
		TextPlayer?.SetPlaybackRate(playbackRate);
	}

	public void SetPaused(bool paused)
	{
		TextPlayer?.SetPaused(paused);
	}

	public void HideDialogue()
	{
		SetUiActive(visibility: false);
	}

	private void OnTextClicked()
	{
		ContinueRequested?.Invoke();
	}
}
