using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Flow;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Flow.Prepare;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay;

[Controller(0)]
public class DartsController : ControllerBase
{
	[CompilerGenerated]
	private sealed class _003C_003Ec__DisplayClass49_0
	{
		public DartsPrepareSession session;

		public int dartItemId;

		internal DartsResult _003CEquipPreparedDart_003Eb__0()
		{
			return session.EquipDart(dartItemId);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CEnterGameplay_003Ed__38 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IDartGameplay gameplayConfig;

		public int interactEntityId;

		public DartsController _003C_003E4__this;

		public Action<bool> onEnd;

		private Awaiter<DartsResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0088: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsController dartsController = _003C_003E4__this;
			try
			{
				Awaiter<DartsResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00d9;
				}
				DartsPrepareOpenContext dartsPrepareOpenContext = CreatePrepareOpenContext(gameplayConfig, interactEntityId);
				if (dartsPrepareOpenContext != null && !dartsPrepareOpenContext.CompetitorIds.Exists((int value) => value <= 0))
				{
					val = dartsController.OpenPrepare(dartsPrepareOpenContext, onEnd).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CEnterGameplay_003Ed__38>(ref val, ref this);
						return;
					}
					goto IL_00d9;
				}
				Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "飞镖玩法开启失败：未配置有效对手", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_00d9:
				DartsResult result = val.GetResult();
				if (!result.Success)
				{
					Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsController] Enter gameplay failed", new ReadOnlySpan<(string, object)>(("message", (object)result.Message)));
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
	private struct _003CEquipPreparedDart_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsResult> _003C_003Et__builder;

		public int dartItemId;

		public DartsController _003C_003E4__this;

		private _003C_003Ec__DisplayClass49_0 _003C_003E8__1;

		private Awaiter<DartsResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0112: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsController dartsController = _003C_003E4__this;
			DartsResult result;
			try
			{
				if (num == 0)
				{
					goto IL_00c1;
				}
				_003C_003E8__1 = new _003C_003Ec__DisplayClass49_0();
				_003C_003E8__1.dartItemId = dartItemId;
				_003C_003E8__1.session = dartsController.RequirePrepareSession();
				DartsResult dartsResult = _003C_003E8__1.session.ValidateDartSelection(_003C_003E8__1.dartItemId);
				if (!dartsResult.Success || _003C_003E8__1.session.SelectedDartId == _003C_003E8__1.dartItemId)
				{
					result = dartsResult;
				}
				else
				{
					if (!dartsController.DartEquipRequestLocked)
					{
						dartsController.DartEquipRequestLocked = true;
						goto IL_00c1;
					}
					result = DartsResult.Fail(EDartsResultCode.InvalidState, "Dart equip request is pending");
				}
				goto end_IL_000e;
				IL_00c1:
				try
				{
					Awaiter<DartsResult> val;
					if (num != 0)
					{
						val = RequestEquipDart(_003C_003E8__1.dartItemId).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CEquipPreparedDart_003Ed__49>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					DartsResult result2 = val.GetResult();
					result = (result2.Success ? dartsController.UpdatePrepareSelection(() => _003C_003E8__1.session.EquipDart(_003C_003E8__1.dartItemId)) : result2);
				}
				finally
				{
					if (num < 0)
					{
						dartsController.DartEquipRequestLocked = false;
					}
				}
				end_IL_000e:;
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
	private struct _003CFinishFormalLevel_003Ed__74 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int levelId;

		public int levelGroupId;

		public DartsController _003C_003E4__this;

		public DartsFinishPayload payload;

		public DartsCancellationToken token;

		public List<DartsRewardItem> rewards;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Expected Obj, but got Unknown
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c8: Expected Obj, but got Unknown
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsController dartsController = _003C_003E4__this;
			try
			{
				if (num != 0 && (levelId <= 0 || levelGroupId <= 0))
				{
					dartsController.PublishSettlementReward(CreateSettlementRewardResult(payload, EDartsRewardState.FailedRetryable, new List<DartsRewardItem>(), isFirstWin: true));
				}
				else
				{
					try
					{
						Awaiter<IMessage> val;
						if (num != 0)
						{
							val = Net.Instance.CallAsync((ERequestMessageId)24116, (IMessage)new DartLevelFinishRequest
							{
								LevelId = levelId
							}, 0).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CFinishFormalLevel_003Ed__74>(ref val, ref this);
								return;
							}
						}
						else
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						DartLevelFinishResponse val2 = (DartLevelFinishResponse)val.GetResult();
						if (dartsController.IsCurrentGeneration(payload.MatchGeneration, token))
						{
							if (val2 == null || (int)val2.ErrorCode != 0)
							{
								Log instance = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("levelId", levelId);
								buffer[1] = ("errorCode", (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
								instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsController] Dart level finish request failed", (ReadOnlySpan<(string, object)>)buffer);
								dartsController.PublishSettlementReward(CreateSettlementRewardResult(payload, EDartsRewardState.FailedRetryable, new List<DartsRewardItem>(), isFirstWin: true));
							}
							else
							{
								if (!dartsController.CompletedLevelIdsByGroup.TryGetValue(levelGroupId, out HashSet<int> value))
								{
									value = new HashSet<int>();
									dartsController.CompletedLevelIdsByGroup[levelGroupId] = value;
								}
								value.Add(levelId);
								dartsController.PublishSettlementReward(CreateSettlementRewardResult(payload, (rewards.Count > 0) ? EDartsRewardState.Confirmed : EDartsRewardState.NoReward, rewards, isFirstWin: true));
							}
						}
					}
					catch (Exception ex)
					{
						if (dartsController.IsCurrentGeneration(payload.MatchGeneration, token))
						{
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
							buffer2[0] = ("levelId", levelId);
							buffer2[1] = ("error", ex.Message);
							instance2.Error((ELogModule)47, (ELogAuthor)105, "[DartsController] Dart level finish request failed", (ReadOnlySpan<(string, object)>)buffer2);
							dartsController.PublishSettlementReward(CreateSettlementRewardResult(payload, EDartsRewardState.FailedRetryable, new List<DartsRewardItem>(), isFirstWin: true));
						}
					}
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
	private struct _003COpenPrepare_003Ed__40 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsResult> _003C_003Et__builder;

		public DartsController _003C_003E4__this;

		public DartsPrepareOpenContext openContext;

		public Action<bool> onEnd;

		private CustomPromise<DartsResult> _003Cpromise_003E5__2;

		private bool _003CkeepTickTimerRunning_003E5__3;

		private UniTask<int?> _003CviewOpenTask_003E5__4;

		private DartsResult _003Cresult_003E5__5;

		private Awaiter<DartsResult> _003C_003Eu__1;

		private Awaiter<int?> _003C_003Eu__2;

		private Awaiter<bool> _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_029b: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_02de: Unknown result type (might be due to invalid IL or missing references)
			//IL_02e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02be: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_014f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_011a: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsController dartsController = _003C_003E4__this;
			DartsResult result;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_00ad;
				}
				if (dartsController.PrepareOpeningLocked || dartsController.StartLocked || dartsController.GetModel().Stage != EDartsStage.Idle)
				{
					result = new DartsResult
					{
						Success = false,
						Code = EDartsResultCode.InvalidState,
						Message = "Darts prepare cannot open in the current state"
					};
				}
				else
				{
					if (dartsController.EnsurePlayerEntityDisabled())
					{
						dartsController.PrepareOpeningLocked = true;
						dartsController.PrepareOpenContext = openContext;
						dartsController.PrepareEndCallback = onEnd;
						_003Cpromise_003E5__2 = new CustomPromise<DartsResult>();
						_003CkeepTickTimerRunning_003E5__3 = false;
						dartsController.PrepareOpenPromise = _003Cpromise_003E5__2;
						goto IL_00ad;
					}
					result = DartsResult.Fail(EDartsResultCode.InvalidState, "Darts current player entity is unavailable");
				}
				goto end_IL_000e;
				IL_00ad:
				try
				{
					UniTask<DartsResult> val2 = default;
					Awaiter<bool> val;
					switch (num)
					{
					default:
					{
						val2 = dartsController.PrepareOpenInternal(openContext);
						UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.DartsPrepareView);
						_003CviewOpenTask_003E5__4 = ((viewByName != null) ? UniTask.FromResult<int?>((int?)viewByName.GetViewId()) : UiManager.Instance.OpenViewAsync(EUiViewName.DartsPrepareView));
						goto case 0;
					}
					case 0:
						try
						{
							Awaiter<DartsResult> val4;
							if (num != 0)
							{
								val4 = val2.GetAwaiter();
								if (!val4.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val4;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003COpenPrepare_003Ed__40>(ref val4, ref this);
									return;
								}
							}
							else
							{
								val4 = _003C_003Eu__1;
								_003C_003Eu__1 = default;
								num = (_003C_003E1__state = -1);
							}
							DartsResult result3 = val4.GetResult();
							_003Cresult_003E5__5 = result3;
						}
						catch (Exception error2)
						{
							_003Cresult_003E5__5 = DartsResult.Fail(EDartsResultCode.MissingData, dartsController.ToErrorMessage(error2));
						}
						_003Cpromise_003E5__2.SetResult(_003Cresult_003E5__5);
						goto case 1;
					case 1:
						try
						{
							Awaiter<int?> val3;
							if (num != 1)
							{
								val3 = _003CviewOpenTask_003E5__4.GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<int?>, _003COpenPrepare_003Ed__40>(ref val3, ref this);
									return;
								}
							}
							else
							{
								val3 = _003C_003Eu__2;
								_003C_003Eu__2 = default;
								num = (_003C_003E1__state = -1);
							}
							int? result2 = val3.GetResult();
							if (!_003Cresult_003E5__5.Success || !result2.HasValue)
							{
								if (_003Cresult_003E5__5.Success)
								{
									_003Cresult_003E5__5 = DartsResult.Fail(EDartsResultCode.ResourceMissing, "Darts prepare UI failed to open");
								}
								goto end_IL_01a8;
							}
							dartsController.StartTickTimer();
							_003CkeepTickTimerRunning_003E5__3 = true;
							result = _003Cresult_003E5__5;
							goto end_IL_00ad;
							end_IL_01a8:;
						}
						catch (Exception error)
						{
							if (_003Cresult_003E5__5.Success)
							{
								_003Cresult_003E5__5 = DartsResult.Fail(EDartsResultCode.ResourceMissing, dartsController.ToErrorMessage(error));
							}
						}
						if (!UiManager.Instance.IsViewOpen(EUiViewName.DartsPrepareView))
						{
							break;
						}
						val = UiManager.Instance.CloseViewAsync(EUiViewName.DartsPrepareView).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003COpenPrepare_003Ed__40>(ref val, ref this);
							return;
						}
						goto IL_02f5;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							goto IL_02f5;
						}
						IL_02f5:
						val.GetResult();
						break;
					}
					dartsController.DestroyPrepareCameras();
					dartsController.RestorePlayerEntity();
					result = _003Cresult_003E5__5;
					end_IL_00ad:;
				}
				finally
				{
					if (num < 0)
					{
						if (dartsController.PrepareOpenPromise == _003Cpromise_003E5__2)
						{
							dartsController.PrepareOpenPromise = null;
						}
						dartsController.PrepareOpeningLocked = false;
						if (!_003CkeepTickTimerRunning_003E5__3)
						{
							dartsController.StopTickTimer();
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cpromise_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cpromise_003E5__2 = null;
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
	private struct _003CPrepareOpenInternal_003Ed__41 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsResult> _003C_003Et__builder;

		public DartsController _003C_003E4__this;

		public DartsPrepareOpenContext openContext;

		private DartsValueResult<DartsRuntimeConfig> _003CconfigResult_003E5__2;

		private UniTask<DartsValueResult<int>> _003CequippedDartTask_003E5__3;

		private DartsValueResult<DartsLevelGroupCompletion>[] _003CqueryResults_003E5__4;

		private DartsPrepareSession _003Csession_003E5__5;

		private DartsResult _003CopenResult_003E5__6;

		private Awaiter<DartsValueResult<DartsRuntimeConfig>> _003C_003Eu__1;

		private Awaiter<DartsValueResult<DartsLevelGroupCompletion>[]> _003C_003Eu__2;

		private Awaiter<DartsValueResult<int>> _003C_003Eu__3;

		private Awaiter<DartsResult> _003C_003Eu__4;

		private void MoveNext()
		{
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_022d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0232: Unknown result type (might be due to invalid IL or missing references)
			//IL_023a: Unknown result type (might be due to invalid IL or missing references)
			//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
			//IL_03e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0212: Unknown result type (might be due to invalid IL or missing references)
			//IL_0214: Unknown result type (might be due to invalid IL or missing references)
			//IL_0126: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015e: Unknown result type (might be due to invalid IL or missing references)
			//IL_039f: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_03a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_0187: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0195: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c2: Unknown result type (might be due to invalid IL or missing references)
			//IL_03c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ac: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsController dartsController = _003C_003E4__this;
			DartsResult result3;
			try
			{
				_ = 3;
				try
				{
					Awaiter<DartsValueResult<DartsRuntimeConfig>> val4;
					Awaiter<DartsValueResult<DartsLevelGroupCompletion>[]> val3;
					Awaiter<DartsValueResult<int>> val2;
					Awaiter<DartsResult> val;
					DartsValueResult<DartsRuntimeConfig> result2;
					DartsValueResult<int> result4;
					DartsValueResult<DartsLevelGroupCompletion>[] result;
					DartsResult result5;
					switch (num)
					{
					default:
						val4 = dartsController.ConfigLoader.LoadAsync().GetAwaiter();
						if (!val4.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val4;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<DartsRuntimeConfig>>, _003CPrepareOpenInternal_003Ed__41>(ref val4, ref this);
							return;
						}
						goto IL_0089;
					case 0:
						val4 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0089;
					case 1:
						val3 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01e1;
					case 2:
						val2 = _003C_003Eu__3;
						_003C_003Eu__3 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0249;
					case 3:
						{
							val = _003C_003Eu__4;
							_003C_003Eu__4 = default;
							num = (_003C_003E1__state = -1);
							goto IL_03f9;
						}
						IL_01e1:
						result = val3.GetResult();
						_003CqueryResults_003E5__4 = result;
						val2 = _003CequippedDartTask_003E5__3.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__3 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<int>>, _003CPrepareOpenInternal_003Ed__41>(ref val2, ref this);
							return;
						}
						goto IL_0249;
						IL_0089:
						result2 = val4.GetResult();
						_003CconfigResult_003E5__2 = result2;
						if (!_003CconfigResult_003E5__2.Success || _003CconfigResult_003E5__2.Value == null)
						{
							EventSystem.Instance.Emit(EEventName.DartsConfigError, (IReadOnlyList<string>)new _003C_003Ez__ReadOnlySingleElementList<string>(_003CconfigResult_003E5__2.Message));
							result3 = _003CconfigResult_003E5__2;
						}
						else
						{
							DartsValueResult<List<int>> dartsValueResult = DartsPrepareSession.ResolveLevelGroupIds(openContext, _003CconfigResult_003E5__2.Value);
							if (dartsValueResult.Success && dartsValueResult.Value != null)
							{
								_003CequippedDartTask_003E5__3 = QueryEquippedDart();
								dartsController.CompletedLevelIdsByGroup.Clear();
								List<UniTask<DartsValueResult<DartsLevelGroupCompletion>>> list = new List<UniTask<DartsValueResult<DartsLevelGroupCompletion>>>();
								List<int>.Enumerator enumerator = dartsValueResult.Value.GetEnumerator();
								try
								{
									while (enumerator.MoveNext())
									{
										int current = enumerator.Current;
										list.Add(QueryLevelGroup(current));
									}
								}
								finally
								{
									if (num < 0)
									{
										((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
									}
								}
								val3 = UniTask.WhenAll<DartsValueResult<DartsLevelGroupCompletion>>((IEnumerable<UniTask<DartsValueResult<DartsLevelGroupCompletion>>>)list).GetAwaiter();
								if (!val3.IsCompleted)
								{
									num = (_003C_003E1__state = 1);
									_003C_003Eu__2 = val3;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<DartsLevelGroupCompletion>[]>, _003CPrepareOpenInternal_003Ed__41>(ref val3, ref this);
									return;
								}
								goto IL_01e1;
							}
							EventSystem.Instance.Emit(EEventName.DartsPrepareStartFailed, dartsValueResult.Message, p2: false);
							result3 = dartsValueResult;
						}
						goto end_IL_0013;
						IL_0249:
						result4 = val2.GetResult();
						if (!result4.Success)
						{
							EventSystem.Instance.Emit(EEventName.DartsPrepareStartFailed, result4.Message, p2: false);
							result3 = result4;
						}
						else
						{
							result = _003CqueryResults_003E5__4;
							int num2 = 0;
							while (num2 < result.Length)
							{
								DartsValueResult<DartsLevelGroupCompletion> dartsValueResult2 = result[num2];
								if (dartsValueResult2.Success && dartsValueResult2.Value != null)
								{
									dartsController.CompletedLevelIdsByGroup[dartsValueResult2.Value.LevelGroupId] = dartsValueResult2.Value.CompletedLevelIds;
									num2++;
									continue;
								}
								EventSystem.Instance.Emit(EEventName.DartsPrepareStartFailed, dartsValueResult2.Message, p2: false);
								result3 = dartsValueResult2;
								goto end_IL_0013;
							}
							_003Csession_003E5__5 = dartsController.PrepareSession ?? dartsController.CreatePrepareSession();
							_003CopenResult_003E5__6 = _003Csession_003E5__5.Open(openContext, _003CconfigResult_003E5__2.Value, dartsController.CompletedLevelIdsByGroup, result4.Value);
							if (_003CopenResult_003E5__6.Success)
							{
								int? selectedDartId = _003Csession_003E5__5.SelectedDartId;
								if (!selectedDartId.HasValue || selectedDartId.Value == result4.Value)
								{
									break;
								}
								val = RequestEquipDart(selectedDartId.Value).GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 3);
									_003C_003Eu__4 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CPrepareOpenInternal_003Ed__41>(ref val, ref this);
									return;
								}
								goto IL_03f9;
							}
							EventSystem.Instance.Emit(EEventName.DartsPrepareStartFailed, _003CopenResult_003E5__6.Message, p2: false);
							result3 = _003CopenResult_003E5__6;
						}
						goto end_IL_0013;
						IL_03f9:
						result5 = val.GetResult();
						if (result5.Success)
						{
							break;
						}
						_003Csession_003E5__5.Close();
						EventSystem.Instance.Emit(EEventName.DartsPrepareStartFailed, result5.Message, p2: false);
						result3 = result5;
						goto end_IL_0013;
					}
					DartsResult dartsResult = dartsController.ActivatePrepareCamera(openContext, _003CconfigResult_003E5__2.Value);
					if (!dartsResult.Success)
					{
						_003Csession_003E5__5.Close();
						EventSystem.Instance.Emit(EEventName.DartsPrepareStartFailed, dartsResult.Message, p2: false);
						result3 = dartsResult;
					}
					else
					{
						dartsController.PreparedRuntimeConfig = _003CconfigResult_003E5__2.Value;
						dartsController.PublishPrepareSnapshot();
						result3 = _003CopenResult_003E5__6;
					}
					end_IL_0013:;
				}
				catch (Exception error)
				{
					result3 = DartsResult.Fail(EDartsResultCode.MissingData, dartsController.ToErrorMessage(error));
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result3);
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
	private struct _003CQueryEquippedDart_003Ed__43 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsValueResult<int>> _003C_003Et__builder;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Expected Obj, but got Unknown
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsValueResult<int> result;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					val = Net.Instance.CallAsync((ERequestMessageId)24628, (IMessage)(object)DartLevelItemRequest.Create(), 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CQueryEquippedDart_003Ed__43>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DartLevelItemResponse val2 = (DartLevelItemResponse)val.GetResult();
				if (val2 == null)
				{
					result = DartsResult.FailValue<int>(EDartsResultCode.MissingData, "DartLevelItemRequest returned no response");
				}
				else
				{
					result = (((int)val2.ErrorCode == 0) ? DartsResult.OkValue(ConvertRelatedItemIdToDartItemId(val2.DartItemId)) : DartsResult.FailValue<int>(EDartsResultCode.InvalidState, $"DartLevelItemRequest failed: error={val2.ErrorCode}"));
				}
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
	private struct _003CQueryLevelCompleted_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsValueResult<bool>> _003C_003Et__builder;

		public int levelGroupId;

		public DartsController _003C_003E4__this;

		public int levelId;

		private Awaiter<DartsValueResult<DartsLevelGroupCompletion>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsController dartsController = _003C_003E4__this;
			DartsValueResult<bool> result2;
			try
			{
				Awaiter<DartsValueResult<DartsLevelGroupCompletion>> val;
				if (num != 0)
				{
					val = QueryLevelGroup(levelGroupId).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<DartsLevelGroupCompletion>>, _003CQueryLevelCompleted_003Ed__33>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DartsValueResult<DartsLevelGroupCompletion> result = val.GetResult();
				if (!result.Success || result.Value == null)
				{
					result2 = DartsResult.FailValue<bool>(result.Code, result.Message);
				}
				else
				{
					DartsLevelGroupCompletion value = result.Value;
					dartsController.CompletedLevelIdsByGroup[levelGroupId] = value.CompletedLevelIds;
					result2 = DartsResult.OkValue(value.CompletedLevelIds.Contains(levelId));
				}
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CQueryLevelGroup_003Ed__42 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsValueResult<DartsLevelGroupCompletion>> _003C_003Et__builder;

		public int levelGroupId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Expected Obj, but got Unknown
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Expected Obj, but got Unknown
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsValueResult<DartsLevelGroupCompletion> result;
			try
			{
				Awaiter<IMessage> val;
				if (num != 0)
				{
					val = Net.Instance.CallAsync((ERequestMessageId)20296, (IMessage)new DartLevelGroupRequest
					{
						LevelGroupId = levelGroupId
					}, 0).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CQueryLevelGroup_003Ed__42>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				DartLevelGroupResponse val2 = (DartLevelGroupResponse)val.GetResult();
				if (val2 == null)
				{
					result = DartsResult.FailValue<DartsLevelGroupCompletion>(EDartsResultCode.MissingData, $"DartLevelGroupRequest returned no response: {levelGroupId}");
				}
				else
				{
					result = (((int)val2.ErrorCode == 0) ? DartsResult.OkValue(new DartsLevelGroupCompletion
					{
						LevelGroupId = levelGroupId,
						CompletedLevelIds = new HashSet<int>((IEnumerable<int>)val2.LevelId)
					}) : DartsResult.FailValue<DartsLevelGroupCompletion>(EDartsResultCode.InvalidState, $"DartLevelGroupRequest failed: group={levelGroupId}, error={val2.ErrorCode}"));
				}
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
	private struct _003CReopenPrepareForRetry_003Ed__61 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsResult> _003C_003Et__builder;

		public DartsController _003C_003E4__this;

		private string _003CopponentId_003E5__2;

		private int? _003CdartId_003E5__3;

		private EDartsMode _003Cmode_003E5__4;

		private DartsPrepareOpenContext _003CopenContext_003E5__5;

		private Action<bool> _003ConEnd_003E5__6;

		private Awaiter<bool> _003C_003Eu__1;

		private Awaiter<DartsResult> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019e: Unknown result type (might be due to invalid IL or missing references)
			//IL_023b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0240: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_0153: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_015c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fd: Unknown result type (might be due to invalid IL or missing references)
			//IL_0202: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0220: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsController dartsController = _003C_003E4__this;
			DartsResult result;
			try
			{
				Awaiter<bool> val2;
				Awaiter<DartsResult> val;
				DartsResult result2;
				DartsResult result3;
				switch (num)
				{
				default:
				{
					DartsPrepareSnapshot dartsPrepareSnapshot = dartsController.PrepareSession?.Snapshot;
					if (dartsPrepareSnapshot == null)
					{
						result = new DartsResult
						{
							Success = false,
							Code = EDartsResultCode.InvalidState,
							Message = "Darts retry requires a previous prepare snapshot"
						};
					}
					else
					{
						_003CopponentId_003E5__2 = dartsPrepareSnapshot.SelectedOpponentId;
						_003CdartId_003E5__3 = dartsPrepareSnapshot.SelectedDartId;
						_003Cmode_003E5__4 = dartsPrepareSnapshot.SelectedMode;
						_003CopenContext_003E5__5 = dartsController.PrepareOpenContext;
						if (_003CopenContext_003E5__5 != null)
						{
							_003ConEnd_003E5__6 = dartsController.PrepareEndCallback;
							dartsController.StopMatch(EDartsStopReason.Normal);
							if (UiManager.Instance.IsViewOpen(EUiViewName.DartsSettlementView))
							{
								val2 = UiManager.Instance.CloseViewAsync(EUiViewName.DartsSettlementView).GetAwaiter();
								if (!val2.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val2;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CReopenPrepareForRetry_003Ed__61>(ref val2, ref this);
									return;
								}
								goto IL_013e;
							}
							goto IL_0146;
						}
						result = new DartsResult
						{
							Success = false,
							Code = EDartsResultCode.InvalidState,
							Message = "Darts retry requires a previous prepare open context"
						};
					}
					goto end_IL_000e;
				}
				case 0:
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_013e;
				case 1:
					val = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01ad;
				case 2:
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0257;
					}
					IL_013e:
					val2.GetResult();
					goto IL_0146;
					IL_0146:
					val = dartsController.OpenPrepare(_003CopenContext_003E5__5, _003ConEnd_003E5__6).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CReopenPrepareForRetry_003Ed__61>(ref val, ref this);
						return;
					}
					goto IL_01ad;
					IL_01ad:
					result2 = val.GetResult();
					if (result2.Success)
					{
						UiManager.Instance.CloseView(EUiViewName.DartsMainView);
						dartsController.SelectPreparedOpponent(_003CopponentId_003E5__2);
						if (!_003CdartId_003E5__3.HasValue)
						{
							break;
						}
						val = dartsController.EquipPreparedDart(_003CdartId_003E5__3.Value).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__2 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CReopenPrepareForRetry_003Ed__61>(ref val, ref this);
							return;
						}
						goto IL_0257;
					}
					result = result2;
					goto end_IL_000e;
					IL_0257:
					result3 = val.GetResult();
					if (result3.Success)
					{
						break;
					}
					result = result3;
					goto end_IL_000e;
				}
				dartsController.SelectPreparedMode(_003Cmode_003E5__4);
				result = new DartsResult
				{
					Success = true,
					Code = EDartsResultCode.Success,
					Message = ""
				};
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CopponentId_003E5__2 = null;
				_003CopenContext_003E5__5 = null;
				_003ConEnd_003E5__6 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CopponentId_003E5__2 = null;
			_003CopenContext_003E5__5 = null;
			_003ConEnd_003E5__6 = null;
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
	private struct _003CRequestEquipDart_003Ed__50 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<DartsResult> _003C_003Et__builder;

		public int dartItemId;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Expected Obj, but got Unknown
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d1: Expected Obj, but got Unknown
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsResult result;
			try
			{
				int relatedItemId = default;
				if (num != 0 && !TryConvertDartItemIdToRelatedItemId(dartItemId, out relatedItemId))
				{
					result = DartsResult.Fail(EDartsResultCode.InvalidConfig, $"DartItem config is missing or invalid: dart={dartItemId}");
				}
				else
				{
					try
					{
						Awaiter<IMessage> val;
						if (num != 0)
						{
							val = Net.Instance.CallAsync((ERequestMessageId)24590, (IMessage)new DartLevelEquipRequest
							{
								DartItemId = relatedItemId
							}, 0).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CRequestEquipDart_003Ed__50>(ref val, ref this);
								return;
							}
						}
						else
						{
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
						}
						DartLevelEquipResponse val2 = (DartLevelEquipResponse)val.GetResult();
						if (val2 == null)
						{
							result = DartsResult.Fail(EDartsResultCode.MissingData, $"DartLevelEquipRequest returned no response: dart={dartItemId}");
						}
						else
						{
							result = (((int)val2.ErrorCode == 0) ? DartsResult.Ok() : DartsResult.Fail(EDartsResultCode.InvalidState, $"DartLevelEquipRequest failed: dart={dartItemId}, error={val2.ErrorCode}"));
						}
					}
					catch (Exception ex)
					{
						result = DartsResult.Fail(EDartsResultCode.MissingData, $"DartLevelEquipRequest failed: dart={dartItemId}, error={ex.Message}");
					}
				}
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
	private struct _003CRequestStartPreparedMatch_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsController _003C_003E4__this;

		public Action<bool> onEnd;

		private DartsPrepareSession _003Cprepare_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsController dartsController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_012d;
				}
				_003Cprepare_003E5__2 = dartsController.RequirePrepareSession();
				DartsRuntimeConfig preparedRuntimeConfig = dartsController.PreparedRuntimeConfig;
				if (preparedRuntimeConfig == null)
				{
					EventSystem.Instance.Emit(EEventName.DartsPrepareStartFailed, "Darts prepare config is not loaded", p2: false);
				}
				else
				{
					_003Cprepare_003E5__2.SetStartState(EDartsPrepareStartState.LocalChecking);
					dartsController.PublishPrepareSnapshot();
					DartsValueResult<DartsFormalStartRequest> dartsValueResult = _003Cprepare_003E5__2.BuildStartRequest();
					if (dartsValueResult.Success && dartsValueResult.Value != null)
					{
						_003Cprepare_003E5__2.SetStartState(EDartsPrepareStartState.Requesting);
						dartsController.PublishPrepareSnapshot();
						val = dartsController.StartFormalMatch(dartsValueResult.Value, onEnd ?? dartsController.PrepareEndCallback, preparedRuntimeConfig).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestStartPreparedMatch_003Ed__55>(ref val, ref this);
							return;
						}
						goto IL_012d;
					}
					_003Cprepare_003E5__2.SetStartState(EDartsPrepareStartState.FailedRecoverable, dartsValueResult.Message);
					dartsController.PublishPrepareSnapshot();
					EventSystem.Instance.Emit(EEventName.DartsPrepareStartFailed, dartsValueResult.Message, p2: true);
				}
				goto end_IL_000e;
				IL_012d:
				bool result = val.GetResult();
				_003Cprepare_003E5__2.SetStartState(result ? EDartsPrepareStartState.Succeeded : EDartsPrepareStartState.FailedRecoverable, result ? null : "Darts_MatchStart_Failed");
				dartsController.PublishPrepareSnapshot();
				if (!result)
				{
					EventSystem.Instance.Emit(EEventName.DartsPrepareStartFailed, "Darts_MatchStart_Failed", p2: true);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cprepare_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cprepare_003E5__2 = null;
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
	private struct _003CStartFormalMatch_003Ed__56 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public DartsController _003C_003E4__this;

		public Action<bool> onEnd;

		public DartsRuntimeConfig preloadedConfig;

		public DartsFormalStartRequest request;

		private DartsModel _003Cmodel_003E5__2;

		private int _003Cgeneration_003E5__3;

		private string _003CattemptId_003E5__4;

		private int _003CplayerId_003E5__5;

		private DartsCancellationToken _003Ctoken_003E5__6;

		private DartsPreparedResources _003CpreparedResources_003E5__7;

		private bool _003CresourcesTransferred_003E5__8;

		private DartsRuntimeConfig _003Cconfig_003E5__9;

		private DartsPrepareSession _003Cprepare_003E5__10;

		private Awaiter<DartsValueResult<DartsRuntimeConfig>> _003C_003Eu__1;

		private Awaiter<DartsValueResult<DartsPreparedResources>> _003C_003Eu__2;

		private Awaiter _003C_003Eu__3;

		private void MoveNext()
		{
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_012d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0201: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_042a: Unknown result type (might be due to invalid IL or missing references)
			//IL_042f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0437: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0105: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_03ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_03f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_040f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0411: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsController dartsController = _003C_003E4__this;
			bool result;
			try
			{
				if ((uint)num <= 2u)
				{
					goto IL_00a7;
				}
				_003Cmodel_003E5__2 = dartsController.GetModel();
				if (!dartsController.StartLocked && _003Cmodel_003E5__2.Stage == EDartsStage.Idle)
				{
					dartsController.EndCallback = onEnd;
					dartsController.StartLocked = true;
					_003Cgeneration_003E5__3 = ++dartsController.CurrentMatchGeneration;
					_003CattemptId_003E5__4 = dartsController.CreateAttemptId();
					_003CplayerId_003E5__5 = PlayerInfoModel.Instance.GetId().GetValueOrDefault();
					_003Ctoken_003E5__6 = dartsController.ReplaceMatchCancellationToken();
					_003CpreparedResources_003E5__7 = null;
					_003CresourcesTransferred_003E5__8 = false;
					goto IL_00a7;
				}
				result = false;
				goto end_IL_000e;
				IL_00a7:
				try
				{
					Awaiter<DartsValueResult<DartsRuntimeConfig>> val3;
					Awaiter<DartsValueResult<DartsPreparedResources>> val2;
					Awaiter val;
					string text;
					DartsValueResult<DartsPreparedResources> result2;
					DartsValueResult<DartsRuntimeConfig> result3;
					switch (num)
					{
					default:
						_003Cmodel_003E5__2.SetLaunchStage(EDartsLaunchStage.LocalPrecheck);
						_003Cconfig_003E5__9 = preloadedConfig;
						if (_003Cconfig_003E5__9 == null)
						{
							val3 = dartsController.ConfigLoader.LoadAsync().GetAwaiter();
							if (!val3.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<DartsRuntimeConfig>>, _003CStartFormalMatch_003Ed__56>(ref val3, ref this);
								return;
							}
							goto IL_013c;
						}
						goto IL_0178;
					case 0:
						val3 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_013c;
					case 1:
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_021d;
					case 2:
						{
							val = _003C_003Eu__3;
							_003C_003Eu__3 = default;
							num = (_003C_003E1__state = -1);
							break;
						}
						IL_0178:
						text = dartsController.ValidateSelection(_003Cconfig_003E5__9, request);
						if (text.Length <= 0)
						{
							_003Cprepare_003E5__10 = dartsController.RequirePrepareSession();
							val2 = _003Cprepare_003E5__10.PrepareMatchResourcesAsync(_003Cconfig_003E5__9, _003Ctoken_003E5__6).GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsValueResult<DartsPreparedResources>>, _003CStartFormalMatch_003Ed__56>(ref val2, ref this);
								return;
							}
							goto IL_021d;
						}
						dartsController.AbortMatchFlow(text);
						result = false;
						goto end_IL_00a7;
						IL_021d:
						result2 = val2.GetResult();
						if (!result2.Success || result2.Value == null)
						{
							dartsController.AbortMatchFlow(result2.Message);
							result = false;
						}
						else
						{
							_003CpreparedResources_003E5__7 = _003Cprepare_003E5__10.TakePreparedResources();
							if (_003CpreparedResources_003E5__7 == null)
							{
								dartsController.AbortMatchFlow("Darts prepared resources were not transferred");
								result = false;
							}
							else
							{
								EventSystem.Instance.Emit(EEventName.DartsConfigReady, _003Cconfig_003E5__9.ConfigVersion);
								_003Cmodel_003E5__2.SetLaunchStage(EDartsLaunchStage.MatchStarting);
								if (!dartsController.IsCurrentGeneration(_003Cgeneration_003E5__3, _003Ctoken_003E5__6))
								{
									result = false;
								}
								else
								{
									DartsResult dartsResult = _003Cmodel_003E5__2.ResetMatch(_003Cconfig_003E5__9, request, new DartsMatchIdentity
									{
										MatchId = $"{"Darts"}-{_003CplayerId_003E5__5}-{_003CattemptId_003E5__4}",
										Generation = _003Cgeneration_003E5__3,
										StartAttemptId = _003CattemptId_003E5__4
									});
									if (dartsResult.Success)
									{
										dartsController.SettlementRewardResult = null;
										bool formalLevelWasCompleted = dartsController.CompletedLevelIdsByGroup.GetValueOrDefault(request.LevelGroupId)?.Contains(request.LevelId) ?? false;
										DartsGameplaySession dartsGameplaySession = dartsController.CreateSession(_003Cmodel_003E5__2, _003Cconfig_003E5__9, _003Cgeneration_003E5__3, _003Ctoken_003E5__6, _003CpreparedResources_003E5__7, request, formalLevelWasCompleted);
										_003CresourcesTransferred_003E5__8 = true;
										UiManager.Instance.GetViewByName(EUiViewName.DartsPrepareView)?.SetUiActive(visibility: false);
										UniTask val4 = dartsGameplaySession.StartFormal();
										val = val4.GetAwaiter();
										if (!val.IsCompleted)
										{
											num = (_003C_003E1__state = 2);
											_003C_003Eu__3 = val;
											_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CStartFormalMatch_003Ed__56>(ref val, ref this);
											return;
										}
										break;
									}
									dartsController.AbortMatchFlow(dartsResult.Message);
									result = false;
								}
							}
						}
						goto end_IL_00a7;
						IL_013c:
						result3 = val3.GetResult();
						if (result3.Success && result3.Value != null)
						{
							_003Cconfig_003E5__9 = result3.Value;
							goto IL_0178;
						}
						dartsController.AbortMatchFlow(result3.Message);
						result = false;
						goto end_IL_00a7;
					}
					val.GetResult();
					result = true;
					end_IL_00a7:;
				}
				catch (Exception error)
				{
					dartsController.AbortMatchFlow(error);
					result = false;
				}
				finally
				{
					if (num < 0)
					{
						if (UiManager.Instance.IsViewOpen(EUiViewName.DartsPrepareView))
						{
							UiManager.Instance.GetViewByName(EUiViewName.DartsPrepareView)?.SetUiActive(visibility: true);
						}
						if (!_003CresourcesTransferred_003E5__8)
						{
							_003CpreparedResources_003E5__7?.Dispose();
						}
						dartsController.StartLocked = false;
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cmodel_003E5__2 = null;
				_003CattemptId_003E5__4 = null;
				_003Ctoken_003E5__6 = null;
				_003CpreparedResources_003E5__7 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cmodel_003E5__2 = null;
			_003CattemptId_003E5__4 = null;
			_003Ctoken_003E5__6 = null;
			_003CpreparedResources_003E5__7 = null;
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
	private struct _003CWaitForPrepareOpen_003Ed__30 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public DartsController _003C_003E4__this;

		private Awaiter<DartsResult> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			DartsController dartsController = _003C_003E4__this;
			try
			{
				Awaiter<DartsResult> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0070;
				}
				CustomPromise<DartsResult> prepareOpenPromise = dartsController.PrepareOpenPromise;
				if (prepareOpenPromise != null)
				{
					val = prepareOpenPromise.Promise.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<DartsResult>, _003CWaitForPrepareOpen_003Ed__30>(ref val, ref this);
						return;
					}
					goto IL_0070;
				}
				goto end_IL_000e;
				IL_0070:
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

	private const string MATCH_ID_PREFIX = "Darts";

	private const string PLAYER_ENTITY_DISABLE_REASON = "DartsGameplay";

	private const int TICK_INTERVAL_MILLISECONDS = 20;

	private const string TICK_TIMER_REASON = "DartsController.Tick";

	private readonly DartsConfigLoader ConfigLoader = new DartsConfigLoader();

	private DartsPrepareSession? PrepareSession;

	private DartsRuntimeConfig? PreparedRuntimeConfig;

	private DartsGameplaySession? ActiveSession;

	private DartsCancellationToken? MatchCancellationToken;

	private int CurrentMatchGeneration;

	private bool StartLocked;

	private bool PrepareOpeningLocked;

	private DartsPrepareOpenContext? PrepareOpenContext;

	private DartsBoardCameraController? PrepareBoardCamera;

	private DartsRolePreviewCameraController? PrepareRoleCamera;

	private Action<bool>? PrepareEndCallback;

	private Action<bool>? EndCallback;

	private readonly Dictionary<int, HashSet<int>> CompletedLevelIdsByGroup = new Dictionary<int, HashSet<int>>();

	private CustomPromise<DartsResult>? PrepareOpenPromise;

	private bool DartEquipRequestLocked;

	private DartsSettlementRewardResult? SettlementRewardResult;

	private TimerHandle? TickTimerHandle;

	private TTimerAction? TickTimerAction;

	private WorldEntity? DisabledPlayerEntity;

	private int? DisabledPlayerEntityHandle;

	private static DartsController? _Instance;

	public static DartsController Instance => _Instance;

	private void OnTickTimer(float deltaMilliseconds)
	{
		ActiveSession?.Tick(deltaMilliseconds);
	}

	private void StartTickTimer()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		if (TickTimerHandle == null || !TimerSystem.Instance.Has(TickTimerHandle))
		{
			if (TickTimerAction == null)
			{
				TickTimerAction = OnTickTimer;
			}
			TickTimerHandle = TimerSystem.Instance.Forever(TickTimerAction, 20f, 1f, (Stat)null, "DartsController.Tick", true);
		}
	}

	private void StopTickTimer()
	{
		TimerHandle tickTimerHandle = TickTimerHandle;
		if (tickTimerHandle != null && TimerSystem.Instance.Has(tickTimerHandle))
		{
			TimerSystem.Instance.Remove(tickTimerHandle);
		}
		TickTimerHandle = null;
	}

	protected override bool OnClear()
	{
		StopMatch(EDartsStopReason.Exit);
		PrepareSession = null;
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		StopMatch(EDartsStopReason.WorldChanged);
		return true;
	}

	[AsyncStateMachine(typeof(_003CWaitForPrepareOpen_003Ed__30))]
	public UniTask WaitForPrepareOpen()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForPrepareOpen_003Ed__30 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForPrepareOpen_003Ed__30>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public DartsPrepareSnapshot? GetPrepareSnapshot()
	{
		return PrepareSession?.Snapshot;
	}

	public DartsValueResult<DartsMapMarkDisplayData> GetMapMarkDisplayData(int mapMarkId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0102: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0206: Unknown result type (might be due to invalid IL or missing references)
		if (mapMarkId <= 0)
		{
			return DartsResult.FailValue<DartsMapMarkDisplayData>(EDartsResultCode.InvalidConfig, $"Darts map mark id is invalid: {mapMarkId}");
		}
		DartsConfig instance = DartsConfig.Instance;
		IReadOnlyList<DartLevelGroup> levelGroups = instance.GetLevelGroups();
		if (levelGroups == null)
		{
			return DartsResult.FailValue<DartsMapMarkDisplayData>(EDartsResultCode.MissingData, "DartLevelGroup config is empty");
		}
		Nullable val = null;
		for (int i = 0; i < levelGroups.Count; i++)
		{
			DartLevelGroup value = levelGroups[i];
			if (value.MapMarkId == mapMarkId)
			{
				val = value;
				break;
			}
		}
		if (!val.HasValue)
		{
			return DartsResult.FailValue<DartsMapMarkDisplayData>(EDartsResultCode.MissingData, $"DartLevelGroup is missing for map mark {mapMarkId}");
		}
		DartLevelGroup value2 = val.Value;
		List<DartsMapModeDisplayData> list = new List<DartsMapModeDisplayData>(value2.LevelGroupLength);
		HashSet<EDartsMode> hashSet = new HashSet<EDartsMode>();
		int num = 0;
		while (num < value2.LevelGroupLength)
		{
			int num2 = value2.LevelGroup(num);
			Nullable level = instance.GetLevel(num2);
			if (level.HasValue)
			{
				DartLevel value3 = level.Value;
				if (DartsConfig.TryParseMode(value3.ModeId, out var mode))
				{
					if (!hashSet.Add(mode))
					{
						return DartsResult.FailValue<DartsMapMarkDisplayData>(EDartsResultCode.InvalidConfig, $"DartLevelGroup {value2.Id} contains duplicate mode {mode}");
					}
					value3 = level.Value;
					DartsValueResult<List<DartsRewardItem>> dartsValueResult = DartsRewardPreviewBuilder.Build(value3.RewardId);
					if (!dartsValueResult.Success || dartsValueResult.Value == null)
					{
						return DartsResult.FailValue<DartsMapMarkDisplayData>(dartsValueResult.Code, dartsValueResult.Message);
					}
					DartsMapModeDisplayData dartsMapModeDisplayData = new DartsMapModeDisplayData
					{
						Mode = mode
					};
					value3 = level.Value;
					dartsMapModeDisplayData.LevelId = value3.Id;
					dartsMapModeDisplayData.RewardPreview = dartsValueResult.Value;
					list.Add(dartsMapModeDisplayData);
					num++;
					continue;
				}
			}
			return DartsResult.FailValue<DartsMapMarkDisplayData>(EDartsResultCode.InvalidConfig, $"DartLevelGroup {value2.Id} references invalid DartLevel {num2}");
		}
		list.Sort((DartsMapModeDisplayData left, DartsMapModeDisplayData right) => left.Mode.CompareTo(right.Mode));
		return DartsResult.OkValue(new DartsMapMarkDisplayData
		{
			MapMarkId = mapMarkId,
			LevelGroupId = value2.Id,
			Modes = list
		});
	}

	[AsyncStateMachine(typeof(_003CQueryLevelCompleted_003Ed__33))]
	public UniTask<DartsValueResult<bool>> QueryLevelCompleted(int levelGroupId, int levelId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryLevelCompleted_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsValueResult<bool>>.Create();
		obj._003C_003E4__this = this;
		obj.levelGroupId = levelGroupId;
		obj.levelId = levelId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryLevelCompleted_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public DartsSettlementRewardResult? GetSettlementRewardResult()
	{
		return SettlementRewardResult;
	}

	public DartsBoardLayoutSnapshot? GetBoardLayout()
	{
		return ActiveSession?.BoardLayout;
	}

	public bool IsGameplayActive()
	{
		return ActiveSession != null;
	}

	public bool IsMapMarkCompleted(int mapMarkId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (mapMarkId <= 0)
		{
			return false;
		}
		IReadOnlyList<DartLevelGroup> levelGroups = DartsConfig.Instance.GetLevelGroups();
		if (levelGroups == null)
		{
			return false;
		}
		for (int i = 0; i < levelGroups.Count; i++)
		{
			DartLevelGroup val = levelGroups[i];
			if (val.MapMarkId != mapMarkId)
			{
				continue;
			}
			if (!CompletedLevelIdsByGroup.TryGetValue(val.Id, out HashSet<int> value))
			{
				return false;
			}
			for (int j = 0; j < val.LevelGroupLength; j++)
			{
				int num = val.LevelGroup(j);
				Nullable level = DartsConfig.Instance.GetLevel(num);
				if (level.HasValue)
				{
					DartLevel value2 = level.Value;
					if (DartsConfig.TryParseMode(value2.ModeId, out var mode) && mode == EDartsMode.M301)
					{
						return value.Contains(num);
					}
				}
			}
			return false;
		}
		return false;
	}

	[AsyncStateMachine(typeof(_003CEnterGameplay_003Ed__38))]
	public UniTask EnterGameplay(IDartGameplay gameplayConfig, int interactEntityId, Action<bool>? onEnd = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CEnterGameplay_003Ed__38 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.gameplayConfig = gameplayConfig;
		obj.interactEntityId = interactEntityId;
		obj.onEnd = onEnd;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEnterGameplay_003Ed__38>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static DartsPrepareOpenContext? CreatePrepareOpenContext(IDartGameplay gameplayConfig, int interactEntityId)
	{
		IDartInteractTypeBase interactType = gameplayConfig.InteractType;
		IDartPlayableRoleInteractType val = (IDartPlayableRoleInteractType)(object)((interactType is IDartPlayableRoleInteractType) ? interactType : null);
		if (val == null)
		{
			IDartChampionOwnerInteractType val2 = (IDartChampionOwnerInteractType)(object)((interactType is IDartChampionOwnerInteractType) ? interactType : null);
			if (val2 == null)
			{
				IDartMachineInteractType val3 = (IDartMachineInteractType)(object)((interactType is IDartMachineInteractType) ? interactType : null);
				if (val3 != null)
				{
					List<int> canInviteCompetitorIds = val3.CanInviteCompetitorIds;
					if (canInviteCompetitorIds != null && canInviteCompetitorIds.Count > 0)
					{
						return new DartsPrepareOpenContext
						{
							InteractEntityId = interactEntityId,
							MachineEntityId = gameplayConfig.MachineEntityId,
							LayoutMode = EDartsPrepareLayoutMode.Machine,
							CompetitorIds = NoLinq.ToList<int>((IEnumerable<int>)canInviteCompetitorIds),
							ChampionId = val3.ChampionId
						};
					}
				}
			}
			else if (val2.CompetitorId > 0)
			{
				DartsPrepareOpenContext dartsPrepareOpenContext = new DartsPrepareOpenContext
				{
					InteractEntityId = interactEntityId,
					MachineEntityId = gameplayConfig.MachineEntityId,
					LayoutMode = EDartsPrepareLayoutMode.ChampionOwner
				};
				int num = 1;
				List<int> list = new List<int>(num);
				CollectionsMarshal.SetCount(list, num);
				Span<int> span = CollectionsMarshal.AsSpan(list);
				int index = 0;
				span[index] = val2.CompetitorId;
				dartsPrepareOpenContext.CompetitorIds = list;
				return dartsPrepareOpenContext;
			}
		}
		else if (val.CompetitorId > 0)
		{
			DartsPrepareOpenContext dartsPrepareOpenContext2 = new DartsPrepareOpenContext();
			int? targetEntityId = val.TargetEntityId;
			int interactEntityId2;
			if (targetEntityId.HasValue)
			{
				int valueOrDefault = targetEntityId.GetValueOrDefault();
				interactEntityId2 = CreatureModel.Instance.GetEntityByPbDataId(valueOrDefault)?.Id ?? interactEntityId;
			}
			else
			{
				interactEntityId2 = interactEntityId;
			}
			dartsPrepareOpenContext2.InteractEntityId = interactEntityId2;
			dartsPrepareOpenContext2.MachineEntityId = gameplayConfig.MachineEntityId;
			dartsPrepareOpenContext2.LayoutMode = EDartsPrepareLayoutMode.PlayableRole;
			int index = 1;
			List<int> list2 = new List<int>(index);
			CollectionsMarshal.SetCount(list2, index);
			Span<int> span = CollectionsMarshal.AsSpan(list2);
			int num = 0;
			span[num] = val.CompetitorId;
			dartsPrepareOpenContext2.CompetitorIds = list2;
			return dartsPrepareOpenContext2;
		}
		return null;
	}

	[AsyncStateMachine(typeof(_003COpenPrepare_003Ed__40))]
	private UniTask<DartsResult> OpenPrepare(DartsPrepareOpenContext openContext, Action<bool>? onEnd = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003COpenPrepare_003Ed__40 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsResult>.Create();
		obj._003C_003E4__this = this;
		obj.openContext = openContext;
		obj.onEnd = onEnd;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COpenPrepare_003Ed__40>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CPrepareOpenInternal_003Ed__41))]
	private UniTask<DartsResult> PrepareOpenInternal(DartsPrepareOpenContext openContext)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareOpenInternal_003Ed__41 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsResult>.Create();
		obj._003C_003E4__this = this;
		obj.openContext = openContext;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareOpenInternal_003Ed__41>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CQueryLevelGroup_003Ed__42))]
	private static UniTask<DartsValueResult<DartsLevelGroupCompletion>> QueryLevelGroup(int levelGroupId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryLevelGroup_003Ed__42 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsValueResult<DartsLevelGroupCompletion>>.Create();
		obj.levelGroupId = levelGroupId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryLevelGroup_003Ed__42>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CQueryEquippedDart_003Ed__43))]
	private static UniTask<DartsValueResult<int>> QueryEquippedDart()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CQueryEquippedDart_003Ed__43 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsValueResult<int>>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CQueryEquippedDart_003Ed__43>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ClosePrepare()
	{
		ClosePrepareInternal();
		RestorePlayerEntity();
		StopTickTimer();
	}

	private void ClosePrepareInternal()
	{
		DestroyPrepareCameras();
		PrepareSession?.Close();
		PrepareOpenPromise = null;
		PreparedRuntimeConfig = null;
		PrepareOpenContext = null;
		PrepareEndCallback = null;
		if (UiManager.Instance.IsViewOpen(EUiViewName.DartsDartSelectView))
		{
			UiManager.Instance.CloseView(EUiViewName.DartsDartSelectView);
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.DartsPrepareView))
		{
			UiManager.Instance.CloseView(EUiViewName.DartsPrepareView);
		}
	}

	private static void CloseGameplayViews()
	{
		if (UiManager.Instance.IsViewOpen(EUiViewName.DartsMainView))
		{
			UiManager.Instance.CloseView(EUiViewName.DartsMainView);
		}
		if (UiManager.Instance.IsViewOpen(EUiViewName.DartsSettlementView))
		{
			UiManager.Instance.CloseView(EUiViewName.DartsSettlementView);
		}
	}

	public DartsResult SelectPreparedOpponent(string opponentId)
	{
		return UpdatePrepareSelection(() => RequirePrepareSession().SelectOpponent(opponentId));
	}

	public DartsResult SelectPreparedMode(EDartsMode mode)
	{
		return UpdatePrepareSelection(() => RequirePrepareSession().SelectMode(mode));
	}

	[AsyncStateMachine(typeof(_003CEquipPreparedDart_003Ed__49))]
	public UniTask<DartsResult> EquipPreparedDart(int dartItemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CEquipPreparedDart_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsResult>.Create();
		obj._003C_003E4__this = this;
		obj.dartItemId = dartItemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CEquipPreparedDart_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestEquipDart_003Ed__50))]
	private static UniTask<DartsResult> RequestEquipDart(int dartItemId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestEquipDart_003Ed__50 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsResult>.Create();
		obj.dartItemId = dartItemId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestEquipDart_003Ed__50>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static int ConvertRelatedItemIdToDartItemId(int relatedItemId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (relatedItemId <= 0)
		{
			return 0;
		}
		IReadOnlyList<DartItem> items = DartsConfig.Instance.GetItems();
		if (items == null)
		{
			return 0;
		}
		for (int i = 0; i < items.Count; i++)
		{
			DartItem val = items[i];
			if (val.ItemId == relatedItemId)
			{
				return val.Id;
			}
		}
		return 0;
	}

	private static bool TryConvertDartItemIdToRelatedItemId(int dartItemId, out int relatedItemId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DartItem> items = DartsConfig.Instance.GetItems();
		if (items != null)
		{
			for (int i = 0; i < items.Count; i++)
			{
				DartItem val = items[i];
				if (val.Id == dartItemId && val.ItemId > 0)
				{
					relatedItemId = val.ItemId;
					return true;
				}
			}
		}
		relatedItemId = 0;
		return false;
	}

	public void AcknowledgePreparedDartSelectionOpened()
	{
		EventSystem.Instance.Emit(EEventName.DartsDartNewStateChanged, 0, p2: false, p3: false);
	}

	public void AcknowledgePreparedDartNew(int dartItemId)
	{
		if (!RequirePrepareSession().AcknowledgeDartNew(dartItemId))
		{
			return;
		}
		PublishPrepareSnapshot();
		bool p = false;
		List<DartsDartDisplayData> list = PrepareSession?.Snapshot?.Darts;
		if (list != null)
		{
			foreach (DartsDartDisplayData item in list)
			{
				if (item.IsNew)
				{
					p = true;
					break;
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.DartsDartNewStateChanged, dartItemId, p2: false, p);
	}

	[AsyncStateMachine(typeof(_003CRequestStartPreparedMatch_003Ed__55))]
	public UniTask RequestStartPreparedMatch(Action<bool>? onEnd = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestStartPreparedMatch_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.onEnd = onEnd;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestStartPreparedMatch_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CStartFormalMatch_003Ed__56))]
	private UniTask<bool> StartFormalMatch(DartsFormalStartRequest request, Action<bool>? onEnd = null, DartsRuntimeConfig? preloadedConfig = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CStartFormalMatch_003Ed__56 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.request = request;
		obj.onEnd = onEnd;
		obj.preloadedConfig = preloadedConfig;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CStartFormalMatch_003Ed__56>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void FeedMobileAim(float x, float y)
	{
		ActiveSession?.FeedMobileAim(x, y);
	}

	public void RequestThrow()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ActiveSession?.RequestThrow();
	}

	public void PauseGameplayInput(EDartsPlayerInputPauseReason reason)
	{
		ActiveSession?.PausePlayerInput(reason);
	}

	public void ResumeGameplayInput(EDartsPlayerInputPauseReason reason)
	{
		ActiveSession?.ResumePlayerInput(reason);
	}

	[AsyncStateMachine(typeof(_003CReopenPrepareForRetry_003Ed__61))]
	public UniTask<DartsResult> ReopenPrepareForRetry()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CReopenPrepareForRetry_003Ed__61 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<DartsResult>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReopenPrepareForRetry_003Ed__61>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void StopMatch(EDartsStopReason reason)
	{
		if (reason == EDartsStopReason.Exit)
		{
			ActiveSession?.ReportPlayerExit();
		}
		CurrentMatchGeneration++;
		SettlementRewardResult = null;
		ActiveSession?.Stop();
		SetActiveSession(null);
		MatchCancellationToken?.Cancel();
		MatchCancellationToken = null;
		ConfigLoader.Cancel();
		EndCallback = null;
		switch (reason)
		{
		case EDartsStopReason.Exit:
		case EDartsStopReason.WorldChanged:
			ClosePrepare();
			CloseGameplayViews();
			break;
		case EDartsStopReason.Normal:
			ClosePrepareInternal();
			break;
		case EDartsStopReason.Error:
			CloseGameplayViews();
			if (UiManager.Instance.IsViewOpen(EUiViewName.DartsPrepareView))
			{
				UiManager.Instance.GetViewByName(EUiViewName.DartsPrepareView)?.SetUiActive(visibility: true);
				break;
			}
			RestorePlayerEntity();
			StopTickTimer();
			break;
		}
		GetModel().ClearMatch();
		Log.Instance.Info((ELogModule)47, (ELogAuthor)105, "[DartsController] Match stopped", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
	}

	private bool EnsurePlayerEntityDisabled()
	{
		if (DisabledPlayerEntityHandle.HasValue)
		{
			return true;
		}
		WorldEntity worldEntity = SceneTeamModel.Instance.GetCurrentEntity?.Entity;
		if (worldEntity == null)
		{
			return false;
		}
		DisabledPlayerEntity = worldEntity;
		DisabledPlayerEntityHandle = ((Entity)worldEntity).Disable("DartsGameplay");
		return true;
	}

	private void RestorePlayerEntity()
	{
		WorldEntity disabledPlayerEntity = DisabledPlayerEntity;
		int? disabledPlayerEntityHandle = DisabledPlayerEntityHandle;
		DisabledPlayerEntity = null;
		DisabledPlayerEntityHandle = null;
		if (disabledPlayerEntity != null && disabledPlayerEntityHandle.HasValue)
		{
			((Entity)disabledPlayerEntity).Enable(disabledPlayerEntityHandle.Value, "DartsGameplay");
		}
	}

	private DartsGameplaySession CreateSession(DartsModel model, DartsRuntimeConfig config, int generation, DartsCancellationToken token, DartsPreparedResources preparedResources, DartsFormalStartRequest formalRequest, bool formalLevelWasCompleted = false)
	{
		ActiveSession?.Stop();
		bool levelFinishRequested = false;
		DartsBoardCameraController dartsBoardCameraController = TakeGameplayBoardCamera(model.MatchState);
		DartsRolePreviewCameraController dartsRolePreviewCameraController = TakePrepareRoleCamera();
		DartsGameplaySessionContext context = new DartsGameplaySessionContext
		{
			Model = model,
			Config = config,
			ChallengeId = formalRequest.CompetitorId,
			BoardCamera = dartsBoardCameraController,
			PrepareRoleCamera = dartsRolePreviewCameraController,
			PreparedResources = preparedResources,
			Generation = generation,
			Token = token,
			FinishMatch = (DartsFinishPayload payload, DartsCancellationToken matchToken) =>
			{
				//IL_0103: Unknown result type (might be due to invalid IL or missing references)
				if (payload.Winner != EDartsSide.Player || formalLevelWasCompleted)
				{
					PublishSettlementReward(new DartsSettlementRewardResult
					{
						MatchId = payload.MatchId,
						MatchGeneration = payload.MatchGeneration,
						State = EDartsRewardState.NoReward,
						Rewards = new List<DartsRewardItem>(),
						IsFirstWin = false,
						NewlyUnlockedOpponentIds = new List<string>(),
						ErrorTextId = null
					});
				}
				else if (!levelFinishRequested)
				{
					levelFinishRequested = true;
					List<DartsRewardItem> settlementRewardPreview = GetSettlementRewardPreview(formalRequest.LevelId);
					PublishSettlementReward(new DartsSettlementRewardResult
					{
						MatchId = payload.MatchId,
						MatchGeneration = payload.MatchGeneration,
						State = EDartsRewardState.Waiting,
						Rewards = new List<DartsRewardItem>(),
						IsFirstWin = true,
						NewlyUnlockedOpponentIds = new List<string>(),
						ErrorTextId = null
					});
					UniTaskExtensions.Forget(FinishFormalLevel(payload, formalRequest.LevelGroupId, formalRequest.LevelId, settlementRewardPreview, matchToken));
				}
			},
			OnFinished = (bool isWin) =>
			{
				NotifyEnd(isWin);
			},
			OnFatalError = (string message) =>
			{
				AbortMatchFlow(message);
			}
		};
		try
		{
			DartsGameplaySession dartsGameplaySession = DartsGameplaySession.Create(context);
			SetActiveSession(dartsGameplaySession);
			return dartsGameplaySession;
		}
		catch
		{
			dartsRolePreviewCameraController?.Destroy();
			dartsBoardCameraController.Destroy();
			throw;
		}
	}

	private void SetActiveSession(DartsGameplaySession? session)
	{
		bool flag = ActiveSession != null;
		ActiveSession = session;
		bool flag2 = ActiveSession != null;
		if (flag != flag2)
		{
			EventSystem.Instance.Emit(EEventName.DartsGameplayActiveChanged, flag2);
		}
	}

	private DartsBoardCameraController TakeGameplayBoardCamera(DartsMatchState matchState)
	{
		DartsBoardCameraController dartsBoardCameraController = PrepareBoardCamera;
		PrepareBoardCamera = null;
		if (dartsBoardCameraController == null)
		{
			dartsBoardCameraController = new DartsBoardCameraController(new DartsBoardCameraContext
			{
				MachineEntityId = matchState.MachineEntityId
			});
		}
		return dartsBoardCameraController;
	}

	private DartsRolePreviewCameraController? TakePrepareRoleCamera()
	{
		DartsRolePreviewCameraController? prepareRoleCamera = PrepareRoleCamera;
		PrepareRoleCamera = null;
		return prepareRoleCamera;
	}

	private DartsResult ActivatePrepareCamera(DartsPrepareOpenContext openContext, DartsRuntimeConfig config)
	{
		DestroyPrepareCameras();
		if (openContext.LayoutMode != EDartsPrepareLayoutMode.PlayableRole)
		{
			return ActivatePrepareBoardCamera(openContext, config);
		}
		return ActivatePrepareRoleCamera(openContext, config);
	}

	private DartsResult ActivatePrepareRoleCamera(DartsPrepareOpenContext openContext, DartsRuntimeConfig config)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		DartsRolePreviewCameraController dartsRolePreviewCameraController = new DartsRolePreviewCameraController(new DartsRolePreviewCameraContext
		{
			OpponentEntityId = openContext.InteractEntityId,
			CameraOffsetCm = config.PlayableRolePrepareCameraOffsetCm,
			CameraFovDegrees = config.BoardLayout.CameraFovDegrees
		});
		DartsResult dartsResult = dartsRolePreviewCameraController.Activate();
		if (!dartsResult.Success)
		{
			dartsRolePreviewCameraController.Destroy();
			return dartsResult;
		}
		PrepareRoleCamera = dartsRolePreviewCameraController;
		return DartsResult.Ok();
	}

	private DartsResult ActivatePrepareBoardCamera(DartsPrepareOpenContext openContext, DartsRuntimeConfig config)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		DartsBoardCameraController dartsBoardCameraController = new DartsBoardCameraController(new DartsBoardCameraContext
		{
			MachineEntityId = openContext.MachineEntityId
		});
		DartsResult dartsResult = dartsBoardCameraController.ActivatePrepareCamera(config.PrepareViewCameraRelativeTransform, config.PrepareViewCameraFOV);
		if (!dartsResult.Success)
		{
			dartsBoardCameraController.Destroy();
			return dartsResult;
		}
		PrepareBoardCamera = dartsBoardCameraController;
		return DartsResult.Ok();
	}

	private void DestroyPrepareCameras()
	{
		PrepareRoleCamera?.Destroy();
		PrepareRoleCamera = null;
		PrepareBoardCamera?.Destroy();
		PrepareBoardCamera = null;
	}

	private List<DartsRewardItem> GetSettlementRewardPreview(int levelId)
	{
		DartsPrepareSnapshot dartsPrepareSnapshot = PrepareSession?.Snapshot;
		if (dartsPrepareSnapshot == null || dartsPrepareSnapshot.SelectedLevelId != levelId)
		{
			return new List<DartsRewardItem>();
		}
		List<DartsRewardItem> list = new List<DartsRewardItem>(dartsPrepareSnapshot.RewardPreview.Count);
		foreach (DartsRewardItem item in dartsPrepareSnapshot.RewardPreview)
		{
			if (item.ItemId > 0 && item.Count > 0)
			{
				list.Add(new DartsRewardItem
				{
					ItemId = item.ItemId,
					Count = item.Count
				});
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CFinishFormalLevel_003Ed__74))]
	private UniTask FinishFormalLevel(DartsFinishPayload payload, int levelGroupId, int levelId, List<DartsRewardItem> rewards, DartsCancellationToken token)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		_003CFinishFormalLevel_003Ed__74 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.payload = payload;
		obj.levelGroupId = levelGroupId;
		obj.levelId = levelId;
		obj.rewards = rewards;
		obj.token = token;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CFinishFormalLevel_003Ed__74>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static DartsSettlementRewardResult CreateSettlementRewardResult(DartsFinishPayload payload, EDartsRewardState state, List<DartsRewardItem> rewards, bool isFirstWin)
	{
		return new DartsSettlementRewardResult
		{
			MatchId = payload.MatchId,
			MatchGeneration = payload.MatchGeneration,
			State = state,
			Rewards = rewards,
			IsFirstWin = isFirstWin,
			NewlyUnlockedOpponentIds = new List<string>(),
			ErrorTextId = null
		};
	}

	private void PublishSettlementReward(DartsSettlementRewardResult result)
	{
		if (result.MatchGeneration == CurrentMatchGeneration)
		{
			SettlementRewardResult = result;
			EventSystem.Instance.Emit(EEventName.DartsSettlementRewardUpdated, result.MatchId, result.MatchGeneration, result);
		}
	}

	private DartsPrepareSession CreatePrepareSession()
	{
		PrepareSession?.Close();
		PreparedRuntimeConfig = null;
		PrepareSession = new DartsPrepareSession();
		return PrepareSession;
	}

	private DartsPrepareSession RequirePrepareSession()
	{
		return PrepareSession ?? CreatePrepareSession();
	}

	private DartsResult UpdatePrepareSelection(Func<DartsResult> action)
	{
		DartsResult dartsResult = action();
		if (dartsResult.Success)
		{
			PublishPrepareSnapshot();
		}
		return dartsResult;
	}

	private void PublishPrepareSnapshot()
	{
		DartsPrepareSnapshot dartsPrepareSnapshot = PrepareSession?.Snapshot;
		if (dartsPrepareSnapshot != null)
		{
			EventSystem.Instance.Emit(EEventName.DartsPrepareSnapshotChanged, dartsPrepareSnapshot);
		}
	}

	private bool IsCurrentGeneration(int generation, DartsCancellationToken token)
	{
		if (generation != CurrentMatchGeneration || token.IsCancelled)
		{
			Log.Instance.Info((ELogModule)47, (ELogAuthor)105, "[DartsController] Ignore stale match generation", new ReadOnlySpan<(string, object)>(("generation", (object)generation)));
			return false;
		}
		return true;
	}

	private DartsCancellationToken ReplaceMatchCancellationToken()
	{
		MatchCancellationToken?.Cancel();
		MatchCancellationToken = new DartsCancellationToken();
		return MatchCancellationToken;
	}

	private DartsModel GetModel()
	{
		if (DartsModel.Instance == null)
		{
			Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsController] DartsModel is not registered", default(ReadOnlySpan<(string, object)>));
		}
		return DartsModel.Instance;
	}

	private string ValidateSelection(DartsRuntimeConfig config, DartsFormalStartRequest request)
	{
		if (!config.Rule.ModeRules.ContainsKey(request.Mode))
		{
			return $"Mode is not supported: {request.Mode}";
		}
		if (!config.DartsById.ContainsKey(request.DartId))
		{
			return $"DartId is not configured: {request.DartId}";
		}
		if (!config.CompetitorsById.ContainsKey(request.CompetitorId))
		{
			return $"CompetitorId is not configured: {request.CompetitorId}";
		}
		return "";
	}

	private void AbortMatchFlow(object error)
	{
		string text = ToErrorMessage(error);
		Log.Instance.Error((ELogModule)47, (ELogAuthor)105, "[DartsController] Start or flow failed", new ReadOnlySpan<(string, object)>(("error", (object)text)));
		EventSystem.Instance.Emit(EEventName.DartsConfigError, (IReadOnlyList<string>)new _003C_003Ez__ReadOnlySingleElementList<string>(text));
		NotifyEnd(isWin: false);
		ActiveSession?.ShowError(new _003C_003Ez__ReadOnlySingleElementList<string>(text));
		ActiveSession?.EnterError();
		StopMatch(EDartsStopReason.Error);
	}

	private void NotifyEnd(bool isWin)
	{
		Action<bool>? endCallback = EndCallback;
		EndCallback = null;
		endCallback?.Invoke(isWin);
	}

	private string CreateAttemptId()
	{
		return $"{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}-{CurrentMatchGeneration}";
	}

	private string ToErrorMessage(object error)
	{
		if (!(error is Exception ex))
		{
			return error.ToString();
		}
		return ex.Message;
	}

	public static DartsController GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new DartsController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DartsController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
