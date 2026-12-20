using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Sharphereal.UniTaskExtensions.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public class DartsFormalPresentationAdapter : DartsPresentationAdapter
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass50_0
	{
		public DartsPresentationTask<EDartsDartHitKind> task;

		internal void _003CPlayThrowSingleDart_003Eb__0(DartsProjectilePlaybackResult result)
		{
			task.TryComplete(result.Reason, (!result.HitReached) ? EDartsDartHitKind.ActorDestroyed : EDartsDartHitKind.Hit);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPlayThrowSingleDart_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPresentationTask<EDartsDartHitKind> task;

		public DartsFormalPresentationAdapter _003C_003E4__this;

		public DartsPendingThrowResult pending;

		public DartsCancellationToken token;

		private _003C_003Ec__DisplayClass50_0 _003C_003E8__1;

		private Awaiter<DartsPresentationTaskResult<DartsActionPlaybackResult>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsFormalPresentationAdapter dartsFormalPresentationAdapter = _003C_003E4__this;
			try
			{
				Awaiter<DartsPresentationTaskResult<DartsActionPlaybackResult>> val;
				if (num != 0)
				{
					_003C_003E8__1 = new _003C_003Ec__DisplayClass50_0();
					_003C_003E8__1.task = task;
					val = dartsFormalPresentationAdapter.ProjectilePresentation.PlaySingle(pending, token, (DartsProjectilePlaybackResult dartsProjectilePlaybackResult) =>
					{
						_003C_003E8__1.task.TryComplete(dartsProjectilePlaybackResult.Reason, (!dartsProjectilePlaybackResult.HitReached) ? EDartsDartHitKind.ActorDestroyed : EDartsDartHitKind.Hit);
					}).Wait().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<DartsActionPlaybackResult>>, _003CPlayThrowSingleDart_003Ed__50>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DartsPresentationTaskResult<DartsActionPlaybackResult> result = val.GetResult();
				if (result.Reason != EDartsPresentationCompletionReason.Completed)
				{
					_003C_003E8__1.task.TryComplete(result.Reason, EDartsDartHitKind.ActorDestroyed);
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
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
	private struct _003CPrepareBoardCamera_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsResult> _003C_003Et__builder;

		public DartsFormalPresentationAdapter _003C_003E4__this;

		public DartsCancellationToken token;

		public int generation;

		private DartsBoardLayoutSnapshot _003Clayout_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private int _003Citeration_003E5__3;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_0328: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0300: Unknown result type (might be due to invalid IL or missing references)
			//IL_0302: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsFormalPresentationAdapter dartsFormalPresentationAdapter = _003C_003E4__this;
			DartsResult result;
			try
			{
				Awaiter<bool> val2;
				Awaiter val;
				DartsResult dartsResult2;
				Vector2D viewportSize;
				float viewportWidth;
				float viewportHeight;
				DartsScreenGeometry geometry;
				DartsResult dartsResult3;
				DartsResult dartsResult4;
				int num2;
				switch (num)
				{
				default:
					if (dartsFormalPresentationAdapter.Destroyed || token.IsCancelled || generation != dartsFormalPresentationAdapter.BoardLayoutGeneration)
					{
						result = DartsResult.Fail(EDartsResultCode.Cancelled, "Darts board adaptation was cancelled");
						break;
					}
					val2 = dartsFormalPresentationAdapter.WaitForStableViewport(token, generation).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareBoardCamera_003Ed__52>(ref val2, ref this);
						return;
					}
					goto IL_00bb;
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				case 1:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0245;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0337;
					}
					IL_0384:
					if (_003Citeration_003E5__3 < 2)
					{
						if (generation != dartsFormalPresentationAdapter.BoardLayoutGeneration)
						{
							result = DartsResult.Fail(EDartsResultCode.Cancelled, "Darts board adaptation was superseded");
							break;
						}
						DartsResult dartsResult = dartsFormalPresentationAdapter.BoardCamera.CalibrateProjection(_003Clayout_003E5__2);
						if (!dartsResult.Success)
						{
							result = dartsResult;
							break;
						}
						UniTask val3 = UniTaskEx.NextFrame();
						val = val3.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CPrepareBoardCamera_003Ed__52>(ref val, ref this);
							return;
						}
						goto IL_0337;
					}
					dartsResult2 = dartsFormalPresentationAdapter.BoardCamera.ValidateProjection(_003Clayout_003E5__2, dartsFormalPresentationAdapter.Config.Rule.BoardGeometry);
					if (!dartsResult2.Success)
					{
						result = dartsResult2;
						break;
					}
					dartsFormalPresentationAdapter.ApplyBoardLayout(_003Clayout_003E5__2);
					dartsFormalPresentationAdapter.ReusePreparedBoardCamera = false;
					result = DartsResult.Ok();
					break;
					IL_0245:
					if (!val2.GetResult())
					{
						result = DartsResult.Fail(token.IsCancelled ? EDartsResultCode.Cancelled : EDartsResultCode.ResourceMissing, "Darts board camera did not become the active view target");
						break;
					}
					if (generation != dartsFormalPresentationAdapter.BoardLayoutGeneration)
					{
						result = DartsResult.Fail(EDartsResultCode.Cancelled, "Darts board adaptation was superseded");
						break;
					}
					_003Citeration_003E5__3 = 0;
					goto IL_0384;
					IL_00bb:
					if (!val2.GetResult())
					{
						result = DartsResult.Fail((dartsFormalPresentationAdapter.Destroyed || token.IsCancelled || generation != dartsFormalPresentationAdapter.BoardLayoutGeneration) ? EDartsResultCode.Cancelled : EDartsResultCode.ResourceMissing, "Darts viewport did not stabilize before board adaptation");
						break;
					}
					viewportSize = UiLayer.Instance.GetViewportSize();
					viewportWidth = MathF.Max(1f, (float)viewportSize.X);
					viewportHeight = MathF.Max(1f, (float)viewportSize.Y);
					geometry = DartsBoardMappingUtil.BuildScreenGeometry(viewportWidth, viewportHeight, dartsFormalPresentationAdapter.Config.BoardLayout);
					dartsResult3 = (dartsFormalPresentationAdapter.BoardCamera.IsActive ? dartsFormalPresentationAdapter.BoardCamera.UpdateGeometry(geometry, dartsFormalPresentationAdapter.Config.BoardLayout, generation) : dartsFormalPresentationAdapter.BoardCamera.Activate(geometry, dartsFormalPresentationAdapter.Config.BoardLayout, generation));
					if (!dartsResult3.Success)
					{
						result = dartsResult3;
						break;
					}
					_003Clayout_003E5__2 = dartsFormalPresentationAdapter.BoardCamera.CurrentLayout;
					if (_003Clayout_003E5__2 == null)
					{
						result = DartsResult.Fail(EDartsResultCode.InvalidState, "Darts board layout is unavailable");
						break;
					}
					dartsResult4 = dartsFormalPresentationAdapter.BoardCamera.ReuseActiveCamera();
					if (!dartsResult4.Success)
					{
						result = dartsResult4;
						break;
					}
					val2 = dartsFormalPresentationAdapter.WaitForBoardCameraViewTarget(token).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPrepareBoardCamera_003Ed__52>(ref val2, ref this);
						return;
					}
					goto IL_0245;
					IL_0337:
					val.GetResult();
					if (dartsFormalPresentationAdapter.Destroyed || token.IsCancelled || generation != dartsFormalPresentationAdapter.BoardLayoutGeneration)
					{
						result = DartsResult.Fail(EDartsResultCode.Cancelled, "Darts board adaptation was cancelled");
						break;
					}
					num2 = _003Citeration_003E5__3 + 1;
					_003Citeration_003E5__3 = num2;
					goto IL_0384;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Clayout_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Clayout_003E5__2 = null;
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
	private struct _003CPreparePlaySceneInternal_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsFormalPresentationAdapter _003C_003E4__this;

		public DartsCancellationToken token;

		public DartsPresentationTask readyTask;

		public int generation;

		private bool _003CreusedPreparedCamera_003E5__2;

		private Awaiter<DartsResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0135: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0189: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsFormalPresentationAdapter dartsFormalPresentationAdapter = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter<DartsResult> val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0105;
					}
					if (dartsFormalPresentationAdapter.Destroyed || token.IsCancelled)
					{
						readyTask.Cancel();
					}
					else
					{
						if (dartsFormalPresentationAdapter.PreparedResources.ProjectileMeshRepository.TryGet(EDartsSide.Player, out DartsDartVisualHandle handle) && dartsFormalPresentationAdapter.PreparedResources.ProjectileMeshRepository.TryGet(EDartsSide.Opponent, out handle))
						{
							_003CreusedPreparedCamera_003E5__2 = dartsFormalPresentationAdapter.ReusePreparedBoardCamera;
							val = dartsFormalPresentationAdapter.PrepareBoardCamera(token, generation).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CPreparePlaySceneInternal_003Ed__49>(ref val, ref this);
								return;
							}
							goto IL_0105;
						}
						readyTask.TryComplete(token.IsCancelled ? EDartsPresentationCompletionReason.Cancelled : EDartsPresentationCompletionReason.ResourceMissing);
					}
					goto end_IL_0011;
					IL_0105:
					DartsResult result = val.GetResult();
					if (!result.Success)
					{
						dartsFormalPresentationAdapter.BoardCamera.Destroy();
						dartsFormalPresentationAdapter.LogCameraReadyError(result.Message);
						readyTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
					}
					else
					{
						if (_003CreusedPreparedCamera_003E5__2)
						{
							Log.Instance.Info((ELogModule)47, (ELogAuthor)105, "[DartsFormalPresentationAdapter] Reused prepare board camera", default(ReadOnlySpan<(string, object)>));
						}
						dartsFormalPresentationAdapter.ReleasePrepareRoleCamera();
						dartsFormalPresentationAdapter.ReusePreparedBoardCamera = false;
						readyTask.TryComplete(EDartsPresentationCompletionReason.Completed);
					}
					end_IL_0011:;
				}
				catch (Exception ex)
				{
					dartsFormalPresentationAdapter.BoardCamera?.Destroy();
					dartsFormalPresentationAdapter.LogCameraReadyError(ex.Message);
					readyTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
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
	private struct _003CRebuildBoardGeometryInternal_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsFormalPresentationAdapter _003C_003E4__this;

		public DartsCancellationToken token;

		public int generation;

		public DartsPresentationTask readyTask;

		private Awaiter<DartsResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsFormalPresentationAdapter dartsFormalPresentationAdapter = _003C_003E4__this;
			try
			{
				try
				{
					Awaiter<DartsResult> val;
					if (num != 0)
					{
						val = dartsFormalPresentationAdapter.PrepareBoardCamera(token, generation).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CRebuildBoardGeometryInternal_003Ed__51>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					DartsResult result = val.GetResult();
					if (dartsFormalPresentationAdapter.Destroyed || token.IsCancelled)
					{
						readyTask.Cancel();
					}
					else if (!result.Success)
					{
						dartsFormalPresentationAdapter.LogCameraReadyError(result.Message);
						readyTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
					}
					else
					{
						readyTask.TryComplete(EDartsPresentationCompletionReason.Completed);
					}
				}
				catch (Exception ex)
				{
					dartsFormalPresentationAdapter.LogCameraReadyError(ex.Message);
					readyTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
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
	private struct _003CShowInternal_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsPresentationTask readyTask;

		public DartsFormalPresentationAdapter _003C_003E4__this;

		public DartsCancellationToken token;

		private bool _003CprepareViewWasOpen_003E5__2;

		private DartsResult _003CcameraResult_003E5__3;

		private Awaiter<int?> _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_02df: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_0086: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_032f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0218: Unknown result type (might be due to invalid IL or missing references)
			//IL_021e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0265: Unknown result type (might be due to invalid IL or missing references)
			//IL_026b: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0378: Unknown result type (might be due to invalid IL or missing references)
			//IL_037e: Unknown result type (might be due to invalid IL or missing references)
			//IL_014a: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_0391: Unknown result type (might be due to invalid IL or missing references)
			//IL_0397: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_02af: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsFormalPresentationAdapter dartsFormalPresentationAdapter = _003C_003E4__this;
			try
			{
				_ = 2;
				try
				{
					Awaiter<int?> val2;
					Awaiter<bool> val;
					bool flag;
					DartsBoardLayoutSnapshot currentLayout;
					DartsResult dartsResult;
					switch (num)
					{
					default:
						_003CprepareViewWasOpen_003E5__2 = UiManager.Instance.IsViewOpen(EUiViewName.DartsPrepareView);
						if (!UiManager.Instance.IsViewOpen(EUiViewName.DartsMainView))
						{
							val2 = UiManager.Instance.OpenViewAsync(EUiViewName.DartsMainView).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003CShowInternal_003Ed__48>(ref val2, ref this);
								return;
							}
							goto IL_00bd;
						}
						goto IL_00eb;
					case 0:
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00bd;
					case 1:
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01a4;
					case 2:
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02fb;
						}
						IL_01b0:
						if (flag)
						{
							dartsFormalPresentationAdapter.LogCameraReadyError(_003CcameraResult_003E5__3.Success ? "Darts board camera was replaced after closing prepare UI" : _003CcameraResult_003E5__3.Message);
							readyTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
							break;
						}
						currentLayout = dartsFormalPresentationAdapter.BoardCamera.CurrentLayout;
						if (currentLayout == null)
						{
							dartsFormalPresentationAdapter.LogCameraReadyError("Darts board layout is unavailable before opening gameplay UI");
							readyTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
							break;
						}
						dartsResult = dartsFormalPresentationAdapter.BoardCamera.ValidateProjection(currentLayout, dartsFormalPresentationAdapter.Config.Rule.BoardGeometry);
						if (!dartsResult.Success)
						{
							dartsFormalPresentationAdapter.LogCameraReadyError(dartsResult.Message);
							readyTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
							break;
						}
						if (UiManager.Instance.IsViewOpen(EUiViewName.DartsMainView))
						{
							if (_003CprepareViewWasOpen_003E5__2)
							{
								val = UiManager.Instance.CloseViewAsync(EUiViewName.DartsPrepareView).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 2);
									_003C_003Eu__2 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowInternal_003Ed__48>(ref val, ref this);
									return;
								}
								goto IL_02fb;
							}
							goto IL_033c;
						}
						readyTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
						_003CcameraResult_003E5__3 = null;
						break;
						IL_033c:
						if (dartsFormalPresentationAdapter.Destroyed || token.IsCancelled || dartsFormalPresentationAdapter.HudReadyTask != readyTask)
						{
							readyTask.Cancel();
						}
						else
						{
							readyTask.TryComplete(EDartsPresentationCompletionReason.Completed);
						}
						break;
						IL_00bd:
						if (!val2.GetResult().HasValue)
						{
							readyTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
							break;
						}
						goto IL_00eb;
						IL_02fb:
						if (!val.GetResult() && UiManager.Instance.IsViewOpen(EUiViewName.DartsPrepareView))
						{
							dartsFormalPresentationAdapter.LogCameraReadyError("Darts prepare UI could not be closed after gameplay UI became ready");
							readyTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
							break;
						}
						goto IL_033c;
						IL_00eb:
						if (dartsFormalPresentationAdapter.Destroyed || token.IsCancelled || dartsFormalPresentationAdapter.HudReadyTask != readyTask)
						{
							readyTask.Cancel();
							break;
						}
						_003CcameraResult_003E5__3 = dartsFormalPresentationAdapter.BoardCamera.ReuseActiveCamera();
						flag = !_003CcameraResult_003E5__3.Success;
						if (!flag)
						{
							val = dartsFormalPresentationAdapter.WaitForBoardCameraViewTarget(token).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CShowInternal_003Ed__48>(ref val, ref this);
								return;
							}
							goto IL_01a4;
						}
						goto IL_01b0;
						IL_01a4:
						flag = !val.GetResult();
						goto IL_01b0;
					}
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)47, (ELogAuthor)105, "[DartsFormalPresentationAdapter] Failed to switch from prepare UI to gameplay UI", ex, default(ReadOnlySpan<(string, object)>));
					readyTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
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
	private struct _003CWaitForBoardCameraViewTarget_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DartsFormalPresentationAdapter _003C_003E4__this;

		public DartsCancellationToken token;

		private int _003Cframe_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0022: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsFormalPresentationAdapter dartsFormalPresentationAdapter = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					_003Cframe_003E5__2 = 0;
					goto IL_00be;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_0074;
				IL_0074:
				val.GetResult();
				if (dartsFormalPresentationAdapter.Destroyed || token.IsCancelled)
				{
					result = false;
				}
				else
				{
					DartsBoardCameraController boardCamera = dartsFormalPresentationAdapter.BoardCamera;
					if (boardCamera == null || !boardCamera.IsCurrentViewTarget)
					{
						int num2 = _003Cframe_003E5__2 + 1;
						_003Cframe_003E5__2 = num2;
						goto IL_00be;
					}
					result = true;
				}
				goto end_IL_000e;
				IL_00be:
				if (_003Cframe_003E5__2 < 3)
				{
					UniTask val2 = UniTaskEx.NextFrame();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForBoardCameraViewTarget_003Ed__54>(ref val, ref this);
						return;
					}
					goto IL_0074;
				}
				result = false;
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
	private struct _003CWaitForStableViewport_003Ed__53 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DartsFormalPresentationAdapter _003C_003E4__this;

		public DartsCancellationToken token;

		public int generation;

		private int _003CstableSampleCount_003E5__2;

		private bool _003ChasPreviousSample_003E5__3;

		private float _003CpreviousUiWidth_003E5__4;

		private float _003CpreviousUiHeight_003E5__5;

		private int _003CpreviousViewportWidth_003E5__6;

		private int _003CpreviousViewportHeight_003E5__7;

		private int _003Cframe_003E5__8;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0174: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0194: Unknown result type (might be due to invalid IL or missing references)
			//IL_019a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsFormalPresentationAdapter dartsFormalPresentationAdapter = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					_003CstableSampleCount_003E5__2 = 0;
					_003ChasPreviousSample_003E5__3 = false;
					_003CpreviousUiWidth_003E5__4 = 0f;
					_003CpreviousUiHeight_003E5__5 = 0f;
					_003CpreviousViewportWidth_003E5__6 = 0;
					_003CpreviousViewportHeight_003E5__7 = 0;
					_003Cframe_003E5__8 = 0;
					goto IL_02a4;
				}
				Awaiter val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00a9;
				IL_00a9:
				val.GetResult();
				if (dartsFormalPresentationAdapter.Destroyed || token.IsCancelled || generation != dartsFormalPresentationAdapter.BoardLayoutGeneration)
				{
					result = false;
				}
				else
				{
					Vector2D viewportSize = UiLayer.Instance.GetViewportSize();
					UUIItem? uiRootItem = UiLayer.Instance.UiRootItem;
					ULGUICanvasScaler val2 = ((uiRootItem != null) ? uiRootItem.GetCanvasScaler() : null);
					int num2 = 0;
					int num3 = 0;
					APlayerController? playerController = Global.PlayerController;
					if (playerController != null)
					{
						playerController.GetViewportSize(ref num2, ref num3);
					}
					if (viewportSize.X <= 0.0 || viewportSize.Y <= 0.0 || num2 <= 0 || num3 <= 0 || val2 == null)
					{
						_003CstableSampleCount_003E5__2 = 0;
						_003ChasPreviousSample_003E5__3 = false;
						goto IL_0292;
					}
					FVector2D val3 = new FVector2D(0f, 0f);
					FVector2D val4 = val2.ConvertPositionFromLGUICanvasToViewport(ref val3);
					val3 = new FVector2D((float)viewportSize.X, (float)viewportSize.Y);
					FVector2D val5 = val2.ConvertPositionFromLGUICanvasToViewport(ref val3);
					float num4 = MathF.Abs(val5.X - val4.X);
					float num5 = MathF.Abs(val5.Y - val4.Y);
					bool flag = ((MathF.Abs(num4 - (float)num2) <= 1f && MathF.Abs(num5 - (float)num3) <= 1f) & _003ChasPreviousSample_003E5__3) && MathF.Abs((float)viewportSize.X - _003CpreviousUiWidth_003E5__4) <= 0.5f && MathF.Abs((float)viewportSize.Y - _003CpreviousUiHeight_003E5__5) <= 0.5f && num2 == _003CpreviousViewportWidth_003E5__6 && num3 == _003CpreviousViewportHeight_003E5__7;
					_003CstableSampleCount_003E5__2 = ((!flag) ? 1 : (_003CstableSampleCount_003E5__2 + 1));
					_003CpreviousUiWidth_003E5__4 = (float)viewportSize.X;
					_003CpreviousUiHeight_003E5__5 = (float)viewportSize.Y;
					_003CpreviousViewportWidth_003E5__6 = num2;
					_003CpreviousViewportHeight_003E5__7 = num3;
					_003ChasPreviousSample_003E5__3 = true;
					if (_003CstableSampleCount_003E5__2 < 3)
					{
						goto IL_0292;
					}
					result = true;
				}
				goto end_IL_000e;
				IL_0292:
				int num6 = _003Cframe_003E5__8 + 1;
				_003Cframe_003E5__8 = num6;
				goto IL_02a4;
				IL_02a4:
				if (_003Cframe_003E5__8 < 12)
				{
					UniTask val6 = UniTaskEx.NextFrame();
					val = val6.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitForStableViewport_003Ed__53>(ref val, ref this);
						return;
					}
					goto IL_00a9;
				}
				result = false;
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

	private const int CAMERA_CALIBRATION_ITERATION_COUNT = 2;

	private const int CAMERA_VIEW_TARGET_WAIT_FRAME_COUNT = 3;

	private const int VIEWPORT_STABLE_SAMPLE_COUNT = 3;

	private const int VIEWPORT_STABLE_WAIT_FRAME_COUNT = 12;

	private const float VIEWPORT_SIZE_TOLERANCE = 0.5f;

	private const float VIEWPORT_MAPPING_TOLERANCE_PX = 1f;

	private readonly DartsUiFeedbackCoordinator Feedback;

	private DartsPresentationTask? HudReadyTask;

	private DartsPresentationTask? CameraReadyTask;

	private DartsPresentationTask? GeometryReadyTask;

	private readonly DartsBoardCameraController BoardCamera;

	private DartsRolePreviewCameraController? PrepareRoleCamera;

	private readonly DartsPreparedResources PreparedResources;

	private readonly DartsProjectilePresentationService ProjectilePresentation;

	private readonly DartsSequencePresentationService SequencePresentation;

	private bool ReusePreparedBoardCamera;

	private bool Destroyed;

	private int BoardLayoutGeneration;

	private readonly DartsRuntimeConfig Config;

	private readonly Func<DartsMatchState> GetMatchState;

	private readonly Action<DartsBoardLayoutSnapshot> ApplyBoardLayout;

	public DartsFormalPresentationAdapter(DartsRuntimeConfig config, Func<DartsMatchState> getMatchState, DartsBoardCameraController boardCamera, DartsRolePreviewCameraController? prepareRoleCamera, DartsPreparedResources preparedResources, Action<DartsBoardLayoutSnapshot> applyBoardLayout)
	{
		Config = config;
		GetMatchState = getMatchState;
		BoardCamera = boardCamera;
		PrepareRoleCamera = prepareRoleCamera;
		PreparedResources = preparedResources;
		ApplyBoardLayout = applyBoardLayout;
		ReusePreparedBoardCamera = boardCamera.IsActive;
		Feedback = new DartsUiFeedbackCoordinator(config.DebugPresentation.TaskTimeoutSeconds);
		ProjectilePresentation = new DartsProjectilePresentationService(preparedResources, config.ProjectilePresentation, config.Ai.PresentationBarrierTimeoutSeconds, () => BoardCamera.CurrentLayout);
		SequencePresentation = new DartsSequencePresentationService(boardCamera, config.BoardLayout);
	}

	public override DartsPresentationTask Show(DartsCancellationToken token)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		if (Destroyed)
		{
			return ResourceMissingTask();
		}
		HudReadyTask?.Cancel();
		HudReadyTask = new DartsPresentationTask(Config.DebugPresentation.TaskTimeoutSeconds, token);
		UniTaskExtensions.Forget(ShowInternal(HudReadyTask, token));
		return HudReadyTask;
	}

	public override void Tick(float deltaSeconds)
	{
		ProjectilePresentation.Tick(deltaSeconds);
	}

	public override DartsPresentationTask RebuildBoardGeometry(DartsCancellationToken token)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		GeometryReadyTask?.Cancel();
		GeometryReadyTask = new DartsPresentationTask(Config.DebugPresentation.TaskTimeoutSeconds, token);
		int generation = ++BoardLayoutGeneration;
		UniTaskExtensions.Forget(RebuildBoardGeometryInternal(GeometryReadyTask, token, generation));
		return GeometryReadyTask;
	}

	public override void RenderDebug(DartsMatchState snapshot)
	{
	}

	public override DartsPresentationTask PreparePlayScene(DartsCancellationToken token)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		CameraReadyTask?.Cancel();
		CameraReadyTask = new DartsPresentationTask(Config.DebugPresentation.TaskTimeoutSeconds, token);
		int generation = ++BoardLayoutGeneration;
		UniTaskExtensions.Forget(PreparePlaySceneInternal(CameraReadyTask, token, generation));
		return CameraReadyTask;
	}

	public override DartsPresentationTask PlayGreeting(DartsCancellationToken token)
	{
		return PlaySequence(EDartsSequenceAsset.PlayerGreeting, applyPlayerGender: true, applyOpponentHologram: false, useOpponentHologram: false, restoreGameplayUiAfterPlay: false, token, EDartsSequenceDartBindingMode.PlayerGender);
	}

	public override DartsPresentationTask PlayTurnReady(EDartsSide side, DartsCancellationToken token)
	{
		DartsMatchState dartsMatchState = GetMatchState();
		return Feedback.PlayTurnReady(dartsMatchState.Round, side);
	}

	public override void SetPlayerThrowUiVisible(bool visible)
	{
		Feedback.SetPlayerThrowUiVisible(visible);
	}

	public override DartsPresentationTask PlayThrowUiFeedback(DartsPendingThrowResult pending)
	{
		if (pending.Owner != EDartsSide.Player)
		{
			return ResourceMissingTask();
		}
		return Feedback.PlayThrowFeedback(pending);
	}

	public override DartsPresentationTask<EDartsDartHitKind> PlayThrowDartActor(DartsPendingThrowResult pending, DartsCancellationToken token)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		DartsPresentationTask<EDartsDartHitKind> dartsPresentationTask = new DartsPresentationTask<EDartsDartHitKind>(Config.Ai.PresentationBarrierTimeoutSeconds, token);
		UniTaskExtensions.Forget(PlayThrowSingleDart(pending, token, dartsPresentationTask));
		return dartsPresentationTask;
	}

	public override DartsPresentationTask<DartsActionPlaybackResult> PlayThrowDartActorBatch(DartsActionPlan action, DartsCancellationToken token, Action<DartsProjectilePlaybackResult> onProjectileCompleted)
	{
		return ProjectilePresentation.PlayAction(action, token, onProjectileCompleted);
	}

	public override void ShowVirtualHit(DartsPendingThrowResult pending)
	{
	}

	public override void StartCommittedFeedback(DartsThrowRecord record)
	{
		Feedback.StartCommittedFeedback(record);
	}

	public override void RecycleTurnDarts(EDartsProjectileRecycleMode mode)
	{
		ProjectilePresentation.RecycleTurnDarts(mode);
	}

	public override DartsPresentationTask PlayTurnSummary(DartsTurnSummary summary, DartsCancellationToken token)
	{
		return Feedback.PlayTurnSummary(summary);
	}

	public override DartsPresentationTask PlayTurnExchange(EDartsSide from, EDartsSide to, DartsCancellationToken token)
	{
		return Feedback.PlayTurnExchange(GetMatchState().Round, from, to);
	}

	public override DartsPresentationTask PlayOpponentEntrance(DartsCancellationToken token)
	{
		return PlaySequence(EDartsSequenceAsset.OpponentEntrance, applyPlayerGender: false, applyOpponentHologram: true, GetMatchState().UseOpponentHologram, restoreGameplayUiAfterPlay: true, token);
	}

	public override DartsPresentationTask PlayPlayerExchangeTurn(DartsCancellationToken token)
	{
		return PlaySequence(EDartsSequenceAsset.PlayerExchangeTurn, applyPlayerGender: true, applyOpponentHologram: false, useOpponentHologram: false, restoreGameplayUiAfterPlay: true, token, EDartsSequenceDartBindingMode.PlayerGender);
	}

	public override DartsPresentationTask PlayPlayerCheckout(DartsCancellationToken token)
	{
		return PlaySequence(EDartsSequenceAsset.PlayerCheckout, applyPlayerGender: true, applyOpponentHologram: false, useOpponentHologram: false, restoreGameplayUiAfterPlay: true, token, EDartsSequenceDartBindingMode.PlayerGender);
	}

	public override DartsPresentationTask PlaySettlement(DartsFinishPayload payload, DartsCancellationToken token)
	{
		return PlaySequence(DartsSequencePolicy.ResolveSettlementAsset(payload.Winner), applyPlayerGender: true, applyOpponentHologram: false, useOpponentHologram: false, restoreGameplayUiAfterPlay: true, token);
	}

	public override void OpenSettlementUiOnce(DartsFinishPayload payload)
	{
		UiManager.Instance.GetViewByName(EUiViewName.DartsMainView)?.SetUiActive(visibility: false);
		if (!UiManager.Instance.IsViewOpen(EUiViewName.DartsSettlementView))
		{
			UiManager.Instance.OpenView(EUiViewName.DartsSettlementView);
		}
	}

	public override void ShowError(List<string> errors)
	{
		Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsFormalPresentationAdapter] Flow error", new ReadOnlySpan<(string, object)>(("errors", (object)string.Join("; ", errors))));
	}

	public override void CancelAll()
	{
		BoardLayoutGeneration++;
		SequencePresentation.Cancel();
		ProjectilePresentation.Cancel();
		CameraReadyTask?.Cancel();
		CameraReadyTask = null;
		GeometryReadyTask?.Cancel();
		GeometryReadyTask = null;
		HudReadyTask?.Cancel();
		HudReadyTask = null;
		ReleasePrepareRoleCamera();
		BoardCamera.Destroy();
		Feedback.CancelAll();
	}

	public override void Destroy()
	{
		if (!Destroyed)
		{
			Destroyed = true;
			CancelAll();
			PreparedResources.Dispose();
		}
	}

	private DartsPresentationTask ResourceMissingTask()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		DartsPresentationTask dartsPresentationTask = new DartsPresentationTask();
		dartsPresentationTask.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
		return dartsPresentationTask;
	}

	private DartsPresentationTask PlaySequence(EDartsSequenceAsset type, bool applyPlayerGender, bool applyOpponentHologram, bool useOpponentHologram, bool restoreGameplayUiAfterPlay, DartsCancellationToken token, EDartsSequenceDartBindingMode dartBindingMode = EDartsSequenceDartBindingMode.None)
	{
		if (!PreparedResources.SequenceRepository.TryGet(type, out ULevelSequence sequence))
		{
			return ResourceMissingTask();
		}
		UStaticMesh dartMesh = null;
		if (dartBindingMode != EDartsSequenceDartBindingMode.None)
		{
			if (!PreparedResources.ProjectileMeshRepository.TryGet(EDartsSide.Player, out DartsDartVisualHandle handle))
			{
				return ResourceMissingTask();
			}
			dartMesh = handle.Mesh;
		}
		AActor playerActor = null;
		if (applyPlayerGender)
		{
			if (!PreparedResources.SequencePlayerRepository.TryGetPlayerActor(out AActor actor))
			{
				return ResourceMissingTask();
			}
			playerActor = actor;
		}
		return SequencePresentation.Play(new DartsSequencePlayRequest
		{
			Sequence = sequence,
			DartMesh = dartMesh,
			PlayerActor = playerActor,
			DartBindingMode = dartBindingMode,
			ApplyPlayerGender = applyPlayerGender,
			ApplyOpponentHologram = applyOpponentHologram,
			UseOpponentHologram = useOpponentHologram,
			RestoreGameplayUiAfterPlay = restoreGameplayUiAfterPlay
		}, token);
	}

	[AsyncStateMachine(typeof(_003CShowInternal_003Ed__48))]
	private UniTask ShowInternal(DartsPresentationTask readyTask, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CShowInternal_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.readyTask = readyTask;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CShowInternal_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPreparePlaySceneInternal_003Ed__49))]
	private UniTask PreparePlaySceneInternal(DartsPresentationTask readyTask, DartsCancellationToken token, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPreparePlaySceneInternal_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.readyTask = readyTask;
		obj.token = token;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPreparePlaySceneInternal_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPlayThrowSingleDart_003Ed__50))]
	private UniTask PlayThrowSingleDart(DartsPendingThrowResult pending, DartsCancellationToken token, DartsPresentationTask<EDartsDartHitKind> task)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayThrowSingleDart_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.pending = pending;
		obj.token = token;
		obj.task = task;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayThrowSingleDart_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRebuildBoardGeometryInternal_003Ed__51))]
	private UniTask RebuildBoardGeometryInternal(DartsPresentationTask readyTask, DartsCancellationToken token, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CRebuildBoardGeometryInternal_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.readyTask = readyTask;
		obj.token = token;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRebuildBoardGeometryInternal_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareBoardCamera_003Ed__52))]
	private UniTask<DartsResult> PrepareBoardCamera(DartsCancellationToken token, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareBoardCamera_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsResult>.Create();
		obj._003C_003E4__this = this;
		obj.token = token;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareBoardCamera_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForStableViewport_003Ed__53))]
	private UniTask<bool> WaitForStableViewport(DartsCancellationToken token, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForStableViewport_003Ed__53 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.token = token;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForStableViewport_003Ed__53>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitForBoardCameraViewTarget_003Ed__54))]
	private UniTask<bool> WaitForBoardCameraViewTarget(DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForBoardCameraViewTarget_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForBoardCameraViewTarget_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ReleasePrepareRoleCamera()
	{
		PrepareRoleCamera?.Destroy();
		PrepareRoleCamera = null;
	}

	private void LogCameraReadyError(string message)
	{
		Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsFormalPresentationAdapter] Board camera preparation failed", new ReadOnlySpan<(string, object)>(("message", (object)message)));
	}
}
