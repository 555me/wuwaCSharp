using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Data.Sequence.Struct;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class FunctionAssistant : SeqBaseAssistant
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass10_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COpenBackgroundImage_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public PlotSubtitleView view;

			public _003C_003Ec__DisplayClass10_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0067: Unknown result type (might be due to invalid IL or missing references)
				//IL_006c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0073: Unknown result type (might be due to invalid IL or missing references)
				//IL_002f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0034: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0050: Unknown result type (might be due to invalid IL or missing references)
				//IL_0051: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass10_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = view.OpenBackgroundUi(obj.uiName, obj.spineName, obj.needLoop, obj.useFullscreenAdaptAnchor);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COpenBackgroundImage_003Eb__0_003Ed>(ref val2, ref this);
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

		public string uiName;

		public string spineName;

		public bool needLoop;

		public bool useFullscreenAdaptAnchor;

		[AsyncStateMachine(typeof(_003C_003COpenBackgroundImage_003Eb__0_003Ed))]
		internal UniTask _003COpenBackgroundImage_003Eb__0(PlotSubtitleView view)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenBackgroundImage_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.view = view;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenBackgroundImage_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass11_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003COpenBackgroundImageInArray_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public PlotSubtitleView view;

			public _003C_003Ec__DisplayClass11_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_0066: Unknown result type (might be due to invalid IL or missing references)
				//IL_006d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0029: Unknown result type (might be due to invalid IL or missing references)
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0031: Unknown result type (might be due to invalid IL or missing references)
				//IL_0036: Unknown result type (might be due to invalid IL or missing references)
				//IL_004a: Unknown result type (might be due to invalid IL or missing references)
				//IL_004b: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass11_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = view.OpenBackgroundUiForSeekSpine(obj.uiName, obj.spineArray, obj.useFullscreenAdaptAnchor);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003COpenBackgroundImageInArray_003Eb__0_003Ed>(ref val2, ref this);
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

		public string uiName;

		public TArray<SpineThingsInfo> spineArray;

		public bool useFullscreenAdaptAnchor;

		[AsyncStateMachine(typeof(_003C_003COpenBackgroundImageInArray_003Eb__0_003Ed))]
		internal UniTask _003COpenBackgroundImageInArray_003Eb__0(PlotSubtitleView view)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003COpenBackgroundImageInArray_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.view = view;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003COpenBackgroundImageInArray_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass12_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPlayUiLevelSequence_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public PlotSubtitleView view;

			public _003C_003Ec__DisplayClass12_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005a: Unknown result type (might be due to invalid IL or missing references)
				//IL_0061: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0025: Unknown result type (might be due to invalid IL or missing references)
				//IL_002a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003e: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass12_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = view.PlayUiLevelSeq(obj.seqName);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPlayUiLevelSequence_003Eb__0_003Ed>(ref val2, ref this);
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

		public string seqName;

		[AsyncStateMachine(typeof(_003C_003CPlayUiLevelSequence_003Eb__0_003Ed))]
		internal UniTask _003CPlayUiLevelSequence_003Eb__0(PlotSubtitleView view)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPlayUiLevelSequence_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.view = view;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPlayUiLevelSequence_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCloseBackgroundImage_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = PlotController.Instance.PlotViewManager.RunWithPlotSubtitleView("CloseBackgroundImage", [AsyncStateMachine(typeof(_003C_003Ec._003C_003CCloseBackgroundImage_003Eb__13_0_003Ed))] (PlotSubtitleView view) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec._003C_003CCloseBackgroundImage_003Eb__13_0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj.view = view;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CCloseBackgroundImage_003Eb__13_0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CCloseBackgroundImage_003Ed__13>(ref val, ref this);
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
	private struct _003COpenBackgroundImage_003Ed__10 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string uiName;

		public string spineName;

		public bool needLoop;

		public bool useFullscreenAdaptAnchor;

		public FunctionAssistant _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00be: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FunctionAssistant functionAssistant = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cd;
				}
				_003C_003Ec__DisplayClass10_0 CS_0024_003C_003E8__locals5 = new _003C_003Ec__DisplayClass10_0();
				CS_0024_003C_003E8__locals5.uiName = uiName;
				CS_0024_003C_003E8__locals5.spineName = spineName;
				CS_0024_003C_003E8__locals5.needLoop = needLoop;
				CS_0024_003C_003E8__locals5.useFullscreenAdaptAnchor = useFullscreenAdaptAnchor;
				if (functionAssistant.Model.State == ESequenceState.Playing)
				{
					val = PlotController.Instance.PlotViewManager.RunWithPlotSubtitleView("OpenBackgroundImage", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass10_0._003C_003COpenBackgroundImage_003Eb__0_003Ed))] (PlotSubtitleView view) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass10_0._003C_003COpenBackgroundImage_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals5;
						obj.view = view;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass10_0._003C_003COpenBackgroundImage_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenBackgroundImage_003Ed__10>(ref val, ref this);
						return;
					}
					goto IL_00cd;
				}
				goto end_IL_000e;
				IL_00cd:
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
	private struct _003COpenBackgroundImageInArray_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string uiName;

		public TArray<SpineThingsInfo> spineArray;

		public bool useFullscreenAdaptAnchor;

		public FunctionAssistant _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FunctionAssistant functionAssistant = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c1;
				}
				_003C_003Ec__DisplayClass11_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass11_0();
				CS_0024_003C_003E8__locals4.uiName = uiName;
				CS_0024_003C_003E8__locals4.spineArray = spineArray;
				CS_0024_003C_003E8__locals4.useFullscreenAdaptAnchor = useFullscreenAdaptAnchor;
				if (functionAssistant.Model.State == ESequenceState.Playing)
				{
					val = PlotController.Instance.PlotViewManager.RunWithPlotSubtitleView("OpenBackgroundImageInArray", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass11_0._003C_003COpenBackgroundImageInArray_003Eb__0_003Ed))] (PlotSubtitleView view) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass11_0._003C_003COpenBackgroundImageInArray_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
						obj.view = view;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass11_0._003C_003COpenBackgroundImageInArray_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenBackgroundImageInArray_003Ed__11>(ref val, ref this);
						return;
					}
					goto IL_00c1;
				}
				goto end_IL_000e;
				IL_00c1:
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
	private struct _003CPlayUiLevelSequence_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public string seqName;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					_003C_003Ec__DisplayClass12_0 CS_0024_003C_003E8__locals2 = new _003C_003Ec__DisplayClass12_0();
					CS_0024_003C_003E8__locals2.seqName = seqName;
					val = PlotController.Instance.PlotViewManager.RunWithPlotSubtitleView("PlayUiLevelSequence", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass12_0._003C_003CPlayUiLevelSequence_003Eb__0_003Ed))] (PlotSubtitleView view) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass12_0._003C_003CPlayUiLevelSequence_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals2;
						obj.view = view;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass12_0._003C_003CPlayUiLevelSequence_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayUiLevelSequence_003Ed__12>(ref val, ref this);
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

	private WaitEntityTask? WaitFunctionEntityTask;

	private TimerHandle? ShowLogoTimer;

	public override void Load(Action<bool>? callback)
	{
		List<int> pbDataIds = ParseFrameEvent(Model.Config.FrameEvents);
		SetFrameEvents(Model.Config.FrameEvents);
		WaitFunctionEntityTask = WaitEntityTask.CreateWithPbDataId("FunctionAssistant.Load", pbDataIds, (bool? result) =>
		{
			WaitFunctionEntityTask = null;
			callback(result == true);
		});
	}

	public override void PreAllPlay(Action<bool>? callback = null)
	{
		ShowLogoTimer = null;
		PlotModel.Instance.PlotTimeOfDay.OnSeqStart();
	}

	public override void AllStop(Action<bool>? callback = null)
	{
		Model.FrameEvents.Clear();
	}

	public override void End()
	{
		if (WaitFunctionEntityTask != null)
		{
			WaitFunctionEntityTask.Cancel();
		}
		if (ShowLogoTimer != null)
		{
			ShowLogoTimer.Remove();
			UiManager.Instance.CloseView(EUiViewName.PlotLogoView);
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.PlotNameView))
		{
			UiManager.Instance.CloseView(EUiViewName.PlotNameView);
		}
		PlotModel.Instance.PlotWeather.StopAllWeather();
		PlotModel.Instance.PlotTimeOfDay.OnSeqEnd();
		Model.FrameEvents.Clear();
		RemoveDirector();
	}

	private List<int> ParseFrameEvent(List<ISequenceFrameEvent>? inEvents)
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Expected I4, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		if (inEvents == null || inEvents.Count == 0)
		{
			return list;
		}
		foreach (ISequenceFrameEvent inEvent in inEvents)
		{
			if (inEvent.EventActions == null || inEvent.EventActions.Count == 0)
			{
				continue;
			}
			foreach (ActionInfo eventAction in inEvent.EventActions)
			{
				List<int> list2 = null;
				EAction name = eventAction.Name;
				if ((int)name != 5)
				{
					if ((int)name == 15)
					{
						ActionParams val = eventAction.Params;
						ChangeEntityState val2 = (ChangeEntityState)(object)((val is ChangeEntityState) ? val : null);
						EChangeEntityState type = val2.Type;
						switch ((int)type)
						{
						case 0:
							list2 = new List<int> { val2.EntityId };
							break;
						case 2:
							list2 = new List<int> { val2.EntityId };
							break;
						case 1:
							list2 = ((IChangeEntityStateBatchDirectly)val2).EntityIds;
							break;
						}
					}
				}
				else
				{
					ActionParams val3 = eventAction.Params;
					list2 = ((AwakeEntity)((val3 is AwakeEntity) ? val3 : null)).EntityIds;
				}
				if (list2 == null || list2.Count <= 0)
				{
					continue;
				}
				foreach (int item in list2)
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public void SetFrameEvents(List<ISequenceFrameEvent>? events)
	{
		if (events == null || events.Count == 0)
		{
			return;
		}
		foreach (ISequenceFrameEvent @event in events)
		{
			Model.FrameEvents[@event.EventKey] = @event.EventActions;
			Model.ActionQueue.Push(@event.EventKey);
		}
	}

	public void RunSequenceFrameEvents(string key)
	{
		if (Model.State == ESequenceState.Ending)
		{
			return;
		}
		List<ActionInfo> frameEvents = Model.GetFrameEvents(key);
		if (Model.ActionQueue == null || Model.ActionQueue.Size <= 0)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "ActionQueue为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (Model.ActionQueue.Pop() != key)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "编辑器与Seq帧事件顺序不一致，可能会导致跳过的表现错误", default(ReadOnlySpan<(string, object)>));
		}
		if (frameEvents == null || frameEvents.Count == 0)
		{
			FlowController.Instance.LogError("没有找到对应的帧事件", ("key", (object)key));
			return;
		}
		FlowController.Instance.ExecuteSubActions(frameEvents, (bool _) =>
		{
		}, append: true);
		int num = 0;
		foreach (KeyValuePair<int, HashSet<string>> item in Model.FrameEventsMap)
		{
			int key2 = item.Key;
			if (item.Value.Contains(key))
			{
				num = key2;
			}
		}
		if (num != 0)
		{
			Model.FrameEventsMap.Remove(num);
		}
	}

	public void ShowLogo(float time)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Expected Obj, but got Unknown
		int num = (int)(time * 1000f);
		if (num < 20)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "展示logo时间过短，不展示", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.PlotLogoView);
		ShowLogoTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			UiManager.Instance.CloseView(EUiViewName.PlotLogoView);
			ShowLogoTimer = null;
		}), (float)num, (Stat)null, (string)null, true, 1f);
	}

	[AsyncStateMachine(typeof(_003COpenBackgroundImage_003Ed__10))]
	public UniTask OpenBackgroundImage(string uiName, string spineName, bool needLoop = true, bool useFullscreenAdaptAnchor = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBackgroundImage_003Ed__10 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiName = uiName;
		obj.spineName = spineName;
		obj.needLoop = needLoop;
		obj.useFullscreenAdaptAnchor = useFullscreenAdaptAnchor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBackgroundImage_003Ed__10>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenBackgroundImageInArray_003Ed__11))]
	public UniTask OpenBackgroundImageInArray(string uiName, TArray<SpineThingsInfo> spineArray, bool useFullscreenAdaptAnchor = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003COpenBackgroundImageInArray_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.uiName = uiName;
		obj.spineArray = spineArray;
		obj.useFullscreenAdaptAnchor = useFullscreenAdaptAnchor;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenBackgroundImageInArray_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayUiLevelSequence_003Ed__12))]
	public UniTask PlayUiLevelSequence(string seqName)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayUiLevelSequence_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.seqName = seqName;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayUiLevelSequence_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CCloseBackgroundImage_003Ed__13))]
	public UniTask CloseBackgroundImage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CCloseBackgroundImage_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCloseBackgroundImage_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PlaySpineAnim(string spineName, bool needLoop = true)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(spineName))
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Ui预览图:SpineName为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PlotController.Instance.PlotViewManager.RunWithPlotSubtitleView("PlaySpineAnim", (PlotSubtitleView view) =>
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			view.PlaySonUiSpine(spineName, needLoop);
			return UniTask.CompletedTask;
		});
	}

	public void PlaySpineAnimInArray(TArray<SpineThingsInfo> spineArray)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (spineArray.Num() <= 0)
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)46, "Ui预览图:spineArray为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PlotController.Instance.PlotViewManager.RunWithPlotSubtitleView("PlaySpineAnimInArray", (PlotSubtitleView view) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			view.PlaySonUiSpineInArray(spineArray);
			return UniTask.CompletedTask;
		});
	}

	public void CloseSpineAnimation(string str)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		PlotController.Instance.PlotViewManager.RunWithPlotSubtitleView("CloseSpineAnimation", (PlotSubtitleView view) =>
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			view.CloseSpineAnimation(str);
			return UniTask.CompletedTask;
		});
	}

	public void CloseSpineAnimationInArray(TArray<string> stringArray)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		if (stringArray.Num() <= 0)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "Ui预览图:未填入数组，关闭失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		PlotController.Instance.PlotViewManager.RunWithPlotSubtitleView("CloseSpineAnimationInArray", (PlotSubtitleView view) =>
		{
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			for (int i = 0; i < stringArray.Num(); i++)
			{
				view.CloseSpineAnimation(stringArray.Get(i));
			}
			return UniTask.CompletedTask;
		});
	}

	public void AdditionSeqPlay(ULevelSequence levelSequence, FName componentName, FName boneName, int frame)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("levelSequence", levelSequence);
		buffer[1] = ("boneName", boneName);
		buffer[2] = ("frame", frame);
		instance.Info((ELogModule)115, (ELogAuthor)46, "[额外Seq播放]AdditionSeqPlay:", (ReadOnlySpan<(string, object)>)buffer);
		AdditionGenerateDirector(levelSequence, componentName, boneName, frame);
	}

	public void AdditionSeqEnd()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[额外Seq播放]AdditionSeqEnd:", new ReadOnlySpan<(string, object)>(("levelSequence", (object)Model.AdditionSeqDirector)));
		if (Model.AdditionSeqDirector == null || Model.AdditionSeqDirector.SequencePlayer == null)
		{
			return;
		}
		ALevelSequenceActor? curLevelSeqActor = Model.CurLevelSeqActor;
		TArray<UObject> val = ((curLevelSeqActor != null) ? curLevelSeqActor.GetBindingByTag(new FName("Dart"), true) : null);
		if (val != null)
		{
			for (int i = 0; i < val.Num(); i++)
			{
				UObject val2 = val.Get(i);
				AActor val3 = (AActor)(object)((val2 is AActor) ? val2 : null);
				if (val3 != null && UObjectGlobals.GetWorld((UObject)(object)val3) != null)
				{
					val3.K2_DetachFromActor((EDetachmentRule)0, (EDetachmentRule)0, (EDetachmentRule)0);
				}
			}
		}
		RemoveDirector();
	}

	private void RemoveDirector()
	{
		ALevelSequenceActor additionSeqDirector = Model.AdditionSeqDirector;
		if (additionSeqDirector != null && ((UnrealObject)additionSeqDirector).IsValid())
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[额外Seq播放]AdditionGenerateDirector 销毁", default(ReadOnlySpan<(string, object)>));
			ActorSystem.Instance.Put("AdditionSeqEnd", (AActor)(object)additionSeqDirector, (TClearFunction)null);
			Model.AdditionSeqDirector = null;
		}
	}

	private void AdditionGenerateDirector(ULevelSequence levelSequence, FName componentName, FName boneName, int frame = 0)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Expected Obj, but got Unknown
		//IL_0108: Expected Obj, but got Unknown
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Expected Obj, but got Unknown
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0226: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0255: Unknown result type (might be due to invalid IL or missing references)
		//IL_025a: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		FMovieSceneSequencePlaybackSettings val = new FMovieSceneSequencePlaybackSettings();
		val.bDisableMovementInput = false;
		val.bDisableLookAtInput = false;
		if (Model.AdditionSeqDirector != null)
		{
			if (Model.AdditionSeqDirector.GetSequence() != levelSequence)
			{
				AdditionSeqEnd();
				Model.AdditionSeqDirector = ActorSystem.Instance.Spawn<ALevelSequenceActor>(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null);
			}
		}
		else
		{
			Model.AdditionSeqDirector = ActorSystem.Instance.Spawn<ALevelSequenceActor>(ALevelSequenceActor.StaticClass(), new FTransformDouble(), (AActor)null);
		}
		ULevelSequencePlayer sequencePlayer = Model.AdditionSeqDirector.SequencePlayer;
		if (sequencePlayer == null || !((UnrealObject)sequencePlayer).IsValid())
		{
			Log.Instance.Error((ELogModule)115, (ELogAuthor)46, "[额外Seq播放]AdditionGenerateDirector 没找到Player", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Model.AdditionSeqDirector.PlaybackSettings = val;
		Model.AdditionSeqDirector.SetSequence(levelSequence);
		((UMovieSceneSequencePlayer)sequencePlayer).Play();
		((UMovieSceneSequencePlayer)sequencePlayer).SetPlaybackPosition(new FMovieSceneSequencePlaybackParams
		{
			Frame = new FFrameTime
			{
				FrameNumber = new FFrameNumber
				{
					Value = frame
				}
			},
			PositionType = (EMovieScenePositionType)0,
			UpdateMethod = (EUpdatePositionMethod)0
		});
		TArray<UObject> bindingByTag = Model.AdditionSeqDirector.GetBindingByTag(new FName("Target"), true);
		if (bindingByTag.Num() <= 0)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[额外Seq播放]AdditionGenerateDirector 获取绑定目标 Target", default(ReadOnlySpan<(string, object)>));
			ULevelSequencePlayer sequencePlayer2 = Model.AdditionSeqDirector.SequencePlayer;
			if (sequencePlayer2 != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer2).Stop();
			}
			return;
		}
		UObject val2 = bindingByTag.Get(0);
		AActor val3 = (AActor)(object)((val2 is AActor) ? val2 : null);
		ALevelSequenceActor? curLevelSeqActor = Model.CurLevelSeqActor;
		TArray<UObject> val4 = ((curLevelSeqActor != null) ? curLevelSeqActor.GetBindingByTag(new FName("Dart"), true) : null);
		if (val4 == null || val4.Num() <= 0)
		{
			Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[额外Seq播放]AdditionGenerateDirector 获取不到要绑定的物品 Dart", default(ReadOnlySpan<(string, object)>));
			ULevelSequencePlayer sequencePlayer3 = Model.AdditionSeqDirector.SequencePlayer;
			if (sequencePlayer3 != null)
			{
				((UMovieSceneSequencePlayer)sequencePlayer3).Stop();
			}
			return;
		}
		for (int i = 0; i < val4.Num(); i++)
		{
			UObject val5 = val4.Get(i);
			if (val5 == null)
			{
				continue;
			}
			AActor val6 = (AActor)(object)((val5 is AActor) ? val5 : null);
			if (val6 == null)
			{
				continue;
			}
			if (UObjectGlobals.GetWorld((UObject)(object)val6) != null)
			{
				TArray<UActorComponent> val7 = val3.K2_GetComponentsByClass(TSubclassOf<UActorComponent>.op_Implicit(USkeletalMeshComponent.StaticClass()));
				USkeletalMeshComponent val8 = null;
				for (int j = 0; j < val7.Num(); j++)
				{
					UActorComponent val9 = val7.Get(j);
					USkeletalMeshComponent val10 = (USkeletalMeshComponent)(object)((val9 is USkeletalMeshComponent) ? val9 : null);
					if (val10 != null && ((UnrealUObject)val10).GetFName() == componentName)
					{
						Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[额外Seq播放]找到了skeletalComp", new ReadOnlySpan<(string, object)>(("skeletalCompName", (object)val10)));
						val8 = val10;
						break;
					}
				}
				if (val8 != null)
				{
					val6.K2_AttachToComponent((USceneComponent)(object)val8, boneName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)1, false, true);
				}
				else
				{
					val6.K2_AttachToActor(val3, boneName, (EAttachmentRule)0, (EAttachmentRule)0, (EAttachmentRule)1, false, true);
				}
			}
			else
			{
				Log.Instance.Info((ELogModule)115, (ELogAuthor)46, "[额外Seq播放]AdditionGenerateDirector actor NotValid", default(ReadOnlySpan<(string, object)>));
			}
		}
	}
}
