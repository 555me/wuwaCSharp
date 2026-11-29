using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class FloroRanchEatGroupActionData : FloroRanchActionDataBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnExecute_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchEatGroupActionData _003C_003E4__this;

		private FloroRanchUiItemBaseComponent _003CcasterUiComponent_003E5__2;

		private IEnumerator<FRUnitEatingAction> _003C_003E7__wrap2;

		private FRUnitEatingAction _003CeatActionData_003E5__4;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0281: Unknown result type (might be due to invalid IL or missing references)
			//IL_0286: Unknown result type (might be due to invalid IL or missing references)
			//IL_028e: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f2: Unknown result type (might be due to invalid IL or missing references)
			//IL_02f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
			//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_015a: Unknown result type (might be due to invalid IL or missing references)
			//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ec: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_02b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_02bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
			//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
			//IL_010f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0114: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_02da: Unknown result type (might be due to invalid IL or missing references)
			//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0132: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cc: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_0243: Unknown result type (might be due to invalid IL or missing references)
			//IL_0248: Unknown result type (might be due to invalid IL or missing references)
			//IL_024c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0251: Unknown result type (might be due to invalid IL or missing references)
			//IL_0266: Unknown result type (might be due to invalid IL or missing references)
			//IL_0268: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FloroRanchEatGroupActionData floroRanchEatGroupActionData = _003C_003E4__this;
			try
			{
				Awaiter val;
				UniTask val2;
				switch (num)
				{
				default:
					_003CcasterUiComponent_003E5__2 = floroRanchEatGroupActionData.CasterEntity.GetUiItemComponent();
					_003C_003E7__wrap2 = floroRanchEatGroupActionData.EatingActionGroupData.Actions.GetEnumerator();
					goto case 0;
				case 0:
				case 1:
				case 2:
					try
					{
						switch (num)
						{
						case 0:
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0107;
						case 1:
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0169;
						case 2:
							val = _003C_003Eu__1;
							_003C_003Eu__1 = default;
							num = (_003C_003E1__state = -1);
							goto IL_0203;
						default:
							{
								if (_003C_003E7__wrap2.MoveNext())
								{
									_003CeatActionData_003E5__4 = _003C_003E7__wrap2.Current;
									FloroRanchEntityBase entity = FloroRanchGamePlayModel.Instance.GetEntity(_003CeatActionData_003E5__4.TargetUnitIncId);
									FloroRanchUiItemBaseComponent uiItemComponent = entity.GetUiItemComponent();
									FloroRanchDebugLogUtil.LogEatActionInfo(floroRanchEatGroupActionData.CasterEntity, entity);
									val2 = _003CcasterUiComponent_003E5__2.MoveToTarget(uiItemComponent.GetUiItem());
									val = val2.GetAwaiter();
									if (!val.IsCompleted)
									{
										num = (_003C_003E1__state = 0);
										_003C_003Eu__1 = val;
										_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__3>(ref val, ref this);
										return;
									}
									goto IL_0107;
								}
								goto end_IL_0050;
							}
							IL_0107:
							val.GetResult();
							val2 = floroRanchEatGroupActionData.WaitIfPause();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__3>(ref val, ref this);
								return;
							}
							goto IL_0169;
							IL_0169:
							val.GetResult();
							if (floroRanchEatGroupActionData.IsExit())
							{
								break;
							}
							floroRanchEatGroupActionData.GroupActionData = new FloroRanchGroupActionData();
							floroRanchEatGroupActionData.GroupActionData.InitActionData(new List<FloroRanchUnitActionMsg>((IEnumerable<FloroRanchUnitActionMsg>)_003CeatActionData_003E5__4.Actions));
							val2 = floroRanchEatGroupActionData.GroupActionData.ExecuteAction();
							val = val2.GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 2);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__3>(ref val, ref this);
								return;
							}
							goto IL_0203;
							IL_0203:
							val.GetResult();
							_003CeatActionData_003E5__4 = null;
							goto default;
						}
						goto end_IL_000e;
						end_IL_0050:;
					}
					finally
					{
						if (num < 0 && _003C_003E7__wrap2 != null)
						{
							_003C_003E7__wrap2.Dispose();
						}
					}
					_003C_003E7__wrap2 = null;
					val2 = floroRanchEatGroupActionData.WaitIfPause();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 3);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_029d;
				case 3:
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_029d;
				case 4:
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
						break;
					}
					IL_029d:
					val.GetResult();
					if (!floroRanchEatGroupActionData.IsExit())
					{
						val2 = _003CcasterUiComponent_003E5__2.MoveToOriginalPosition();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 4);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnExecute_003Ed__3>(ref val, ref this);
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
				_003CcasterUiComponent_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcasterUiComponent_003E5__2 = null;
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

	private readonly FRUnitEatingActionGroup EatingActionGroupData;

	private FloroRanchGroupActionData GroupActionData;

	public FloroRanchEatGroupActionData(FloroRanchUnitActionMsg actionData)
		: base(actionData)
	{
		EatingActionGroupData = actionData.EatingGroup;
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
		if (GroupActionData != null)
		{
			GroupActionData.Pause();
		}
	}

	protected override void OnResume()
	{
		if (GroupActionData != null)
		{
			GroupActionData.Resume();
		}
	}
}
