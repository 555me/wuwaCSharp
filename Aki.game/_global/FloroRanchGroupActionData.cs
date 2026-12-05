using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class FloroRanchGroupActionData : FloroRanchAsyncActionBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecute_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchGroupActionData _003C_003E4__this;

		private List<FloroRanchAsyncActionBase>.Enumerator _003C_003E7__wrap1;

		private FloroRanchAsyncActionBase _003CactionData_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_010e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0115: Unknown result type (might be due to invalid IL or missing references)
			//IL_0167: Unknown result type (might be due to invalid IL or missing references)
			//IL_016c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_012c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0131: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0059: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchGroupActionData floroRanchGroupActionData = _003C_003E4__this;
			try
			{
				if ((uint)num > 2u)
				{
					_003C_003E7__wrap1 = floroRanchGroupActionData.ActionDataList.GetEnumerator();
				}
				try
				{
					Awaiter val;
					UniTask val2;
					switch (num)
					{
					case 0:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_00af;
					case 1:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0124;
					case 2:
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0182;
					default:
						{
							if (_003C_003E7__wrap1.MoveNext())
							{
								_003CactionData_003E5__3 = _003C_003E7__wrap1.Current;
								floroRanchGroupActionData.CurActionData = _003CactionData_003E5__3;
								val2 = floroRanchGroupActionData.WaitIfPause();
								val = val2.GetAwaiter();
								if (!val.IsCompleted)
								{
									num = (_003C_003E1__state = 0);
									_003C_003Eu__1 = val;
									_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__3>(ref val, ref this);
									return;
								}
								goto IL_00af;
							}
							goto end_IL_0024;
						}
						IL_00af:
						val.GetResult();
						if (floroRanchGroupActionData.CurActionData.IsExit())
						{
							break;
						}
						val2 = _003CactionData_003E5__3.ExecuteAction();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_0124;
						IL_0182:
						val.GetResult();
						if (floroRanchGroupActionData.CurActionData.IsExit())
						{
							break;
						}
						_003CactionData_003E5__3 = null;
						goto default;
						IL_0124:
						val.GetResult();
						val2 = floroRanchGroupActionData.WaitIfPause();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__3>(ref val, ref this);
							return;
						}
						goto IL_0182;
					}
					goto end_IL_000e;
					end_IL_0024:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap1 = default;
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

	private readonly List<FloroRanchAsyncActionBase> ActionDataList = new List<FloroRanchAsyncActionBase>();

	private FloroRanchAsyncActionBase? CurActionData;

	public void InitActionData(List<FloroRanchUnitActionMsg> actionDataList)
	{
		ActionDataList.Clear();
		foreach (FloroRanchUnitActionMsg actionData in actionDataList)
		{
			FloroRanchActionDataBase item = FloroRanchEntityActionSystem.CreateActionData(actionData);
			ActionDataList.Add(item);
		}
	}

	[AsyncStateMachine(typeof(_003COnExecute_003Ed__3))]
	public override UniTask OnExecute()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecute_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecute_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnPause()
	{
		if (CurActionData != null)
		{
			CurActionData.Pause();
		}
	}

	protected override void OnResume()
	{
		if (CurActionData != null)
		{
			CurActionData.Resume();
		}
	}

	protected override void OnExit()
	{
		if (CurActionData != null)
		{
			CurActionData.Exit();
		}
		foreach (FloroRanchAsyncActionBase actionData in ActionDataList)
		{
			actionData.Exit();
		}
		ActionDataList.Clear();
	}

	public void SetIgnoreCasterEntityAnim(int entityId)
	{
		foreach (FloroRanchAsyncActionBase actionData in ActionDataList)
		{
			if (actionData is FloroRanchActionDataBase)
			{
				((FloroRanchActionDataBase)actionData).SetIgnoreCasterEntityAnim(entityId);
			}
		}
	}
}
