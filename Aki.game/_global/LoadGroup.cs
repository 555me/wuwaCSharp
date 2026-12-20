using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class LoadGroup
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRun_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public LoadGroup _003C_003E4__this;

		private Awaiter<bool[]> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_010b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0110: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_008a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			LoadGroup loadGroup = _003C_003E4__this;
			bool result;
			try
			{
				Awaiter<bool[]> val;
				if (num != 0)
				{
					List<(string, Func<bool>, Func<UniTask<bool>>, Action<bool>)>.Enumerator enumerator = loadGroup.Handles.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							(string, Func<bool>, Func<UniTask<bool>>, Action<bool>) current = enumerator.Current;
							(string, Func<bool>, Func<UniTask<bool>>, Action<bool>) tuple = current;
							Func<bool> item = tuple.Item2;
							Func<UniTask<bool>> item2 = tuple.Item3;
							Action<bool> afterHandle = tuple.Item4;
							if (item == null || item())
							{
								UniTaskCompletionSource<bool> tcs = new UniTaskCompletionSource<bool>();
								UniTaskExtensions.ContinueWith<bool>(item2(), (Action<bool>)((bool flag) =>
								{
									afterHandle?.Invoke(flag);
									tcs.TrySetResult(flag);
								}));
								loadGroup.Promises.Add(tcs.Task);
								continue;
							}
							result = true;
							goto end_IL_000e;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val = UniTask.WhenAll<bool>((IEnumerable<UniTask<bool>>)loadGroup.Promises).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool[]>, _003CRun_003Ed__6>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				bool[] result2 = val.GetResult();
				int num2 = 0;
				while (true)
				{
					if (num2 < result2.Length)
					{
						string item3 = loadGroup.Handles[num2].Item1;
						if (!result2[num2])
						{
							Log instance = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer = default;
							buffer[0] = ("name", item3);
							buffer[1] = ("index", num2);
							instance.Error((ELogModule)84, (ELogAuthor)3, "执行函数Handle失败", (ReadOnlySpan<(string, object)>)buffer);
							result = false;
							break;
						}
						num2++;
						continue;
					}
					result = true;
					break;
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

	private readonly List<UniTask<bool>> Promises = new List<UniTask<bool>>();

	private readonly List<(string, Func<bool>?, Func<UniTask<bool>>, Action<bool>?)> Handles = new List<(string, Func<bool>, Func<UniTask<bool>>, Action<bool>)>();

	public string Name { get; }

	public LoadGroup(string name)
	{
		Name = name;
	}

	[AsyncStateMachine(typeof(_003CRun_003Ed__6))]
	public UniTask<bool> Run()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRun_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRun_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool Add(string name, Func<bool>? beforeHandle, Func<UniTask<bool>> handle, Action<bool>? afterHandle)
	{
		Handles.Add((name, beforeHandle, handle, afterHandle));
		return true;
	}
}
