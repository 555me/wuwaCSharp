using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class VideoPromptView : UiViewBase
{
	private enum EChildComp
	{
		Texture
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public VideoPromptView _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			VideoPromptView videoPromptView = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a1;
				}
				VideoPromptParam videoPromptParam = videoPromptView.OpenParam as VideoPromptParam;
				if (!string.IsNullOrEmpty(videoPromptParam?.TextureId))
				{
					string logoPathByLanguage = UiResourceConfig.Instance.GetLogoPathByLanguage(videoPromptParam.TextureId);
					UniTask val2 = videoPromptView.SetTextureAsync(logoPathByLanguage, videoPromptView.GetTexture(0));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_00a1;
				}
				goto end_IL_000e;
				IL_00a1:
				val.GetResult();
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

	private bool HasAttachVideoView;

	public VideoPromptView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__4))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		OnVideoViewShow();
		EventSystem.Instance.Add(EEventName.VideoViewShow, (Action)OnVideoViewShow);
		EventSystem.Instance.Add<bool>(EEventName.VideoViewHide, OnVideoViewHide);
	}

	protected override void OnAfterShow()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		if (OpenParam is VideoPromptParam { AutoCloseTime: not null } videoPromptParam)
		{
			TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				CloseMe();
			}), videoPromptParam.AutoCloseTime.Value * 1000f, (Stat)null, (string)null, true, 1f);
		}
	}

	protected override void OnAfterHide()
	{
		OnVideoViewHide(_: false);
		EventSystem.Instance.Remove(EEventName.VideoViewShow, (Action)OnVideoViewShow);
		EventSystem.Instance.Remove<bool>(EEventName.VideoViewHide, OnVideoViewHide);
	}

	private void OnVideoViewShow()
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.VideoView);
		if (!HasAttachVideoView && viewByName != null)
		{
			UUIItem rootItem = viewByName.GetRootItem();
			UUIItem? originalItem = GetOriginalItem();
			if (originalItem != null)
			{
				originalItem.SetUIParent(rootItem, false);
			}
			HasAttachVideoView = true;
		}
	}

	private void OnVideoViewHide(bool _)
	{
		if (HasAttachVideoView)
		{
			UUIItem? originalItem = GetOriginalItem();
			if (originalItem != null)
			{
				originalItem.SetUIParent(UiLayer.Instance.GetLayerRootUiItem(ELayerType.Float), false);
			}
			HasAttachVideoView = false;
		}
	}
}
