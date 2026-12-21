using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Action;
using AkiClient.Game.Aki.Sequence.Manager;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.MovieMode;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.Plot.FlowActions;

public class FlowActionSetPlotMode : FlowActionBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass15_0
	{
		[StructLayout(LayoutKind.Auto)]
		private struct _003C_003CPreloadSequenceUiAsync_003Eb__0_003Ed : IAsyncStateMachine
		{
			public int _003C_003E1__state;

			public AsyncUniTaskMethodBuilder _003C_003Et__builder;

			public PlotSubtitleView view;

			public _003C_003Ec__DisplayClass15_0 _003C_003E4__this;

			private Awaiter _003C_003Eu__1;

			private void MoveNext()
			{
				//IL_0056: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Unknown result type (might be due to invalid IL or missing references)
				//IL_0062: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0023: Unknown result type (might be due to invalid IL or missing references)
				//IL_0026: Unknown result type (might be due to invalid IL or missing references)
				//IL_002b: Unknown result type (might be due to invalid IL or missing references)
				//IL_003f: Unknown result type (might be due to invalid IL or missing references)
				//IL_0040: Unknown result type (might be due to invalid IL or missing references)
				int num = _003C_003E1__state;
				_003C_003Ec__DisplayClass15_0 obj = _003C_003E4__this;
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
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003C_003CPreloadSequenceUiAsync_003Eb__0_003Ed>(ref val2, ref this);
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

		public List<string> preloadUi;

		public Action<BP_SequenceData_C?, string> _003C_003E9__1;

		internal void _003CPreloadSequenceUiAsync_003Eb__1(BP_SequenceData_C? asset, string _)
		{
			if (asset?.GeneratedData?.PreloadUiArray == null)
			{
				return;
			}
			foreach (string item in ObjectUtils.ueArrayToArray<string>(asset.GeneratedData.PreloadUiArray))
			{
				preloadUi.Add(item);
			}
		}

		[AsyncStateMachine(typeof(_003C_003CPreloadSequenceUiAsync_003Eb__0_003Ed))]
		internal UniTask _003CPreloadSequenceUiAsync_003Eb__0(PlotSubtitleView view)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			_003C_003CPreloadSequenceUiAsync_003Eb__0_003Ed obj = default;
			obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
			obj._003C_003E4__this = this;
			obj.view = view;
			obj._003C_003E1__state = -1;
			obj._003C_003Et__builder.Start<_003C_003CPreloadSequenceUiAsync_003Eb__0_003Ed>(ref obj);
			return obj._003C_003Et__builder.Task;
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CCheckPosSafe_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlowActionSetPlotMode _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Expected Obj, but got Unknown
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0171: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlowActionSetPlotMode CS_0024_003C_003E8__locals8 = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bf;
				}
				if (!AutoRunModel.Instance.IsInLogicTreeGmMode())
				{
					Vector val2 = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
					if (CS_0024_003C_003E8__locals8.Context?.Pos == null)
					{
						Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "无剧情保底坐标点", new ReadOnlySpan<(string, object)>(("curPos", (object)val2)));
					}
					else
					{
						double num2 = Vector.Dist(val2, CS_0024_003C_003E8__locals8.Context.Pos);
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray3<(string, object)> buffer = default;
						buffer[0] = ("dist", num2);
						buffer[1] = ("cur", val2);
						buffer[2] = ("target", CS_0024_003C_003E8__locals8.Context.Pos);
						instance.Info((ELogModule)115, (ELogAuthor)27, "剧情坐标检查", (ReadOnlySpan<(string, object)>)buffer);
						if (num2 > 3000.0)
						{
							Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "剧情前保底传送 -开始", default(ReadOnlySpan<(string, object)>));
							CS_0024_003C_003E8__locals8.TeleportPromise = new CustomPromise();
							FlowNetworks.RequestSafeTeleport(CS_0024_003C_003E8__locals8.Context.FlowIncId, (bool result) =>
							{
								if (!result)
								{
									CS_0024_003C_003E8__locals8.TeleportPromise.SetResult();
								}
								else
								{
									EventSystem.Instance.Once<TeleportContext>(EEventName.TeleportComplete, CS_0024_003C_003E8__locals8.OnTeleportComplete);
								}
							});
							UniTask promise = CS_0024_003C_003E8__locals8.TeleportPromise.Promise;
							val = promise.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CCheckPosSafe_003Ed__19>(ref val, ref this);
								return;
							}
							goto IL_01bf;
						}
					}
				}
				goto end_IL_000e;
				IL_01bf:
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
	private struct _003CHandleViewAsync_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlowActionSetPlotMode _003C_003E4__this;

		public SetPlotMode inSetPlotMode;

		private UniTask _003CfadeInPromise_003E5__2;

		private bool _003CskipUiWaiting_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0279: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0244: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0117: Unknown result type (might be due to invalid IL or missing references)
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0181: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0217: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0142: Unknown result type (might be due to invalid IL or missing references)
			//IL_0144: Unknown result type (might be due to invalid IL or missing references)
			//IL_029c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_022c: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlowActionSetPlotMode flowActionSetPlotMode = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				UniTask val3;
				UniTask val4;
				switch (num)
				{
				default:
				{
					val2 = flowActionSetPlotMode.WaitFadeIn();
					_003CfadeInPromise_003E5__2 = val2.Preserve();
					_003CskipUiWaiting_003E5__3 = SequenceModel.Instance.SkipUiWaiting;
					IPlotFilmModeConfig filmModeConfig = inSetPlotMode.FilmModeConfig;
					if (filmModeConfig != null && filmModeConfig.IsAdaptFilmAspectRatio == true)
					{
						PlotModel.Instance.HasEnterMovieMode = true;
						val = _003CfadeInPromise_003E5__2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleViewAsync_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_00cf;
					}
					goto IL_0180;
				}
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00cf;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0179;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0203;
				case 3:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_0180:
					val3 = flowActionSetPlotMode.OpenViewAsync();
					if (!_003CskipUiWaiting_003E5__3)
					{
						val2 = UniTask.WhenAll(new UniTask[2] { _003CfadeInPromise_003E5__2, val3 });
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleViewAsync_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_0203;
					}
					val = _003CfadeInPromise_003E5__2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleViewAsync_003Ed__11>(ref val, ref this);
						return;
					}
					break;
					IL_0203:
					val.GetResult();
					goto end_IL_000e;
					IL_0179:
					val.GetResult();
					goto IL_0180;
					IL_00cf:
					val.GetResult();
					val4 = MovieModeController.Instance.EnterMovieMode(new EnterMovieModeParams
					{
						BlendTime = 0f,
						IsBanAdaptation = (GameSettingsManager.Instance.GetCurrentValue(EFunction.FlowAdaptation) != 1)
					});
					if (!_003CskipUiWaiting_003E5__3)
					{
						val = val4.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CHandleViewAsync_003Ed__11>(ref val, ref this);
							return;
						}
						goto IL_0179;
					}
					goto IL_0180;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfadeInPromise_003E5__2 = default;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfadeInPromise_003E5__2 = default;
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
	private struct _003CLoadTypeAsync_003Ed__12 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Expected Obj, but got Unknown
			//IL_0057: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00aa;
				}
				if (!PlotModel.Instance.HasLoadEventType)
				{
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)17), (Action)(() =>
					{
						PlotModel.Instance.HasLoadEventType = true;
						promise.TrySetResult();
					}), "js_undefined");
					UniTask task = promise.Task;
					val = task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CLoadTypeAsync_003Ed__12>(ref val, ref this);
						return;
					}
					goto IL_00aa;
				}
				goto end_IL_0007;
				IL_00aa:
				val.GetResult();
				end_IL_0007:;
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
	private struct _003COpenViewAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlowActionSetPlotMode _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Expected Obj, but got Unknown
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlowActionSetPlotMode flowActionSetPlotMode = _003C_003E4__this;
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
						goto IL_0116;
					}
					UniTaskCompletionSource promise = new UniTaskCompletionSource();
					PlotController.Instance.OpenCurrentPlotView((bool result) =>
					{
						if (!result)
						{
							FlowController.Instance.LogError("剧情打开界面失败", default(ReadOnlySpan<(string, object)>));
						}
						promise.TrySetResult();
					}, flowActionSetPlotMode.Context.UiParam, flowActionSetPlotMode.Context.FlowIncId);
					val2 = promise.Task;
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenViewAsync_003Ed__14>(ref val, ref this);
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
				val2 = flowActionSetPlotMode.PreloadSequenceUiAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COpenViewAsync_003Ed__14>(ref val, ref this);
					return;
				}
				goto IL_0116;
				IL_0116:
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
	private struct _003CPreloadSequenceUiAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlowActionSetPlotMode _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlowActionSetPlotMode flowActionSetPlotMode = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0137;
				}
				_003C_003Ec__DisplayClass15_0 CS_0024_003C_003E8__locals4 = new _003C_003Ec__DisplayClass15_0();
				CS_0024_003C_003E8__locals4.preloadUi = new List<string>();
				if (flowActionSetPlotMode.CacheNeedPreloadUiSequenceData != null)
				{
					List<string>.Enumerator enumerator = flowActionSetPlotMode.CacheNeedPreloadUiSequenceData.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							string current = enumerator.Current;
							PreloadModelNew.Instance.PlotAssetManager.GetAsset<BP_SequenceData_C>(current, (Action<BP_SequenceData_C?, string>)((BP_SequenceData_C? asset, string _) =>
							{
								if (asset?.GeneratedData?.PreloadUiArray == null)
								{
									return;
								}
								foreach (string item in ObjectUtils.ueArrayToArray<string>(asset.GeneratedData.PreloadUiArray))
								{
									CS_0024_003C_003E8__locals4.preloadUi.Add(item);
								}
							}));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					flowActionSetPlotMode.CacheNeedPreloadUiSequenceData = null;
					if (flowActionSetPlotMode.Context != null)
					{
						flowActionSetPlotMode.Context.NeedPreloadUiSequenceData = null;
					}
				}
				if (CS_0024_003C_003E8__locals4.preloadUi.Count != 0)
				{
					val = PlotController.Instance.PlotViewManager.RunWithPlotSubtitleView("PrePreloadOpenBackgroundUi", [AsyncStateMachine(typeof(_003C_003Ec__DisplayClass15_0._003C_003CPreloadSequenceUiAsync_003Eb__0_003Ed))] (PlotSubtitleView view) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0039: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec__DisplayClass15_0._003C_003CPreloadSequenceUiAsync_003Eb__0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj._003C_003E4__this = CS_0024_003C_003E8__locals4;
						obj.view = view;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec__DisplayClass15_0._003C_003CPreloadSequenceUiAsync_003Eb__0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					}).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPreloadSequenceUiAsync_003Ed__15>(ref val, ref this);
						return;
					}
					goto IL_0137;
				}
				goto end_IL_000e;
				IL_0137:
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
	private struct _003CWaitFadeIn_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlowActionSetPlotMode _003C_003E4__this;

		private ActionRecord _003CfadeIn_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_011c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0128: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Expected Obj, but got Unknown
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0106: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlowActionSetPlotMode flowActionSetPlotMode = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0137;
				}
				if (flowActionSetPlotMode.NeedFade != null)
				{
					PlotModel.Instance.IsFadeIn = true;
					_003CfadeIn_003E5__2 = new ActionRecord
					{
						ActionInfo = new ActionInfo
						{
							Name = (EAction)185,
							Params = (ActionParams)(object)flowActionSetPlotMode.NeedFade
						}
					};
					if (flowActionSetPlotMode.NeedFade.FadeBackground == null)
					{
						LevelLoadingController instance = LevelLoadingController.Instance;
						object[] array = new object[2];
						IEaseData ease = flowActionSetPlotMode.NeedFade.Ease;
						array[0] = ((ease != null) ? ease.Duration : 0.5f);
						array[1] = flowActionSetPlotMode.NeedFade.ScreenType;
						UniTask val2 = instance.WaitOpenLoading(ELoadingReason.Common, ELoadingPerform.CameraFade, "FlowActionSetPlotMode_WaitFadeIn", array);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitFadeIn_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_0137;
					}
					PlotModel.Instance.BlackScreenType = EBlackScreenType.Ui;
					FadeBackgroundController.Instance.OpenFadeBackground(flowActionSetPlotMode.NeedFade.FadeBackground);
					flowActionSetPlotMode.RecordAction(_003CfadeIn_003E5__2);
				}
				goto end_IL_000e;
				IL_0137:
				val.GetResult();
				flowActionSetPlotMode.RecordAction(_003CfadeIn_003E5__2);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CfadeIn_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CfadeIn_003E5__2 = null;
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
	private struct _003CWaitInteractTurnAndChangeRoleAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlowActionSetPlotMode _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlowActionSetPlotMode flowActionSetPlotMode = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				Awaiter val3;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00f9;
					}
					UniTask val2 = flowActionSetPlotMode.WaitInteractTurnPromise();
					val3 = val2.GetAwaiter();
					if (!val3.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitInteractTurnAndChangeRoleAsync_003Ed__13>(ref val3, ref this);
						return;
					}
				}
				else
				{
					val3 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val3.GetResult();
				if (PlotModel.Instance.PlotConfig.ShouldSwitchMainRole)
				{
					if (SceneTeamModel.Instance.LoadTeamPromise != null)
					{
						val = SceneTeamModel.Instance.LoadTeamPromise.Promise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitInteractTurnAndChangeRoleAsync_003Ed__13>(ref val, ref this);
							return;
						}
						goto IL_00f9;
					}
					goto IL_0101;
				}
				goto end_IL_000e;
				IL_00f9:
				val.GetResult();
				goto IL_0101;
				IL_0101:
				PlotController.Instance.RequestChangeRole();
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
	private struct _003CWaitInteractTurnPromise_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FlowActionSetPlotMode _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Expected Obj, but got Unknown
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0081: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FlowActionSetPlotMode flowActionSetPlotMode = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c7;
				}
				if (PlotModel.Instance.PlotConfig.PlotLevel == EPlotLevel.LevelC && InteractionModel.Instance.IsInteractionTurning)
				{
					flowActionSetPlotMode.WaitTurnPromise = new CustomPromise();
					flowActionSetPlotMode.WaitTurnTime = 0f;
					flowActionSetPlotMode.WaitTurnTicker = PlotController.Instance.AddTick(flowActionSetPlotMode.OnCheckTurn);
					UniTask promise = flowActionSetPlotMode.WaitTurnPromise.Promise;
					val = promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitInteractTurnPromise_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_00c7;
				}
				goto end_IL_000e;
				IL_00c7:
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

	private const float GUARANTEED_WAIT_TIME = 3000f;

	private const float DEFAULT_FADE_DURATION = 0.5f;

	private const float SAFE_DISTANCE_SQAURED = 3000f;

	private bool DelayBlendInDialogueCamera;

	private CustomPromise? WaitTurnPromise;

	private int WaitTurnTicker = -1;

	private float WaitTurnTime;

	private FadeInScreen? NeedFade;

	private CustomPromise? TeleportPromise;

	private List<string>? CacheNeedPreloadUiSequenceData;

	protected override void OnExecute()
	{
		//IL_025d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0269: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0282: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_029d: Unknown result type (might be due to invalid IL or missing references)
		DelayBlendInDialogueCamera = Context.HasAdjustCamera;
		ActionParams val = ActionInfo.Params;
		SetPlotMode val2 = (SetPlotMode)(object)((val is SetPlotMode) ? val : null);
		if (Context != null)
		{
			Context.TalkHistory.Clear();
		}
		PlotModel.Instance.PlotConfig.SetMode(val2);
		PlotModel.Instance.ApplyPlotConfig(DelayBlendInDialogueCamera, Context.SeamlessPlot);
		NeedFade = val2.FastFadeIn;
		Context.IsWaitRenderData = val2.NoUiEnterAnimation != true && !Context.SeamlessPlot;
		SequenceModel.Instance.SkipUiWaiting = Context.SeamlessPlot;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("Level", val2.Mode);
		buffer[1] = ("ChangeRole", val2.IsSwitchMainRole);
		buffer[2] = ("DisableAutoFadeOut", val2.DisableAutoFadeOut);
		instance.Info((ELogModule)115, (ELogAuthor)27, "SetPlotMode", (ReadOnlySpan<(string, object)>)buffer);
		UiParam? uiParam = Context.UiParam;
		if (uiParam != null && uiParam.ViewName.HasValue && !UiManager.Instance.IsViewShow(Context.UiParam.ViewName.Value))
		{
			Log.Instance.Warn((ELogModule)115, (ELogAuthor)27, "剧情界面所依赖的界面未打开，本段剧情跳过", new ReadOnlySpan<(string, object)>(("ViewName", (object)Context.UiParam.ViewName)));
			Context.IsBackground = true;
			FinishExecute(isSuccess: true);
			return;
		}
		FlowContext? context = Context;
		if (context != null && context.SeamlessPlot && !FlowLaunchResCheckHardCodingList.TempDisableSequenceInertiaKeeper.Contains(Context.FormatId) && (val2.Mode == EPlotLevel.LevelA.ToEnumString() || val2.Mode == EPlotLevel.LevelB.ToEnumString()))
		{
			PlotSequenceInertiaKeeper.Instance.Start("FlowActionSetPlotMode.OnExecute");
		}
		CacheNeedPreloadUiSequenceData = Context?.NeedPreloadUiSequenceData;
		EventSystem.Instance.Emit(EEventName.OnExecuteAfterSetPlotMode);
		UniTaskExtensions.Forget(UniTaskExtension.Finally(UniTask.WhenAll((IEnumerable<UniTask>)new List<UniTask>
		{
			WaitInteractTurnAndChangeRoleAsync(),
			CheckPosSafe(),
			LoadTypeAsync(),
			HandleViewAsync(val2)
		}), (Action)(() =>
		{
			FinishExecute(isSuccess: true);
		})));
	}

	[AsyncStateMachine(typeof(_003CHandleViewAsync_003Ed__11))]
	private UniTask HandleViewAsync(SetPlotMode inSetPlotMode)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CHandleViewAsync_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.inSetPlotMode = inSetPlotMode;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CHandleViewAsync_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadTypeAsync_003Ed__12))]
	private UniTask LoadTypeAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadTypeAsync_003Ed__12 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadTypeAsync_003Ed__12>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitInteractTurnAndChangeRoleAsync_003Ed__13))]
	private UniTask WaitInteractTurnAndChangeRoleAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitInteractTurnAndChangeRoleAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitInteractTurnAndChangeRoleAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COpenViewAsync_003Ed__14))]
	private UniTask OpenViewAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COpenViewAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenViewAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreloadSequenceUiAsync_003Ed__15))]
	private UniTask PreloadSequenceUiAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CPreloadSequenceUiAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreloadSequenceUiAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitFadeIn_003Ed__16))]
	private UniTask WaitFadeIn()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitFadeIn_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitFadeIn_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitInteractTurnPromise_003Ed__17))]
	private UniTask WaitInteractTurnPromise()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitInteractTurnPromise_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitInteractTurnPromise_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnCheckTurn(float deltaTime)
	{
		if (InteractionModel.Instance.IsInteractionTurning && WaitTurnTime < 3000f)
		{
			WaitTurnTime += deltaTime;
			return;
		}
		PlotController.Instance.RemoveTick(WaitTurnTicker);
		WaitTurnTime = 0f;
		WaitTurnTicker = -1;
		WaitTurnPromise.SetResult();
		WaitTurnPromise = null;
	}

	[AsyncStateMachine(typeof(_003CCheckPosSafe_003Ed__19))]
	private UniTask CheckPosSafe()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CCheckPosSafe_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CCheckPosSafe_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnTeleportComplete(TeleportContext? context = null)
	{
		Log.Instance.Info((ELogModule)115, (ELogAuthor)27, "剧情前保底传送 -结束", default(ReadOnlySpan<(string, object)>));
		CustomPromise? teleportPromise = TeleportPromise;
		TeleportPromise = null;
		teleportPromise.SetResult();
	}

	protected override void OnInterruptExecute()
	{
		if (EventSystem.Instance.Has<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete))
		{
			EventSystem.Instance.Remove<TeleportContext>(EEventName.TeleportComplete, OnTeleportComplete);
			OnTeleportComplete();
		}
	}

	protected override void OnBackgroundExecute()
	{
		ActionParams val = ActionInfo.Params;
		SetPlotMode val2 = (SetPlotMode)(object)((val is SetPlotMode) ? val : null);
		PlotModel.Instance.PlotConfig.SetMode(val2);
		PlotModel.Instance.ApplyPlotConfig(DelayBlendInDialogueCamera, Context?.SeamlessPlot ?? false);
		PlotModel.Instance.IsFadeIn = val2.FastFadeIn != null;
		FinishExecute(isSuccess: true);
	}
}
