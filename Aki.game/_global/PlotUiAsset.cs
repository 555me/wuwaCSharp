using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class PlotUiAsset
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass14_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CLoadAsync_003Eb__1_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public _003C_003Ec__DisplayClass14_0 _003C_003E4__this;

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
				_003C_003Ec__DisplayClass14_0 CS_0024_003C_003E8__locals1 = _003C_003E4__this;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = PlotController.Instance.PlotViewManager.RunWithPlotSubtitleView("PreloadPlotUiAsset", [AsyncStateMachine(typeof(_003C_003CLoadAsync_003Eb__3_003Ed))] (PlotSubtitleView view) =>
						{
							//IL_0002: Unknown result type (might be due to invalid IL or missing references)
							//IL_0007: Unknown result type (might be due to invalid IL or missing references)
							//IL_0039: Unknown result type (might be due to invalid IL or missing references)
							_003C_003CLoadAsync_003Eb__3_003Ed obj = default;
							obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
							obj._003C_003E4__this = CS_0024_003C_003E8__locals1;
							obj.view = view;
							obj._003C_003E1__state = -1;
							obj._003C_003Et__builder.Start<_003C_003CLoadAsync_003Eb__3_003Ed>(ref obj);
							return obj._003C_003Et__builder.Task;
						}).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003C_003CLoadAsync_003Eb__1_003Ed>(ref val, ref this);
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
		private struct _003C_003CLoadAsync_003Eb__3_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder<object> _003C_003Et__builder;

			public PlotSubtitleView view;

			public _003C_003Ec__DisplayClass14_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0057: Unknown result type (might be due to invalid IL or missing references)
				//IL_005c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0063: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0027: Unknown result type (might be due to invalid IL or missing references)
				//IL_002c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				//IL_0041: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass14_0 obj = _003C_003E4__this;
				object result;
				try
				{
					Awaiter val2;
					if (num != 0)
					{
						UniTask val = view.PrePreloadOpenBackgroundUi(obj.preloadUi);
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CLoadAsync_003Eb__3_003Ed>(ref val2, ref this);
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

		public UniTaskCompletionSource promisePlotUi;

		public List<string> preloadUiArray;

		public List<string> preloadUi;

		public Func<PlotSubtitleView, UniTask<object?>> _003C_003E9__3;

		internal void _003CLoadAsync_003Eb__0(bool success)
		{
			if (!success)
			{
				promisePlotUi.TrySetResult();
				return;
			}
			int pendingAssetCount = preloadUiArray.Count;
			if (pendingAssetCount == 0)
			{
				promisePlotUi.TrySetResult();
				return;
			}
			foreach (string item in preloadUiArray)
			{
				PreloadModelNew.Instance.PlotAssetManager.GetAsset<BP_SequenceData_C>(item, (Action<BP_SequenceData_C?, string>)((BP_SequenceData_C? asset, string _) =>
				{
					//IL_0025: Unknown result type (might be due to invalid IL or missing references)
					//IL_002a: Unknown result type (might be due to invalid IL or missing references)
					if (asset?.GeneratedData?.PreloadUiArray != null)
					{
						Enumerator<string> enumerator2 = asset.GeneratedData.PreloadUiArray.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								string current2 = enumerator2.Current;
								preloadUi.Add(current2);
							}
						}
						finally
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					if (--pendingAssetCount == 0)
					{
						promisePlotUi.TrySetResult();
					}
				}));
			}
		}

		[AsyncStateMachine(typeof(_003C_003CLoadAsync_003Eb__1_003Ed))]
		internal UniTask _003CLoadAsync_003Eb__1()
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CLoadAsync_003Eb__1_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CLoadAsync_003Eb__1_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}

		[AsyncStateMachine(typeof(_003C_003CLoadAsync_003Eb__3_003Ed))]
		internal UniTask<object?> _003CLoadAsync_003Eb__3(PlotSubtitleView view)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CLoadAsync_003Eb__3_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<object>.Create();
			obj._003C_003E4__this = this;
			obj.view = view;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CLoadAsync_003Eb__3_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotUiAsset _003C_003E4__this;

		private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

		private PlotAssetExtra _003CextraData_003E5__2;

		private List<UniTask> _003Cpromises_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0327: Unknown result type (might be due to invalid IL or missing references)
			//IL_032c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_039b: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0375: Unknown result type (might be due to invalid IL or missing references)
			//IL_037a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_013f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Invalid comparison between Unknown and I4
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Invalid comparison between Unknown and I4
			//IL_0282: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Expected Obj, but got Unknown
			//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_030c: Unknown result type (might be due to invalid IL or missing references)
			//IL_030e: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a2: Invalid comparison between Unknown and I4
			int num = _003C_003E1__state;
			PlotUiAsset plotUiAsset = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0343;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0405;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass14_0();
				UniTask val4;
				if (!plotUiAsset.IsPlotUiAssetLoading)
				{
					plotUiAsset.IsPlotUiAssetLoading = true;
					string flowListName = plotUiAsset.FlowListName;
					int flowId = plotUiAsset.FlowId;
					int stateId = plotUiAsset.StateId;
					List<ActionInfo> flowStateActions = FlowConfig.Instance.GetFlowStateActions(flowListName, flowId, stateId);
					if (flowStateActions == null)
					{
						plotUiAsset.IsPlotUiAssetLoading = false;
						plotUiAsset.IsPlotUiAssetLoaded = true;
						plotUiAsset.LoadPromise.SetResult();
					}
					else
					{
						bool flag = false;
						_003C_003E8__1.preloadUiArray = new List<string>();
						string text = $"{flowListName},{flowId},{stateId}";
						_003CextraData_003E5__2 = new PlotAssetExtra(text);
						EUiViewName? eUiViewName = null;
						bool flag2 = true;
						List<ActionInfo>.Enumerator enumerator = flowStateActions.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								ActionInfo current = enumerator.Current;
								if (flag2 && (int)current.Name == 81)
								{
									ActionParams val2 = current.Params;
									SetPlotMode plotMode = (SetPlotMode)(object)((val2 is SetPlotMode) ? val2 : null);
									eUiViewName = PlotModel.Instance.PlotConfig.GetPlotViewNameByMode(plotMode);
									flag = true;
								}
								flag2 = false;
								if ((int)current.Name != 87)
								{
									continue;
								}
								ActionParams val3 = current.Params;
								ActionParams obj = ((val3 is ShowTalk) ? val3 : null);
								string sequenceDataAsset = ((ShowTalk)obj).SequenceDataAsset;
								if (!string.IsNullOrEmpty(sequenceDataAsset))
								{
									_003C_003E8__1.preloadUiArray.Add(sequenceDataAsset);
								}
								List<ITalkItem>.Enumerator enumerator2 = ((ShowTalk)obj).TalkItems.GetEnumerator();
								try
								{
									while (enumerator2.MoveNext())
									{
										ITalkItem current2 = enumerator2.Current;
										if ((int)current2.Type.GetValueOrDefault() == 4)
										{
											_003CextraData_003E5__2.QteIds.Add(((ITalkItemQte)((current2 is ITalkItemQte) ? current2 : null)).QteId);
										}
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
									}
								}
								flag = true;
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						if (!flag)
						{
							plotUiAsset.IsPlotUiAssetLoading = false;
							plotUiAsset.IsPlotUiAssetLoaded = true;
							plotUiAsset.LoadPromise.SetResult();
						}
						else
						{
							if (eUiViewName.HasValue)
							{
								_003Cpromises_003E5__3 = new List<UniTask>();
								_003C_003E8__1.promisePlotUi = new UniTaskCompletionSource();
								_003C_003E8__1.preloadUi = new List<string>();
								PlotController.Instance.PlotViewManager.OpenPlotView(eUiViewName.Value, (bool success) =>
								{
									_003C_003Ec__DisplayClass14_0 obj2 = _003C_003E8__1;
									if (!success)
									{
										_003C_003E8__1.promisePlotUi.TrySetResult();
									}
									else
									{
										int pendingAssetCount = _003C_003E8__1.preloadUiArray.Count;
										if (pendingAssetCount != 0)
										{
											foreach (string item in _003C_003E8__1.preloadUiArray)
											{
												PreloadModelNew.Instance.PlotAssetManager.GetAsset<BP_SequenceData_C>(item, (Action<BP_SequenceData_C?, string>)((BP_SequenceData_C? asset, string _) =>
												{
													//IL_0025: Unknown result type (might be due to invalid IL or missing references)
													//IL_002a: Unknown result type (might be due to invalid IL or missing references)
													if (asset?.GeneratedData?.PreloadUiArray != null)
													{
														Enumerator<string> enumerator5 = asset.GeneratedData.PreloadUiArray.GetEnumerator();
														try
														{
															while (enumerator5.MoveNext())
															{
																string current5 = enumerator5.Current;
																obj2.preloadUi.Add(current5);
															}
														}
														finally
														{
															((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
														}
													}
													if (--pendingAssetCount == 0)
													{
														obj2.promisePlotUi.TrySetResult();
													}
												}));
											}
											return;
										}
										_003C_003E8__1.promisePlotUi.TrySetResult();
									}
								}, new UiParam
								{
									DisableAnim = true
								});
								val4 = _003C_003E8__1.promisePlotUi.Task;
								val = val4.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadAsync_003Ed__14>(ref val, ref this);
									return;
								}
								goto IL_0343;
							}
							Log.Instance.Warn((ELogModule)25, (ELogAuthor)75, "[预加载][Plot] 不支持ui预加载的PlotMode", new ReadOnlySpan<(string, object)>(("Plot", (object)text)));
							plotUiAsset.IsPlotUiAssetLoading = false;
							plotUiAsset.IsPlotUiAssetLoaded = true;
							plotUiAsset.LoadPromise.SetResult();
						}
					}
				}
				goto end_IL_000e;
				IL_0343:
				val.GetResult();
				if (_003CextraData_003E5__2.QteIds.Count > 0)
				{
					_003Cpromises_003E5__3.Add(UniTask<bool>.op_Implicit(CommonQteController.Instance.PreloadQteRes(_003CextraData_003E5__2.QteIds)));
				}
				_003Cpromises_003E5__3.Add(UniTask.Create((Func<UniTask>)([AsyncStateMachine(typeof(_003C_003Ec__DisplayClass14_0._003C_003CLoadAsync_003Eb__1_003Ed))] () =>
				{
					//IL_0002: Unknown result type (might be due to invalid IL or missing references)
					//IL_0007: Unknown result type (might be due to invalid IL or missing references)
					//IL_0031: Unknown result type (might be due to invalid IL or missing references)
					_003C_003Ec__DisplayClass14_0._003C_003CLoadAsync_003Eb__1_003Ed obj2 = default;
					obj2._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
					obj2._003C_003E4__this = _003C_003E8__1;
					obj2._003C_003E1__state = -1;
					obj2._003C_003Et__builder.Start<_003C_003Ec__DisplayClass14_0._003C_003CLoadAsync_003Eb__1_003Ed>(ref obj2);
					return obj2._003C_003Et__builder.Task;
				})));
				val4 = UniTask.WhenAll((IEnumerable<UniTask>)_003Cpromises_003E5__3);
				val = val4.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0405;
				IL_0405:
				val.GetResult();
				List<int>.Enumerator enumerator3 = _003CextraData_003E5__2.QteIds.GetEnumerator();
				try
				{
					while (enumerator3.MoveNext())
					{
						int current3 = enumerator3.Current;
						plotUiAsset.QteIdSet.Add(current3);
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
					}
				}
				plotUiAsset.IsPlotUiAssetLoading = false;
				plotUiAsset.IsPlotUiAssetLoaded = true;
				plotUiAsset.LoadPromise.SetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003CextraData_003E5__2 = null;
				_003Cpromises_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003CextraData_003E5__2 = null;
			_003Cpromises_003E5__3 = null;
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
	private struct _003CWaitForLoadAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PlotUiAsset _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PlotUiAsset plotUiAsset = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_007f;
				}
				if (!plotUiAsset.IsPlotUiAssetLoaded && plotUiAsset.LoadPromise != null)
				{
					UniTask promise = plotUiAsset.LoadPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForLoadAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_007f;
				}
				goto end_IL_000e;
				IL_007f:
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

	private bool IsPlotUiAssetLoading;

	private bool IsPlotUiAssetLoaded;

	private readonly CustomPromise? LoadPromise;

	private readonly HashSet<int> QteIdSet = new HashSet<int>();

	private string FlowListName;

	private int FlowId;

	private int StateId;

	public PlotUiAsset(string FlowListName, int FlowId, int StateId)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		this.FlowListName = FlowListName;
		this.FlowId = FlowId;
		this.StateId = StateId;
		LoadPromise = new CustomPromise();
	}

	public bool IsLoading()
	{
		if (IsPlotUiAssetLoading)
		{
			return !IsPlotUiAssetLoaded;
		}
		return false;
	}

	public bool IsFinished()
	{
		return IsPlotUiAssetLoaded;
	}

	public List<int> GetPreloadQteIds()
	{
		return new List<int>(QteIdSet);
	}

	public bool HasPreloadQte(List<int> qteIds)
	{
		foreach (int qteId in qteIds)
		{
			if (!QteIdSet.Contains(qteId))
			{
				return false;
			}
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CWaitForLoadAsync_003Ed__12))]
	public UniTask WaitForLoadAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForLoadAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForLoadAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Clear()
	{
		IsPlotUiAssetLoaded = false;
		IsPlotUiAssetLoading = false;
		QteIdSet.Clear();
	}

	[AsyncStateMachine(typeof(_003CLoadAsync_003Ed__14))]
	public UniTask LoadAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
