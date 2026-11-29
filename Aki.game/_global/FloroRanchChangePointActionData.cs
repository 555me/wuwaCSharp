using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class FloroRanchChangePointActionData : FloroRanchActionDataBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecute_003Ed__2 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchChangePointActionData _003C_003E4__this;

		private List<UniTask> _003CpromiseList_003E5__2;

		private List<FloroRanchEntityBase> _003CentityList_003E5__3;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_0206: Unknown result type (might be due to invalid IL or missing references)
			//IL_0258: Unknown result type (might be due to invalid IL or missing references)
			//IL_025d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0264: Unknown result type (might be due to invalid IL or missing references)
			//IL_0336: Unknown result type (might be due to invalid IL or missing references)
			//IL_033b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0342: Unknown result type (might be due to invalid IL or missing references)
			//IL_021d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0222: Unknown result type (might be due to invalid IL or missing references)
			//IL_0225: Unknown result type (might be due to invalid IL or missing references)
			//IL_022a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_023e: Unknown result type (might be due to invalid IL or missing references)
			//IL_023f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
			//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0303: Unknown result type (might be due to invalid IL or missing references)
			//IL_0306: Unknown result type (might be due to invalid IL or missing references)
			//IL_030b: Unknown result type (might be due to invalid IL or missing references)
			//IL_031f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0320: Unknown result type (might be due to invalid IL or missing references)
			//IL_0192: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e1: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchChangePointActionData floroRanchChangePointActionData = _003C_003E4__this;
			try
			{
				UniTask val2;
				Awaiter val;
				switch (num)
				{
				default:
					if (!floroRanchChangePointActionData.IsIgnoreCasterAnim)
					{
						val2 = floroRanchChangePointActionData.CasterEntity.GetUiItemComponent().PlayNormalAnim();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_0091;
					}
					goto IL_0098;
				case 0:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0091;
				case 1:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ef;
				case 2:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0215;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0273;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_00ef:
					val.GetResult();
					if (!floroRanchChangePointActionData.IsExit())
					{
						_003CpromiseList_003E5__2 = new List<UniTask>();
						_003CentityList_003E5__3 = new List<FloroRanchEntityBase>();
						IEnumerator<FloroRanchPlayUnit> enumerator = floroRanchChangePointActionData.ActionData.Phantom.GetEnumerator();
						try
						{
							while (enumerator.MoveNext())
							{
								FloroRanchPlayUnit current = enumerator.Current;
								_003CentityList_003E5__3.Add(FloroRanchGamePlayModel.Instance.GetEntity(current.PlayIncId));
							}
						}
						finally
						{
							if (num < 0)
							{
								enumerator?.Dispose();
							}
						}
						List<FloroRanchEntityBase>.Enumerator enumerator2 = _003CentityList_003E5__3.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								FloroRanchEntityBase current2 = enumerator2.Current;
								_003CpromiseList_003E5__2.Add(current2.GetUiItemComponent().PlayHideAnim());
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)_003CpromiseList_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 2);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__2>(ref val, ref this);
							return;
						}
						goto IL_0215;
					}
					goto end_IL_000e;
					IL_0215:
					val.GetResult();
					val2 = floroRanchChangePointActionData.WaitIfPause();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_0273;
					IL_0091:
					val.GetResult();
					goto IL_0098;
					IL_0098:
					val2 = floroRanchChangePointActionData.WaitIfPause();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__2>(ref val, ref this);
						return;
					}
					goto IL_00ef;
					IL_0273:
					val.GetResult();
					if (!floroRanchChangePointActionData.IsExit())
					{
						FloroRanchGamePlayModel.Instance.RefreshEntityList((IEnumerable<FloroRanchPlayUnit>)floroRanchChangePointActionData.ActionData.Phantom);
						_003CpromiseList_003E5__2.Clear();
						List<FloroRanchEntityBase>.Enumerator enumerator2 = _003CentityList_003E5__3.GetEnumerator();
						try
						{
							while (enumerator2.MoveNext())
							{
								FloroRanchEntityBase current3 = enumerator2.Current;
								_003CpromiseList_003E5__2.Add(UniTask<FloroRanchUiItemBase>.op_Implicit(current3.GetUiItemComponent().PlayShowAnim()));
							}
						}
						finally
						{
							if (num < 0)
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
						}
						val2 = UniTask.WhenAll((IEnumerable<UniTask>)_003CpromiseList_003E5__2);
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__2>(ref val, ref this);
							return;
						}
						break;
					}
					goto end_IL_000e;
				}
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpromiseList_003E5__2 = null;
				_003CentityList_003E5__3 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpromiseList_003E5__2 = null;
			_003CentityList_003E5__3 = null;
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

	private readonly FRChangePointAction ActionData;

	public FloroRanchChangePointActionData(FloroRanchUnitActionMsg actionData)
		: base(actionData)
	{
		ActionData = actionData.ChangePointAction;
	}

	[AsyncStateMachine(typeof(_003COnExecute_003Ed__2))]
	public override UniTask OnExecute()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnExecute_003Ed__2 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnExecute_003Ed__2>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
