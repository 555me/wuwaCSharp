using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Module.Plot.Sequence.Assistant;
using CSharpScript.Game.Module.Plot.TipsTalk;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.PlotView;

public class PlotViewManager
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass25_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdatePlotSubtitle_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass25_0 _003C_003E4__this;

			private void MoveNext()
			{
				_003C_003Ec__DisplayClass25_0 obj = _003C_003E4__this;
				object result;
				try
				{
					EventSystem.Instance.Emit<ITalkItem>(EEventName.UpdatePlotSubtitle, obj.talkItem);
					result = null;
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

		public ITalkItem talkItem;

		[AsyncStateMachine(typeof(_003C_003CUpdatePlotSubtitle_003Eb__0_003Ed))]
		internal UniTask<object?> _003CUpdatePlotSubtitle_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdatePlotSubtitle_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdatePlotSubtitle_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass27_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CEmitPlotStartShowTalk_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass27_0 _003C_003E4__this;

			private void MoveNext()
			{
				_003C_003Ec__DisplayClass27_0 obj = _003C_003E4__this;
				object result;
				try
				{
					EventSystem.Instance.Emit<ShowTalk>(EEventName.PlotStartShowTalk, obj.showTalk);
					result = null;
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

		public ShowTalk showTalk;

		[AsyncStateMachine(typeof(_003C_003CEmitPlotStartShowTalk_003Eb__0_003Ed))]
		internal UniTask<object?> _003CEmitPlotStartShowTalk_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CEmitPlotStartShowTalk_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CEmitPlotStartShowTalk_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass28_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdatePortraitVisible_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass28_0 _003C_003E4__this;

			private void MoveNext()
			{
				_003C_003Ec__DisplayClass28_0 obj = _003C_003E4__this;
				object result;
				try
				{
					EventSystem.Instance.Emit<SetHeadIconVisible, Action>(EEventName.UpdatePortraitVisible, obj.config, obj.callback);
					result = null;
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

		public SetHeadIconVisible config;

		public Action callback;

		[AsyncStateMachine(typeof(_003C_003CUpdatePortraitVisible_003Eb__0_003Ed))]
		internal UniTask<object?> _003CUpdatePortraitVisible_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdatePortraitVisible_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdatePortraitVisible_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass31_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CHidePlotUi_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass31_0 _003C_003E4__this;

			private void MoveNext()
			{
				_003C_003Ec__DisplayClass31_0 obj = _003C_003E4__this;
				object result;
				try
				{
					EventSystem.Instance.Emit(EEventName.HidePlotUi, obj.isHidden);
					result = null;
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

		public bool isHidden;

		[AsyncStateMachine(typeof(_003C_003CHidePlotUi_003Eb__0_003Ed))]
		internal UniTask<object?> _003CHidePlotUi_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CHidePlotUi_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CHidePlotUi_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass32_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPlotViewBgFadePhoto_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass32_0 _003C_003E4__this;

			private void MoveNext()
			{
				_003C_003Ec__DisplayClass32_0 obj = _003C_003E4__this;
				object result;
				try
				{
					EventSystem.Instance.Emit(EEventName.PlotViewBgFadePhoto, obj.isFadeIn, obj.isFull, obj.path, obj.callback);
					result = null;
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

		public bool isFadeIn;

		public bool isFull;

		public string path;

		public Action callback;

		[AsyncStateMachine(typeof(_003C_003CPlotViewBgFadePhoto_003Eb__0_003Ed))]
		internal UniTask<object?> _003CPlotViewBgFadePhoto_003Eb__0(PlotView _)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPlotViewBgFadePhoto_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPlotViewBgFadePhoto_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass33_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPlotViewBgFadeBlackScreen_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass33_0 _003C_003E4__this;

			private void MoveNext()
			{
				_003C_003Ec__DisplayClass33_0 obj = _003C_003E4__this;
				object result;
				try
				{
					EventSystem.Instance.Emit(EEventName.PlotViewBgFadeBlackScreen, obj.isFadeIn, obj.callback);
					result = null;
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

		public bool isFadeIn;

		public Action callback;

		[AsyncStateMachine(typeof(_003C_003CPlotViewBgFadeBlackScreen_003Eb__0_003Ed))]
		internal UniTask<object?> _003CPlotViewBgFadeBlackScreen_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPlotViewBgFadeBlackScreen_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPlotViewBgFadeBlackScreen_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass34_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPlotDoingTextShow_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass34_0 _003C_003E4__this;

			private void MoveNext()
			{
				_003C_003Ec__DisplayClass34_0 obj = _003C_003E4__this;
				object result;
				try
				{
					EventSystem.Instance.Emit(EEventName.PlotDoingTextShow, obj.isShow);
					result = null;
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

		public bool isShow;

		[AsyncStateMachine(typeof(_003C_003CPlotDoingTextShow_003Eb__0_003Ed))]
		internal UniTask<object?> _003CPlotDoingTextShow_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPlotDoingTextShow_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPlotDoingTextShow_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass35_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CEnableInteractPlot_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass35_0 _003C_003E4__this;

			private void MoveNext()
			{
				_003C_003Ec__DisplayClass35_0 obj = _003C_003E4__this;
				object result;
				try
				{
					EventSystem.Instance.Emit(EEventName.EnableInteractPlot, obj.enable, obj.includeSubtitleButton, obj.reason);
					result = null;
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

		public bool enable;

		public bool? includeSubtitleButton;

		public string reason;

		[AsyncStateMachine(typeof(_003C_003CEnableInteractPlot_003Eb__0_003Ed))]
		internal UniTask<object?> _003CEnableInteractPlot_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CEnableInteractPlot_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CEnableInteractPlot_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass36_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CEnableSkipPlotByReason_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass36_0 _003C_003E4__this;

			private void MoveNext()
			{
				_003C_003Ec__DisplayClass36_0 obj = _003C_003E4__this;
				object result;
				try
				{
					EventSystem.Instance.Emit(EEventName.EnableSkipPlotByReason, obj.enable, obj.reason);
					result = null;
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

		public bool enable;

		public string reason;

		[AsyncStateMachine(typeof(_003C_003CEnableSkipPlotByReason_003Eb__0_003Ed))]
		internal UniTask<object?> _003CEnableSkipPlotByReason_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CEnableSkipPlotByReason_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CEnableSkipPlotByReason_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass37_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CUpdateSeqSubtitle_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass37_0 _003C_003E4__this;

			private void MoveNext()
			{
				_003C_003Ec__DisplayClass37_0 obj = _003C_003E4__this;
				object result;
				try
				{
					SequenceController.Instance.Event.Emit<PlotSubtitleConfig>(ESequenceEventName.UpdateSeqSubtitle, obj.subtitle);
					result = null;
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

		public PlotSubtitleConfig subtitle;

		[AsyncStateMachine(typeof(_003C_003CUpdateSeqSubtitle_003Eb__0_003Ed))]
		internal UniTask<object?> _003CUpdateSeqSubtitle_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CUpdateSeqSubtitle_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CUpdateSeqSubtitle_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass38_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CHandleSeqSubtitleEnd_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass38_0 _003C_003E4__this;

			private void MoveNext()
			{
				_003C_003Ec__DisplayClass38_0 obj = _003C_003E4__this;
				object result;
				try
				{
					SequenceController.Instance.Event.Emit<int, bool>(ESequenceEventName.HandleSeqSubtitleEnd, obj.id, obj.isSkip);
					result = null;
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

		public int id;

		public bool isSkip;

		[AsyncStateMachine(typeof(_003C_003CHandleSeqSubtitleEnd_003Eb__0_003Ed))]
		internal UniTask<object?> _003CHandleSeqSubtitleEnd_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CHandleSeqSubtitleEnd_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CHandleSeqSubtitleEnd_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass39_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CHandlePlotOptionSelected_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass39_0 _003C_003E4__this;

			private void MoveNext()
			{
				_003C_003Ec__DisplayClass39_0 obj = _003C_003E4__this;
				object result;
				try
				{
					SequenceController.Instance.Event.Emit<int>(ESequenceEventName.HandlePlotOptionSelected, obj.option);
					result = null;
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

		public int option;

		[AsyncStateMachine(typeof(_003C_003CHandlePlotOptionSelected_003Eb__0_003Ed))]
		internal UniTask<object?> _003CHandlePlotOptionSelected_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CHandlePlotOptionSelected_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CHandlePlotOptionSelected_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass42_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRunWithPlotView_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass42_0 _003C_003E4__this;

			private Awaiter<object?> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00af: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0070: Unknown result type (might be due to invalid IL or missing references)
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_008c: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass42_0 obj = _003C_003E4__this;
				object result;
				try
				{
					Awaiter<object> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00be;
					}
					if (obj._003C_003E4__this.GetCurrentView() is PlotView arg)
					{
						val = obj.operation(arg).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003C_003CRunWithPlotView_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_00be;
					}
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[PlotView] 当前界面不支持PlotView操作", new ReadOnlySpan<(string, object)>(("operation", (object)obj.name)));
					result = false;
					goto end_IL_000e;
					IL_00be:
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

		public PlotViewManager _003C_003E4__this;

		public string name;

		public Func<PlotView, UniTask<object?>> operation;

		[AsyncStateMachine(typeof(_003C_003CRunWithPlotView_003Eb__0_003Ed))]
		internal UniTask<object?> _003CRunWithPlotView_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRunWithPlotView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRunWithPlotView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass43_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRunWithPlotSubtitleViewChecked_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass43_0 _003C_003E4__this;

			private Awaiter<object?> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_009e: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
				//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
				//IL_0063: Unknown result type (might be due to invalid IL or missing references)
				//IL_0068: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0071: Unknown result type (might be due to invalid IL or missing references)
				//IL_0086: Unknown result type (might be due to invalid IL or missing references)
				//IL_0088: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass43_0 obj = _003C_003E4__this;
				object result;
				try
				{
					Awaiter<object> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00ba;
					}
					if (obj._003C_003E4__this.GetCurrentView() is PlotSubtitleView)
					{
						val = obj.operation().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003C_003CRunWithPlotSubtitleViewChecked_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_00ba;
					}
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[PlotView] 当前界面不支持PlotSubtitleView操作", new ReadOnlySpan<(string, object)>(("operation", (object)obj.name)));
					result = false;
					goto end_IL_000e;
					IL_00ba:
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

		public PlotViewManager _003C_003E4__this;

		public string name;

		public PlotUiAsyncOperation operation;

		[AsyncStateMachine(typeof(_003C_003CRunWithPlotSubtitleViewChecked_003Eb__0_003Ed))]
		internal UniTask<object?> _003CRunWithPlotSubtitleViewChecked_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRunWithPlotSubtitleViewChecked_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRunWithPlotSubtitleViewChecked_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass44_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass44_0 _003C_003E4__this;

			private Awaiter<object?> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
				//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
				//IL_00af: Unknown result type (might be due to invalid IL or missing references)
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0070: Unknown result type (might be due to invalid IL or missing references)
				//IL_0075: Unknown result type (might be due to invalid IL or missing references)
				//IL_008a: Unknown result type (might be due to invalid IL or missing references)
				//IL_008c: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass44_0 obj = _003C_003E4__this;
				object result;
				try
				{
					Awaiter<object> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00be;
					}
					if (obj._003C_003E4__this.GetCurrentView() is PlotSubtitleView arg)
					{
						val = obj.operation(arg).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed>(ref val, ref this);
							return;
						}
						goto IL_00be;
					}
					Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[PlotView] 当前界面不支持PlotSubtitleView操作", new ReadOnlySpan<(string, object)>(("operation", (object)obj.name)));
					result = false;
					goto end_IL_000e;
					IL_00be:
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

		public PlotViewManager _003C_003E4__this;

		public string name;

		public Func<PlotSubtitleView, UniTask<object?>> operation;

		[AsyncStateMachine(typeof(_003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed))]
		internal UniTask<object?> _003CRunWithPlotSubtitleView_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass45_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass45_0 _003C_003E4__this;

			public PlotSubtitleView view;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass45_0 obj = _003C_003E4__this;
				object result;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = obj.operation(view);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed>(ref val2, ref this);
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
					result = null;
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

		public Func<PlotSubtitleView, UniTask> operation;

		[AsyncStateMachine(typeof(_003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed))]
		internal UniTask<object?> _003CRunWithPlotSubtitleView_003Eb__0(PlotSubtitleView view)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj.view = view;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass57_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COpen_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public _003C_003Ec__DisplayClass57_0 _003C_003E4__this;

			private void MoveNext()
			{
				_003C_003Ec__DisplayClass57_0 obj = _003C_003E4__this;
				object result;
				try
				{
					EventSystem.Instance.Emit(EEventName.UpdatePlotUiParam, obj.param);
					result = null;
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

		public UiParam param;

		[AsyncStateMachine(typeof(_003C_003COpen_003Eb__0_003Ed))]
		internal UniTask<object?> _003COpen_003Eb__0()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpen_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpen_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteNextPendingViewOperation_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotViewManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_014c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0213: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0113: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0199: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewManager plotViewManager = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (plotViewManager.PendingViewOperations.Count != 0 && plotViewManager.CanRunViewOperation())
					{
						PlotUiOperationHandle plotUiOperationHandle = plotViewManager.PendingViewOperations[0];
						plotViewManager.PendingViewOperations.RemoveAt(0);
						EUiViewName targetView = plotUiOperationHandle.TargetView;
						EUiViewName? currentView = plotViewManager.CurrentView;
						if (targetView != currentView)
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer = default;
							buffer[0] = ("operation", plotUiOperationHandle.Name);
							buffer[1] = ("target", plotUiOperationHandle.TargetView);
							buffer[2] = ("current", plotViewManager.CurrentView);
							instance.Warn((ELogModule)115, (ELogAuthor)27, "[PlotView] UI操作目标界面已变化，操作取消", (ReadOnlySpan<(string, object)>)buffer);
							plotViewManager.CancelViewOperation(plotUiOperationHandle);
							val2 = plotViewManager.ExecuteNextPendingViewOperation();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteNextPendingViewOperation_003Ed__76>(ref val, ref this);
								return;
							}
							goto IL_0168;
						}
						val2 = plotViewManager.ExecuteViewOperation(plotUiOperationHandle);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteNextPendingViewOperation_003Ed__76>(ref val, ref this);
							return;
						}
						goto IL_01d0;
					}
					goto end_IL_000e;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0168;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d0;
				case 2:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0168:
					val.GetResult();
					goto end_IL_000e;
					IL_01d0:
					val.GetResult();
					val2 = plotViewManager.ExecuteNextPendingViewOperation();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 2);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteNextPendingViewOperation_003Ed__76>(ref val, ref this);
						return;
					}
					break;
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteViewOperation_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotUiOperationHandle handle;

		private bool _003Cb_003E5__2;

		private Awaiter<object?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				try
				{
					Awaiter<object> val;
					if (num != 0)
					{
						val = handle.Operation().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<object>, _003CExecuteViewOperation_003Ed__77>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					object result = val.GetResult();
					CustomPromise<bool> resultPromise = handle.ResultPromise;
					int num2;
					if (result is bool)
					{
						_003Cb_003E5__2 = (bool)result;
						num2 = ((1 == 0) ? 1 : 0);
					}
					else
					{
						num2 = 1;
					}
					resultPromise.SetResult((byte)((uint)num2 | (_003Cb_003E5__2 ? 1u : 0u)) != 0);
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("operation", handle.Name);
					buffer[1] = ("error", ex.ToString());
					instance.Error((ELogModule)115, (ELogAuthor)27, "[PlotView] UI操作执行失败", (ReadOnlySpan<(string, object)>)buffer);
					handle.OnCancel?.Invoke();
					handle.ResultPromise.SetResult(false);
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
	private struct _003CFlushPendingViewOperations_003Ed__75 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotViewManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewManager plotViewManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0079;
				}
				if (!plotViewManager.IsFlushingViewOperation)
				{
					plotViewManager.IsFlushingViewOperation = true;
					UniTask val2 = plotViewManager.ExecuteNextPendingViewOperation();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CFlushPendingViewOperations_003Ed__75>(ref val, ref this);
						return;
					}
					goto IL_0079;
				}
				goto end_IL_000e;
				IL_0079:
				val.GetResult();
				plotViewManager.IsFlushingViewOperation = false;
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
	private struct _003CHandleCurrentViewShown_003Ed__69 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotViewManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewManager plotViewManager = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ac;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_010f;
				}
				plotViewManager.DoCallback(result: true);
				UniTask val2;
				if (!plotViewManager.IsSwitching)
				{
					val2 = plotViewManager.FlushPendingViewOperations();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleCurrentViewShown_003Ed__69>(ref val, ref this);
						return;
					}
					goto IL_010f;
				}
				if (!plotViewManager.SwitchFromView.HasValue)
				{
					plotViewManager.FinishSwitching();
					val2 = plotViewManager.FlushPendingViewOperations();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleCurrentViewShown_003Ed__69>(ref val, ref this);
						return;
					}
					goto IL_00ac;
				}
				UiManager.Instance.CloseView(plotViewManager.SwitchFromView.Value);
				goto end_IL_000e;
				IL_00ac:
				val.GetResult();
				plotViewManager.CheckPending();
				goto end_IL_000e;
				IL_010f:
				val.GetResult();
				plotViewManager.CheckPending();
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
	private struct _003CHandleSwitchFromViewClosed_003Ed__70 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotViewManager _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewManager plotViewManager = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					plotViewManager.FinishSwitching();
					UniTask val = plotViewManager.FlushPendingViewOperations();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleSwitchFromViewClosed_003Ed__70>(ref val2, ref this);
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
				plotViewManager.CheckPending();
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
	private struct _003COpenTipsView_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotViewManager _003C_003E4__this;

		public EPromptStyle style;

		public UiParam param;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Expected I4, but got Unknown
			//IL_0097: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotViewManager plotViewManager = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00eb;
				}
				if (plotViewManager.TipsView == null)
				{
					EPromptStyle val2 = style;
					switch ((int)val2)
					{
					case 0:
						plotViewManager.TipsView = new PlotTipsView();
						goto IL_008b;
					case 2:
						plotViewManager.TipsView = new PlotBattleTipsView();
						goto IL_008b;
					case 1:
						plotViewManager.TipsView = new PlotPhotoTipsView();
						goto IL_008b;
					case 3:
						plotViewManager.TipsView = new PlotBattleTopRightTipsView();
						goto IL_008b;
					default:
						{
							FlowController.Instance.BackgroundFlow("剧情界面打开失败 跳过剧情", useFade: false);
							goto end_IL_000e;
						}
						IL_008b:
						val = plotViewManager.TipsView.OpenAsync(param).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenTipsView_003Ed__55>(ref val, ref this);
							return;
						}
						break;
					}
					goto IL_00eb;
				}
				goto end_IL_000e;
				IL_00eb:
				if (!val.GetResult())
				{
					FlowController.Instance.BackgroundFlow("剧情界面打开失败 跳过剧情", useFade: false);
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

	private EUiViewName? CurrentView;

	private long? CurrentViewOwnerId;

	private HashSet<TCallback> Callbacks = new HashSet<TCallback>();

	private bool IsShowing;

	private bool ViewEnable;

	private bool IsLock;

	private readonly Queue<ViewHandle> PendingHandle = new Queue<ViewHandle>(4);

	private PlotTipsViewBase? TipsView;

	private readonly List<PlotUiOperationHandle> PendingViewOperations = new List<PlotUiOperationHandle>();

	private bool IsFlushingViewOperation;

	private EUiViewName? SwitchFromView;

	private EUiViewName? SwitchToView;

	private bool IsSwitching;

	public bool IsMechaHudShowNotified;

	public void RegisterEvent()
	{
		EventSystem.Instance.Add<EUiViewName, bool>(EEventName.PlotViewChange, OnPlotViewChange);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Add<bool>(EEventName.OnTutorialTipExistChanged, InterruptHud);
		EventSystem.Instance.Add<EUiViewName>(EEventName.OpenViewFail, OpenViewFail);
		EventSystem.Instance.Add<bool>(EEventName.BattleUiSlowTimeVisibleChanged, OnBattleUiSlowTimeVisibleChanged);
		EventSystem.Instance.Add(EEventName.BeforeMechaHudShow, (Action)OnBeforeMechaHudShow);
		EventSystem.Instance.Add(EEventName.BeforeMechaHudHide, (Action)OnBeforeMechaHudHide);
	}

	public void UnRegisterEvent()
	{
		EventSystem.Instance.Remove<EUiViewName, bool>(EEventName.PlotViewChange, OnPlotViewChange);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.OpenView, OnOpenView);
		EventSystem.Instance.Remove<EUiViewName, int>(EEventName.CloseView, OnCloseView);
		EventSystem.Instance.Remove<bool>(EEventName.OnTutorialTipExistChanged, InterruptHud);
		EventSystem.Instance.Remove<EUiViewName>(EEventName.OpenViewFail, OpenViewFail);
		EventSystem.Instance.Remove<bool>(EEventName.BattleUiSlowTimeVisibleChanged, OnBattleUiSlowTimeVisibleChanged);
		EventSystem.Instance.Remove(EEventName.BeforeMechaHudShow, (Action)OnBeforeMechaHudShow);
		EventSystem.Instance.Remove(EEventName.BeforeMechaHudHide, (Action)OnBeforeMechaHudHide);
	}

	private void OnPlotViewChange(EUiViewName name, bool isShow)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("name", name);
		buffer[1] = ("isShow", isShow);
		instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] ViewChange", (ReadOnlySpan<(string, object)>)buffer);
		if (IsSwitching && SwitchToView != name)
		{
			return;
		}
		EUiViewName? currentView = CurrentView;
		EUiViewName eUiViewName = name;
		if (currentView.HasValue && !(currentView.GetValueOrDefault() != eUiViewName) && (!isShow || ViewEnable))
		{
			IsShowing = isShow;
			if (IsShowing)
			{
				Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] 界面显示，打开完成", new ReadOnlySpan<(string, object)>(("open", (object)CurrentView)));
				UniTaskExtensions.Forget(HandleCurrentViewShown());
			}
		}
	}

	public EUiViewName? GetCurrentViewName()
	{
		return CurrentView;
	}

	private void OnOpenView(EUiViewName viewName, int viewId)
	{
	}

	private void OnCloseView(EUiViewName viewName, int viewId)
	{
		ViewCloseCheck(viewName);
	}

	private void OpenViewFail(EUiViewName viewName)
	{
		if (ViewEnable)
		{
			EUiViewName? currentView = CurrentView;
			if (!(viewName != currentView))
			{
				Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[PlotView] 剧情界面打开失败", default(ReadOnlySpan<(string, object)>));
				CurrentView = null;
				CurrentViewOwnerId = null;
				IsShowing = false;
				ViewEnable = false;
				IsLock = true;
				FinishSwitching();
				DoCallback(result: false);
				CancelPendingViewOperations();
				FlowController.Instance.BackgroundFlow("剧情界面打开失败 跳过剧情", useFade: false);
				CheckPending();
			}
		}
	}

	public void OnUpdateSubtitle(ITalkItem talkItem)
	{
		PlotModel.Instance.CurTalkItem = talkItem;
		EventSystem.Instance.Emit<ITalkItem, bool>(EEventName.PlotShowTalk, talkItem, p2: true);
		FlowController.Instance.RecordTalkItem(talkItem);
	}

	public bool UpdateTipsSubtitle(ITalkItem talkItem)
	{
		if (TipsView == null)
		{
			return false;
		}
		OnUpdateSubtitle(talkItem);
		TipsView.RefreshSubtitle(talkItem);
		return true;
	}

	public void OnSubmitSubtitle()
	{
		EventSystem.Instance.Emit<ITalkItem, bool>(EEventName.PlotShowTalk, PlotModel.Instance.CurTalkItem, p2: false);
		PlotModel.Instance.CurTalkItem = null;
	}

	public void OnShowOptions()
	{
		PlotModel.Instance.InOptions = true;
	}

	public void UpdatePlotSubtitle(ITalkItem talkItem)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass25_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass25_0();
		CS_0024_003C_003E8__locals3.talkItem = talkItem;
		OnUpdateSubtitle(CS_0024_003C_003E8__locals3.talkItem);
		UniTaskExtensions.Forget<bool>(RunWhenCurrentViewReady("UpdatePlotSubtitle", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass25_0._003C_003CUpdatePlotSubtitle_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass25_0._003C_003CUpdatePlotSubtitle_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass25_0._003C_003CUpdatePlotSubtitle_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}));
	}

	public void ShowPlotSubtitleOptions()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		OnShowOptions();
		UniTaskExtensions.Forget<bool>(RunWhenCurrentViewReady("ShowPlotSubtitleOptions", [AsyncStateMachine(typeof(_003C_003Ec._003C_003CShowPlotSubtitleOptions_003Eb__26_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CShowPlotSubtitleOptions_003Eb__26_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CShowPlotSubtitleOptions_003Eb__26_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}));
	}

	public void EmitPlotStartShowTalk(ShowTalk showTalk)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass27_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass27_0();
		CS_0024_003C_003E8__locals2.showTalk = showTalk;
		UniTaskExtensions.Forget<bool>(RunWhenCurrentViewReady("PlotStartShowTalk", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass27_0._003C_003CEmitPlotStartShowTalk_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass27_0._003C_003CEmitPlotStartShowTalk_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass27_0._003C_003CEmitPlotStartShowTalk_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}));
	}

	public void UpdatePortraitVisible(SetHeadIconVisible config, Action callback)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass28_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass28_0();
		CS_0024_003C_003E8__locals4.config = config;
		CS_0024_003C_003E8__locals4.callback = callback;
		UniTaskExtensions.Forget<bool>(RunWhenCurrentViewReady("UpdatePortraitVisible", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass28_0._003C_003CUpdatePortraitVisible_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass28_0._003C_003CUpdatePortraitVisible_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass28_0._003C_003CUpdatePortraitVisible_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}, CS_0024_003C_003E8__locals4.callback));
	}

	public void StopPlotVoiceOnInterrupt(long ownerId)
	{
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		if (CheckOwner("StopPlotVoiceOnInterrupt", ownerId))
		{
			PlotConfig plotConfig = PlotModel.Instance.PlotConfig;
			IPlotAudioConfig? audioConfig = plotConfig.AudioConfig;
			IPlotVoiceFadeOutOnInterrupt val = ((audioConfig != null) ? audioConfig.VoiceFadeOutOnInterrupt : null);
			if (plotConfig.PlotLevel == EPlotLevel.LevelD && val != null && GetCurrentView() is PlotViewHud plotViewHud)
			{
				int value = (float.IsFinite(val.FadeDuration) ? ((int)Math.Clamp(val.FadeDuration, 0.0, 2147483647.0)) : 0);
				EAudioFadeCurve value2 = (EAudioFadeCurve)(val.FadeCurve.HasValue ? ((byte)val.FadeCurve.Value) : 4);
				plotViewHud.StopVoiceOnInterrupt(new ExecuteActionArgs((int?)value, (Nullable)value2, (AActor)null));
			}
		}
	}

	public void ClearPlotSubtitle(long? ownerId = null)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (CheckOwner("ClearPlotSubtitle", ownerId))
		{
			UniTaskExtensions.Forget<bool>(RunWhenCurrentViewReady("ClearPlotSubtitle", [AsyncStateMachine(typeof(_003C_003Ec._003C_003CClearPlotSubtitle_003Eb__30_0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec._003C_003CClearPlotSubtitle_003Eb__30_0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CClearPlotSubtitle_003Eb__30_0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}));
		}
	}

	public void HidePlotUi(bool isHidden, long? ownerId = null)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass31_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass31_0();
		CS_0024_003C_003E8__locals2.isHidden = isHidden;
		if (CheckOwner("HidePlotUi", ownerId))
		{
			UniTaskExtensions.Forget<bool>(RunWhenCurrentViewReady("HidePlotUi", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass31_0._003C_003CHidePlotUi_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass31_0._003C_003CHidePlotUi_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass31_0._003C_003CHidePlotUi_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}));
		}
	}

	public void PlotViewBgFadePhoto(bool isFadeIn, bool isFull, string? path = null, Action? callback = null)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass32_0 CS_0024_003C_003E8__locals6 = new _003C_003Ec__DisplayClass32_0();
		CS_0024_003C_003E8__locals6.isFadeIn = isFadeIn;
		CS_0024_003C_003E8__locals6.isFull = isFull;
		CS_0024_003C_003E8__locals6.path = path;
		CS_0024_003C_003E8__locals6.callback = callback;
		UniTaskExtensions.Forget<bool>(RunWithPlotView("PlotViewBgFadePhoto", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass32_0._003C_003CPlotViewBgFadePhoto_003Eb__0_003Ed))] (PlotView _) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass32_0._003C_003CPlotViewBgFadePhoto_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals6;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass32_0._003C_003CPlotViewBgFadePhoto_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}, CS_0024_003C_003E8__locals6.callback));
	}

	public void PlotViewBgFadeBlackScreen(bool isFadeIn, Action? callback = null)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass33_0();
		CS_0024_003C_003E8__locals4.isFadeIn = isFadeIn;
		CS_0024_003C_003E8__locals4.callback = callback;
		UniTaskExtensions.Forget<bool>(RunWhenCurrentViewReady("PlotViewBgFadeBlackScreen", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass33_0._003C_003CPlotViewBgFadeBlackScreen_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass33_0._003C_003CPlotViewBgFadeBlackScreen_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass33_0._003C_003CPlotViewBgFadeBlackScreen_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}, CS_0024_003C_003E8__locals4.callback));
	}

	public void PlotDoingTextShow(bool isShow)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass34_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass34_0();
		CS_0024_003C_003E8__locals2.isShow = isShow;
		UniTaskExtensions.Forget<bool>(RunWithPlotSubtitleViewChecked("PlotDoingTextShow", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass34_0._003C_003CPlotDoingTextShow_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass34_0._003C_003CPlotDoingTextShow_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass34_0._003C_003CPlotDoingTextShow_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}));
	}

	public void EnableInteractPlot(bool enable, bool? includeSubtitleButton = null, string? reason = null)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass35_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass35_0();
		CS_0024_003C_003E8__locals4.enable = enable;
		CS_0024_003C_003E8__locals4.includeSubtitleButton = includeSubtitleButton;
		CS_0024_003C_003E8__locals4.reason = reason;
		UniTaskExtensions.Forget<bool>(RunWithPlotSubtitleViewChecked("EnableInteractPlot", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass35_0._003C_003CEnableInteractPlot_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass35_0._003C_003CEnableInteractPlot_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass35_0._003C_003CEnableInteractPlot_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}));
	}

	public void EnableSkipPlotByReason(bool enable, string reason)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass36_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass36_0();
		CS_0024_003C_003E8__locals3.enable = enable;
		CS_0024_003C_003E8__locals3.reason = reason;
		UniTaskExtensions.Forget<bool>(RunWithPlotSubtitleViewChecked("EnableSkipPlotByReason", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass36_0._003C_003CEnableSkipPlotByReason_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass36_0._003C_003CEnableSkipPlotByReason_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass36_0._003C_003CEnableSkipPlotByReason_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}));
	}

	public void UpdateSeqSubtitle(PlotSubtitleConfig subtitle)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass37_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass37_0();
		CS_0024_003C_003E8__locals2.subtitle = subtitle;
		UniTaskExtensions.Forget<bool>(RunWhenCurrentViewReady("UpdateSeqSubtitle", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass37_0._003C_003CUpdateSeqSubtitle_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass37_0._003C_003CUpdateSeqSubtitle_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass37_0._003C_003CUpdateSeqSubtitle_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}));
	}

	public void HandleSeqSubtitleEnd(int id, bool isSkip)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass38_0 CS_0024_003C_003E8__locals3 = new _003C_003Ec__DisplayClass38_0();
		CS_0024_003C_003E8__locals3.id = id;
		CS_0024_003C_003E8__locals3.isSkip = isSkip;
		UniTaskExtensions.Forget<bool>(RunWhenCurrentViewReady("HandleSeqSubtitleEnd", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass38_0._003C_003CHandleSeqSubtitleEnd_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass38_0._003C_003CHandleSeqSubtitleEnd_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals3;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass38_0._003C_003CHandleSeqSubtitleEnd_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}));
	}

	public void HandlePlotOptionSelected(int option)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass39_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass39_0();
		CS_0024_003C_003E8__locals2.option = option;
		UniTaskExtensions.Forget<bool>(RunWhenCurrentViewReady("HandlePlotOptionSelected", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass39_0._003C_003CHandlePlotOptionSelected_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass39_0._003C_003CHandlePlotOptionSelected_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass39_0._003C_003CHandlePlotOptionSelected_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}));
	}

	public void HandleSubSequenceStop()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(RunWhenCurrentViewReady("HandleSubSequenceStop", [AsyncStateMachine(typeof(_003C_003Ec._003C_003CHandleSubSequenceStop_003Eb__40_0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec._003C_003CHandleSubSequenceStop_003Eb__40_0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CHandleSubSequenceStop_003Eb__40_0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}));
	}

	public void HangPlotViewHud(bool isHang)
	{
		EventSystem.Instance.Emit(EEventName.HangPlotViewHud, isHang);
	}

	public UniTask<bool> RunWithPlotView(string name, Func<PlotView, UniTask<object?>> operation, Action? onCancel = null)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass42_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass42_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.name = name;
		CS_0024_003C_003E8__locals5.operation = operation;
		return RunWhenCurrentViewReady(CS_0024_003C_003E8__locals5.name, [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass42_0._003C_003CRunWithPlotView_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass42_0._003C_003CRunWithPlotView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass42_0._003C_003CRunWithPlotView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}, onCancel);
	}

	public UniTask<bool> RunWithPlotSubtitleViewChecked(string name, PlotUiAsyncOperation operation, Action? onCancel = null)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass43_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass43_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.name = name;
		CS_0024_003C_003E8__locals5.operation = operation;
		return RunWhenCurrentViewReady(CS_0024_003C_003E8__locals5.name, [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass43_0._003C_003CRunWithPlotSubtitleViewChecked_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass43_0._003C_003CRunWithPlotSubtitleViewChecked_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass43_0._003C_003CRunWithPlotSubtitleViewChecked_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}, onCancel);
	}

	public UniTask<bool> RunWithPlotSubtitleView(string name, Func<PlotSubtitleView, UniTask<object?>> operation, Action? onCancel = null)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass44_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass44_0();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.name = name;
		CS_0024_003C_003E8__locals5.operation = operation;
		return RunWhenCurrentViewReady(CS_0024_003C_003E8__locals5.name, [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass44_0._003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed))] () =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass44_0._003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass44_0._003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}, onCancel);
	}

	public UniTask<bool> RunWithPlotSubtitleView(string name, Func<PlotSubtitleView, UniTask> operation, Action? onCancel = null)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass45_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass45_0();
		CS_0024_003C_003E8__locals2.operation = operation;
		return RunWithPlotSubtitleView(name, [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass45_0._003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed))] (PlotSubtitleView view) =>
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003Ec__DisplayClass45_0._003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
			obj.view = view;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass45_0._003C_003CRunWithPlotSubtitleView_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}, onCancel);
	}

	public void OnSelectedOptions()
	{
		PlotModel.Instance.InOptions = false;
	}

	private void InterruptHud(bool isHang)
	{
		if (isHang)
		{
			PlotModel.Instance.HangViewHud = true;
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] 引导界面打开挂起HUD剧情", default(ReadOnlySpan<(string, object)>));
			HangPlotViewHud(isHang: true);
		}
		else
		{
			PlotModel.Instance.HangViewHud = false;
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] 引导界面解除挂起HUD剧情", default(ReadOnlySpan<(string, object)>));
			HangPlotViewHud(isHang: false);
		}
	}

	private void OnBeforeMechaHudShow()
	{
		IsMechaHudShowNotified = true;
		HandleMechaHudVisibleChanged(shown: true);
	}

	private void OnBeforeMechaHudHide()
	{
		IsMechaHudShowNotified = false;
		HandleMechaHudVisibleChanged(shown: false);
	}

	private void HandleMechaHudVisibleChanged(bool shown)
	{
		if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelD && GetCurrentView() is PlotViewHud plotViewHud)
		{
			plotViewHud.HandleMechaHudVisibleChanged(shown);
		}
	}

	private void OnBattleUiSlowTimeVisibleChanged(bool visible)
	{
		if (GetCurrentViewName() == EUiViewName.PlotViewHUD)
		{
			(UiManager.Instance.GetViewByName(EUiViewName.PlotViewHUD) as PlotViewHud)?.SetEnableTranslucent(visible);
		}
		PlotModel.Instance.TranslucentHud = visible;
	}

	private void ViewCloseCheck(EUiViewName viewName)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (IsSwitching && SwitchFromView == viewName)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] 旧剧情界面按计划关闭", new ReadOnlySpan<(string, object)>(("viewName", (object)SwitchFromView)));
			UniTaskExtensions.Forget(HandleSwitchFromViewClosed());
		}
		else if (!(CurrentView != viewName))
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] 剧情界面关闭", new ReadOnlySpan<(string, object)>(("viewName", (object)CurrentView)));
			CurrentView = null;
			CurrentViewOwnerId = null;
			IsShowing = false;
			CancelPendingViewOperations();
			if (ViewEnable)
			{
				Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[PlotView] 剧情界面意外关闭，跳过当前剧情", default(ReadOnlySpan<(string, object)>));
				ViewEnable = false;
				IsLock = true;
				FinishSwitching();
				DoCallback(result: false);
				FlowController.Instance.BackgroundFlow("剧情界面意外关闭 跳过剧情", useFade: false);
			}
			CheckPending();
		}
	}

	public void OpenPlotView(EUiViewName viewName, TCallback? callback = null, UiParam? uiParam = null, long? ownerId = null)
	{
		Open(viewName, uiParam, callback, ownerId);
	}

	public void ClosePlotView(long? ownerId = null)
	{
		Close(ownerId);
	}

	[AsyncStateMachine(typeof(_003COpenTipsView_003Ed__55))]
	public UniTask OpenTipsView(EPromptStyle style, UiParam param)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenTipsView_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.style = style;
		obj.param = param;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenTipsView_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void CloseTipsView()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (TipsView != null)
		{
			UniTaskExtensions.Forget(TipsView.CloseAsync());
		}
		TipsView = null;
	}

	private void Open(EUiViewName viewName, UiParam? param = null, TCallback? callback = null, long? ownerId = null)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass57_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass57_0();
		CS_0024_003C_003E8__locals5.param = param;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("new", viewName);
		buffer[1] = ("current", CurrentView);
		buffer[2] = ("ownerId", ownerId);
		instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] 请求打开界面", (ReadOnlySpan<(string, object)>)buffer);
		if (IsLock)
		{
			AddPending(new ViewHandle(viewName, CS_0024_003C_003E8__locals5.param, callback, ownerId));
		}
		else if (CurrentView == viewName)
		{
			if (ownerId.HasValue)
			{
				CurrentViewOwnerId = ownerId;
			}
			UniTaskExtensions.Forget<bool>(RunWhenCurrentViewReady("UpdatePlotUiParam", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass57_0._003C_003COpen_003Eb__0_003Ed))] () =>
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				_003C_003Ec__DisplayClass57_0._003C_003COpen_003Eb__0_003Ed obj = default;
				obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
				obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
				obj._003C_003E1__state = -1;
				obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass57_0._003C_003COpen_003Eb__0_003Ed>(ref obj);
				return obj._003C_003Et__builder.Task;
			}));
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] 重复打开", default(ReadOnlySpan<(string, object)>));
			WaitOpenCallback(callback);
			ContinuePendingAfterSkip();
		}
		else if (CurrentView.HasValue)
		{
			OpenBeforeClose(viewName, CS_0024_003C_003E8__locals5.param, callback, ownerId);
		}
		else
		{
			IsLock = true;
			ViewEnable = true;
			CurrentView = viewName;
			CurrentViewOwnerId = ownerId;
			WaitOpenCallback(callback);
			Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] 打开", new ReadOnlySpan<(string, object)>(("open", (object)viewName)));
			OpenViewByName(viewName, CS_0024_003C_003E8__locals5.param);
		}
	}

	private void OpenBeforeClose(EUiViewName viewName, UiParam? param = null, TCallback? callback = null, long? ownerId = null)
	{
		if (IsSwitching)
		{
			AddPending(new ViewHandle(viewName, param, callback, ownerId));
			return;
		}
		IsSwitching = true;
		SwitchFromView = CurrentView;
		SwitchToView = viewName;
		IsLock = true;
		IsShowing = false;
		ViewEnable = true;
		CancelPendingViewOperations();
		CurrentView = viewName;
		CurrentViewOwnerId = ownerId;
		WaitOpenCallback(callback);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("from", SwitchFromView);
		buffer[1] = ("to", SwitchToView);
		instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] 剧情界面切换，先开新后关旧", (ReadOnlySpan<(string, object)>)buffer);
		OpenViewByName(viewName, param);
	}

	private void OpenViewByName(EUiViewName viewName, UiParam? param = null)
	{
		int num = 3;
		List<EUiViewName> list = new List<EUiViewName>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<EUiViewName> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = EUiViewName.PlotViewHUD;
		num2++;
		span[num2] = EUiViewName.PlotGiantSubtitleView;
		num2++;
		span[num2] = EUiViewName.ActivityGamePlayPlotView;
		if (list.Contains(viewName))
		{
			UiManager.Instance.OpenView(viewName, param);
		}
		else
		{
			UiManager.Instance.OpenViewByPlot(viewName, param);
		}
	}

	private void Close(long? ownerId = null)
	{
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("current", CurrentView);
		buffer[1] = ("ownerId", ownerId);
		buffer[2] = ("currentOwnerId", CurrentViewOwnerId);
		instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] 请求关闭界面", (ReadOnlySpan<(string, object)>)buffer);
		if (!CheckOwner("ClosePlotView", ownerId))
		{
			ContinuePendingAfterSkip();
			return;
		}
		if (IsLock)
		{
			AddPending(new ViewHandle(null, null, null, ownerId));
			return;
		}
		if (!CurrentView.HasValue)
		{
			ContinuePendingAfterSkip();
			return;
		}
		IsLock = true;
		ViewEnable = false;
		CancelPendingViewOperations();
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] 关闭", new ReadOnlySpan<(string, object)>(("close", (object)CurrentView)));
		UiManager.Instance.CloseView(CurrentView.Value);
	}

	internal bool TryWaitForQueuedViewAfterClose(EUiViewName targetView, long ownerId, TCallback callback)
	{
		if (!IsLock || ViewEnable || !CurrentView.HasValue)
		{
			return false;
		}
		foreach (ViewHandle item in PendingHandle)
		{
			EUiViewName? viewName = item.ViewName;
			if (viewName.HasValue && !(viewName.GetValueOrDefault() != targetView) && item.OwnerId == ownerId)
			{
				item.Callback = (TCallback)Delegate.Combine(item.Callback, callback);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ownerId", ownerId);
				buffer[1] = ("targetView", targetView);
				instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] 等待关闭后打开本剧情界面", (ReadOnlySpan<(string, object)>)buffer);
				return true;
			}
		}
		return false;
	}

	public void WaitOpenCallback(TCallback? callback = null)
	{
		if (callback != null)
		{
			if (!ViewEnable)
			{
				callback(result: false);
			}
			else if (!IsShowing)
			{
				Callbacks.Add(callback);
			}
			else
			{
				callback(result: true);
			}
		}
	}

	public void RemoveCallback(TCallback? callback = null)
	{
		if (callback != null)
		{
			Callbacks.Remove(callback);
		}
	}

	private void DoCallback(bool result)
	{
		HashSet<TCallback> callbacks = Callbacks;
		Callbacks = new HashSet<TCallback>();
		foreach (TCallback item in callbacks)
		{
			item?.Invoke(result);
		}
	}

	private void CheckPending()
	{
		IsLock = false;
		if (PendingHandle.Size != 0)
		{
			ViewHandle viewHandle = PendingHandle.Pop();
			if (viewHandle != null && viewHandle.ViewName.HasValue)
			{
				Open(viewHandle.ViewName.Value, viewHandle.Param, viewHandle.Callback, viewHandle.OwnerId);
			}
			else
			{
				Close(viewHandle?.OwnerId);
			}
		}
	}

	private void ContinuePendingAfterSkip()
	{
		if (!IsLock)
		{
			CheckPending();
		}
	}

	private void AddPending(ViewHandle handle)
	{
		PendingHandle.Push(handle);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		ref(string, object) reference = ref buffer[0];
		EUiViewName? viewName = handle.ViewName;
		reference = ("Handle", viewName.HasValue ? ((string)viewName.GetValueOrDefault()) : "CloseView");
		buffer[1] = ("ownerId", handle.OwnerId);
		instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] 操作进入缓存", (ReadOnlySpan<(string, object)>)buffer);
	}

	public UniTask<bool> RunWhenCurrentViewReady(string name, PlotUiAsyncOperation operation, Action? onCancel = null)
	{
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		CustomPromise<bool> val = new CustomPromise<bool>();
		if (!CanQueueViewOperation())
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "[PlotView] 剧情界面不存在，操作取消", new ReadOnlySpan<(string, object)>(("operation", (object)name)));
			onCancel?.Invoke();
			val.SetResult(false);
			return val.Promise;
		}
		PlotUiOperationHandle plotUiOperationHandle = new PlotUiOperationHandle(name, CurrentView.Value, operation, val, onCancel);
		if (CanRunViewOperation())
		{
			UniTaskExtensions.Forget(ExecuteViewOperation(plotUiOperationHandle));
			return val.Promise;
		}
		PendingViewOperations.Add(plotUiOperationHandle);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("operation", name);
		buffer[1] = ("view", plotUiOperationHandle.TargetView);
		instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] UI操作进入缓存", (ReadOnlySpan<(string, object)>)buffer);
		return val.Promise;
	}

	[AsyncStateMachine(typeof(_003CHandleCurrentViewShown_003Ed__69))]
	private UniTask HandleCurrentViewShown()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleCurrentViewShown_003Ed__69 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleCurrentViewShown_003Ed__69>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHandleSwitchFromViewClosed_003Ed__70))]
	private UniTask HandleSwitchFromViewClosed()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleSwitchFromViewClosed_003Ed__70 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleSwitchFromViewClosed_003Ed__70>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool CanQueueViewOperation()
	{
		return CurrentView.HasValue;
	}

	private bool CheckOwner(string operation, long? ownerId = null)
	{
		if (!ownerId.HasValue || ownerId == CurrentViewOwnerId)
		{
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("operation", operation);
		buffer[1] = ("current", CurrentView);
		buffer[2] = ("ownerId", ownerId);
		buffer[3] = ("currentOwnerId", CurrentViewOwnerId);
		instance.Info((ELogModule)115, (ELogAuthor)27, "[PlotView] UI操作归属不匹配，操作跳过", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	private bool CanRunViewOperation()
	{
		if (IsSwitching && SwitchFromView.HasValue)
		{
			return false;
		}
		if (ViewEnable && IsShowing)
		{
			return GetCurrentView() != null;
		}
		return false;
	}

	private object? GetCurrentView()
	{
		if (!CurrentView.HasValue)
		{
			return null;
		}
		return UiManager.Instance.GetViewByName(CurrentView.Value);
	}

	[AsyncStateMachine(typeof(_003CFlushPendingViewOperations_003Ed__75))]
	private UniTask FlushPendingViewOperations()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CFlushPendingViewOperations_003Ed__75 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFlushPendingViewOperations_003Ed__75>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteNextPendingViewOperation_003Ed__76))]
	private UniTask ExecuteNextPendingViewOperation()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteNextPendingViewOperation_003Ed__76 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteNextPendingViewOperation_003Ed__76>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteViewOperation_003Ed__77))]
	private UniTask ExecuteViewOperation(PlotUiOperationHandle handle)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteViewOperation_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.handle = handle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteViewOperation_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void CancelPendingViewOperations()
	{
		while (PendingViewOperations.Count > 0)
		{
			CancelViewOperation(PendingViewOperations[0]);
			PendingViewOperations.RemoveAt(0);
		}
	}

	private void CancelViewOperation(PlotUiOperationHandle handle)
	{
		handle.OnCancel?.Invoke();
		handle.ResultPromise.SetResult(false);
	}

	private void FinishSwitching()
	{
		IsSwitching = false;
		SwitchFromView = null;
		SwitchToView = null;
	}
}
