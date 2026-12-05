using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.VisualNovel;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolVisualNovelCenterTextView : UiViewBase
{
	private static class EComponents
	{
		public const int Text = 0;

		public const int BackgroundTexture = 1;

		public const int ContentTexture = 2;

		public const int ContinueButton = 3;

		public const int StateItem = 5;

		public const int SkipButton = 6;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowTextAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolVisualNovelCenterTextView _003C_003E4__this;

		public string content;

		public EVisualNovelPlaybackMode playbackMode;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolVisualNovelCenterTextView solarSchoolVisualNovelCenterTextView = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					((UUIItem)solarSchoolVisualNovelCenterTextView.GetText(0)).SetUIActive(true);
					UniTask val = solarSchoolVisualNovelCenterTextView.TextPlayer.PlayAsync(content, playbackMode);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CShowTextAsync_003Ed__15>(ref val2, ref this);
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

	private VisualNovelTextPlayer? TextPlayer;

	private bool IsInputLocked;

	public bool IsTyping => TextPlayer?.IsTyping ?? false;

	public event Action? ContinueRequested;

	public event Action? UltraFastForwardRequested;

	public SolarSchoolVisualNovelCenterTextView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnContinueButtonClicked));
		num++;
		span2[num] = (6, new Action(OnSkipButtonClicked));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIText text = GetText(0);
		TextPlayer = new VisualNovelTextPlayer(text);
		GetItem(5).SetUIActive(false);
		((UUIItem)GetTexture(2)).SetUIActive(false);
		((ULGUIBehaviour)GetButton(3)).GetRootComponent().SetUIActive(true);
		SetUltraFastForwardButtonVisible(visible: false);
		object openParam = OpenParam;
		SetInputLocked(openParam is bool && (bool)openParam);
	}

	protected override void OnBeforeDestroy()
	{
		TextPlayer?.Destroy();
		TextPlayer = null;
		ContinueRequested = null;
		UltraFastForwardRequested = null;
	}

	[AsyncStateMachine(typeof(_003CShowTextAsync_003Ed__15))]
	public UniTask ShowTextAsync(string content, EVisualNovelPlaybackMode playbackMode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShowTextAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.content = content;
		obj.playbackMode = playbackMode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowTextAsync_003Ed__15>(ref obj);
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

	public void SetUltraFastForwardButtonVisible(bool visible)
	{
		SetButtonUiActive(6, visible);
	}

	public void SetInputLocked(bool locked)
	{
		IsInputLocked = locked;
		if (!IsDestroyOrDestroying)
		{
			((UUISelectableComponent)GetButton(3)).SetSelfInteractive(!locked);
			((UUISelectableComponent)GetButton(6)).SetSelfInteractive(!locked);
		}
	}

	private void OnContinueButtonClicked()
	{
		if (!IsInputLocked)
		{
			ContinueRequested?.Invoke();
		}
	}

	private void OnSkipButtonClicked()
	{
		if (!IsInputLocked)
		{
			UltraFastForwardRequested?.Invoke();
		}
	}
}
