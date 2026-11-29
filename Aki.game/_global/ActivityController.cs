using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using Google.Protobuf;

[Controller(0)]
public class ActivityController : ControllerBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CClaimBpRewardsAsync_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityController _003C_003E4__this;

		public int activityId;

		private ActivityBaseData _003Cowner_003E5__2;

		private int _003CreachedLevelBeforeRequest_003E5__3;

		private bool _003CinLimitTimeBeforeRequest_003E5__4;

		private int _003Cgeneration_003E5__5;

		private int _003CrequestSerial_003E5__6;

		private Awaiter<IMessage?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0136: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Expected Obj, but got Unknown
			//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_020a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0242: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityController activityController = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_00d3;
				}
				if (!activityController.BpRewardPending && TryGetBpOwner(activityId, out _003Cowner_003E5__2))
				{
					_003CreachedLevelBeforeRequest_003E5__3 = (ActivityModel.Instance.GetBpData(activityId)?.Bp?.BpLevel).GetValueOrDefault();
					_003CinLimitTimeBeforeRequest_003E5__4 = _003Cowner_003E5__2.CheckIfInLimitTime();
					activityController.BpRewardPending = true;
					_003Cgeneration_003E5__5 = activityController.BpGeneration;
					_003CrequestSerial_003E5__6 = ++activityController.BpRewardSerial;
					ActivityModel.Instance.NotifyBpDataChanged(activityId);
					goto IL_00d3;
				}
				result = false;
				goto end_IL_000e;
				IL_00d3:
				try
				{
					Awaiter<IMessage> val;
					if (num != 0)
					{
						val = activityController.WaitForBpResponseAsync((ERequestMessageId)19846, (IMessage)new ActivityBpRewardRequest
						{
							ActivityId = activityId
						}, _003Cgeneration_003E5__5).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CClaimBpRewardsAsync_003Ed__13>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IMessage result2 = val.GetResult();
					ActivityBpRewardResponse val2 = (ActivityBpRewardResponse)(object)((result2 is ActivityBpRewardResponse) ? result2 : null);
					if (!activityController.OwnsBpRequest(activityId, _003Cowner_003E5__2, _003Cgeneration_003E5__5, _003CrequestSerial_003E5__6, activityController.BpRewardSerial))
					{
						result = false;
					}
					else if (val2 == null || (val2.ActivityId != 0 && val2.ActivityId != activityId) || (int)val2.ErrorCode != 0)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("ActivityId", activityId);
						buffer[1] = ("ErrorCode", (val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null));
						instance.Error((ELogModule)202, (ELogAuthor)38, "[ActivityBp] 一键领取BP奖励失败", (ReadOnlySpan<(string, object)>)buffer);
						ShowBpResponseError((val2 != null) ? new Nullable(val2.ErrorCode) : ((Nullable)null), (EResponseMessageId)29066);
						result = false;
					}
					else
					{
						ActivityBpRewardConfig activity = ActivityBpConfig.Instance.GetActivity(activityId);
						if (activity != null)
						{
							bool flag = _003CinLimitTimeBeforeRequest_003E5__4 && _003Cowner_003E5__2.CheckIfInLimitTime();
							List<int> list = new List<int>();
							List<int> list2 = new List<int>();
							IEnumerator<ActivityBpLevelConfig> enumerator = activity.BpLevels.GetEnumerator();
							try
							{
								while (enumerator.MoveNext())
								{
									ActivityBpLevelConfig current = enumerator.Current;
									if (current.Level <= _003CreachedLevelBeforeRequest_003E5__3)
									{
										if (current.PaidDropId > 0)
										{
											list.Add(current.Level);
										}
										if (flag && current.LimitDropId > 0)
										{
											list2.Add(current.Level);
										}
									}
								}
							}
							finally
							{
								if (num < 0)
								{
									enumerator?.Dispose();
								}
							}
							ActivityModel.Instance.MarkBpTaken(activityId, list, list2);
						}
						result = true;
					}
				}
				finally
				{
					if (num < 0 && _003Cgeneration_003E5__5 == activityController.BpGeneration && _003CrequestSerial_003E5__6 == activityController.BpRewardSerial)
					{
						activityController.BpRewardPending = false;
						ActivityModel.Instance.NotifyBpDataChanged(activityId);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cowner_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cowner_003E5__2 = null;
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
	private struct _003CClaimBpTargetRewardAsync_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public ActivityBpTargetRewardType type;

		public int activityId;

		public ActivityController _003C_003E4__this;

		public int rewardId;

		private ActivityBaseData _003Cowner_003E5__2;

		private bool _003Climited_003E5__3;

		private int _003Clevel_003E5__4;

		private int _003Cgeneration_003E5__5;

		private int _003CrequestSerial_003E5__6;

		private Awaiter<IMessage?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Invalid comparison between Unknown and I4
			//IL_0203: Unknown result type (might be due to invalid IL or missing references)
			//IL_0208: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_018c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0191: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Expected Obj, but got Unknown
			//IL_01c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_0329: Unknown result type (might be due to invalid IL or missing references)
			//IL_0280: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_029f: Unknown result type (might be due to invalid IL or missing references)
			//IL_02a9: Invalid comparison between Unknown and I4
			//IL_0394: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c9: Invalid comparison between Unknown and I4
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityController activityController = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0189;
				}
				ActivityBpTargetRewardType val = type;
				bool flag = (int)val <= 1;
				bool flag2 = flag;
				bool flag3 = TryGetBpOwner(activityId, out _003Cowner_003E5__2);
				if (activityController.BpRewardPending || rewardId <= 0 || !flag2 || !flag3)
				{
					result = false;
				}
				else
				{
					ActivityBpLevelConfig? bpLevel = ActivityBpConfig.Instance.GetBpLevel(activityId, rewardId);
					ActivityBpSnapshot activityBpSnapshot = ActivityModel.Instance.GetBpData(activityId)?.Bp;
					if (!bpLevel.HasValue || activityBpSnapshot == null || activityBpSnapshot.BpLevel < bpLevel.Value.Level)
					{
						result = false;
					}
					else
					{
						_003Climited_003E5__3 = (int)type == 1;
						if (_003Climited_003E5__3 && !_003Cowner_003E5__2.CheckIfInLimitTime())
						{
							result = false;
						}
						else
						{
							int num2 = (_003Climited_003E5__3 ? bpLevel.Value.LimitDropId : bpLevel.Value.PaidDropId);
							_003Clevel_003E5__4 = bpLevel.Value.Level;
							if (num2 > 0 && !activityBpSnapshot.IsTaken(_003Clevel_003E5__4, type))
							{
								activityController.BpRewardPending = true;
								_003Cgeneration_003E5__5 = activityController.BpGeneration;
								_003CrequestSerial_003E5__6 = ++activityController.BpRewardSerial;
								ActivityModel.Instance.NotifyBpDataChanged(activityId);
								goto IL_0189;
							}
							result = false;
						}
					}
				}
				goto end_IL_000e;
				IL_0189:
				try
				{
					Awaiter<IMessage> val2;
					if (num != 0)
					{
						ActivityBpTargetRewardRequest request = new ActivityBpTargetRewardRequest
						{
							ActivityId = activityId,
							RewardId = rewardId,
							Type = type
						};
						val2 = activityController.WaitForBpResponseAsync((ERequestMessageId)22131, (IMessage)(object)request, _003Cgeneration_003E5__5).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CClaimBpTargetRewardAsync_003Ed__14>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IMessage result2 = val2.GetResult();
					ActivityBpTargetRewardResponse val3 = (ActivityBpTargetRewardResponse)(object)((result2 is ActivityBpTargetRewardResponse) ? result2 : null);
					if (!activityController.OwnsBpRequest(activityId, _003Cowner_003E5__2, _003Cgeneration_003E5__5, _003CrequestSerial_003E5__6, activityController.BpRewardSerial))
					{
						result = false;
					}
					else
					{
						int[] levels = new int[1] { _003Clevel_003E5__4 };
						if (val3 == null || val3.ActivityId != activityId || (int)val3.ErrorCode != 0)
						{
							if (val3 != null && val3.ActivityId == activityId && (int)val3.ErrorCode == 2700341)
							{
								MarkBpLevelTaken(activityId, levels, _003Climited_003E5__3);
							}
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray4<(string, object)> buffer = default;
							buffer[0] = ("ActivityId", activityId);
							buffer[1] = ("RewardId", rewardId);
							buffer[2] = ("Type", type);
							buffer[3] = ("ErrorCode", (val3 != null) ? new Nullable(val3.ErrorCode) : ((Nullable)null));
							instance.Error((ELogModule)202, (ELogAuthor)38, "[ActivityBp] 领取指定BP奖励失败", (ReadOnlySpan<(string, object)>)buffer);
							ShowBpResponseError((val3 != null) ? new Nullable(val3.ErrorCode) : ((Nullable)null), (EResponseMessageId)26169);
							result = false;
						}
						else
						{
							MarkBpLevelTaken(activityId, levels, _003Climited_003E5__3);
							result = true;
						}
					}
				}
				finally
				{
					if (num < 0 && _003Cgeneration_003E5__5 == activityController.BpGeneration && _003CrequestSerial_003E5__6 == activityController.BpRewardSerial)
					{
						activityController.BpRewardPending = false;
						ActivityModel.Instance.NotifyBpDataChanged(activityId);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cowner_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cowner_003E5__2 = null;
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
	private struct _003CClaimBpTaskRewardsAsync_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public int activityId;

		public ActivityController _003C_003E4__this;

		public IEnumerable<int> taskIds;

		private ActivityBaseData _003Cowner_003E5__2;

		private List<int> _003Cids_003E5__3;

		private int _003Cgeneration_003E5__4;

		private int _003CrequestSerial_003E5__5;

		private Awaiter<IMessage?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			//IL_0145: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Expected Obj, but got Unknown
			//IL_0219: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_0107: Unknown result type (might be due to invalid IL or missing references)
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0125: Unknown result type (might be due to invalid IL or missing references)
			//IL_0127: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityController activityController = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_0088;
				}
				bool flag = TryGetBpOwner(activityId, out _003Cowner_003E5__2);
				if (activityController.BpTaskRewardPending || !flag)
				{
					result = false;
				}
				else
				{
					_003Cids_003E5__3 = CopyPositiveDistinct(taskIds);
					if (_003Cids_003E5__3.Count != 0)
					{
						activityController.BpTaskRewardPending = true;
						_003Cgeneration_003E5__4 = activityController.BpGeneration;
						_003CrequestSerial_003E5__5 = ++activityController.BpTaskRewardSerial;
						goto IL_0088;
					}
					result = false;
				}
				goto end_IL_000e;
				IL_0088:
				try
				{
					Awaiter<IMessage> val2;
					if (num != 0)
					{
						ActivityModel.Instance.NotifyBpDataChanged(activityId);
						ActivityBpTaskRewardRequest val = new ActivityBpTaskRewardRequest
						{
							ActivityId = activityId
						};
						List<int>.Enumerator enumerator = _003Cids_003E5__3.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								int current = enumerator.Current;
								val.TaskIds.Add(current);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
						}
						val2 = activityController.WaitForBpResponseAsync((ERequestMessageId)25032, (IMessage)(object)val, _003Cgeneration_003E5__4).GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CClaimBpTaskRewardsAsync_003Ed__15>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					IMessage result2 = val2.GetResult();
					ActivityBpTaskRewardResponse val3 = (ActivityBpTaskRewardResponse)(object)((result2 is ActivityBpTaskRewardResponse) ? result2 : null);
					if (!activityController.OwnsBpRequest(activityId, _003Cowner_003E5__2, _003Cgeneration_003E5__4, _003CrequestSerial_003E5__5, activityController.BpTaskRewardSerial))
					{
						result = false;
					}
					else if (val3 == null || (val3.ActivityId != 0 && val3.ActivityId != activityId) || (int)val3.ErrorCode != 0)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("ActivityId", activityId);
						buffer[1] = ("ErrorCode", (val3 != null) ? new Nullable(val3.ErrorCode) : ((Nullable)null));
						instance.Error((ELogModule)202, (ELogAuthor)38, "[ActivityBp] 领取BP任务奖励失败", (ReadOnlySpan<(string, object)>)buffer);
						ShowBpResponseError((val3 != null) ? new Nullable(val3.ErrorCode) : ((Nullable)null), (EResponseMessageId)20858);
						result = false;
					}
					else
					{
						ActivityModel instance2 = ActivityModel.Instance;
						int num2 = activityId;
						IEnumerable<int> enumerable2;
						if (val3.SuccessTaskIds.Count <= 0)
						{
							IEnumerable<int> enumerable = _003Cids_003E5__3;
							enumerable2 = enumerable;
						}
						else
						{
							IEnumerable<int> enumerable = (IEnumerable<int>)val3.SuccessTaskIds;
							enumerable2 = enumerable;
						}
						instance2.MarkBpTasksTaken(num2, enumerable2);
						result = true;
					}
				}
				finally
				{
					if (num < 0 && _003Cgeneration_003E5__4 == activityController.BpGeneration && _003CrequestSerial_003E5__5 == activityController.BpTaskRewardSerial)
					{
						activityController.BpTaskRewardPending = false;
						if (ActivityModel.Instance.GetActivityById(activityId) == _003Cowner_003E5__2)
						{
							ActivityModel.Instance.NotifyBpDataChanged(activityId);
						}
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cowner_003E5__2 = null;
				_003Cids_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cowner_003E5__2 = null;
			_003Cids_003E5__3 = null;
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
	private struct _003CInitActivityDataOnWorldDone_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ActivityController _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityController activityController = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num != 0)
				{
					val = activityController.RequestActivityData().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CInitActivityDataOnWorldDone_003Ed__52>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				if (val.GetResult())
				{
					EventSystem.Instance.Emit(EEventName.ActivityDataInitComplete);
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
	private struct _003CRequestActivityData_003Ed__64 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			bool result;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b6;
				}
				if (FunctionModel.Instance.IsOpen(10053))
				{
					UniTaskCompletionSource<bool> promise = new UniTaskCompletionSource<bool>();
					ActivityRequest val2 = ActivityRequest.Create();
					Net.Instance.Call((ERequestMessageId)24362, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
					{
						//IL_0001: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Expected Obj, but got Unknown
						//IL_0019: Unknown result type (might be due to invalid IL or missing references)
						//IL_0026: Unknown result type (might be due to invalid IL or missing references)
						ActivityResponse val3 = (ActivityResponse)msg;
						if (val3 == null)
						{
							promise.TrySetResult(false);
						}
						else if ((int)val3.ErrorCode != 0)
						{
							ErrorCodeController.Instance.OpenErrorCodeTipView(val3.ErrorCode, 16547);
							promise.TrySetResult(false);
						}
						else
						{
							ActivityModel.Instance.OnReceiveMessageData((IReadOnlyList<ActivityData>)val3.Activities);
							ActivityModel.Instance.InitCache();
							promise.TrySetResult(true);
						}
					}), 0);
					val = promise.Task.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestActivityData_003Ed__64>(ref val, ref this);
						return;
					}
					goto IL_00b6;
				}
				result = false;
				goto end_IL_0007;
				IL_00b6:
				result = val.GetResult();
				end_IL_0007:;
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
	private struct _003CWaitForBpResponseAsync_003Ed__21 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IMessage> _003C_003Et__builder;

		public ERequestMessageId requestId;

		public IMessage request;

		public int generation;

		public ActivityController _003C_003E4__this;

		private Awaiter<IMessage> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ActivityController activityController = _003C_003E4__this;
			IMessage result2;
			try
			{
				try
				{
					Awaiter<IMessage> val;
					if (num != 0)
					{
						val = Net.Instance.CallAsync(requestId, request, 0).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<IMessage>, _003CWaitForBpResponseAsync_003Ed__21>(ref val, ref this);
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
					result2 = ((generation == activityController.BpGeneration) ? result : null);
				}
				catch (Exception ex)
				{
					if (generation != activityController.BpGeneration)
					{
						result2 = null;
					}
					else
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("Request", requestId);
						buffer[1] = ("Error", ex.Message);
						instance.Error((ELogModule)202, (ELogAuthor)38, "[ActivityBp] 请求失败", (ReadOnlySpan<(string, object)>)buffer);
						result2 = null;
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

	private int BpGeneration;

	private int BpRewardSerial;

	private int BpTaskRewardSerial;

	private bool BpRewardPending;

	private bool BpTaskRewardPending;

	private TimerHandle? CheckActivityTimer;

	private bool IsDataInit;

	private TimerHandle? RefreshTimer;

	private HashSet<Action<float>> RefreshTimerDelegateSet = new HashSet<Action<float>>();

	private Action<float>[] RefreshTimerDelegateSnapshot = Array.Empty<Action<float>>();

	private static ActivityController? _Instance;

	public static ActivityController Instance => _Instance;

	private void RegisterBpNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)24618, (Action<IMessage, CallbackStatus>)OnBpUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)17334, (Action<IMessage, CallbackStatus>)OnBpTaskInfoNotify);
		Net.Instance.Register((ENotifyMessageId)15698, (Action<IMessage, CallbackStatus>)OnBpTaskUpdateNotify);
	}

	private void UnRegisterBpNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)24618);
		Net.Instance.UnRegister((ENotifyMessageId)17334);
		Net.Instance.UnRegister((ENotifyMessageId)15698);
	}

	private void ResetBpRequests()
	{
		BpGeneration++;
		BpRewardSerial++;
		BpTaskRewardSerial++;
		BpRewardPending = false;
		BpTaskRewardPending = false;
	}

	private void OnBpUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		ActivityBpUpdateNotify val = (ActivityBpUpdateNotify)(object)((msg is ActivityBpUpdateNotify) ? msg : null);
		if (val != null && val.BpInfo != null)
		{
			ActivityModel.Instance.ApplyBpInfo(val.BpInfo);
		}
	}

	private void OnBpTaskInfoNotify(IMessage? msg, CallbackStatus? _)
	{
		ActivityBpTaskInfoNotify val = (ActivityBpTaskInfoNotify)(object)((msg is ActivityBpTaskInfoNotify) ? msg : null);
		if (val != null)
		{
			ActivityModel.Instance.ApplyBpTasks(val.ActivityId, (IEnumerable<ConditionTask>)val.Tasks);
		}
	}

	private void OnBpTaskUpdateNotify(IMessage? msg, CallbackStatus? _)
	{
		ActivityBpTaskUpdateNotify val = (ActivityBpTaskUpdateNotify)(object)((msg is ActivityBpTaskUpdateNotify) ? msg : null);
		if (val != null)
		{
			ActivityModel.Instance.ApplyBpTaskUpdates(val.ActivityId, (IEnumerable<ConditionTask>)val.Tasks);
		}
	}

	public bool IsBpRewardPending()
	{
		return BpRewardPending;
	}

	public bool IsBpTaskRewardPending()
	{
		return BpTaskRewardPending;
	}

	[AsyncStateMachine(typeof(_003CClaimBpRewardsAsync_003Ed__13))]
	public UniTask<bool> ClaimBpRewardsAsync(int activityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CClaimBpRewardsAsync_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClaimBpRewardsAsync_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CClaimBpTargetRewardAsync_003Ed__14))]
	public UniTask<bool> ClaimBpTargetRewardAsync(int activityId, int rewardId, ActivityBpTargetRewardType type)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CClaimBpTargetRewardAsync_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj.rewardId = rewardId;
		obj.type = type;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClaimBpTargetRewardAsync_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CClaimBpTaskRewardsAsync_003Ed__15))]
	public UniTask<bool> ClaimBpTaskRewardsAsync(int activityId, IEnumerable<int> taskIds)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CClaimBpTaskRewardsAsync_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.activityId = activityId;
		obj.taskIds = taskIds;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CClaimBpTaskRewardsAsync_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void MarkBpLevelTaken(int activityId, int[] levels, bool limited)
	{
		if (limited)
		{
			ActivityModel.Instance.MarkBpTaken(activityId, Array.Empty<int>(), levels);
		}
		else
		{
			ActivityModel.Instance.MarkBpTaken(activityId, levels, Array.Empty<int>());
		}
	}

	private static bool TryGetBpOwner(int activityId, out ActivityBaseData owner)
	{
		owner = ActivityModel.Instance.GetActivityById(activityId);
		if (activityId > 0 && owner != null && owner.CheckIfInOpenTime())
		{
			return owner.IsUnLock();
		}
		return false;
	}

	private bool OwnsBpActivity(int activityId, ActivityBaseData owner, int generation)
	{
		if (generation == BpGeneration && ActivityModel.Instance.GetActivityById(activityId) == owner && owner.CheckIfInOpenTime())
		{
			return owner.IsUnLock();
		}
		return false;
	}

	private bool OwnsBpRequest(int activityId, ActivityBaseData owner, int generation, int requestSerial, int currentSerial)
	{
		if (requestSerial == currentSerial)
		{
			return OwnsBpActivity(activityId, owner, generation);
		}
		return false;
	}

	private static List<int> CopyPositiveDistinct(IEnumerable<int> values)
	{
		List<int> list = new List<int>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int value in values)
		{
			if (value > 0 && hashSet.Add(value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	[AsyncStateMachine(typeof(_003CWaitForBpResponseAsync_003Ed__21))]
	private UniTask<IMessage?> WaitForBpResponseAsync(ERequestMessageId requestId, IMessage request, int generation)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitForBpResponseAsync_003Ed__21 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IMessage>.Create();
		obj._003C_003E4__this = this;
		obj.requestId = requestId;
		obj.request = request;
		obj.generation = generation;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitForBpResponseAsync_003Ed__21>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static void ShowBpResponseError(Nullable errorCode, EResponseMessageId responseId)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (errorCode.HasValue && (int)errorCode.Value != 0)
		{
			ErrorCodeController.Instance.OpenErrorCodeTipView(errorCode.Value, responseId);
		}
	}

	protected override bool OnInit()
	{
		OnAddEvents();
		OnRegisterNetEvent();
		ActivityManager.Init();
		OnAddOpenViewCheckFunction();
		InputManager.Instance.RegisterOpenViewFunc(EUiViewName.CommonActivityView, OpenActivityView);
		IsDataInit = false;
		return true;
	}

	protected override bool OnClear()
	{
		OnRemoveEvents();
		OnUnRegisterNetEvent();
		ActivityManager.Clear();
		CancelTimer();
		OnRemoveOpenViewCheckFunction();
		IsDataInit = false;
		DisableRefreshTimer();
		ResetBpRequests();
		return true;
	}

	public void EnableRefreshTimer(float interval)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Expected Obj, but got Unknown
		if (RefreshTimer == null)
		{
			RefreshTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnRefreshTimer, interval, 1f, (Stat)null, (string)null, true);
		}
	}

	public void DisableRefreshTimer()
	{
		if (RefreshTimer != null)
		{
			RefreshTimerDelegateSet.Clear();
			RefreshTimerDelegateSnapshot = Array.Empty<Action<float>>();
			TimerSystem.GameplayTimeInstance.Remove(RefreshTimer);
			RefreshTimer = null;
		}
	}

	public void RegisterRefreshTimerDelegate(Action<float> @delegate)
	{
		if (RefreshTimerDelegateSet.Add(@delegate))
		{
			RefreshTimerDelegateSnapshot = NoLinq.ToArray<Action<float>>((IEnumerable<Action<float>>)RefreshTimerDelegateSet);
		}
	}

	public void UnregisterRefreshTimerDelegate(Action<float> @delegate)
	{
		if (RefreshTimerDelegateSet.Remove(@delegate))
		{
			RefreshTimerDelegateSnapshot = NoLinq.ToArray<Action<float>>((IEnumerable<Action<float>>)RefreshTimerDelegateSet);
		}
	}

	private void OnRefreshTimer(float delta)
	{
		if (RefreshTimerDelegateSnapshot.Length != 0)
		{
			Action<float>[] refreshTimerDelegateSnapshot = RefreshTimerDelegateSnapshot;
			for (int i = 0; i < refreshTimerDelegateSnapshot.Length; i++)
			{
				refreshTimerDelegateSnapshot[i](delta);
			}
		}
	}

	private void OpenActivityView()
	{
		OpenActivityById(0, EActivityViewOpenType.HotKey);
	}

	protected void OnAddOpenViewCheckFunction()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.CommonActivityView, CheckCanOpen, "ActivityController.CheckCanOpen");
	}

	protected void OnRemoveOpenViewCheckFunction()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.CommonActivityView, CheckCanOpen);
	}

	public bool CheckCanOpen(EUiViewName viewName, object param)
	{
		if (!FunctionModel.Instance.IsOpen(10053))
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
			return false;
		}
		return ActivityModel.Instance.GetCurrentShowingActivities().Count != 0;
	}

	public bool CheckCanOpenWithoutPrompt()
	{
		if (!FunctionModel.Instance.IsOpen(10053))
		{
			return false;
		}
		return ActivityModel.Instance.GetCurrentShowingActivities().Count != 0;
	}

	private void CheckActivityActiveState()
	{
		ActivityModel.Instance.RefreshShowingActivities();
	}

	public void ShowActivityRefreshAndBackToBattleView()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.ActivityEnd);
		confirmBoxDataNew.FunctionMap.Add(1, ConfirmCallback);
		confirmBoxDataNew.FunctionMap.Add(0, ConfirmCallback);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		static void ConfirmCallback()
		{
			UiManager.Instance.ResetToBattleView();
		}
	}

	private void ShowActivityClose()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.AllActivityClose);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void OnAddEvents()
	{
		EventSystem.Instance.Add(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
		EventSystem.Instance.Add(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Add(EEventName.LocalStorageInitPlayerId, (Action)InitActivityLocalRedPointData);
		EventSystem.Instance.Add<int, IReadOnlyList<int>>(EEventName.OnReceiveActivityData, OnReceiveActivityData);
		EventSystem.Instance.Add<IReadOnlySet<int>>(EEventName.OnActivityClose, OnActivityClose);
		EventSystem.Instance.Add(EEventName.CrossDay, (Action)OnCrossDay);
	}

	private void OnRemoveEvents()
	{
		EventSystem.Instance.Remove(EEventName.OnLoadingNetDataDone, (Action)OnDataDone);
		EventSystem.Instance.Remove(EEventName.WorldDone, (Action)OnWorldDone);
		EventSystem.Instance.Remove(EEventName.LocalStorageInitPlayerId, (Action)InitActivityLocalRedPointData);
		EventSystem.Instance.Remove(EEventName.OnReceiveActivityData, (Delegate)new Action<int, IReadOnlyList<int>>(OnReceiveActivityData));
		EventSystem.Instance.Remove(EEventName.OnActivityClose, (Delegate)new Action<IReadOnlySet<int>>(OnActivityClose));
		EventSystem.Instance.Remove(EEventName.CrossDay, (Action)OnCrossDay);
	}

	private void OnReceiveActivityData(int type, IReadOnlyList<int> activityIds)
	{
		InitActivity(type);
	}

	public void InitActivity(int type)
	{
	}

	private void InitActivityLocalRedPointData()
	{
		ActivityModel.Instance.InitCache();
	}

	protected void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)15215, (Action<IMessage, CallbackStatus>)OnActivityUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)23880, (Action<IMessage, CallbackStatus>)OnActivityDisableNotify);
		RegisterBpNetEvent();
	}

	protected void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)15215);
		Net.Instance.UnRegister((ENotifyMessageId)23880);
		UnRegisterBpNetEvent();
	}

	private void OnDataDone()
	{
		InitTimer();
	}

	private void OnWorldDone()
	{
		if (!IsDataInit)
		{
			IsDataInit = true;
			GameModeController.Instance.AddWorldDoneBlocker(InitActivityDataOnWorldDone);
		}
	}

	[AsyncStateMachine(typeof(_003CInitActivityDataOnWorldDone_003Ed__52))]
	private UniTask InitActivityDataOnWorldDone()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CInitActivityDataOnWorldDone_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CInitActivityDataOnWorldDone_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnActivityClose(IReadOnlySet<int> closeActivities)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected I4, but got Unknown
		foreach (int closeActivity in closeActivities)
		{
			ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(closeActivity);
			if (activityById != null && IsOpeningActivityRelativeView((int)activityById.Type))
			{
				ShowActivityRefreshAndBackToBattleView();
				break;
			}
		}
	}

	private void OnCrossDay()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UniTaskExtensions.ContinueWith<bool>(RequestActivityData(), (Action<bool>)((bool success) =>
		{
			if (success)
			{
				Log.Instance.Info((ELogModule)202, (ELogAuthor)38, "[CrossDay][Activity] 跨天活动数据刷新完成", default(ReadOnlySpan<(string, object)>));
				EventSystem.Instance.Emit(EEventName.ActivityCrossDayRefresh);
			}
		}));
	}

	private void CancelTimer()
	{
		if (CheckActivityTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(CheckActivityTimer);
			CheckActivityTimer = null;
		}
	}

	private void InitTimer()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		CancelTimer();
		CheckActivityTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)OnCheckActivityTimer, 600000f, 1f, (Stat)null, (string)null, false);
	}

	private void OnCheckActivityTimer(float delta)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		RequestActivityData();
	}

	public bool OpenActivityById(int id = 0, EActivityViewOpenType openType = EActivityViewOpenType.Other, object? activityOpenParam = null, Action<bool>? finishCallback = null)
	{
		if (!FunctionModel.Instance.IsOpen(10053))
		{
			GenericPromptController.Instance.ShowPromptByCode("FunctionDisable");
			return false;
		}
		if (ActivityModel.Instance.GetCurrentShowingActivities().Count == 0)
		{
			ShowActivityClose();
			return false;
		}
		if (!UiManager.Instance.IsViewOpen(EUiViewName.CommonActivityView))
		{
			UiManager.Instance.OpenView(EUiViewName.CommonActivityView, new object[3] { openType, id, activityOpenParam }, (bool success, int viewId) =>
			{
				finishCallback?.Invoke(success);
			});
		}
		else
		{
			EventSystem.Instance.Emit(EEventName.ActivityViewChange, id);
		}
		return true;
	}

	public void OpenActivityContentView(ActivityBaseData data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		ActivityManager.GetActivityController(data.Type).OpenView(data);
	}

	public void JumpToViewOrOpenPreGuideQuest(ActivityBaseData data, EUiViewName unlockedJumpToViewName, object? param = null, TOpenViewCallBack? finishCallback = null)
	{
		switch (data.GetActivityOpenStatus())
		{
		case EActivityOpenStatus.Unlocked:
			UiManager.Instance.OpenView(unlockedJumpToViewName, param ?? data, finishCallback);
			break;
		case EActivityOpenStatus.PreGuideQuestPending:
		{
			int unFinishPreGuideQuestId = data.GetUnFinishPreGuideQuestId();
			UiManager.Instance.OpenView(EUiViewName.QuestView, unFinishPreGuideQuestId);
			break;
		}
		}
	}

	public void JumpAndLog(ActivityBaseData data, EUiViewName unlockedJumpToViewName, object? param = null, TOpenViewCallBack? finishCallback = null)
	{
		JumpToViewOrOpenPreGuideQuest(data, unlockedJumpToViewName, param ?? data, finishCallback);
		ActivityModel.Instance.SendActivityViewJumpClickLogData(data);
	}

	public void JumpAndLog(ActivityBaseData data, Action onClicked)
	{
		onClicked();
		ActivityModel.Instance.SendActivityViewJumpClickLogData(data);
	}

	public void JumpAndLog(ActivityBaseData data, Action<ActivityViewJumpClickLogData> onClicked)
	{
		ActivityViewJumpClickLogData defaultActivityViewJumpClickLogData = ActivityModel.Instance.GetDefaultActivityViewJumpClickLogData(data);
		onClicked(defaultActivityViewJumpClickLogData);
		ActivityModel.Instance.SendActivityViewJumpClickLogData(defaultActivityViewJumpClickLogData);
	}

	[AsyncStateMachine(typeof(_003CRequestActivityData_003Ed__64))]
	public UniTask<bool> RequestActivityData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestActivityData_003Ed__64 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestActivityData_003Ed__64>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void RequestReadActivity(ActivityBaseData? activityData)
	{
		ActivityBaseData? activityBaseData = activityData;
		if (activityBaseData != null && activityBaseData.GetIfFirstOpen())
		{
			ActivityFirstReadRequest val = ActivityFirstReadRequest.Create();
			val.ActivityId = activityData.Id;
			Net.Instance.Call((ERequestMessageId)22385, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_0007: Expected Obj, but got Unknown
				//IL_000c: Unknown result type (might be due to invalid IL or missing references)
				//IL_0019: Unknown result type (might be due to invalid IL or missing references)
				ActivityFirstReadResponse val2 = (ActivityFirstReadResponse)msg;
				if (val2 != null)
				{
					if ((int)val2.ErrorCode != 0)
					{
						ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 25675);
					}
					ActivityModel.Instance.OnReceiveActivityRead(activityData.Id);
				}
			}), 0);
		}
		ActivityModel.Instance.OnReceiveActivityRead(activityData.Id);
	}

	public void RequestPreOpenActivity(ActivityBaseData? activityData, Action<bool>? callback)
	{
		ActivityBaseData? activityBaseData = activityData;
		if (activityBaseData == null || !activityBaseData.CanPreOpen())
		{
			return;
		}
		ActivityPreOpenRequest val = ActivityPreOpenRequest.Create();
		val.ActivityId = activityData.Id;
		Net.Instance.Call((ERequestMessageId)22797, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			ActivityPreOpenResponse val2 = (ActivityPreOpenResponse)msg;
			if (val2 == null)
			{
				callback?.Invoke(obj: false);
			}
			else if ((int)val2.ErrorCode != 0)
			{
				ErrorCodeController.Instance.OpenErrorCodeTipView(val2.ErrorCode, 16417);
				callback?.Invoke(obj: false);
			}
			else
			{
				EventSystem.Instance.Emit(EEventName.OnActivityPreOpen, activityData.Id);
				callback?.Invoke(obj: true);
			}
		}), 0);
	}

	private void OnActivityUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ActivityUpdateNotify val = (ActivityUpdateNotify)msg;
		ActivityModel.Instance.OnActivityUpdate((IReadOnlyList<ActivityData>)val.Activities);
		CheckActivityActiveState();
	}

	private void OnActivityDisableNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		ActivityDisableNotify val = (ActivityDisableNotify)msg;
		ActivityModel.Instance.OnDisableActivity((IReadOnlyList<int>)val.ActivityIds);
		CheckActivityActiveState();
	}

	public ActivityBaseData CreateActivityData(ActivityData data)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return ActivityManager.GetActivityController(data.Type).CreateActivityData(data);
	}

	public bool IsOpeningActivityRelativeView(int type)
	{
		return ActivityManager.GetActivityController(type)?.GetIsOpeningActivityRelativeView() ?? false;
	}

	public void OpenActivityConditionView(int activityId)
	{
		if (activityId != 0)
		{
			ActivityConditionGroupData param = new ActivityConditionGroupData(activityId);
			UiManager.Instance.OpenView(EUiViewName.ActivityConditionView, param);
		}
	}

	public void CheckIsActivityClose(int? type = null, int? activityId = null)
	{
		if (activityId.HasValue)
		{
			ActivityBaseData? activityById = ActivityModel.Instance.GetActivityById(activityId.Value);
			if (activityById != null && activityById.CheckIfClose())
			{
				ShowActivityRefreshAndBackToBattleView();
			}
		}
		else
		{
			if (!type.HasValue)
			{
				return;
			}
			foreach (ActivityBaseData item in ActivityModel.Instance.GetActivitiesByType(type.Value))
			{
				if (item.CheckIfClose())
				{
					ShowActivityRefreshAndBackToBattleView();
					break;
				}
			}
		}
	}

	public static ActivityController GetOrCreateInstance()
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
		_Instance = new ActivityController();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityController()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
