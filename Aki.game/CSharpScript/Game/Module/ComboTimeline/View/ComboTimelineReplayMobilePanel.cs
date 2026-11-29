using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.ComboTimeline.View;

public class ComboTimelineReplayMobilePanel : ComboTimelineReplayControlPanel
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ComboTimelineReplayMobilePanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01db: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0185: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ComboTimelineReplayMobilePanel comboTimelineReplayMobilePanel = _003C_003E4__this;
			try
			{
				Awaiter val4;
				if (num != 0)
				{
					AActor owner = ((UActorComponent)comboTimelineReplayMobilePanel.GetItem(2)).GetOwner();
					UUIItem item = comboTimelineReplayMobilePanel.GetItem(1);
					int num2 = ComboTimelineDefine.playbackActionNames.Length;
					List<AActor> list = new List<AActor>(num2) { owner };
					for (int i = 1; i < num2; i++)
					{
						AActor val = LguiUtil.Instance.DuplicateActor(owner, (USceneComponent?)(object)item);
						list.Add(val);
						if (val == null)
						{
							Log.Instance.Error((ELogModule)354, (ELogAuthor)96, "[ComboTimeline][UI] 生成移动端回放按钮失败", new ReadOnlySpan<(string, object)>(("Index", (object)i)));
						}
					}
					List<UniTask> list2 = new List<UniTask>(num2);
					for (int j = 0; j < num2; j++)
					{
						AActor val2 = list[j];
						if (val2 != null)
						{
							string actionName = ComboTimelineReplayControlPanel.GetActionName(j);
							string text = ComboTimelineReplayControlPanel.GetActionTextId(actionName);
							if (actionName == "开启和停止倍速")
							{
								text = "TeachAutoShow_Button_FastForwardOn";
							}
							else if (actionName == "演示播放和暂停")
							{
								text = "TeachAutoShow_Button_2";
							}
							ComboTimelineReplayMobileButton comboTimelineReplayMobileButton = new ComboTimelineReplayMobileButton(actionName, text, () =>
							{
								ComboTimelinePlaybackInput.ExecuteAction(actionName);
							});
							if (actionName == "开启和停止倍速")
							{
								comboTimelineReplayMobilePanel.FastForwardButton = comboTimelineReplayMobileButton;
							}
							else if (actionName == "演示播放和暂停")
							{
								comboTimelineReplayMobilePanel.PlayPauseButton = comboTimelineReplayMobileButton;
							}
							comboTimelineReplayMobilePanel.Buttons.Add(comboTimelineReplayMobileButton);
							list2.Add(comboTimelineReplayMobileButton.CreateThenShowByActorAsync(val2));
						}
					}
					UniTask val3 = UniTask.WhenAll((IEnumerable<UniTask>)list2);
					val4 = val3.GetAwaiter();
					if (!val4.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val4;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__3>(ref val4, ref this);
						return;
					}
				}
				else
				{
					val4 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val4.GetResult();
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

	private readonly List<ComboTimelineReplayMobileButton> Buttons = new List<ComboTimelineReplayMobileButton>();

	private ComboTimelineReplayMobileButton? FastForwardButton;

	private ComboTimelineReplayMobileButton? PlayPauseButton;

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__3))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public override void SetFastForward(bool isFastForward)
	{
		base.SetFastForward(isFastForward);
		FastForwardButton?.SetTextId(isFastForward ? "TeachAutoShow_Button_FastForwardOff" : "TeachAutoShow_Button_FastForwardOn");
		FastForwardButton?.SetSelected(isFastForward);
	}

	public void SetPaused(bool paused)
	{
		PlayPauseButton?.SetTextId(paused ? "TeachAutoShow_Button_1" : "TeachAutoShow_Button_2");
		PlayPauseButton?.SetSelected(paused);
	}

	protected override void OnBeforeDestroy()
	{
		base.OnBeforeDestroy();
		foreach (ComboTimelineReplayMobileButton button in Buttons)
		{
			button.Destroy();
		}
		Buttons.Clear();
		FastForwardButton = null;
		PlayPauseButton = null;
	}
}
