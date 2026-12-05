using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.WuwaGo.Controller.GameplayEntity;
using CSharpScript.Game.Module.WuwaGo.Model;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

namespace CSharpScript.Game.Module.WuwaGo.Movement;

public class WuWaGoGridMutationService(WuWaGoGameData data) : IWuWaGoGridMutationService
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecuteMovableFloorBatch_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<IWuWaGoMovableFloorBatchResult> _003C_003Et__builder;

		public IReadOnlyList<MovableFloorController> controllers;

		public WuWaGoGridMutationService _003C_003E4__this;

		public string batchSource;

		private List<IMovableFloorMoveRequest> _003Crequests_003E5__2;

		private IReadOnlyList<IGridMoveParticipantExecution> _003CparticipantExecutions_003E5__3;

		private IReadOnlyList<int> _003CmovedRoleIds_003E5__4;

		private Awaiter<bool[]> _003C_003Eu__1;

		private Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_034f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0354: Unknown result type (might be due to invalid IL or missing references)
			//IL_035c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0311: Unknown result type (might be due to invalid IL or missing references)
			//IL_0316: Unknown result type (might be due to invalid IL or missing references)
			//IL_031a: Unknown result type (might be due to invalid IL or missing references)
			//IL_031f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0334: Unknown result type (might be due to invalid IL or missing references)
			//IL_0336: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGridMutationService wuWaGoGridMutationService = _003C_003E4__this;
			IWuWaGoMovableFloorBatchResult result;
			try
			{
				Awaiter<bool[]> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0192;
				}
				Awaiter val2;
				if (num == 1)
				{
					val2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_036b;
				}
				_003Crequests_003E5__2 = new List<IMovableFloorMoveRequest>();
				IEnumerator<MovableFloorController> enumerator = controllers.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						IMovableFloorMoveRequest movableFloorMoveRequest = enumerator.Current.CreateMoveRequest();
						if (movableFloorMoveRequest != null)
						{
							_003Crequests_003E5__2.Add(movableFloorMoveRequest);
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
				if (_003Crequests_003E5__2.Count == 0)
				{
					result = wuWaGoGridMutationService.CreateMovableFloorBatchResult(committed: false);
				}
				else
				{
					if (wuWaGoGridMutationService.ValidateMovableFloorBatchRequests(_003Crequests_003E5__2, batchSource))
					{
						_003CparticipantExecutions_003E5__3 = wuWaGoGridMutationService.CollectParticipantExecutions(_003Crequests_003E5__2);
						_003CmovedRoleIds_003E5__4 = wuWaGoGridMutationService.CollectMovedRoleIds(_003CparticipantExecutions_003E5__3);
						wuWaGoGridMutationService.RunBeforeGridMoveParticipants(_003CparticipantExecutions_003E5__3);
						List<UniTask<bool>> list = new List<UniTask<bool>>();
						List<IMovableFloorMoveRequest>.Enumerator enumerator2 = _003Crequests_003E5__2.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								IMovableFloorMoveRequest current = enumerator2.Current;
								list.Add(wuWaGoGridMutationService.PlayRelocationPresentation(current));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)list).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CExecuteMovableFloorBatch_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_0192;
					}
					wuWaGoGridMutationService.RollbackMovableFloorBatchRequests(_003Crequests_003E5__2, batchSource);
					result = wuWaGoGridMutationService.CreateMovableFloorBatchResult(committed: false);
				}
				goto end_IL_000e;
				IL_036b:
				val2.GetResult();
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("batchSource", batchSource);
				buffer[1] = ("count", _003Crequests_003E5__2.Count);
				instance.Info((ELogModule)348, (ELogAuthor)19, "移动板批量提交完成", (ReadOnlySpan<(string, object)>)buffer);
				result = wuWaGoGridMutationService.CreateMovableFloorBatchResult(committed: true, _003CmovedRoleIds_003E5__4);
				goto end_IL_000e;
				IL_0192:
				bool[] result2 = val.GetResult();
				int num2 = 0;
				while (true)
				{
					if (num2 >= result2.Length)
					{
						WuWaGoGameData wuWaGoGameData = wuWaGoGridMutationService.data;
						List<IMovableFloorMoveRequest>.Enumerator enumerator2 = _003Crequests_003E5__2.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								IMovableFloorMoveRequest current2 = enumerator2.Current;
								wuWaGoGameData.RemoveGridByKey(current2.RelocationRequest.OldKey);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						enumerator2 = _003Crequests_003E5__2.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								IWuWaGoGridRelocationRequest relocationRequest = enumerator2.Current.RelocationRequest;
								wuWaGoGameData.RegisterRelocatedGrid(relocationRequest.Grid, relocationRequest.TargetCoordinate);
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						enumerator2 = _003Crequests_003E5__2.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								IMovableFloorMoveRequest current3 = enumerator2.Current;
								IEnumerator<IWuWaGoGridMoveParticipant> enumerator3 = current3.RelocationRequest.Participants.GetEnumerator();
								try
								{
									while (enumerator3.MoveNext())
									{
										enumerator3.Current.CommitGridMove?.Invoke(current3.RelocationRequest);
									}
								}
								finally
								{
									if (num < 0)
									{
										enumerator3?.Dispose();
									}
								}
								current3.Controller.FinishMoveRequest();
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						wuWaGoGameData.RebuildAllGridLinks();
						UniTask val3 = wuWaGoGridMutationService.RunAfterGridMoveParticipants(_003CparticipantExecutions_003E5__3);
						val2 = val3.GetAwaiter();
						if (val2.IsCompleted)
						{
							break;
						}
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteMovableFloorBatch_003Ed__3>(ref val2, ref this);
						return;
					}
					if (result2[num2])
					{
						num2++;
						continue;
					}
					wuWaGoGridMutationService.RollbackMovableFloorBatchRequests(_003Crequests_003E5__2, batchSource);
					result = wuWaGoGridMutationService.CreateMovableFloorBatchResult(committed: false);
					goto end_IL_000e;
				}
				goto IL_036b;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Crequests_003E5__2 = null;
				_003CparticipantExecutions_003E5__3 = null;
				_003CmovedRoleIds_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Crequests_003E5__2 = null;
			_003CparticipantExecutions_003E5__3 = null;
			_003CmovedRoleIds_003E5__4 = null;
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
	private struct _003CPlayRelocationPresentation_003Ed__11 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public IMovableFloorMoveRequest request;

		public WuWaGoGridMutationService _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0188: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0148: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0151: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			WuWaGoGridMutationService wuWaGoGridMutationService = _003C_003E4__this;
			bool result;
			try
			{
				if (num == 0)
				{
					goto IL_00fa;
				}
				IWuWaGoGridRelocationRequest relocationRequest = request.RelocationRequest;
				Transform originTransform = wuWaGoGridMutationService.data.OriginTransform;
				Vector worldPositionByCoordinate = default;
				Vector worldPositionByCoordinate2 = default;
				if (originTransform != null)
				{
					worldPositionByCoordinate = WuWaGoUtil.GetWorldPositionByCoordinate(originTransform, relocationRequest.StartCoordinate);
					worldPositionByCoordinate2 = WuWaGoUtil.GetWorldPositionByCoordinate(originTransform, relocationRequest.TargetCoordinate);
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("entityId", request.Controller.Entity.Id);
					buffer[1] = ("from", relocationRequest.StartCoordinate);
					buffer[2] = ("to", relocationRequest.TargetCoordinate);
					instance.Info((ELogModule)348, (ELogAuthor)19, "移动板移动", (ReadOnlySpan<(string, object)>)buffer);
					request.Controller.PlayMoveAudio();
					goto IL_00fa;
				}
				result = true;
				goto end_IL_000e;
				IL_00fa:
				bool result2;
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = new WuWaGoWorldMoveDriver(new WuWaGoWorldMoveDriverOptions
						{
							Targets = relocationRequest.GridController.BuildWorldMoveTargets(relocationRequest),
							FromWorldPosition = worldPositionByCoordinate,
							ToWorldPosition = worldPositionByCoordinate2,
							Speed = wuWaGoGridMutationService.ResolveMoveSpeed(),
							DurationMs = LegacyMoveDurationPerGridMs
						}).Run().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CPlayRelocationPresentation_003Ed__11>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result2 = val.GetResult();
				}
				finally
				{
					if (num < 0)
					{
						request.Controller.StopMoveSmokeEffect(immediately: false);
					}
				}
				result = result2;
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
	private struct _003CRunAfterGridMoveParticipants_003Ed__8 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IReadOnlyList<IGridMoveParticipantExecution> executions;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = UniTask.WhenAll(EnumerableAsyncExtensions.Select<IGridMoveParticipantExecution>((IEnumerable<IGridMoveParticipantExecution>)executions, (Func<IGridMoveParticipantExecution, UniTask>)([AsyncStateMachine(typeof(_003C_003Ec._003C_003CRunAfterGridMoveParticipants_003Eb__8_0_003Ed))] (IGridMoveParticipantExecution execution) =>
					{
						//IL_0002: Unknown result type (might be due to invalid IL or missing references)
						//IL_0007: Unknown result type (might be due to invalid IL or missing references)
						//IL_0031: Unknown result type (might be due to invalid IL or missing references)
						_003C_003Ec._003C_003CRunAfterGridMoveParticipants_003Eb__8_0_003Ed obj = default;
						obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
						obj.execution = execution;
						obj._003C_003E1__state = -1;
						obj._003C_003Et__builder.Start<_003C_003Ec._003C_003CRunAfterGridMoveParticipants_003Eb__8_0_003Ed>(ref obj);
						return obj._003C_003Et__builder.Task;
					})));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunAfterGridMoveParticipants_003Ed__8>(ref val2, ref this);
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

	private static readonly int LegacyMoveDurationPerGridMs = 150;

	[AsyncStateMachine(typeof(_003CExecuteMovableFloorBatch_003Ed__3))]
	public UniTask<IWuWaGoMovableFloorBatchResult> ExecuteMovableFloorBatch(IReadOnlyList<MovableFloorController> controllers, string batchSource)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteMovableFloorBatch_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<IWuWaGoMovableFloorBatchResult>.Create();
		obj._003C_003E4__this = this;
		obj.controllers = controllers;
		obj.batchSource = batchSource;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteMovableFloorBatch_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private bool ValidateMovableFloorBatchRequests(IReadOnlyList<IMovableFloorMoveRequest> requests, string batchSource)
	{
		HashSet<string> hashSet = new HashSet<string>();
		foreach (IMovableFloorMoveRequest request in requests)
		{
			hashSet.Add(request.RelocationRequest.OldKey);
		}
		HashSet<string> hashSet2 = new HashSet<string>();
		WuWaGoGameData wuWaGoGameData = data;
		foreach (IMovableFloorMoveRequest request2 in requests)
		{
			IWuWaGoGridRelocationRequest relocationRequest = request2.RelocationRequest;
			if (!hashSet2.Add(relocationRequest.TargetKey))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("batchSource", batchSource);
				buffer[1] = ("entityId", request2.Controller.Entity.Id);
				buffer[2] = ("pbDataId", request2.Controller.Entity.EntityPbDataId);
				buffer[3] = ("targetKey", relocationRequest.TargetKey);
				instance.Error((ELogModule)348, (ELogAuthor)19, "移动板批量提交失败：目标坐标重复", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
			WuWaGoGrid gridByKey = wuWaGoGameData.GetGridByKey(relocationRequest.TargetKey);
			if (gridByKey != null && !hashSet.Contains(relocationRequest.TargetKey))
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
				buffer2[0] = ("batchSource", batchSource);
				buffer2[1] = ("entityId", request2.Controller.Entity.Id);
				buffer2[2] = ("pbDataId", request2.Controller.Entity.EntityPbDataId);
				buffer2[3] = ("targetKey", relocationRequest.TargetKey);
				buffer2[4] = ("occupiedGridId", gridByKey.Id);
				instance2.Error((ELogModule)348, (ELogAuthor)19, "移动板批量提交失败：目标坐标被非本批次Grid占用", (ReadOnlySpan<(string, object)>)buffer2);
				return false;
			}
		}
		return true;
	}

	private void RollbackMovableFloorBatchRequests(IReadOnlyList<IMovableFloorMoveRequest> requests, string batchSource)
	{
		foreach (IMovableFloorMoveRequest request in requests)
		{
			request.Controller.CancelPendingMove();
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("batchSource", batchSource);
		buffer[1] = ("count", requests.Count);
		instance.Warn((ELogModule)348, (ELogAuthor)19, "移动板批量提交已回滚", (ReadOnlySpan<(string, object)>)buffer);
	}

	private IReadOnlyList<IGridMoveParticipantExecution> CollectParticipantExecutions(IReadOnlyList<IMovableFloorMoveRequest> requests)
	{
		Dictionary<string, IGridMoveParticipantExecution> dictionary = new Dictionary<string, IGridMoveParticipantExecution>();
		foreach (IMovableFloorMoveRequest request in requests)
		{
			foreach (IWuWaGoGridMoveParticipant participant in request.RelocationRequest.Participants)
			{
				if (!dictionary.ContainsKey(participant.ParticipantKey))
				{
					dictionary.Add(participant.ParticipantKey, new GridMoveParticipantExecution
					{
						Participant = participant,
						Context = request.RelocationRequest
					});
				}
			}
		}
		return new List<IGridMoveParticipantExecution>(dictionary.Values);
	}

	private void RunBeforeGridMoveParticipants(IReadOnlyList<IGridMoveParticipantExecution> executions)
	{
		foreach (IGridMoveParticipantExecution execution in executions)
		{
			execution.Participant.BeforeGridMove?.Invoke(execution.Context);
		}
	}

	[AsyncStateMachine(typeof(_003CRunAfterGridMoveParticipants_003Ed__8))]
	private UniTask RunAfterGridMoveParticipants(IReadOnlyList<IGridMoveParticipantExecution> executions)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunAfterGridMoveParticipants_003Ed__8 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.executions = executions;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunAfterGridMoveParticipants_003Ed__8>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private IReadOnlyList<int> CollectMovedRoleIds(IReadOnlyList<IGridMoveParticipantExecution> executions)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (IGridMoveParticipantExecution execution in executions)
		{
			int? movedRoleId = execution.Participant.MovedRoleId;
			if (movedRoleId.HasValue)
			{
				hashSet.Add(movedRoleId.Value);
			}
		}
		return new List<int>(hashSet);
	}

	private IWuWaGoMovableFloorBatchResult CreateMovableFloorBatchResult(bool committed, IReadOnlyList<int>? movedRoleIds = null)
	{
		return new WuWaGoMovableFloorBatchResult
		{
			Committed = committed,
			MovedRoleIds = (movedRoleIds ?? new List<int>())
		};
	}

	[AsyncStateMachine(typeof(_003CPlayRelocationPresentation_003Ed__11))]
	private UniTask<bool> PlayRelocationPresentation(IMovableFloorMoveRequest request)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CPlayRelocationPresentation_003Ed__11 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj.request = request;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPlayRelocationPresentation_003Ed__11>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private float? ResolveMoveSpeed()
	{
		int? num = WuWaGoGlobal.Setting?.MovableFloorMoveSpeed;
		if (num.HasValue && num > 0)
		{
			return num;
		}
		int? num2 = WuWaGoGlobal.Setting?.SingleGridSize;
		bool flag = ((!num2.HasValue || num2.GetValueOrDefault() == 0) ? true : false);
		if (flag || num2 <= 0)
		{
			return null;
		}
		return (float?)num2 / ((float)LegacyMoveDurationPerGridMs / 1000f);
	}
}
