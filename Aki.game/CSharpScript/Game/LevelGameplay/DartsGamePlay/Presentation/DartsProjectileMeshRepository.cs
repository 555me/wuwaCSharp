using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public sealed class DartsProjectileMeshRepository
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadDartMesh_003Ed__16 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsValueResult<UStaticMesh>> _003C_003Et__builder;

		public DartsProjectileMeshRepository _003C_003E4__this;

		public DartsCancellationToken token;

		public int dartId;

		public DartsRuntimeConfig config;

		private DartsDartRuntimeConfig _003Cdart_003E5__2;

		private int _003CloadHandle_003E5__3;

		private Awaiter<DartsPresentationTaskResult<UStaticMesh>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0197: Unknown result type (might be due to invalid IL or missing references)
			//IL_019c: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0162: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_017c: Unknown result type (might be due to invalid IL or missing references)
			//IL_017e: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsProjectileMeshRepository dartsProjectileMeshRepository = _003C_003E4__this;
			DartsValueResult<UStaticMesh> result;
			try
			{
				Awaiter<DartsPresentationTaskResult<UStaticMesh>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01b3;
				}
				DartsProjectileMeshRepository dartsProjectileMeshRepository2 = _003C_003E4__this;
				DartsCancellationToken token = this.token;
				if (dartsProjectileMeshRepository.MeshesByDartId.TryGetValue(dartId, out UStaticMesh value) && ((UnrealObject)value).IsValid())
				{
					result = DartsResult.OkValue<UStaticMesh>(value);
				}
				else
				{
					if (config.DartsById.TryGetValue(dartId, out _003Cdart_003E5__2) && !string.IsNullOrWhiteSpace(_003Cdart_003E5__2.MeshPath))
					{
						DartsPresentationTask<UStaticMesh> task = new DartsPresentationTask<UStaticMesh>(config.Ai.PresentationBarrierTimeoutSeconds, token);
						bool callbackCalled = false;
						_003CloadHandle_003E5__3 = ResourceSystem.Instance.LoadAsync<UStaticMesh>(_003Cdart_003E5__2.MeshPath, (Action<UStaticMesh, string>)((UStaticMesh? mesh, string _) =>
						{
							callbackCalled = true;
							if (mesh != null && ((UnrealObject)mesh).IsValid() && !dartsProjectileMeshRepository2.Disposed && !token.IsCancelled)
							{
								task.TryComplete(EDartsPresentationCompletionReason.Completed, mesh);
							}
							else
							{
								task.TryComplete(token.IsCancelled ? EDartsPresentationCompletionReason.Cancelled : EDartsPresentationCompletionReason.ResourceMissing);
							}
						}), 100, "js_undefined");
						if (!callbackCalled && _003CloadHandle_003E5__3 != -1)
						{
							dartsProjectileMeshRepository.PendingLoadHandles.Add(_003CloadHandle_003E5__3);
						}
						else if (!callbackCalled)
						{
							task.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
						}
						val = task.Wait().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UStaticMesh>>, _003CLoadDartMesh_003Ed__16>(ref val, ref this);
							return;
						}
						goto IL_01b3;
					}
					result = DartsResult.FailValue<UStaticMesh>(EDartsResultCode.MissingData, $"Darts mesh path is missing: {dartId}");
				}
				goto end_IL_000e;
				IL_01b3:
				DartsPresentationTaskResult<UStaticMesh> result2 = val.GetResult();
				if (_003CloadHandle_003E5__3 != -1)
				{
					dartsProjectileMeshRepository.PendingLoadHandles.Remove(_003CloadHandle_003E5__3);
					if (result2.Reason != EDartsPresentationCompletionReason.Completed)
					{
						ResourceSystem.Instance.CancelAsyncLoad(_003CloadHandle_003E5__3);
					}
				}
				if (result2.Reason != EDartsPresentationCompletionReason.Completed)
				{
					goto IL_0214;
				}
				UStaticMesh? value2 = result2.Value;
				if (value2 == null || !((UnrealObject)value2).IsValid())
				{
					goto IL_0214;
				}
				dartsProjectileMeshRepository.MeshesByDartId[dartId] = result2.Value;
				result = DartsResult.OkValue<UStaticMesh>(result2.Value);
				goto end_IL_000e;
				IL_0214:
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("dartId", dartId);
				buffer[1] = ("path", _003Cdart_003E5__2.MeshPath);
				buffer[2] = ("reason", result2.Reason);
				instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsProjectileMeshRepository] Failed to prepare dart mesh", (ReadOnlySpan<(string, object)>)buffer);
				result = DartsResult.FailValue<UStaticMesh>((result2.Reason == EDartsPresentationCompletionReason.Cancelled) ? EDartsResultCode.Cancelled : EDartsResultCode.ResourceMissing, $"Failed to load dart mesh: dart={dartId}, reason={result2.Reason}");
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cdart_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cdart_003E5__2 = null;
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
	private struct _003CLoadEffect_003Ed__18 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsResult> _003C_003Et__builder;

		public DartsProjectileMeshRepository _003C_003E4__this;

		public DartsCancellationToken token;

		public string effectPath;

		public float timeoutSeconds;

		public int dartId;

		public string effectKind;

		private int _003CloadHandle_003E5__2;

		private Awaiter<DartsPresentationTaskResult<UEffectModelBase>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_0108: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsProjectileMeshRepository dartsProjectileMeshRepository = _003C_003E4__this;
			DartsResult result;
			try
			{
				Awaiter<DartsPresentationTaskResult<UEffectModelBase>> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0154;
				}
				DartsProjectileMeshRepository dartsProjectileMeshRepository2 = _003C_003E4__this;
				DartsCancellationToken token = this.token;
				if (string.IsNullOrWhiteSpace(effectPath))
				{
					result = DartsResult.Ok();
				}
				else
				{
					if (!dartsProjectileMeshRepository.EffectAssetsByPath.TryGetValue(effectPath, out UEffectModelBase value) || !((UnrealObject)value).IsValid())
					{
						DartsPresentationTask<UEffectModelBase> task = new DartsPresentationTask<UEffectModelBase>(timeoutSeconds, token);
						bool callbackCalled = false;
						_003CloadHandle_003E5__2 = ResourceSystem.Instance.LoadAsync<UEffectModelBase>(effectPath, (Action<UEffectModelBase, string>)((UEffectModelBase? effect, string _) =>
						{
							callbackCalled = true;
							if (effect != null && ((UnrealObject)effect).IsValid() && !dartsProjectileMeshRepository2.Disposed && !token.IsCancelled)
							{
								task.TryComplete(EDartsPresentationCompletionReason.Completed, effect);
							}
							else
							{
								task.TryComplete(token.IsCancelled ? EDartsPresentationCompletionReason.Cancelled : EDartsPresentationCompletionReason.ResourceMissing);
							}
						}), 100, "js_undefined");
						if (!callbackCalled && _003CloadHandle_003E5__2 != -1)
						{
							dartsProjectileMeshRepository.PendingLoadHandles.Add(_003CloadHandle_003E5__2);
						}
						else if (!callbackCalled)
						{
							task.TryComplete(EDartsPresentationCompletionReason.ResourceMissing);
						}
						val = task.Wait().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsPresentationTaskResult<UEffectModelBase>>, _003CLoadEffect_003Ed__18>(ref val, ref this);
							return;
						}
						goto IL_0154;
					}
					result = DartsResult.Ok();
				}
				goto end_IL_000e;
				IL_01b5:
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("dartId", dartId);
				buffer[1] = ("effectKind", effectKind);
				buffer[2] = ("path", effectPath);
				DartsPresentationTaskResult<UEffectModelBase> result2;
				buffer[3] = ("reason", result2.Reason);
				instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsProjectileMeshRepository] Failed to prepare dart effect", (ReadOnlySpan<(string, object)>)buffer);
				result = DartsResult.Fail((result2.Reason == EDartsPresentationCompletionReason.Cancelled) ? EDartsResultCode.Cancelled : EDartsResultCode.ResourceMissing, $"Failed to load dart {effectKind} effect: dart={dartId}, reason={result2.Reason}");
				goto end_IL_000e;
				IL_0154:
				result2 = val.GetResult();
				if (_003CloadHandle_003E5__2 != -1)
				{
					dartsProjectileMeshRepository.PendingLoadHandles.Remove(_003CloadHandle_003E5__2);
					if (result2.Reason != EDartsPresentationCompletionReason.Completed)
					{
						ResourceSystem.Instance.CancelAsyncLoad(_003CloadHandle_003E5__2);
					}
				}
				if (result2.Reason != EDartsPresentationCompletionReason.Completed)
				{
					goto IL_01b5;
				}
				UEffectModelBase? value2 = result2.Value;
				if (value2 == null || !((UnrealObject)value2).IsValid())
				{
					goto IL_01b5;
				}
				dartsProjectileMeshRepository.EffectAssetsByPath[effectPath] = result2.Value;
				result = DartsResult.Ok();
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
	private struct _003CPrepareAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsResult> _003C_003Et__builder;

		public DartsProjectileMeshRepository _003C_003E4__this;

		public DartsRuntimeConfig config;

		public int playerDartId;

		public int competitorId;

		public DartsCancellationToken token;

		private DartsDartRuntimeConfig _003CplayerDart_003E5__2;

		private int _003CopponentDartId_003E5__3;

		private DartsDartRuntimeConfig _003CopponentDart_003E5__4;

		private DartsValueResult<UStaticMesh> _003CplayerResult_003E5__5;

		private float _003CeffectLoadTimeoutSeconds_003E5__6;

		private UStaticMesh _003CopponentMesh_003E5__7;

		private Awaiter<DartsValueResult<UStaticMesh>> _003C_003Eu__1;

		private Awaiter<DartsResult> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_019f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_0283: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_0290: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			//IL_0341: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0404: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0304: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0319: Unknown result type (might be due to invalid IL or missing references)
			//IL_031b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0184: Unknown result type (might be due to invalid IL or missing references)
			//IL_0186: Unknown result type (might be due to invalid IL or missing references)
			//IL_0245: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0253: Unknown result type (might be due to invalid IL or missing references)
			//IL_03b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_03be: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			//IL_026a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_03de: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsProjectileMeshRepository dartsProjectileMeshRepository = _003C_003E4__this;
			DartsResult result;
			try
			{
				Awaiter<DartsValueResult<UStaticMesh>> val2;
				Awaiter<DartsResult> val;
				DartsResult result2;
				DartsValueResult<UStaticMesh> result3;
				DartsResult result4;
				DartsValueResult<UStaticMesh> result5;
				switch (num)
				{
				default:
				{
					dartsProjectileMeshRepository.Dispose();
					dartsProjectileMeshRepository.Disposed = false;
					DartsOpponentRuntimeConfig value;
					if (!config.DartsById.TryGetValue(playerDartId, out _003CplayerDart_003E5__2))
					{
						result = DartsResult.Fail(EDartsResultCode.MissingData, $"Player dart visual config is missing: {playerDartId}");
					}
					else if (!config.CompetitorsById.TryGetValue(competitorId, out value))
					{
						result = DartsResult.Fail(EDartsResultCode.MissingData, $"Darts competitor is missing while preparing visuals: {competitorId}");
					}
					else
					{
						_003CopponentDartId_003E5__3 = value.DartId;
						if (config.DartsById.TryGetValue(_003CopponentDartId_003E5__3, out _003CopponentDart_003E5__4))
						{
							val2 = dartsProjectileMeshRepository.LoadDartMesh(config, playerDartId, token).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<UStaticMesh>>, _003CPrepareAsync_003Ed__13>(ref val2, ref this);
								return;
							}
							goto IL_01bb;
						}
						result = DartsResult.Fail(EDartsResultCode.MissingData, $"Opponent dart visual config is missing: competitor={competitorId}, dart={_003CopponentDartId_003E5__3}");
					}
					goto end_IL_000e;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01bb;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_029f;
				case 2:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0350;
				case 3:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0413;
					}
					IL_029f:
					result2 = val.GetResult();
					if (result2.Success)
					{
						if (_003CopponentDartId_003E5__3 == playerDartId)
						{
							_003CopponentMesh_003E5__7 = _003CplayerResult_003E5__5.Value;
							break;
						}
						val2 = dartsProjectileMeshRepository.LoadDartMesh(config, _003CopponentDartId_003E5__3, token).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<UStaticMesh>>, _003CPrepareAsync_003Ed__13>(ref val2, ref this);
							return;
						}
						goto IL_0350;
					}
					dartsProjectileMeshRepository.Dispose();
					result = result2;
					goto end_IL_000e;
					IL_0350:
					result3 = val2.GetResult();
					if (result3.Success)
					{
						UStaticMesh? value2 = result3.Value;
						if (value2 != null && ((UnrealObject)value2).IsValid())
						{
							_003CopponentMesh_003E5__7 = result3.Value;
							val = dartsProjectileMeshRepository.PrepareDartEffects(_003CopponentDart_003E5__4, _003CeffectLoadTimeoutSeconds_003E5__6, token).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 3);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CPrepareAsync_003Ed__13>(ref val, ref this);
								return;
							}
							goto IL_0413;
						}
					}
					dartsProjectileMeshRepository.Dispose();
					result = DartsResult.Fail(result3.Code, result3.Message);
					goto end_IL_000e;
					IL_0413:
					result4 = val.GetResult();
					if (result4.Success)
					{
						break;
					}
					dartsProjectileMeshRepository.Dispose();
					result = result4;
					goto end_IL_000e;
					IL_01bb:
					result5 = val2.GetResult();
					_003CplayerResult_003E5__5 = result5;
					if (_003CplayerResult_003E5__5.Success)
					{
						UStaticMesh? value3 = _003CplayerResult_003E5__5.Value;
						if (value3 != null && ((UnrealObject)value3).IsValid())
						{
							_003CeffectLoadTimeoutSeconds_003E5__6 = config.Ai.PresentationBarrierTimeoutSeconds;
							val = dartsProjectileMeshRepository.PrepareDartEffects(_003CplayerDart_003E5__2, _003CeffectLoadTimeoutSeconds_003E5__6, token).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CPrepareAsync_003Ed__13>(ref val, ref this);
								return;
							}
							goto IL_029f;
						}
					}
					dartsProjectileMeshRepository.Dispose();
					result = DartsResult.Fail(_003CplayerResult_003E5__5.Code, _003CplayerResult_003E5__5.Message);
					goto end_IL_000e;
				}
				if (token.IsCancelled)
				{
					dartsProjectileMeshRepository.Dispose();
					result = DartsResult.Fail(EDartsResultCode.Cancelled, "Darts visual preparation was cancelled");
				}
				else
				{
					dartsProjectileMeshRepository.PlayerDartId = playerDartId;
					dartsProjectileMeshRepository.OpponentDartId = _003CopponentDartId_003E5__3;
					dartsProjectileMeshRepository.HandlesBySide[EDartsSide.Player] = new DartsDartVisualHandle
					{
						Side = EDartsSide.Player,
						DartId = playerDartId,
						Mesh = _003CplayerResult_003E5__5.Value,
						HitEffectPath = _003CplayerDart_003E5__2.HitEffectPath,
						TrailEffectPath = _003CplayerDart_003E5__2.TrailEffectPath
					};
					dartsProjectileMeshRepository.HandlesBySide[EDartsSide.Opponent] = new DartsDartVisualHandle
					{
						Side = EDartsSide.Opponent,
						DartId = _003CopponentDartId_003E5__3,
						Mesh = _003CopponentMesh_003E5__7,
						HitEffectPath = _003CopponentDart_003E5__4.HitEffectPath,
						TrailEffectPath = _003CopponentDart_003E5__4.TrailEffectPath
					};
					result = DartsResult.Ok();
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CplayerDart_003E5__2 = null;
				_003CopponentDart_003E5__4 = null;
				_003CplayerResult_003E5__5 = null;
				_003CopponentMesh_003E5__7 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CplayerDart_003E5__2 = null;
			_003CopponentDart_003E5__4 = null;
			_003CplayerResult_003E5__5 = null;
			_003CopponentMesh_003E5__7 = null;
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
	private struct _003CPrepareDartEffects_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsResult> _003C_003Et__builder;

		public DartsProjectileMeshRepository _003C_003E4__this;

		public DartsDartRuntimeConfig dart;

		public float timeoutSeconds;

		public DartsCancellationToken token;

		private Awaiter<DartsResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_0121: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0045: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00de: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsProjectileMeshRepository dartsProjectileMeshRepository = _003C_003E4__this;
			DartsResult result2;
			try
			{
				Awaiter<DartsResult> val;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0130;
					}
					val = dartsProjectileMeshRepository.LoadEffect(dart.DartId, dart.HitEffectPath, "hit", timeoutSeconds, token).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CPrepareDartEffects_003Ed__17>(ref val, ref this);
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
				if (result.Success)
				{
					val = dartsProjectileMeshRepository.LoadEffect(dart.DartId, dart.TrailEffectPath, "trail", timeoutSeconds, token).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CPrepareDartEffects_003Ed__17>(ref val, ref this);
						return;
					}
					goto IL_0130;
				}
				result2 = result;
				goto end_IL_000e;
				IL_0130:
				result2 = val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result2);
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

	private readonly Dictionary<int, UStaticMesh> MeshesByDartId = new Dictionary<int, UStaticMesh>();

	private readonly Dictionary<string, UEffectModelBase> EffectAssetsByPath = new Dictionary<string, UEffectModelBase>();

	private readonly Dictionary<EDartsSide, DartsDartVisualHandle> HandlesBySide = new Dictionary<EDartsSide, DartsDartVisualHandle>();

	private readonly List<int> PendingLoadHandles = new List<int>();

	private bool Disposed;

	public int PlayerDartId { get; private set; }

	public int OpponentDartId { get; private set; }

	[AsyncStateMachine(typeof(_003CPrepareAsync_003Ed__13))]
	public UniTask<DartsResult> PrepareAsync(DartsRuntimeConfig config, int playerDartId, int competitorId, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsResult>.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj.playerDartId = playerDartId;
		obj.competitorId = competitorId;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool TryGet(EDartsSide side, out DartsDartVisualHandle handle)
	{
		if (!Disposed && HandlesBySide.TryGetValue(side, out DartsDartVisualHandle value) && ((UnrealObject)value.Mesh).IsValid())
		{
			handle = value;
			return true;
		}
		handle = null;
		return false;
	}

	public void Dispose()
	{
		for (int i = 0; i < PendingLoadHandles.Count; i++)
		{
			int num = PendingLoadHandles[i];
			if (num != -1)
			{
				ResourceSystem.Instance.CancelAsyncLoad(num);
			}
		}
		PendingLoadHandles.Clear();
		HandlesBySide.Clear();
		MeshesByDartId.Clear();
		EffectAssetsByPath.Clear();
		PlayerDartId = 0;
		OpponentDartId = 0;
		Disposed = true;
	}

	[AsyncStateMachine(typeof(_003CLoadDartMesh_003Ed__16))]
	private UniTask<DartsValueResult<UStaticMesh>> LoadDartMesh(DartsRuntimeConfig config, int dartId, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadDartMesh_003Ed__16 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsValueResult<UStaticMesh>>.Create();
		obj._003C_003E4__this = this;
		obj.config = config;
		obj.dartId = dartId;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadDartMesh_003Ed__16>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareDartEffects_003Ed__17))]
	private UniTask<DartsResult> PrepareDartEffects(DartsDartRuntimeConfig dart, float timeoutSeconds, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareDartEffects_003Ed__17 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsResult>.Create();
		obj._003C_003E4__this = this;
		obj.dart = dart;
		obj.timeoutSeconds = timeoutSeconds;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareDartEffects_003Ed__17>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CLoadEffect_003Ed__18))]
	private UniTask<DartsResult> LoadEffect(int dartId, string effectPath, string effectKind, float timeoutSeconds, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CLoadEffect_003Ed__18 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsResult>.Create();
		obj._003C_003E4__this = this;
		obj.dartId = dartId;
		obj.effectPath = effectPath;
		obj.effectKind = effectKind;
		obj.timeoutSeconds = timeoutSeconds;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CLoadEffect_003Ed__18>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
