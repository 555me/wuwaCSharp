using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class FloroRanchEntityActionSystem : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddEntities_003Ed__13 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<FloroRanchPlayUnit> units;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					List<UniTask> list = new List<UniTask>();
					List<FloroRanchPlayUnit>.Enumerator enumerator = units.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							FloroRanchPlayUnit current = enumerator.Current;
							list.Add(AddEntity(current));
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UniTask val = UniTask.WhenAll((IEnumerable<UniTask>)list);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CAddEntities_003Ed__13>(ref val2, ref this);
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CAddEntity_003Ed__14 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchPlayUnit unit;

		private Awaiter<FloroRanchUiItemBase?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<FloroRanchUiItemBase> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				FloroRanchEntityBase floroRanchEntityBase = FloroRanchGamePlayModel.Instance.AddEntity(unit);
				FloroRanchUiItemBaseComponent uiItemComponent = floroRanchEntityBase.GetUiItemComponent();
				if (uiItemComponent != null && floroRanchEntityBase.CheckGetComponent<FloroRanchEntityDataComponent>().Point >= 0)
				{
					val = uiItemComponent.PlayShowAnim().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<FloroRanchUiItemBase>, _003CAddEntity_003Ed__14>(ref val, ref this);
						return;
					}
					goto IL_008d;
				}
				goto end_IL_0007;
				IL_008d:
				val.GetResult();
				end_IL_0007:;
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
	private struct _003CDayStart_003Ed__4 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchDayStart dayStartData;

		private FloroRanchGamePlayView _003CgamePlayView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_010c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0111: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0082: Unknown result type (might be due to invalid IL or missing references)
			//IL_0083: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b7;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0127;
				}
				UniTask val2;
				if (CheckCanExecuteAction())
				{
					_003CgamePlayView_003E5__2 = FloroRanchGamePlayModel.Instance.GetGamePlayView();
					_003CgamePlayView_003E5__2.SetMaskPanelActive(bActive: true);
					FloroRanchGamePlayModel.Instance.OnDayStart(dayStartData);
					CurrentAction = new FloroRanchDayStartAction(dayStartData);
					val2 = CurrentAction.ExecuteAction();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDayStart_003Ed__4>(ref val, ref this);
						return;
					}
					goto IL_00b7;
				}
				goto end_IL_0007;
				IL_0127:
				val.GetResult();
				_003CgamePlayView_003E5__2.SetMaskPanelActive(bActive: false);
				goto end_IL_0007;
				IL_00b7:
				val.GetResult();
				CurrentAction = null;
				val2 = FloroRanchGamePlayModel.Instance.FloroRanchTimerSystem.Wait(1000f, (Stat)null);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CDayStart_003Ed__4>(ref val, ref this);
					return;
				}
				goto IL_0127;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgamePlayView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgamePlayView_003E5__2 = null;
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
	private struct _003CExecuteActionList_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public List<FloroRanchUnitActionMsg> actionDataList;

		private FloroRanchGamePlayView _003CgamePlayView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
			//IL_0103: Unknown result type (might be due to invalid IL or missing references)
			//IL_010a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a9;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0119;
				}
				UniTask val2;
				if (CheckCanExecuteAction())
				{
					_003CgamePlayView_003E5__2 = FloroRanchGamePlayModel.Instance.GetGamePlayView();
					_003CgamePlayView_003E5__2.SetMaskPanelActive(bActive: true);
					FloroRanchAsyncActionBase? floroRanchGroupActionData = (CurrentAction = new FloroRanchGroupActionData());
					((FloroRanchGroupActionData)floroRanchGroupActionData).InitActionData(actionDataList);
					val2 = floroRanchGroupActionData.ExecuteAction();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteActionList_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_00a9;
				}
				goto end_IL_0007;
				IL_0119:
				val.GetResult();
				_003CgamePlayView_003E5__2.SetMaskPanelActive(bActive: false);
				goto end_IL_0007;
				IL_00a9:
				val.GetResult();
				CurrentAction = null;
				val2 = FloroRanchGamePlayModel.Instance.FloroRanchTimerSystem.Wait(1000f, (Stat)null);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteActionList_003Ed__5>(ref val, ref this);
					return;
				}
				goto IL_0119;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgamePlayView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgamePlayView_003E5__2 = null;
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
	private struct _003CExecuteWageSettleAction_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FloroRanchWageSettleTask wageSettle;

		private FloroRanchGamePlayView _003CgamePlayView_003E5__2;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_008e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
			//IL_0118: Unknown result type (might be due to invalid IL or missing references)
			//IL_011d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0124: Unknown result type (might be due to invalid IL or missing references)
			//IL_0101: Unknown result type (might be due to invalid IL or missing references)
			//IL_0102: Unknown result type (might be due to invalid IL or missing references)
			//IL_004e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00a4;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0133;
				}
				UniTask val2;
				if (CheckCanExecuteAction())
				{
					_003CgamePlayView_003E5__2 = FloroRanchGamePlayModel.Instance.GetGamePlayView();
					_003CgamePlayView_003E5__2.SetMaskPanelActive(bActive: true);
					CurrentAction = new FloroRanchWageSettleAction(wageSettle);
					val2 = CurrentAction.ExecuteAction();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteWageSettleAction_003Ed__6>(ref val, ref this);
						return;
					}
					goto IL_00a4;
				}
				goto end_IL_0007;
				IL_0133:
				val.GetResult();
				_003CgamePlayView_003E5__2.SetMaskPanelActive(bActive: false);
				goto end_IL_0007;
				IL_00a4:
				val.GetResult();
				CurrentAction = null;
				float num2 = FloroRanchGamePlayModel.Instance.GetWageSettleWaitTime() + FloroRanchGamePlayModel.Instance.GetBezierCurveTime() + FloroRanchGamePlayModel.Instance.GetPopupRewardStayTime();
				val2 = FloroRanchGamePlayModel.Instance.FloroRanchTimerSystem.Wait((float)(int)num2, (Stat)null);
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CExecuteWageSettleAction_003Ed__6>(ref val, ref this);
					return;
				}
				goto IL_0133;
				end_IL_0007:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CgamePlayView_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CgamePlayView_003E5__2 = null;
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
	private struct _003CRemoveEntity_003Ed__15 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public int entityId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00c8;
				}
				FloroRanchEntityBase entity = FloroRanchGamePlayModel.Instance.GetEntity(entityId);
				if (entity == null)
				{
					Log.Instance.Error((ELogModule)246, (ELogAuthor)79, "FloroRanchEntityActionSystem RemoveEntity 实体不存在", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
				}
				else
				{
					FloroRanchGamePlayModel.Instance.RemoveOwnEntityData(entity);
					FloroRanchUiItemBaseComponent uiItemComponent = entity.GetUiItemComponent();
					if (uiItemComponent != null)
					{
						UniTask val2 = uiItemComponent.PlayHideAnim();
						val = val2.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRemoveEntity_003Ed__15>(ref val, ref this);
							return;
						}
						goto IL_00c8;
					}
				}
				goto end_IL_0007;
				IL_00c8:
				val.GetResult();
				end_IL_0007:;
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

	private static FloroRanchAsyncActionBase? CurrentAction;

	static FloroRanchEntityActionSystem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CurrentAction = null;
	}

	public static void ResetStaticDefaultValue()
	{
		CurrentAction = null;
	}

	[AsyncStateMachine(typeof(_003CDayStart_003Ed__4))]
	public static UniTask DayStart(FloroRanchDayStart dayStartData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CDayStart_003Ed__4 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.dayStartData = dayStartData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CDayStart_003Ed__4>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteActionList_003Ed__5))]
	public static UniTask ExecuteActionList(List<FloroRanchUnitActionMsg> actionDataList)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteActionList_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.actionDataList = actionDataList;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteActionList_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CExecuteWageSettleAction_003Ed__6))]
	public static UniTask ExecuteWageSettleAction(FloroRanchWageSettleTask wageSettle)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CExecuteWageSettleAction_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.wageSettle = wageSettle;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecuteWageSettleAction_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private static bool CheckCanExecuteAction()
	{
		if (CurrentAction != null)
		{
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, "FloroRanchEntityActionSystem ExecuteActionList 正在执行", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return true;
	}

	public static void Pause()
	{
		if (CurrentAction != null)
		{
			CurrentAction.Pause();
		}
	}

	public static void Resume()
	{
		if (CurrentAction != null)
		{
			CurrentAction.Resume();
		}
	}

	public static void Exit()
	{
		if (CurrentAction != null)
		{
			CurrentAction.Exit();
			CurrentAction = null;
		}
	}

	public static FloroRanchActionDataBase CreateActionData(FloroRanchUnitActionMsg actionData)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected I4, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchUnitActionType unitActionType = actionData.UnitActionType;
		switch ((int)unitActionType)
		{
		case 0:
			return new FloroRanchBuffUpdateActionData(actionData);
		case 1:
			return new FloroRanchEntityChangeActionData(actionData);
		case 3:
			return new FloroRanchResourceChangeActionData(actionData);
		case 4:
			return new FloroRanchEatGroupActionData(actionData);
		case 5:
			return new FloroRanchEvolveUpdateActionData(actionData);
		case 6:
			return new FloroRanchFusionActionData(actionData);
		case 7:
			return new FloroRanchSacrificeActionData(actionData);
		case 8:
			return new FloroRanchDebugInfoActionData(actionData);
		case 9:
			return new FloroRanchEatActionData(actionData);
		case 10:
			return new FloroRanchChangePointActionData(actionData);
		case 11:
			return new FloroRanchActionStopActionData(actionData);
		case 12:
			return new FloroRanchToyLevelUpActionData(actionData);
		case 14:
			return new FloroRanchStageTributeChange(actionData);
		case 15:
			return new FloroRanchSelfDefineValueActionData(actionData);
		default:
			Log.Instance.Error((ELogModule)246, (ELogAuthor)59, $"FloroRanchEntityActionSystem CreateActionData 未知的行为类型:{actionData.UnitActionType}", default(ReadOnlySpan<(string, object)>));
			return new FloroRanchActionDataBase(actionData);
		}
	}

	public static void DayEnd()
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.FloroRanchGamePlayView);
		if (viewByName != null)
		{
			((FloroRanchGamePlayView)viewByName).SetNewDayButtonActive(bActive: true);
		}
	}

	[AsyncStateMachine(typeof(_003CAddEntities_003Ed__13))]
	public static UniTask AddEntities(List<FloroRanchPlayUnit> units)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAddEntities_003Ed__13 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.units = units;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddEntities_003Ed__13>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CAddEntity_003Ed__14))]
	public static UniTask AddEntity(FloroRanchPlayUnit unit)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CAddEntity_003Ed__14 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.unit = unit;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CAddEntity_003Ed__14>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRemoveEntity_003Ed__15))]
	public static UniTask RemoveEntity(int entityId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRemoveEntity_003Ed__15 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.entityId = entityId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRemoveEntity_003Ed__15>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
