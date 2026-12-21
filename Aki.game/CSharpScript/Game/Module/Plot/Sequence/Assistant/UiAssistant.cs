using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.Sequence.Qte;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Plot.Sequence.Assistant;

public class UiAssistant : SeqBaseAssistant
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass33_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPreloadUi_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass33_0 _003C_003E4__this;

			private Awaiter<bool> _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0079: Unknown result type (might be due to invalid IL or missing references)
				//IL_007e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0085: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_0045: Unknown result type (might be due to invalid IL or missing references)
				//IL_0049: Unknown result type (might be due to invalid IL or missing references)
				//IL_004e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_0063: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals1 = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = PlotController.Instance.PlotViewManager.RunWithPlotSubtitleView("PreloadOpenBackgroundUi", [AsyncStateMachine(typeof(_003C_003CPreloadUi_003Eb__2_003Ed))] (PlotSubtitleView view) =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0039: Unknown result type (might be due to invalid IL or missing references)
							_003C_003CPreloadUi_003Eb__2_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
							obj._003C_003E4__this = CS_0024_003C_003E8__locals1;
							obj.view = view;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003CPreloadUi_003Eb__2_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						}).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CPreloadUi_003Eb__1_003Ed>(ref val, ref this);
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
		private struct _003C_003CPreloadUi_003Eb__2_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public PlotSubtitleView view;

			public _003C_003Ec__DisplayClass33_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_006a: Unknown result type (might be due to invalid IL or missing references)
				//IL_006f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0076: Unknown result type (might be due to invalid IL or missing references)
				//IL_0032: Unknown result type (might be due to invalid IL or missing references)
				//IL_0037: Unknown result type (might be due to invalid IL or missing references)
				//IL_003a: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0053: Unknown result type (might be due to invalid IL or missing references)
				//IL_0054: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass33_0 obj = _003C_003E4__this;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = view.PreloadOpenBackgroundUi(obj._003C_003E4__this.Model.SequenceData.GeneratedData.PreloadUiArray);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPreloadUi_003Eb__2_003Ed>(ref val2, ref this);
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

		public CustomPromise<bool> promise;

		public UiAssistant _003C_003E4__this;

		public Func<PlotSubtitleView, UniTask> _003C_003E9__2;

		[AsyncStateMachine(typeof(_003C_003CPreloadUi_003Eb__1_003Ed))]
		internal UniTask _003CPreloadUi_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPreloadUi_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPreloadUi_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CPreloadUi_003Eb__2_003Ed))]
		internal UniTask _003CPreloadUi_003Eb__2(PlotSubtitleView view)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPreloadUi_003Eb__2_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.view = view;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPreloadUi_003Eb__2_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CHandlePlotSubtitleEnd_003Ed__27 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int id;

		public bool isSkip;

		public UiAssistant _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiAssistant uiAssistant = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ff;
				}
				if (FlowController.Instance.FlowSequence.OnSubtitleEnd(id))
				{
					PlotController.Instance.PlotViewManager.OnSubmitSubtitle();
					CustomPromise? subtitleActionPromise = FlowController.Instance.FlowSequence.SubtitleActionPromise;
					Nullable val2 = ((subtitleActionPromise != null) ? new Nullable(subtitleActionPromise.Promise) : ((Nullable)null));
					if (val2.HasValue)
					{
						SequenceController.Instance.PauseSequence("Action");
						PlotController.Instance.PlotViewManager.HandleSeqSubtitleEnd(id, isSkip);
						UniTask value = val2.Value;
						val = value.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandlePlotSubtitleEnd_003Ed__27>(ref val, ref this);
							return;
						}
						goto IL_00ff;
					}
					PlotController.Instance.PlotViewManager.HandleSeqSubtitleEnd(id, isSkip);
				}
				goto end_IL_000e;
				IL_00ff:
				val.GetResult();
				if (uiAssistant.Model.IsPlaying)
				{
					SequenceController.Instance.ResumeSequence("Action");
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
	private struct _003CHandleSelectedOption_003Ed__28 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiAssistant _003C_003E4__this;

		public int talkItemId;

		public int inOption;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_017f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_0149: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_0169: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiAssistant uiAssistant = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask value;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_019b;
					}
					UniTaskExtensions.Forget(uiAssistant.HandlePlotSubtitleEnd(talkItemId, isSkip: true));
					SequenceController.Instance.PauseSequence("Option");
					PlotController.Instance.PlotViewManager.HandlePlotOptionSelected(inOption);
					CustomPromise? subtitleActionPromise = FlowController.Instance.FlowSequence.SubtitleActionPromise;
					Nullable val2 = ((subtitleActionPromise != null) ? new Nullable(subtitleActionPromise.Promise) : ((Nullable)null));
					if (!val2.HasValue)
					{
						goto IL_00e7;
					}
					value = val2.Value;
					val = value.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleSelectedOption_003Ed__28>(ref val, ref this);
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
				goto IL_00e7;
				IL_00e7:
				if (uiAssistant.Model.IsPlaying)
				{
					FlowController.Instance.FlowSequence.OnSelectOption(inOption);
					CustomPromise? optionActionPromise = FlowController.Instance.FlowSequence.OptionActionPromise;
					Nullable val3 = ((optionActionPromise != null) ? new Nullable(optionActionPromise.Promise) : ((Nullable)null));
					if (val3.HasValue)
					{
						value = val3.Value;
						val = value.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleSelectedOption_003Ed__28>(ref val, ref this);
							return;
						}
						goto IL_019b;
					}
					goto IL_01a2;
				}
				goto end_IL_000e;
				IL_019b:
				val.GetResult();
				goto IL_01a2;
				IL_01a2:
				if (uiAssistant.Model.IsPlaying)
				{
					SequenceController.Instance.ResumeSequence("Option");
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
	private struct _003CLoadPromise_003Ed__9 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UiAssistant _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiAssistant uiAssistant = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c0;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0131;
				}
				if (!uiAssistant.Model.SkipUiWaiting)
				{
					uiAssistant.Promise = new CustomPromise<bool>();
					PlotController.Instance.WaitViewCallback(uiAssistant.OnViewDone);
					if (uiAssistant.Promise != null)
					{
						val = uiAssistant.Promise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CLoadPromise_003Ed__9>(ref val, ref this);
							return;
						}
						goto IL_00c0;
					}
					goto IL_00c8;
				}
				PlotController.Instance.CreateAspectTransformView();
				result = true;
				goto end_IL_000e;
				IL_0138:
				result = true;
				goto end_IL_000e;
				IL_0131:
				val2.GetResult();
				goto IL_0138;
				IL_00c8:
				if (uiAssistant.Model.IsSeamless)
				{
					UniTask val3 = PlotController.Instance.CreateAspectTransformView();
					val2 = val3.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadPromise_003Ed__9>(ref val2, ref this);
						return;
					}
					goto IL_0131;
				}
				goto IL_0138;
				IL_00c0:
				val.GetResult();
				goto IL_00c8;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPreloadQte_003Ed__32 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public UiAssistant _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			UiAssistant uiAssistant = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0088;
				}
				List<int> allQteIds = uiAssistant.GetAllQteIds();
				if (!PreloadModelNew.Instance.PlotUiAssetManager.HasPreloadQte(allQteIds))
				{
					val = CommonQteController.Instance.PreloadQteRes(allQteIds).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreloadQte_003Ed__32>(ref val, ref this);
						return;
					}
					goto IL_0088;
				}
				goto end_IL_000e;
				IL_0088:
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

	private const string SUBTITLE_ACTION_PAUSE = "Action";

	private const string OPTION_ACTION_PAUSE = "Option";

	public Event<ESequenceEventName> Event = new Event<ESequenceEventName>();

	private readonly Queue<CacheDialogueData> CacheDialogueQueue = new Queue<CacheDialogueData>(4);

	private bool SubtitleEventRegistered;

	private readonly QteManger QteManger = new QteManger();

	private readonly SequenceQteManager SequenceQteManger = new SequenceQteManager();

	private Dictionary<int, int> PendingOptionResult => SequenceQteManger.PendingOptionResult;

	[AsyncStateMachine(typeof(_003CLoadPromise_003Ed__9))]
	public override UniTask<bool> LoadPromise()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadPromise_003Ed__9 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadPromise_003Ed__9>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnViewDone(bool result)
	{
		Promise?.SetResult(result);
		Promise = null;
	}

	public override void PreAllPlay(Action<bool>? callback = null)
	{
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (Model.IsSubtitleUiUse)
		{
			AddDialogueEvent();
		}
		PlotController.Instance.PlotViewManager.PlotDoingTextShow(Model.SequenceData.标识为演出制作中);
		switch (LanguageSystem.Instance.PackageAudio)
		{
		case "zh":
			Model.CurLanguageAudio = (ELanguageAudio)1;
			break;
		case "ja":
			Model.CurLanguageAudio = (ELanguageAudio)3;
			break;
		case "ko":
			Model.CurLanguageAudio = (ELanguageAudio)4;
			break;
		case "en":
			Model.CurLanguageAudio = (ELanguageAudio)2;
			break;
		default:
			Model.CurLanguageAudio = (ELanguageAudio)0;
			break;
		}
		SequenceQteManger.Init();
	}

	public override void EachStop()
	{
		PlotController.Instance.PlotViewManager.HandleSubSequenceStop();
	}

	public override void AllStop(Action<bool>? callback = null)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (Model.GetLastFadeEnd())
		{
			PlotModel.Instance.IsFadeIn = true;
			LevelLoadingController.Instance.OpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "Plot_LastFadeEnd", null, 0, LevelLoadingController.Instance.CameraFade.ColorSearch());
		}
	}

	public override void End()
	{
		List<int> allQteIds = GetAllQteIds();
		if (Model.IsSubtitleUiUse)
		{
			RemoveDialogueEvent();
		}
		PlotController.Instance.RemoveViewCallback(OnViewDone);
		QteManger.StopQte();
		SequenceQteManger.Clear();
		if (Promise != null)
		{
			Promise.SetResult(false);
			Promise = null;
		}
		CommonQteController.Instance.ClearPreloadQteRes(allQteIds);
		if (!FlowController.Instance.CollectSeamlessFinalize(ESeamlessFinalizeFlag.UiRemoveAspectView))
		{
			bool flag = UiManager.Instance.IsViewOpen(EUiViewName.VideoView);
			FlowContext currentContext = FlowController.Instance.GetCurrentContext();
			if (flag && currentContext != null)
			{
				currentContext.AddDeferredFinalizeFlag(ESeamlessFinalizeFlag.UiRemoveAspectView);
			}
			else if (!flag)
			{
				PlotController.Instance.RemoveAspectTransformView();
			}
		}
	}

	private void AddDialogueEvent()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		if (!SubtitleEventRegistered)
		{
			SubtitleEventRegistered = true;
			UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UMovieSceneDialogueSubsystem.StaticClass()));
			UWorldSubsystem obj = ((subsystem is UMovieSceneDialogueSubsystem) ? subsystem : null);
			UMovieSceneQteManager qteManager = ((UMovieSceneDialogueSubsystem)obj).GetQteManager();
			((UMovieSceneDialogueSubsystem)obj).OnShowDialogueWithUnison.Add((FOnDialogueWithUnisonEvent_ScriptDelegate)OnShowDialogue);
			qteManager.OnQteStart.Add((Action<FMovieSceneQteEventParam>)OnQteStart);
			qteManager.OnQteAnimEnd.Add((Action<int>)OnQteAnimEnd);
			qteManager.OnQteSectionEnd.Add((Action<int>)OnQteSectionEnd);
		}
	}

	private void RemoveDialogueEvent()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		if (SubtitleEventRegistered)
		{
			SubtitleEventRegistered = false;
			UWorldSubsystem subsystem = UKuroRenderingRuntimeBPPluginBPLibrary.GetSubsystem((UObject)(object)GlobalData.World, TSubclassOf<UWorldSubsystem>.op_Implicit(UMovieSceneDialogueSubsystem.StaticClass()));
			UWorldSubsystem obj = ((subsystem is UMovieSceneDialogueSubsystem) ? subsystem : null);
			UMovieSceneQteManager qteManager = ((UMovieSceneDialogueSubsystem)obj).GetQteManager();
			((UMovieSceneDialogueSubsystem)obj).OnShowDialogueWithUnison.Remove((FOnDialogueWithUnisonEvent_ScriptDelegate)OnShowDialogue);
			qteManager.OnQteStart.Remove((Action<FMovieSceneQteEventParam>)OnQteStart);
			qteManager.OnQteAnimEnd.Remove((Action<int>)OnQteAnimEnd);
			qteManager.OnQteSectionEnd.Remove((Action<int>)OnQteSectionEnd);
		}
	}

	public void OnQteStart(FMovieSceneQteEventParam param)
	{
		if (Model.State != ESequenceState.Playing)
		{
			SequenceQteManger.EnqueueQteRelease(param.QteId);
		}
		else
		{
			SequenceQteManger.EnqueueQteStart(param);
		}
	}

	public void OnQteAnimEnd(int qteId)
	{
		if (Model.State == ESequenceState.Playing)
		{
			SequenceQteManger.EnqueueQteAnimEnd(qteId);
		}
	}

	public void OnQteSectionEnd(int qteId)
	{
		if (Model.State == ESequenceState.Playing)
		{
			SequenceQteManger.EnqueueQteSectionEnd(qteId);
		}
	}

	public void OnShowDialogue(bool bShow, in FText dialogueId, int guardTime, int audioDelay, int audioTransitionDuration, ELanguageAudio languageAudio, int autoPlayDelay, in TArray<int> unisonIdList)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (Model.State == ESequenceState.Playing)
		{
			float guardTime2 = (float)guardTime / 0.03f;
			CacheDialogueQueue.Push(new CacheDialogueData(bShow, ((object)dialogueId).ToString(), guardTime2, audioDelay, audioTransitionDuration, languageAudio, autoPlayDelay, unisonIdList));
		}
	}

	public void TriggerAllSubtitle()
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (Model.IsPaused == true)
		{
			return;
		}
		while (CacheDialogueQueue.Size > 0)
		{
			CacheDialogueData cacheDialogueData = CacheDialogueQueue.Pop();
			if (cacheDialogueData != null)
			{
				HandleSequenceDialog(cacheDialogueData.Show, cacheDialogueData.DialogueId, cacheDialogueData.GuardTime, cacheDialogueData.AudioDelay, cacheDialogueData.AudioTransitionDuration, cacheDialogueData.LanguageAudio, cacheDialogueData.AutoPlayDelay, cacheDialogueData.UnisonIdList);
			}
		}
	}

	private void HandleSequenceDialog(bool isShow, string id, float guardTime, float audioDelay, float audioTransitionDuration, ELanguageAudio languageAudio, float autoPlayDelay, TArray<int>? unisonIdList)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		if ((int)languageAudio == 0 || languageAudio == Model.CurLanguageAudio)
		{
			if (isShow)
			{
				TriggerSubtitle(id, guardTime, audioDelay, audioTransitionDuration, autoPlayDelay, unisonIdList);
			}
			else
			{
				TriggerSubtitleEnd(id);
			}
		}
	}

	private void TriggerSubtitle(string id, float guardTime, float audioDelay, float audioTransitionDuration, float autoPlayDelay, TArray<int>? unisonIdList)
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Invalid comparison between Unknown and I4
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Invalid comparison between Unknown and I4
		if (id == "None")
		{
			return;
		}
		int talkId = int.Parse(id);
		ITalkItem val = FlowController.Instance.FlowSequence.CreateSubtitleFromTalkItem(talkId);
		if (val == null)
		{
			return;
		}
		if (PendingOptionResult.ContainsKey(val.Id))
		{
			FlowController.Instance.FlowSequence.OnSubtitleStart(val.Id);
			return;
		}
		Nullable type = val.Type;
		if (type.HasValue)
		{
			ETalkItemType valueOrDefault = type.GetValueOrDefault();
			if ((int)valueOrDefault == 4)
			{
				QteManger.HandlePlotQte(val);
				return;
			}
			if ((int)valueOrDefault == 5)
			{
				HandlePlotNoText(val);
				return;
			}
		}
		HandlePlotSubtitle(val, guardTime, audioDelay, audioTransitionDuration, autoPlayDelay, unisonIdList);
	}

	private void TriggerSubtitleEnd(string id)
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Invalid comparison between Unknown and I4
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Invalid comparison between Unknown and I4
		if (id == "None")
		{
			return;
		}
		int num = int.Parse(id);
		ITalkItem val = FlowController.Instance.FlowSequence.CreateSubtitleFromTalkItem(num);
		if (val == null)
		{
			return;
		}
		if (PendingOptionResult.ContainsKey(val.Id))
		{
			int index = PendingOptionResult[val.Id];
			FlowController.Instance.FlowSequence.OnSubtitleEnd(val.Id);
			FlowController.Instance.FlowSequence.OnSelectOption(index);
			return;
		}
		Nullable type = val.Type;
		if (type.HasValue)
		{
			ETalkItemType valueOrDefault = type.GetValueOrDefault();
			if ((int)valueOrDefault == 4)
			{
				QteManger.HandlePlotQteEnd(num);
				return;
			}
			if ((int)valueOrDefault == 5)
			{
				HandlePlotNoTextEnd(num);
				return;
			}
		}
		UniTaskExtensions.Forget(HandlePlotSubtitleEnd(num));
	}

	private void InitSubtitle()
	{
		Model.DefaultGuardTime = PlotModel.Instance.PlotGlobalConfig.GuardTime;
		Model.DefaultAudioDelay = PlotModel.Instance.PlotGlobalConfig.AudioDelay;
		Model.DefaultAudioTransitionDuration = PlotModel.Instance.PlotGlobalConfig.AudioTransitionDuration;
		Model.IsSubtitleConfigInit = true;
	}

	public void HandlePlotSubtitle(ITalkItem inSubtitles, float guardTime, float audioDelay, float audioTransitionDuration, float autoPlayDelay, TArray<int>? unisonIdList)
	{
		if (!Model.IsSubtitleConfigInit)
		{
			InitSubtitle();
		}
		Model.CurSubtitle.Subtitles = inSubtitles;
		if (guardTime < 0f)
		{
			Model.CurSubtitle.GuardTime = 0f;
		}
		else if (guardTime == 0f)
		{
			Model.CurSubtitle.GuardTime = Model.DefaultGuardTime * (float)TimeUtil.Instance.InverseMillisecond;
		}
		else
		{
			Model.CurSubtitle.GuardTime = MathUtils.Instance.Clamp(guardTime, 20f, 180000f);
		}
		if (audioDelay < 0f)
		{
			Model.CurSubtitle.AudioDelay = 0f;
		}
		else if (audioDelay == 0f)
		{
			Model.CurSubtitle.AudioDelay = Model.DefaultAudioDelay * (float)TimeUtil.Instance.InverseMillisecond;
		}
		else
		{
			Model.CurSubtitle.AudioDelay = audioDelay;
		}
		if (audioTransitionDuration < 0f)
		{
			Model.CurSubtitle.AudioTransitionDuration = 0f;
		}
		else if (audioTransitionDuration == 0f)
		{
			Model.CurSubtitle.AudioTransitionDuration = Model.DefaultAudioTransitionDuration * (float)TimeUtil.Instance.InverseMillisecond;
		}
		else
		{
			Model.CurSubtitle.AudioTransitionDuration = audioTransitionDuration;
		}
		if (autoPlayDelay <= 0f)
		{
			Model.CurSubtitle.AutoPlayDelay = 0f;
		}
		else
		{
			Model.CurSubtitle.AutoPlayDelay = autoPlayDelay * (float)TimeUtil.Instance.InverseMillisecond;
		}
		PlotSubtitleConfig curSubtitle = Model.CurSubtitle;
		PlotController.Instance.PlotViewManager.OnUpdateSubtitle(curSubtitle.Subtitles);
		FlowController.Instance.FlowSequence.OnSubtitleStart(curSubtitle.Subtitles.Id);
		PlotController.Instance.PlotViewManager.UpdateSeqSubtitle(curSubtitle);
		string sequenceMouthAnimKey = SequenceMouthAnimUtil.GetSequenceMouthAnimKey(curSubtitle.Subtitles);
		if (sequenceMouthAnimKey != null)
		{
			List<int> sequenceMouthAnimSpeakerIds = SequenceMouthAnimUtil.GetSequenceMouthAnimSpeakerIds(curSubtitle.Subtitles, unisonIdList);
			if (sequenceMouthAnimSpeakerIds.Count > 0)
			{
				SequenceController.Instance.TryApplyMouthAnim(sequenceMouthAnimKey, sequenceMouthAnimSpeakerIds);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CHandlePlotSubtitleEnd_003Ed__27))]
	public UniTask HandlePlotSubtitleEnd(int id, bool isSkip = false)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CHandlePlotSubtitleEnd_003Ed__27 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.id = id;
		obj.isSkip = isSkip;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandlePlotSubtitleEnd_003Ed__27>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CHandleSelectedOption_003Ed__28))]
	public UniTask HandleSelectedOption(int inOption, int talkItemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleSelectedOption_003Ed__28 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.inOption = inOption;
		obj.talkItemId = talkItemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleSelectedOption_003Ed__28>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void HandlePlotNoText(ITalkItem subtitle)
	{
		FlowController.Instance.FlowSequence.OnSubtitleStart(subtitle.Id);
	}

	private void HandlePlotNoTextEnd(int id)
	{
		FlowController.Instance.FlowSequence.OnSubtitleEnd(id);
	}

	private List<int> GetAllQteIds()
	{
		List<int> allQte = FlowController.Instance.FlowSequence.GetAllQte();
		TArray<int> val = Model.SequenceData?.GeneratedData?.QteId;
		if (val != null && val.Num() > 0)
		{
			for (int i = 0; i < val.Num(); i++)
			{
				int item = val.Get(i);
				allQte.Add(item);
			}
		}
		return allQte;
	}

	[AsyncStateMachine(typeof(_003CPreloadQte_003Ed__32))]
	private UniTask PreloadQte()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadQte_003Ed__32 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadQte_003Ed__32>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void PreloadUi(CustomPromise<bool> promise)
	{
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_013d: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		_003C_003Ec__DisplayClass33_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass33_0();
		CS_0024_003C_003E8__locals4.promise = promise;
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		string formatId = PlotModel.Instance.PlotResult.FormatId;
		if (!PlotController.Instance.GetCurrentViewName().HasValue)
		{
			SetResult();
			return;
		}
		if (Model.SequenceData?.GeneratedData?.PreloadUiArray != null)
		{
			BP_SequenceData_C? sequenceData = Model.SequenceData;
			if (sequenceData == null || !(sequenceData.GeneratedData?.PreloadUiArray.Num() <= 0))
			{
				List<UniTask> list = new List<UniTask>();
				if (PreloadModelNew.Instance.PlotUiAssetManager.IsLoading(formatId))
				{
					list.Add(PreloadModelNew.Instance.PlotUiAssetManager.WaitForPlotUiAsset(formatId));
				}
				else
				{
					list.Add(PreloadQte());
					list.Add(UniTask.Create((Func<UniTask>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass33_0._003C_003CPreloadUi_003Eb__1_003Ed))] () =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass33_0._003C_003CPreloadUi_003Eb__1_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass33_0._003C_003CPreloadUi_003Eb__1_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					})));
				}
				if (SequenceModel.Instance.SkipUiWaiting)
				{
					UniTask.WhenAll((IEnumerable<UniTask>)list);
					SetResult();
				}
				else
				{
					UniTaskExtensions.ContinueWith(UniTask.WhenAll((IEnumerable<UniTask>)list), (Action)SetResult);
				}
				return;
			}
		}
		SetResult();
		void SetResult()
		{
			CS_0024_003C_003E8__locals4.promise.SetResult(true);
		}
	}
}
