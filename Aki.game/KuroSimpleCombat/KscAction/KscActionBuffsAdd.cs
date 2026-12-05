using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.KuroSimpleCombat;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace KuroSimpleCombat.KscAction;

public class KscActionBuffsAdd : KscActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddBuffsAsync_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscActionBuffsAdd _003C_003E4__this;

		public int kscEntityId;

		private KscEntityHandle _003CkscEntityHandle_003E5__2;

		private int[] _003CbuffKeys_003E5__3;

		private Awaiter<Dictionary<int, UKSC_DA_Buff>> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0154: Unknown result type (might be due to invalid IL or missing references)
			//IL_0159: Unknown result type (might be due to invalid IL or missing references)
			//IL_0161: Unknown result type (might be due to invalid IL or missing references)
			//IL_0116: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_011f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KscActionBuffsAdd kscActionBuffsAdd = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0107;
				}
				if (kscActionBuffsAdd.KscCtrl.CurSubModel.KscEntities.TryGetValue(kscEntityId, out _003CkscEntityHandle_003E5__2) && _003CkscEntityHandle_003E5__2.Valid)
				{
					List<int> list = new List<int>();
					IEnumerator<int> enumerator = kscActionBuffsAdd.Params.NewComponentData.BuffLayers.Keys.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							int current = enumerator.Current;
							list.Add(current);
						}
					}
					finally
					{
						if (num < 0)
						{
							enumerator?.Dispose();
						}
					}
					_003CbuffKeys_003E5__3 = list.ToArray();
					goto IL_0107;
				}
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("id", kscEntityId);
				buffer[1] = ("Params", kscActionBuffsAdd.Params);
				kscActionBuffsAdd.Warn(KscLog.EModule.Skill, "实体子类型变更刷新buff时失败", buffer);
				kscActionBuffsAdd.SetResult();
				goto end_IL_000e;
				IL_0107:
				try
				{
					Awaiter<Dictionary<int, UKSC_DA_Buff>> val;
					if (num != 0)
					{
						val = kscActionBuffsAdd.KscCtrl.LoadBuffAssets(_003CbuffKeys_003E5__3).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<Dictionary<int, UKSC_DA_Buff>>, _003CAddBuffsAsync_003Ed__3>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					Dictionary<int, UKSC_DA_Buff> result = val.GetResult();
					if (kscActionBuffsAdd.IsCancel)
					{
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("id", kscEntityId);
						buffer2[1] = ("Params", kscActionBuffsAdd.Params);
						kscActionBuffsAdd.Warn(KscLog.EModule.Skill, "buff加载完成后, 任务已被取消", buffer2);
					}
					else
					{
						int[] array = _003CbuffKeys_003E5__3;
						foreach (int key in array)
						{
							if (result.TryGetValue(key, out var value))
							{
								_003CkscEntityHandle_003E5__2.KscEntity.ApplyBuffSelf(value);
							}
						}
					}
				}
				catch (Exception value2)
				{
					string log = $"实体子类型变更刷新异常{value2}";
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("id", kscActionBuffsAdd.EntityId);
					buffer3[1] = ("Params", kscActionBuffsAdd.Params);
					kscActionBuffsAdd.Warn(KscLog.EModule.Skill, log, buffer3);
				}
				finally
				{
					if (num < 0)
					{
						kscActionBuffsAdd.SetResult();
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CkscEntityHandle_003E5__2 = null;
				_003CbuffKeys_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CkscEntityHandle_003E5__2 = null;
			_003CbuffKeys_003E5__3 = null;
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
	private struct _003CRunContent_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public KscActionBuffsAdd _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0163: Unknown result type (might be due to invalid IL or missing references)
			//IL_011b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0129: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0140: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			KscActionBuffsAdd kscActionBuffsAdd = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0103;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0172;
				}
				int? logicProxy = kscActionBuffsAdd.KscCtrl.CurSubModel.GetLogicProxy(kscActionBuffsAdd.EntityId);
				UniTask val2;
				if (logicProxy.HasValue)
				{
					val2 = kscActionBuffsAdd.AddBuffsAsync(logicProxy.Value);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunContent_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_0103;
				}
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("EntityId", kscActionBuffsAdd.EntityId);
				buffer[1] = ("Params", kscActionBuffsAdd.Params);
				kscActionBuffsAdd.Warn(KscLog.EModule.Skill, "刷新buff时找不到Id", buffer);
				kscActionBuffsAdd.SetResult();
				goto end_IL_000e;
				IL_0172:
				val.GetResult();
				goto end_IL_000e;
				IL_0103:
				val.GetResult();
				UniTaskCompletionSource? promiseInternal = kscActionBuffsAdd.PromiseInternal;
				val2 = ((promiseInternal != null) ? promiseInternal.Task : UniTask.CompletedTask);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRunContent_003Ed__2>(ref val, ref this);
					return;
				}
				goto IL_0172;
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

	public SimpleCombatEntitySubTypeChangeNotify Params;

	public KscActionBuffsAdd(SimpleCombatEntitySubTypeChangeNotify params_)
		: base(params_.EntityId)
	{
		Params = params_;
	}

	[AsyncStateMachine(typeof(_003CRunContent_003Ed__2))]
	protected override UniTask RunContent()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRunContent_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRunContent_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAddBuffsAsync_003Ed__3))]
	private UniTask AddBuffsAsync(int kscEntityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CAddBuffsAsync_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.kscEntityId = kscEntityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddBuffsAsync_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
