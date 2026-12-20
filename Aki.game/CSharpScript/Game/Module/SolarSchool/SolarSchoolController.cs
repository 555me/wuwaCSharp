using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

namespace CSharpScript.Game.Module.SolarSchool;

[Controller(0)]
public class SolarSchoolController : ActivityControllerBase
{
	private sealed class BatchSyncSession
	{
		public bool HasFailed;

		public bool IsDiscarded;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CApplyLoadedSave_003Ed__60 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolSavePb save;

		public SolarSchoolController _003C_003E4__this;

		public int activityId;

		public int slotId;

		public Action<bool> onFinish;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolController solarSchoolController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					if (save.Preview != null)
					{
						solarSchoolController.PredictedLastSyncedGameDay = save.Preview.GameDay - 1;
					}
					val = SolarSchoolGamePlayModel.Instance.SwitchToSaveAsync(activityId, slotId, save).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CApplyLoadedSave_003Ed__60>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (!val.GetResult())
				{
					onFinish?.Invoke(obj: false);
				}
				else
				{
					solarSchoolController.SendLoadAutoSave(slotId, onFinish);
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
	private struct _003CSendBatchSyncAsync_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BatchSyncSession session;

		public SolarSchoolBatchSyncRequest request;

		public SolarSchoolController _003C_003E4__this;

		public UniTaskCompletionSource<bool> completionSource;

		private bool _003Csuccess_003E5__2;

		private bool _003CrequestSent_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<IMessage> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_012f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_013c: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			//IL_016f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_0178: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_018f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_024e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0249: Unknown result type (might be due to invalid IL or missing references)
			//IL_0288: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_032f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0339: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolController solarSchoolController = _003C_003E4__this;
			try
			{
				if ((uint)num > 1u)
				{
					_003Csuccess_003E5__2 = false;
					_003CrequestSent_003E5__3 = false;
				}
				try
				{
					Awaiter val;
					if (num == 0)
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_014b;
					}
					Awaiter<IMessage> val2;
					if (num == 1)
					{
						val2 = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_01c4;
					}
					if (session.IsDiscarded)
					{
						if (request != null)
						{
							Log.Instance.Warn((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 读档已废弃旧局，本批不再发送", new ReadOnlySpan<(string, object)>(("sentCount", (object)request.SyncData.Count)));
						}
					}
					else if (session.HasFailed)
					{
						if (request != null)
						{
							Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 前序批量同步失败，本批不再发送", new ReadOnlySpan<(string, object)>(("sentCount", (object)request.SyncData.Count)));
						}
					}
					else
					{
						if (request != null)
						{
							UniTask val3 = solarSchoolController.WaitBatchSyncCooldownAsync();
							val = val3.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSendBatchSyncAsync_003Ed__47>(ref val, ref this);
								return;
							}
							goto IL_014b;
						}
						_003Csuccess_003E5__2 = true;
					}
					goto end_IL_0021;
					IL_014b:
					val.GetResult();
					_003CrequestSent_003E5__3 = true;
					val2 = Net.Instance.CallAsync((ERequestMessageId)16716, (IMessage)(object)request, 0).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendBatchSyncAsync_003Ed__47>(ref val2, ref this);
						return;
					}
					goto IL_01c4;
					IL_01c4:
					IMessage result = val2.GetResult();
					SolarSchoolBatchSyncResponse val4 = (SolarSchoolBatchSyncResponse)(object)((result is SolarSchoolBatchSyncResponse) ? result : null);
					_003Csuccess_003E5__2 = val4 != null && (int)val4.ErrorCode == 0 && val4.FailedIndex < 0;
					if (!_003Csuccess_003E5__2)
					{
						session.HasFailed = true;
						int num2 = ((val4 != null) ? val4.FailedIndex : (-1));
						DataOneofCase val5 = (DataOneofCase)((num2 >= 0 && num2 < request.SyncData.Count) ? ((int)request.SyncData[num2].DataCase) : 0);
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray4<(string, object)> buffer = default;
						buffer[0] = ("errorCode", (val4 != null) ? new Nullable(val4.ErrorCode) : ((Nullable)null));
						buffer[1] = ("failedIndex", num2);
						buffer[2] = ("failedCase", val5);
						buffer[3] = ("sentCount", request.SyncData.Count);
						instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 批量同步上报失败，强制退出局内", (ReadOnlySpan<(string, object)>)buffer);
						if (session == solarSchoolController.CurrentBatchSyncSession)
						{
							if (val4 != null && (int)val4.ErrorCode != 0)
							{
								solarSchoolController.ShowServerFailedTip(val4.ErrorCode, (EResponseMessageId)24161);
							}
							solarSchoolController.ExitGameplayOnServerFailed();
						}
					}
					end_IL_0021:;
				}
				catch (Exception ex)
				{
					session.HasFailed = true;
					Log.Instance.ErrorWithStack((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 批量同步异常，强制退出局内", ex, default(ReadOnlySpan<(string, object)>));
					if (session == solarSchoolController.CurrentBatchSyncSession)
					{
						solarSchoolController.ExitGameplayOnServerFailed();
					}
				}
				finally
				{
					if (num < 0)
					{
						if (_003CrequestSent_003E5__3)
						{
							solarSchoolController.LastBatchSyncResponseTime = TimerSystem.RealTimeInstance.Now;
						}
						completionSource.TrySetResult(_003Csuccess_003E5__2);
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
	private struct _003CSendLoadAsync_003Ed__59 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolLoadRequest request;

		public Action<bool> onFinish;

		public SolarSchoolController _003C_003E4__this;

		public Action onServerLoaded;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00df: Invalid comparison between Unknown and I4
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_016a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolController solarSchoolController = _003C_003E4__this;
			try
			{
				SolarSchoolLoadResponse val2;
				try
				{
					Awaiter<IMessage> val;
					if (num != 0)
					{
						val = Net.Instance.CallAsync((ERequestMessageId)27650, (IMessage)(object)request, 0).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendLoadAsync_003Ed__59>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IMessage result = val.GetResult();
					val2 = (SolarSchoolLoadResponse)(object)((result is SolarSchoolLoadResponse) ? result : null);
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 读档请求执行异常", ex, default(ReadOnlySpan<(string, object)>));
					onFinish?.Invoke(obj: false);
					goto end_IL_000e;
				}
				if (val2 == null || (int)val2.ErrorCode != 0)
				{
					if (val2 != null)
					{
						if ((int)val2.ErrorCode == 3100484)
						{
							solarSchoolController.ShowServerFailedTip(val2.ErrorCode, (EResponseMessageId)25460);
							solarSchoolController.ExitGameplayOnServerFailed();
						}
						else
						{
							ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25460);
						}
					}
					onFinish?.Invoke(obj: false);
				}
				else
				{
					SolarSchoolModel.Instance.SetFlowData((IEnumerable<SolarSchoolFlowPb>)val2.Flow);
					onServerLoaded?.Invoke();
					UniTaskExtensions.Forget(solarSchoolController.ApplyLoadedSave(request.ActivityId, request.SlotId, val2.SavePb, onFinish));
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
	private struct _003CSendNetworkRequestsAsync_003Ed__49 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolController solarSchoolController = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0026;
				}
				if (!solarSchoolController.IsSendingNetworkRequest)
				{
					solarSchoolController.IsSendingNetworkRequest = true;
					goto IL_0026;
				}
				goto end_IL_000e;
				IL_0026:
				try
				{
					if (num == 0)
					{
						goto IL_003b;
					}
					goto IL_00c5;
					IL_00c5:
					Func<UniTask> func = default;
					if (solarSchoolController.NetworkRequestQueue.Count > 0)
					{
						func = solarSchoolController.NetworkRequestQueue.Dequeue();
						goto IL_003b;
					}
					goto end_IL_0026;
					IL_003b:
					try
					{
						Awaiter val2;
						if (num != 0)
						{
							UniTask val = func();
							val2 = val.GetAwaiter();
							if (!val2.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val2;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSendNetworkRequestsAsync_003Ed__49>(ref val2, ref this);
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
					catch (Exception ex)
					{
						Log.Instance.ErrorWithStack((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 网络请求队列执行异常", ex, default(ReadOnlySpan<(string, object)>));
					}
					goto IL_00c5;
					end_IL_0026:;
				}
				finally
				{
					if (num < 0)
					{
						solarSchoolController.IsSendingNetworkRequest = false;
					}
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
	private struct _003CSendSaveAsync_003Ed__55 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BatchSyncSession session;

		public SolarSchoolSaveRequest request;

		public SolarSchoolController _003C_003E4__this;

		public SolarSchoolSlotLocalData localRecordSnapshot;

		public Action<bool> onFinish;

		private bool _003Csuccess_003E5__2;

		private SolarSchoolGamePlayModel _003Cmodel_003E5__3;

		private Awaiter _003C_003Eu__1;

		private Awaiter<IMessage> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0062: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_018d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_0196: Unknown result type (might be due to invalid IL or missing references)
			//IL_019b: Unknown result type (might be due to invalid IL or missing references)
			//IL_024a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_028c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0362: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolController solarSchoolController = _003C_003E4__this;
			try
			{
				if ((uint)num > 1u)
				{
					_003Csuccess_003E5__2 = false;
				}
				try
				{
					Awaiter<IMessage> val;
					Awaiter val3;
					if (num != 0)
					{
						if (num == 1)
						{
							val = _003C_003Eu__2;
							_003C_003Eu__2 = default;
							num = (_003C_003E1__state = -1);
							goto IL_01e7;
						}
						YieldAwaitable val2 = UniTask.Yield();
						val3 = val2.GetAwaiter();
						if (!val3.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val3;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CSendSaveAsync_003Ed__55>(ref val3, ref this);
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
					if (session.HasFailed)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("slotId", request.SavePb.Preview.SlotId);
						buffer[1] = ("reason", request.Reason);
						instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 存档取消：前序批量同步失败", (ReadOnlySpan<(string, object)>)buffer);
						if (session == solarSchoolController.CurrentBatchSyncSession)
						{
							solarSchoolController.ExitGameplayOnServerFailed();
						}
					}
					else
					{
						_003Cmodel_003E5__3 = SolarSchoolGamePlayModel.Instance;
						if (!session.IsDiscarded && session == solarSchoolController.CurrentBatchSyncSession && _003Cmodel_003E5__3.IsInGamePlay && _003Cmodel_003E5__3.ActivityId == request.ActivityId)
						{
							val = Net.Instance.CallAsync((ERequestMessageId)23862, (IMessage)(object)request, 0).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CSendSaveAsync_003Ed__55>(ref val, ref this);
								return;
							}
							goto IL_01e7;
						}
					}
					goto end_IL_001a;
					IL_01e7:
					IMessage result = val.GetResult();
					SolarSchoolSaveResponse val4 = (SolarSchoolSaveResponse)(object)((result is SolarSchoolSaveResponse) ? result : null);
					if (session == solarSchoolController.CurrentBatchSyncSession && _003Cmodel_003E5__3.IsInGamePlay && _003Cmodel_003E5__3.ActivityId == request.ActivityId)
					{
						int slotId = request.SavePb.Preview.SlotId;
						if (val4 == null || (int)val4.ErrorCode != 0)
						{
							Log instance2 = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
							buffer2[0] = ("errorCode", (val4 != null) ? new Nullable(val4.ErrorCode) : ((Nullable)null));
							buffer2[1] = ("slotId", slotId);
							buffer2[2] = ("reason", request.Reason);
							instance2.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 存档失败，强制退出局内", (ReadOnlySpan<(string, object)>)buffer2);
							if (val4 != null)
							{
								solarSchoolController.ShowServerFailedTip(val4.ErrorCode, (EResponseMessageId)29934);
							}
							solarSchoolController.ExitGameplayOnServerFailed();
						}
						else
						{
							Log instance3 = Log.Instance;
							_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
							buffer3[0] = ("slotId", slotId);
							buffer3[1] = ("reason", request.Reason);
							buffer3[2] = ("gameDay", request.SavePb.Preview.GameDay);
							instance3.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 存档成功", (ReadOnlySpan<(string, object)>)buffer3);
							SolarSchoolModel.Instance.SetFlowData((IEnumerable<SolarSchoolFlowPb>)val4.Flow);
							SolarSchoolModel.Instance.GetActivityData(request.ActivityId)?.UpdateSavePreview(request.SavePb.Preview);
							EventSystem.Instance.Emit(EEventName.SolarSchoolSaveUpdate);
							_003Csuccess_003E5__2 = SolarSchoolUtils.SaveLocalSlot(request.ActivityId, slotId, localRecordSnapshot);
							_003Cmodel_003E5__3 = null;
						}
					}
					end_IL_001a:;
				}
				catch (Exception ex)
				{
					Log.Instance.ErrorWithStack((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 存档请求执行异常", ex, default(ReadOnlySpan<(string, object)>));
					if (session == solarSchoolController.CurrentBatchSyncSession)
					{
						solarSchoolController.ExitGameplayOnServerFailed();
					}
				}
				finally
				{
					if (num < 0)
					{
						onFinish?.Invoke(_003Csuccess_003E5__2);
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
	private struct _003CWaitBatchSyncCooldownAsync_003Ed__48 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public SolarSchoolController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SolarSchoolController solarSchoolController = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00f3;
				}
				if (solarSchoolController.LastBatchSyncResponseTime.HasValue)
				{
					double num2 = solarSchoolController.LastBatchSyncResponseTime.Value + 500.0 - TimerSystem.RealTimeInstance.Now;
					if (!(num2 <= 0.0))
					{
						Log.Instance.Info((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 距上批同步不足冷却时间，延后发送", new ReadOnlySpan<(string, object)>(("waitMs", (object)num2)));
						UniTask val2 = TimerSystem.RealTimeInstance.Wait((float)Math.Max(num2, 20.0), (Stat)null);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CWaitBatchSyncCooldownAsync_003Ed__48>(ref val, ref this);
							return;
						}
						goto IL_00f3;
					}
				}
				goto end_IL_000e;
				IL_00f3:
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

	private readonly Queue<(int FlowId, int PlotId)> ReadPlotQueue = new Queue<(int, int)>();

	private bool IsSendingReadPlot;

	private readonly List<SolarSchoolBatchSyncData> PendingSyncList = new List<SolarSchoolBatchSyncData>();

	private readonly Dictionary<ESolarSchoolSecondAttr, (AttrChangeSyncDataPb Change, int StartValue)> PendingAttrChangeMap = new Dictionary<ESolarSchoolSecondAttr, (AttrChangeSyncDataPb, int)>();

	private readonly Dictionary<int, ItemDeltaPb> PendingItemChangeMap = new Dictionary<int, ItemDeltaPb>();

	private const int MaxBatchSyncCount = 256;

	private int PredictedLastSyncedGameDay;

	private readonly Queue<Func<UniTask>> NetworkRequestQueue = new Queue<Func<UniTask>>();

	private bool IsSendingNetworkRequest;

	private BatchSyncSession CurrentBatchSyncSession = new BatchSyncSession();

	private double? LastBatchSyncResponseTime;

	private const int BatchSyncCooldownMs = 500;

	private static SolarSchoolController? _Instance;

	public static SolarSchoolController Instance => _Instance;

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiView_SolarSchoolActivityMain";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new SolarSchoolActivityView();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		return new SolarSchoolActivityData();
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return false;
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)28777, (Action<IMessage, CallbackStatus>)OnSolarSchoolTaskUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)16721, (Action<IMessage, CallbackStatus>)OnSolarSchoolGalleryUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)28777);
		Net.Instance.UnRegister((ENotifyMessageId)16721);
	}

	private void OnSolarSchoolGalleryUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SolarSchoolGalleryUpdateNotify val = (SolarSchoolGalleryUpdateNotify)msg;
		SolarSchoolActivityData currentActivityData = SolarSchoolModel.Instance.GetCurrentActivityData();
		currentActivityData.UpdateGalleryInfo((IEnumerable<SolarSchoolGalleryPb>)val.Gallery);
		currentActivityData.IsUnlockGallery |= val.GalleryEntryUnlocked;
		EventSystem.Instance.Emit(EEventName.SolarSchoolGalleryUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, currentActivityData.Id);
	}

	private void OnSolarSchoolTaskUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		SolarSchoolTaskUpdateNotify val = (SolarSchoolTaskUpdateNotify)msg;
		SolarSchoolActivityData currentActivityData = SolarSchoolModel.Instance.GetCurrentActivityData();
		currentActivityData.UpdateTaskInfo((IEnumerable<SolarSchoolTaskTypePb>)val.Task);
		EventSystem.Instance.Emit(EEventName.SolarSchoolRewardTaskUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, currentActivityData.Id);
	}

	public bool StartGame(int activityId)
	{
		return SolarSchoolGamePlayModel.Instance.InitGame(activityId);
	}

	public void RecordReadPlot(int flowId, int plotId)
	{
		ReadPlotQueue.Enqueue((flowId, plotId));
		SendNextReadPlot();
	}

	private void SendNextReadPlot()
	{
		if (IsSendingReadPlot || ReadPlotQueue.Count == 0)
		{
			return;
		}
		IsSendingReadPlot = true;
		(int, int) tuple = ReadPlotQueue.Peek();
		int flowId = tuple.Item1;
		int plotId = tuple.Item2;
		SolarSchoolSetFlowRequest val = SolarSchoolSetFlowRequest.Create();
		val.SolarSchoolFlowId = flowId;
		val.ReadPlot.Add(plotId);
		Net.Instance.Call((ERequestMessageId)22302, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			SolarSchoolSetFlowResponse val2 = (SolarSchoolSetFlowResponse)(object)((msg is SolarSchoolSetFlowResponse) ? msg : null);
			if (val2 == null)
			{
				FinishReadPlotRequest();
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 20007);
				FinishReadPlotRequest();
			}
			else
			{
				SolarSchoolModel.Instance.RecordReadPlot(flowId, plotId);
				FinishReadPlotRequest();
			}
		}), 0);
	}

	private void FinishReadPlotRequest()
	{
		ReadPlotQueue.Dequeue();
		IsSendingReadPlot = false;
		SendNextReadPlot();
	}

	public void GetRewardTaskReward(SolarSchoolTaskType taskType, List<int> taskIds)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolOneKeyRewardRequest val = SolarSchoolOneKeyRewardRequest.Create();
		val.TaskType = taskType;
		val.TaskId.AddRange((IEnumerable<int>)taskIds);
		Net.Instance.Call((ERequestMessageId)25609, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			SolarSchoolOneKeyRewardResponse val2 = (SolarSchoolOneKeyRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 15999);
			}
		}), 0);
	}

	public void GetRewardTaskProgressReward(int activity)
	{
		SolarSchoolTaskProgressRewardRequest val = SolarSchoolTaskProgressRewardRequest.Create();
		val.ActivityId = activity;
		Net.Instance.Call((ERequestMessageId)22033, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			SolarSchoolTaskProgressRewardResponse val2 = (SolarSchoolTaskProgressRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 19913);
			}
			else
			{
				SolarSchoolActivityData currentActivityData = SolarSchoolModel.Instance.GetCurrentActivityData();
				if (currentActivityData != null)
				{
					currentActivityData.IsGetLimitTaskProgressReward = val2.Activity.LimitTaskProgressRewarded;
					EventSystem.Instance.Emit(EEventName.SolarSchoolRewardTaskUpdate);
					EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, currentActivityData.Id);
				}
			}
		}), 0);
	}

	public void GetGalleryReward(List<int> ids)
	{
		SolarSchoolOneKeyGalleryRewardRequest val = SolarSchoolOneKeyGalleryRewardRequest.Create();
		val.Id.AddRange((IEnumerable<int>)ids);
		Net.Instance.Call((ERequestMessageId)23391, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			SolarSchoolOneKeyGalleryRewardResponse val2 = (SolarSchoolOneKeyGalleryRewardResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 21496);
			}
		}), 0);
	}

	public void EnqueueAttrChange(ESolarSchoolSecondAttr attr, int oldValue, int newValue)
	{
		int num = newValue - oldValue;
		if (num != 0)
		{
			if (!PendingAttrChangeMap.TryGetValue(attr, out (AttrChangeSyncDataPb, int) value))
			{
				AttrChangeSyncDataPb val = AttrChangeSyncDataPb.Create();
				val.AttrType = (SolarSchoolAttrType)attr;
				SolarSchoolBatchSyncData val2 = SolarSchoolBatchSyncData.Create();
				val2.AttrChange = val;
				PendingSyncList.Add(val2);
				value = (val, oldValue);
				PendingAttrChangeMap.Add(attr, value);
			}
			if (num > 0)
			{
				var (val3, _) = value;
				val3.AttrAdd += num;
			}
			else
			{
				var (val4, _) = value;
				val4.AttrCost -= num;
			}
		}
	}

	public void EnqueueUnlockNpc(int roleId)
	{
		UnlockNpcSyncDataPb val = UnlockNpcSyncDataPb.Create();
		val.NpcId.Add(roleId);
		SolarSchoolBatchSyncData val2 = SolarSchoolBatchSyncData.Create();
		val2.UnlockNpc = val;
		PendingSyncList.Add(val2);
	}

	public void EnqueueNpcFavorChange(int roleId, int favorAbsolute, int favorLevel)
	{
		NpcFavorChangeSyncDataPb val = NpcFavorChangeSyncDataPb.Create();
		val.NpcId = roleId;
		val.FavorAbsolute = favorAbsolute;
		val.FavorLevel = favorLevel;
		SolarSchoolBatchSyncData val2 = SolarSchoolBatchSyncData.Create();
		val2.NpcFavorChange = val;
		PendingSyncList.Add(val2);
	}

	public void EnqueueJoinInfluence(int influenceId)
	{
		JoinInfluenceSyncDataPb val = JoinInfluenceSyncDataPb.Create();
		val.InfluenceId.Add(influenceId);
		SolarSchoolBatchSyncData val2 = SolarSchoolBatchSyncData.Create();
		val2.JoinInfluence = val;
		PendingSyncList.Add(val2);
	}

	public void EnqueueBehave(int behaviorId, bool isSuccess, ESolarSchoolSpecialState specialState)
	{
		BehaveSyncDataPb val = BehaveSyncDataPb.Create();
		val.BehaviorId = behaviorId;
		val.IsSuccess = isSuccess;
		val.SpecialState = (int)specialState;
		SolarSchoolBatchSyncData val2 = SolarSchoolBatchSyncData.Create();
		val2.Behave = val;
		PendingSyncList.Add(val2);
	}

	public void EnqueueItemChange(int itemId, int delta)
	{
		if (delta != 0)
		{
			if (!PendingItemChangeMap.TryGetValue(itemId, out ItemDeltaPb value))
			{
				value = ItemDeltaPb.Create();
				value.ItemId = itemId;
				ItemChangeSyncDataPb val = ItemChangeSyncDataPb.Create();
				val.Item = value;
				SolarSchoolBatchSyncData val2 = SolarSchoolBatchSyncData.Create();
				val2.ItemChange = val;
				PendingSyncList.Add(val2);
				PendingItemChangeMap.Add(itemId, value);
			}
			if (delta > 0)
			{
				ItemDeltaPb val3 = value;
				val3.ItemAdd += delta;
			}
			else
			{
				ItemDeltaPb val4 = value;
				val4.ItemCost -= delta;
			}
		}
	}

	public void EnqueueExamFinish(int examId, int score)
	{
		ExamFinishSyncDataPb val = ExamFinishSyncDataPb.Create();
		val.ExamId = examId;
		val.Score = score;
		SolarSchoolBatchSyncData val2 = SolarSchoolBatchSyncData.Create();
		val2.ExamFinish = val;
		PendingSyncList.Add(val2);
	}

	public void EnqueueShopBuy(int shopId, int goodsId, int count)
	{
		ShopBuySyncDataPb val = ShopBuySyncDataPb.Create();
		val.ShopId = shopId;
		val.GoodsId = goodsId;
		val.Count = count;
		SolarSchoolBatchSyncData val2 = SolarSchoolBatchSyncData.Create();
		val2.ShopBuy = val;
		PendingSyncList.Add(val2);
	}

	public void EnqueueCompleteQuest(int questId)
	{
		CompleteQuestSyncDataPb val = CompleteQuestSyncDataPb.Create();
		val.QuestId.Add(questId);
		SolarSchoolBatchSyncData val2 = SolarSchoolBatchSyncData.Create();
		val2.CompleteQuest = val;
		PendingSyncList.Add(val2);
	}

	public void ResetBatchSync()
	{
		ClearPendingSync();
		CurrentBatchSyncSession = new BatchSyncSession();
	}

	private void ClearPendingSync()
	{
		PendingSyncList.Clear();
		PendingAttrChangeMap.Clear();
		PendingItemChangeMap.Clear();
	}

	public void DiscardBatchSync()
	{
		CurrentBatchSyncSession.IsDiscarded = true;
		ClearPendingSync();
	}

	public void DiscardPendingSyncBeforeNewCycle()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (PendingSyncList.Count == 0)
		{
			return;
		}
		List<DataOneofCase> list = new List<DataOneofCase>(PendingSyncList.Count);
		foreach (SolarSchoolBatchSyncData pendingSync in PendingSyncList)
		{
			list.Add(pendingSync.DataCase);
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("count", PendingSyncList.Count);
		buffer[1] = ("dataCases", string.Join(",", list));
		instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 新周目存档前存在未发送的批量同步，已丢弃", (ReadOnlySpan<(string, object)>)buffer);
		ClearPendingSync();
	}

	public void FlushBatchSync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(QueueBatchSyncAsync());
	}

	public void FlushDayEndBatchSync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.Forget<bool>(QueueBatchSyncAsync(sendWhenEmpty: true));
	}

	private UniTask<bool> QueueBatchSyncAsync(bool sendWhenEmpty = false)
	{
		//IL_0137: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		BatchSyncSession session = CurrentBatchSyncSession;
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int activityId = instance.ActivityId;
		SolarSchoolBatchSyncRequest request = null;
		if (((PendingSyncList.Count > 0) | sendWhenEmpty) && activityId != 0)
		{
			request = SolarSchoolBatchSyncRequest.Create();
			request.ActivityId = activityId;
			request.TraceId = instance.TraceId;
			request.GameDayNow = instance.TimeData.DayIndex;
			request.SyncData.AddRange((IEnumerable<SolarSchoolBatchSyncData>)PendingSyncList);
			LogPendingSyncPredictErrors(request.GameDayNow);
			PredictedLastSyncedGameDay = request.GameDayNow;
		}
		if (PendingSyncList.Count > 0 && activityId == 0)
		{
			session.HasFailed = true;
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 批量同步丢弃：ActivityId 已清空", new ReadOnlySpan<(string, object)>(("count", (object)PendingSyncList.Count)));
		}
		ClearPendingSync();
		UniTaskCompletionSource<bool> completionSource = new UniTaskCompletionSource<bool>();
		NetworkRequestQueue.Enqueue(() =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			return SendBatchSyncAsync(session, request, completionSource);
		});
		UniTaskExtensions.Forget(SendNetworkRequestsAsync());
		return completionSource.Task;
	}

	private void LogPendingSyncPredictErrors(int gameDayNow)
	{
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_030d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0231: Unknown result type (might be due to invalid IL or missing references)
		//IL_0236: Unknown result type (might be due to invalid IL or missing references)
		//IL_0373: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0461: Unknown result type (might be due to invalid IL or missing references)
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0546: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		if (PendingSyncList.Count > 256)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("count", PendingSyncList.Count);
			buffer[1] = ("max", 256);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 批量同步预判失败：条数超过服务器上限", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (PendingSyncList.Count > 0 && gameDayNow <= PredictedLastSyncedGameDay)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("gameDayNow", gameDayNow);
			buffer2[1] = ("lastSyncedGameDay", PredictedLastSyncedGameDay);
			buffer2[2] = ("count", PendingSyncList.Count);
			instance2.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 批量同步预判失败：该 GameDay 已同步过", (ReadOnlySpan<(string, object)>)buffer2);
		}
		SolarSchoolGamePlayModel instance3 = SolarSchoolGamePlayModel.Instance;
		int num = Math.Max(gameDayNow - PredictedLastSyncedGameDay, 0);
		Dictionary<ESolarSchoolSecondAttr, long> pendingItemAttrQuota = GetPendingItemAttrQuota();
		foreach (KeyValuePair<ESolarSchoolSecondAttr, (AttrChangeSyncDataPb, int)> item3 in PendingAttrChangeMap)
		{
			ESolarSchoolSecondAttr key = item3.Key;
			(AttrChangeSyncDataPb, int) value = item3.Value;
			AttrChangeSyncDataPb item = value.Item1;
			int item2 = value.Item2;
			Nullable attrConfig = instance3.GetAttrConfig(key);
			if (!attrConfig.HasValue)
			{
				Log instance4 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
				buffer3[0] = ("attr", key);
				buffer3[1] = ("activityId", instance3.ActivityId);
				instance4.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 批量同步预判失败：属性配置缺失", (ReadOnlySpan<(string, object)>)buffer3);
				continue;
			}
			long num2 = (long)item.AttrAdd - (long)item.AttrCost;
			long num3 = item2 + num2;
			SolarSchoolAttr value2 = attrConfig.Value;
			if (num3 >= value2.MinValue)
			{
				value2 = attrConfig.Value;
				if (num3 <= value2.MaxValue)
				{
					goto IL_0363;
				}
			}
			Log instance5 = Log.Instance;
			_003C_003Ey__InlineArray7<(string, object)> buffer4 = default;
			buffer4[0] = ("attr", key);
			buffer4[1] = ("start", item2);
			buffer4[2] = ("add", item.AttrAdd);
			buffer4[3] = ("cost", item.AttrCost);
			buffer4[4] = ("final", num3);
			ref(string, object) reference = ref buffer4[5];
			value2 = attrConfig.Value;
			reference = ("min", value2.MinValue);
			ref(string, object) reference2 = ref buffer4[6];
			value2 = attrConfig.Value;
			reference2 = ("max", value2.MaxValue);
			instance5.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 批量同步预判失败：属性最终值越界", (ReadOnlySpan<(string, object)>)buffer4);
			goto IL_0363;
			IL_0363:
			long valueOrDefault = pendingItemAttrQuota.GetValueOrDefault(key, 0L);
			value2 = attrConfig.Value;
			long num4 = valueOrDefault + (long)value2.DailyMax * (long)num;
			if (key != ESolarSchoolSecondAttr.Fatigue && num2 > num4)
			{
				Log instance6 = Log.Instance;
				_003C_003Ey__InlineArray7<(string, object)> buffer5 = default;
				buffer5[0] = ("attr", key);
				buffer5[1] = ("add", item.AttrAdd);
				buffer5[2] = ("cost", item.AttrCost);
				buffer5[3] = ("quota", num4);
				buffer5[4] = ("itemQuota", valueOrDefault);
				ref(string, object) reference3 = ref buffer5[5];
				value2 = attrConfig.Value;
				reference3 = ("dailyMax", value2.DailyMax);
				buffer5[6] = ("dayFactor", num);
				instance6.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 批量同步预判失败：属性净增长超过额度", (ReadOnlySpan<(string, object)>)buffer5);
			}
			if (key == ESolarSchoolSecondAttr.Money && item.AttrAdd > num4)
			{
				Log instance7 = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer6 = default;
				buffer6[0] = ("add", item.AttrAdd);
				buffer6[1] = ("quota", num4);
				buffer6[2] = ("itemQuota", valueOrDefault);
				ref(string, object) reference4 = ref buffer6[3];
				value2 = attrConfig.Value;
				reference4 = ("dailyMax", value2.DailyMax);
				buffer6[4] = ("dayFactor", num);
				instance7.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 批量同步预判失败：货币总获得超过额度", (ReadOnlySpan<(string, object)>)buffer6);
			}
		}
	}

	private Dictionary<ESolarSchoolSecondAttr, long> GetPendingItemAttrQuota()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		Dictionary<ESolarSchoolSecondAttr, long> dictionary = new Dictionary<ESolarSchoolSecondAttr, long>();
		foreach (ItemDeltaPb value2 in PendingItemChangeMap.Values)
		{
			Nullable item = SolarSchoolConfig.Instance.GetItem(value2.ItemId);
			if (!item.HasValue)
			{
				continue;
			}
			SolarSchoolItem value = item.Value;
			long num = 0L;
			if (value.ItemType == 2)
			{
				num += value2.ItemAdd;
			}
			if (value.CanUse)
			{
				num += value2.ItemCost;
			}
			if (num == 0L)
			{
				continue;
			}
			foreach (var (key, num2) in instance.GetItemAttrDeltas(value))
			{
				if (num2 > 0)
				{
					dictionary[key] = dictionary.GetValueOrDefault(key, 0L) + num2 * num;
				}
			}
		}
		return dictionary;
	}

	[AsyncStateMachine(typeof(_003CSendBatchSyncAsync_003Ed__47))]
	private UniTask SendBatchSyncAsync(BatchSyncSession session, SolarSchoolBatchSyncRequest? request, UniTaskCompletionSource<bool> completionSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSendBatchSyncAsync_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.session = session;
		obj.request = request;
		obj.completionSource = completionSource;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendBatchSyncAsync_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CWaitBatchSyncCooldownAsync_003Ed__48))]
	private UniTask WaitBatchSyncCooldownAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitBatchSyncCooldownAsync_003Ed__48 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitBatchSyncCooldownAsync_003Ed__48>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CSendNetworkRequestsAsync_003Ed__49))]
	private UniTask SendNetworkRequestsAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CSendNetworkRequestsAsync_003Ed__49 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendNetworkRequestsAsync_003Ed__49>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SendReachEnding(int endingId)
	{
		SolarSchoolReachEndingRequest val = SolarSchoolReachEndingRequest.Create();
		val.Id.Add(endingId);
		Net.Instance.Call((ERequestMessageId)27886, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_0008: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			SolarSchoolReachEndingResponse val2 = (SolarSchoolReachEndingResponse)msg;
			if ((int)val2.ErrorCode != 0)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("errorCode", val2.ErrorCode);
				buffer[1] = ("endingId", endingId);
				instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 结局达成上报失败", (ReadOnlySpan<(string, object)>)buffer);
			}
		}), 0);
	}

	public void SendAutoSave(SolarSchoolSaveReason reason, Action<bool>? onFinish = null)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		SendSaveInternal(reason, 0, onFinish);
	}

	private void SendLoadAutoSave(int sourceSlotId, Action<bool>? onFinish)
	{
		SendSaveInternal((SolarSchoolSaveReason)3, 0, onFinish, sourceSlotId);
	}

	public void SendManualSave(int slotId, Action<bool>? onFinish = null)
	{
		int activityId = SolarSchoolGamePlayModel.Instance.ActivityId;
		int saveSlotCount = SolarSchoolConfig.Instance.GetSaveSlotCount(activityId);
		if (slotId <= 0 || slotId >= saveSlotCount)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("slotId", slotId);
			buffer[1] = ("activityId", activityId);
			buffer[2] = ("可用范围", $"1~{saveSlotCount - 1}");
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 手动存档失败：槽位越界或试图覆盖自动档", (ReadOnlySpan<(string, object)>)buffer);
			onFinish?.Invoke(obj: false);
		}
		else
		{
			SendSaveInternal((SolarSchoolSaveReason)0, slotId, onFinish);
		}
	}

	private void SendSaveInternal(SolarSchoolSaveReason reason, int slotId, Action<bool>? onFinish, int loadSourceSlotId = 0)
	{
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Invalid comparison between Unknown and I4
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		int activityId = instance.ActivityId;
		SolarSchoolSavePb? weekSnapshot = instance.GetWeekSnapshot();
		SolarSchoolSavePb val = ((weekSnapshot != null) ? weekSnapshot.Clone() : null);
		SolarSchoolSlotLocalData localRecordSnapshot = instance.GetWeekLocalRecordSnapshot();
		if (((val != null) ? val.Preview : null) == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("reason", reason);
			buffer[1] = ("slotId", slotId);
			instance2.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 存档失败：本周快照尚未定格", (ReadOnlySpan<(string, object)>)buffer);
			onFinish?.Invoke(obj: false);
			return;
		}
		val.Preview.SlotId = slotId;
		val.Preview.LastSaveTime = (long)TimeUtil.Instance.GetServerTime();
		val.Version = SolarSchoolConfig.Instance.GetParamInt(activityId, "SolarSchoolCsCheckResVersion");
		if (reason - 1 <= 1)
		{
			PredictedLastSyncedGameDay = val.Preview.GameDay - 1;
		}
		BatchSyncSession session = CurrentBatchSyncSession;
		SolarSchoolSaveRequest request = SolarSchoolSaveRequest.Create();
		request.ActivityId = activityId;
		request.SavePb = val;
		request.Reason = reason;
		request.LoadSourceSlotId = loadSourceSlotId;
		NetworkRequestQueue.Enqueue(() =>
		{
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			return SendSaveAsync(session, request, localRecordSnapshot, onFinish);
		});
		UniTaskExtensions.Forget(SendNetworkRequestsAsync());
	}

	[AsyncStateMachine(typeof(_003CSendSaveAsync_003Ed__55))]
	private UniTask SendSaveAsync(BatchSyncSession session, SolarSchoolSaveRequest request, SolarSchoolSlotLocalData localRecordSnapshot, Action<bool>? onFinish)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CSendSaveAsync_003Ed__55 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.session = session;
		obj.request = request;
		obj.localRecordSnapshot = localRecordSnapshot;
		obj.onFinish = onFinish;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendSaveAsync_003Ed__55>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ExitGameplayOnServerFailed()
	{
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		if (instance.IsInGamePlay)
		{
			instance.ChangeState(ESolarSchoolStageStateType.GameExit);
			if (SolarSchoolModel.Instance.IsLoadingViewOpen())
			{
				SolarSchoolModel.Instance.FinishAllLoadingPhases();
			}
		}
	}

	private void ShowServerFailedTip(ErrorCode errorCode, EResponseMessageId messageId)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Expected I4, but got Unknown
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected I4, but got Unknown
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Expected I4, but got Unknown
		if (ErrorCodeController.Instance.IsErrorCodeOpen)
		{
			string textByErrorId = ErrorCodeConfig.Instance.GetTextByErrorId(errorCode);
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ErrorCodeTips);
			confirmBoxDataNew.SetTextArgs($"[{(int)messageId}][{(int)errorCode}]:{textByErrorId}");
			confirmBoxDataNew.ErrorCode = (int)errorCode;
			confirmBoxDataNew.NotAddChildToTopStackView = true;
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	public void RequestLoad(int activityId, int slotId, Action<bool>? onFinish = null, Action? onServerLoaded = null)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolLoadRequest request = SolarSchoolLoadRequest.Create();
		request.ActivityId = activityId;
		request.SlotId = slotId;
		request.SolarSchoolClientResVersion = SolarSchoolConfig.Instance.GetParamInt(activityId, "SolarSchoolCsCheckResVersion");
		UniTaskExtensions.Forget<bool>(QueueBatchSyncAsync());
		NetworkRequestQueue.Enqueue(() =>
		{
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			return SendLoadAsync(request, onFinish, onServerLoaded);
		});
		UniTaskExtensions.Forget(SendNetworkRequestsAsync());
	}

	[AsyncStateMachine(typeof(_003CSendLoadAsync_003Ed__59))]
	private UniTask SendLoadAsync(SolarSchoolLoadRequest request, Action<bool>? onFinish, Action? onServerLoaded)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CSendLoadAsync_003Ed__59 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.request = request;
		obj.onFinish = onFinish;
		obj.onServerLoaded = onServerLoaded;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSendLoadAsync_003Ed__59>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CApplyLoadedSave_003Ed__60))]
	private UniTask ApplyLoadedSave(int activityId, int slotId, SolarSchoolSavePb save, Action<bool>? onFinish)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CApplyLoadedSave_003Ed__60 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj.slotId = slotId;
		obj.save = save;
		obj.onFinish = onFinish;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CApplyLoadedSave_003Ed__60>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override UniTask<bool> OnOpenSubView(EUiViewName viewName, int activityId = 0)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (viewName == EUiViewName.SolarSchoolEntranceView)
		{
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolEntranceView);
		}
		return UniTask.FromResult<bool>(true);
	}

	public override void OnShowActivityFirstUnlockView(ActivityBaseData data)
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolActivityOpenTipsView);
	}

	public static SolarSchoolController GetOrCreateInstance()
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
		_Instance = new SolarSchoolController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SolarSchoolController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
