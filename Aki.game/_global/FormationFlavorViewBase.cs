using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public abstract class FormationFlavorViewBase(UiViewInfo viewInfo) : FormationViewBase<FormationDataProvider, FormationContextValidator, ISlotPresenter>(viewInfo)
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationFlavorViewBase _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_018b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0190: Unknown result type (might be due to invalid IL or missing references)
			//IL_0198: Unknown result type (might be due to invalid IL or missing references)
			//IL_01af: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ea: Unknown result type (might be due to invalid IL or missing references)
			//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f7: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_014d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0152: Unknown result type (might be due to invalid IL or missing references)
			//IL_0156: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0170: Unknown result type (might be due to invalid IL or missing references)
			//IL_0172: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationFlavorViewBase formationFlavorViewBase = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01a7;
				}
				if (num == 1)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0206;
				}
				formationFlavorViewBase.InitCommonStartContext();
				formationFlavorViewBase.IsResetToBattle = !(formationFlavorViewBase.OpenParam is bool flag) || flag;
				FormationModel instance = FormationModel.Instance;
				FormationViewSwitchCache formationViewSwitchCache = instance.TakeViewSwitchCache();
				int? num2 = ((formationViewSwitchCache != null) ? new int?(formationViewSwitchCache.EditFormationId) : instance.CurrentFormationId);
				UniTask val2;
				if (num2.HasValue)
				{
					formationFlavorViewBase.EditFormationId = num2.Value;
					formationFlavorViewBase.GoBattleFormationId = formationViewSwitchCache?.GoBattleFormationId ?? num2.Value;
					long? num3 = FormationController.Instance.TakeFormationViewOpenStartTimeMs();
					formationFlavorViewBase.ViewOpenStartTimeMs = formationViewSwitchCache?.SwitchStartTimeMs ?? num3 ?? formationFlavorViewBase.ViewOpenStartTimeMs;
					if (formationViewSwitchCache != null)
					{
						instance.RestoreEditingFormationSnapshot(formationViewSwitchCache.EditingSnapshot);
					}
					else
					{
						instance.InitEditingFormationMap();
					}
					formationFlavorViewBase.OpenLogData = formationFlavorViewBase.CreateFormationLogData((formationViewSwitchCache != null) ? (formationFlavorViewBase.IsFormation3DView() ? 1 : 0) : 2, num2.Value);
					val2 = formationFlavorViewBase.CreateAllFormationButtons();
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
						return;
					}
					goto IL_01a7;
				}
				Log.Instance.Error((ELogModule)45, (ELogAuthor)108, "[" + formationFlavorViewBase.GetType().Name + "] 打开界面时当前编队为空", default(ReadOnlySpan<(string, object)>));
				goto end_IL_000e;
				IL_0206:
				val.GetResult();
				formationFlavorViewBase.CreateFormationSwitchToggle();
				formationFlavorViewBase.RefreshConfirmButton();
				formationFlavorViewBase.FinalizeStartViewVisibility();
				goto end_IL_000e;
				IL_01a7:
				val.GetResult();
				val2 = formationFlavorViewBase.CreateAllSlotsAsync();
				val = val2.GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__1 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__25>(ref val, ref this);
					return;
				}
				goto IL_0206;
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
	private struct _003COnHandlePostLoadSceneAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationFlavorViewBase _003C_003E4__this;

		public bool isSceneLoad;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0053: Unknown result type (might be due to invalid IL or missing references)
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_009f: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationFlavorViewBase formationFlavorViewBase = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					UniTask val = ((UiViewBase)formationFlavorViewBase).OnHandlePostLoadSceneAsync(isSceneLoad);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnHandlePostLoadSceneAsync_003Ed__26>(ref val2, ref this);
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
				if (formationFlavorViewBase.IsFormation3DView() && !formationFlavorViewBase.HasHandledInitial3dRoleViewAsync)
				{
					formationFlavorViewBase.HasHandledInitial3dRoleViewAsync = true;
					formationFlavorViewBase.HasRefreshedRoleViewBeforeShowAsync = true;
					formationFlavorViewBase.InitialRoleLoadPromise = formationFlavorViewBase.WaitRoleLoadAsync(formationFlavorViewBase.RefreshAllRoleViewAsync(formationFlavorViewBase.EditFormationId)).Preserve();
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
	private struct _003CRefreshAllRoleViewAsync_003Ed__33 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<long?> _003C_003Et__builder;

		public FormationFlavorViewBase _003C_003E4__this;

		public int formationId;

		public int[] needRefreshPosition;

		private Awaiter<long?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationFlavorViewBase formationFlavorViewBase = _003C_003E4__this;
			long? result;
			try
			{
				Awaiter<long?> val;
				if (num != 0)
				{
					formationFlavorViewBase.RefreshAllRoleView(formationId, needRefreshPosition);
					val = UniTask.FromResult<long?>((long?)0L).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<long?>, _003CRefreshAllRoleViewAsync_003Ed__33>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = val.GetResult();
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
	private struct _003CReportFormationLogAsync_003Ed__77 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationFlavorViewBase _003C_003E4__this;

		public UniTask<long?> roleLoadPromise;

		public Team3DSwitchLogData logData;

		private Awaiter<long?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0021: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_003b: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationFlavorViewBase formationFlavorViewBase = _003C_003E4__this;
			try
			{
				Awaiter<long?> val;
				if (num != 0)
				{
					val = formationFlavorViewBase.WaitRoleLoadAsync(roleLoadPromise).GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<long?>, _003CReportFormationLogAsync_003Ed__77>(ref val, ref this);
						return;
					}
				}
				else
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				long? result = val.GetResult();
				if (result.HasValue && !formationFlavorViewBase.WaitToDestroy && !formationFlavorViewBase.IsDestroyOrDestroying)
				{
					logData.i_use_time = (int)result.Value;
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray5<(string, object)> buffer = default;
					buffer[0] = ("i_type", logData.i_type);
					buffer[1] = ("i_formation_id", logData.i_formation_id);
					buffer[2] = ("s_roles", logData.s_roles);
					buffer[3] = ("i_cost_time", logData.i_cost_time);
					buffer[4] = ("i_use_time", logData.i_use_time);
					instance.Info((ELogModule)45, (ELogAuthor)108, "[Formation] 2D/3D 切换上报", (ReadOnlySpan<(string, object)>)buffer);
					LogReportController.Instance.LogReport(logData);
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
	private struct _003CRequestOnClose_003Ed__52 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationFlavorViewBase _003C_003E4__this;

		private bool _003CisMulti_003E5__2;

		private int? _003CcurrentFormationId_003E5__3;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_008b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
			//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			//IL_0056: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0158: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
			//IL_0070: Unknown result type (might be due to invalid IL or missing references)
			//IL_0072: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationFlavorViewBase formationFlavorViewBase = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				bool flag;
				if (num != 0)
				{
					if (num != 1)
					{
						_003CisMulti_003E5__2 = GameModeModel.Instance.IsMulti;
						_003CcurrentFormationId_003E5__3 = FormationModel.Instance.CurrentFormationId;
						flag = false;
						if (!_003CisMulti_003E5__2)
						{
							val = FormationNetHandler.EditFormationRequest(_003CcurrentFormationId_003E5__3.Value).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestOnClose_003Ed__52>(ref val, ref this);
								return;
							}
							goto IL_00a7;
						}
						val = FormationNetHandler.UpdateFightRoleRequest().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestOnClose_003Ed__52>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					flag = val.GetResult();
					goto IL_0113;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00a7;
				IL_00a7:
				flag = val.GetResult();
				goto IL_0113;
				IL_0113:
				bool flag2 = formationFlavorViewBase.EditFormationId == _003CcurrentFormationId_003E5__3;
				if (!_003CisMulti_003E5__2 & flag2 & flag)
				{
					FormationModel.Instance.ApplyCurrentFormationData(_003CcurrentFormationId_003E5__3.Value);
				}
				formationFlavorViewBase.WaitEntityAddBeforeClose();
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
	private struct _003CRequestOnConfirm_003Ed__51 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationFlavorViewBase _003C_003E4__this;

		private bool _003CisMulti_003E5__2;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00da: Unknown result type (might be due to invalid IL or missing references)
			//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_0122: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationFlavorViewBase formationFlavorViewBase = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				bool flag;
				if (num != 0)
				{
					if (num != 1)
					{
						_003CisMulti_003E5__2 = GameModeModel.Instance.IsMulti;
						flag = false;
						if (!_003CisMulti_003E5__2)
						{
							val = FormationNetHandler.EditFormationRequest(formationFlavorViewBase.EditFormationId).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestOnConfirm_003Ed__51>(ref val, ref this);
								return;
							}
							goto IL_008f;
						}
						val = FormationNetHandler.UpdateFightRoleRequest().GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestOnConfirm_003Ed__51>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					flag = val.GetResult();
					goto IL_00f8;
				}
				val = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_008f;
				IL_008f:
				flag = val.GetResult();
				goto IL_00f8;
				IL_00f8:
				formationFlavorViewBase.GoBattleFormationId = formationFlavorViewBase.EditFormationId;
				if (!_003CisMulti_003E5__2 & flag)
				{
					FormationModel.Instance.ApplyCurrentFormationData(formationFlavorViewBase.GoBattleFormationId);
				}
				formationFlavorViewBase.WaitEntityAddBeforeClose();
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
	private struct _003CSwitchFormationViewAsync_003Ed__72 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationFlavorViewBase _003C_003E4__this;

		public bool use3DView;

		private bool _003CpreviousUse3DView_003E5__2;

		private EUiViewName _003CcurrentViewName_003E5__3;

		private EUiViewName _003CnextViewName_003E5__4;

		private bool _003CisSwitch2DTo3D_003E5__5;

		private string _003CpreviousCloseSequenceName_003E5__6;

		private FormationModel _003Cmodel_003E5__7;

		private bool _003CisSuccess_003E5__8;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_013e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
			//IL_0100: Unknown result type (might be due to invalid IL or missing references)
			//IL_0104: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0120: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationFlavorViewBase formationFlavorViewBase = _003C_003E4__this;
			try
			{
				object openParam = default;
				if (num != 0)
				{
					openParam = formationFlavorViewBase.OpenParam;
					_003CpreviousUse3DView_003E5__2 = formationFlavorViewBase.IsFormation3DView();
					_003CcurrentViewName_003E5__3 = formationFlavorViewBase.ViewInfo.Name;
					_003CnextViewName_003E5__4 = (use3DView ? EUiViewName.Formation3DView : EUiViewName.Formation2DView);
					_003CisSwitch2DTo3D_003E5__5 = !_003CpreviousUse3DView_003E5__2 & use3DView;
					_003CpreviousCloseSequenceName_003E5__6 = formationFlavorViewBase.UiViewSequence?.CloseSequenceName;
					_003Cmodel_003E5__7 = FormationModel.Instance;
					_003Cmodel_003E5__7.SetViewSwitchCache(formationFlavorViewBase.EditFormationId, formationFlavorViewBase.GoBattleFormationId);
					FormationController.Instance.SetUseFormation3DView(use3DView);
					if (_003CisSwitch2DTo3D_003E5__5)
					{
						formationFlavorViewBase.UiViewSequence.CloseSequenceName = "To3D";
					}
					formationFlavorViewBase.WaitingClose = true;
					_003Cmodel_003E5__7.SetViewSwitching(isSwitching: true);
					_003CisSuccess_003E5__8 = false;
				}
				try
				{
					Awaiter<bool> val;
					if (num != 0)
					{
						val = UiManager.Instance.CloseAndOpenViewAsync(_003CcurrentViewName_003E5__3, _003CnextViewName_003E5__4, openParam).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSwitchFormationViewAsync_003Ed__72>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result = val.GetResult();
					_003CisSuccess_003E5__8 = result;
				}
				catch (Exception ex)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("currentViewName", _003CcurrentViewName_003E5__3);
					buffer[1] = ("nextViewName", _003CnextViewName_003E5__4);
					instance.ErrorWithStack((ELogModule)45, (ELogAuthor)108, "[Formation] 2D/3D 切换流程执行异常", ex, (ReadOnlySpan<(string, object)>)buffer);
				}
				if (!_003CisSuccess_003E5__8)
				{
					_003Cmodel_003E5__7.SetViewSwitching(isSwitching: false);
					if (_003CisSwitch2DTo3D_003E5__5 && formationFlavorViewBase.UiViewSequence != null && _003CpreviousCloseSequenceName_003E5__6 != null)
					{
						formationFlavorViewBase.UiViewSequence.CloseSequenceName = _003CpreviousCloseSequenceName_003E5__6;
					}
					_003Cmodel_003E5__7.ClearViewSwitchCache();
					FormationController.Instance.SetUseFormation3DView(_003CpreviousUse3DView_003E5__2);
					if (!formationFlavorViewBase.IsDestroyOrDestroying)
					{
						formationFlavorViewBase.WaitingClose = false;
						formationFlavorViewBase.RefreshFormationSwitchToggleState();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CcurrentViewName_003E5__3 = default;
				_003CnextViewName_003E5__4 = default;
				_003CpreviousCloseSequenceName_003E5__6 = null;
				_003Cmodel_003E5__7 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CcurrentViewName_003E5__3 = default;
			_003CnextViewName_003E5__4 = default;
			_003CpreviousCloseSequenceName_003E5__6 = null;
			_003Cmodel_003E5__7 = null;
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
	private struct _003CWaitEntityAddBeforeClose_003Ed__54 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public FormationFlavorViewBase _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0087: Unknown result type (might be due to invalid IL or missing references)
			//IL_008c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_006f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			FormationFlavorViewBase formationFlavorViewBase = _003C_003E4__this;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					formationFlavorViewBase.WaitingClose = true;
					UUIExtendToggle? formationSwitchToggle = formationFlavorViewBase.FormationSwitchToggle;
					if (formationSwitchToggle != null)
					{
						UUIItem val = ((ULGUIBehaviour)formationSwitchToggle).RootUIComp.Get();
						if (val != null)
						{
							val.SetUIActive(false);
						}
					}
					GameModePromise loadTeamPromise = SceneTeamModel.Instance.LoadTeamPromise;
					if (loadTeamPromise == null)
					{
						goto IL_00ab;
					}
					val2 = loadTeamPromise.Promise.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CWaitEntityAddBeforeClose_003Ed__54>(ref val2, ref this);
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
				goto IL_00ab;
				IL_00ab:
				UiLayer.Instance.SetShowMaskLayer("FormationViewClosing", show: false);
				formationFlavorViewBase.CloseFormationView();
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
	private struct _003CWaitRoleLoadAsync_003Ed__76 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<long?> _003C_003Et__builder;

		public UniTask<long?> roleLoadPromise;

		private Awaiter<long?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			long? result;
			try
			{
				try
				{
					Awaiter<long?> val;
					if (num != 0)
					{
						val = roleLoadPromise.GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<long?>, _003CWaitRoleLoadAsync_003Ed__76>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					result = val.GetResult();
				}
				catch (Exception)
				{
					result = null;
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

	protected int GoBattleFormationId = -1;

	protected bool IsResetToBattle = true;

	protected TimerHandle? DelayLoadingTimer;

	protected TimerHandle? AutoCloseTimer;

	private UUIExtendToggle? FormationSwitchToggle;

	private bool HasHandledInitial3dRoleViewAsync;

	private bool HasRefreshedRoleViewBeforeShowAsync;

	private bool IsFormationEditViewOpen;

	private LevelSequencePlayer? TabStartSequencePlayer;

	private LevelSequencePlayer? TabCloseSequencePlayer;

	private bool IsTabVisible = true;

	private long ViewOpenStartTimeMs = DateTimeOffset.Now.ToUnixTimeMilliseconds();

	private Team3DSwitchLogData? OpenLogData;

	private UniTask<long?> InitialRoleLoadPromise = UniTask.FromResult<long?>((long?)0L);

	private Team3DSwitchLogData? QuickSelectLogData;

	protected override FormationDataProvider Provider { get; } = new FormationDataProvider();

	protected override FormationContextValidator Validator { get; } = new FormationContextValidator();

	protected abstract FormationActionKeys FormationActionKeys { get; }

	protected virtual EUiViewName RoleSelectViewName { get; } = EUiViewName.TeamRoleSelectView;

	protected abstract UniTask CreateAllSlotsAsync();

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__25))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__25 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__25>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnHandlePostLoadSceneAsync_003Ed__26))]
	protected override UniTask OnHandlePostLoadSceneAsync(bool isSceneLoad)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnHandlePostLoadSceneAsync_003Ed__26 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.isSceneLoad = isSceneLoad;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnHandlePostLoadSceneAsync_003Ed__26>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnBeforeShow()
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		Presenter.ActivateDragData();
		bool flag = !GameModeModel.Instance.IsMulti;
		if (flag)
		{
			int index = EditFormationId - 1;
			TabComponent.SelectToggleByIndex(index);
			TabComponent.ScrollToToggleByIndex(index);
			TabComponent.RefreshTitleByIndex(index);
			RefreshTeamBattleTips();
		}
		UUIButtonComponent? button = GetButton(FormationActionKeys.PresetForm);
		object obj;
		if (button == null)
		{
			obj = null;
		}
		else
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			obj = ((val != null) ? ((USceneComponent)val).GetAttachParent() : null);
		}
		object obj2 = ((obj is UUIItem) ? obj : null);
		if (obj2 != null)
		{
			((UUIItem)obj2).SetUIActive(flag);
		}
		UUIButtonComponent? button2 = GetButton(FormationActionKeys.EditFormName);
		if (button2 != null)
		{
			UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
			if (val2 != null)
			{
				val2.SetUIActive(flag);
			}
		}
		if (HasRefreshedRoleViewBeforeShowAsync)
		{
			HasRefreshedRoleViewBeforeShowAsync = false;
		}
		else
		{
			RefreshAllRoleView(EditFormationId);
		}
		RefreshFormationSwitchToggleState();
	}

	protected override void OnStart()
	{
		RoleModel.Instance.StartGamePlayRoleEdit(ESkillBranchCacheType.Normal);
		UUIItem item = GetItem(Keys.Tab);
		TabStartSequencePlayer = new LevelSequencePlayer(item);
		TabCloseSequencePlayer = new LevelSequencePlayer(item);
	}

	protected override void OnAfterShow()
	{
		FormationModel.Instance.SetViewSwitching(isSwitching: false);
		ReportSwitchLog();
	}

	protected override void OnBeforeDestroy()
	{
		UUIExtendToggle? formationSwitchToggle = FormationSwitchToggle;
		if (formationSwitchToggle != null)
		{
			formationSwitchToggle.OnStateChange.Remove((Action<EToggleState>)OnFormationSwitchToggleStateChange);
		}
		FormationSwitchToggle = null;
		base.OnBeforeDestroy();
		if (DelayLoadingTimer != null)
		{
			if (TimerSystem.Instance.Has(DelayLoadingTimer))
			{
				TimerSystem.Instance.Remove(DelayLoadingTimer);
			}
			DelayLoadingTimer = null;
		}
		if (AutoCloseTimer != null)
		{
			if (TimerSystem.Instance.Has(AutoCloseTimer))
			{
				TimerSystem.Instance.Remove(AutoCloseTimer);
			}
			AutoCloseTimer = null;
		}
		TabStartSequencePlayer?.Clear();
		TabStartSequencePlayer = null;
		TabCloseSequencePlayer?.Clear();
		TabCloseSequencePlayer = null;
	}

	protected override void OnRefreshRoleView(int[]? needRefreshPosition = null)
	{
		if (!IsDestroyOrDestroying)
		{
			RefreshConfirmButton();
			RefreshAllRoleView(EditFormationId, needRefreshPosition);
		}
	}

	protected override void RefreshAllRoleView(int formationId, int[]? needRefreshPosition = null)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Team3DSwitchLogData quickSelectLogData = QuickSelectLogData;
		QuickSelectLogData = null;
		if (quickSelectLogData != null && quickSelectLogData.i_formation_id == formationId)
		{
			ReportFormationLogAsync(quickSelectLogData, RefreshAllRoleViewAsync(formationId, needRefreshPosition));
			return;
		}
		if (FormationModel.Instance.GetEditingRoleIdList(formationId).Length == 0)
		{
			Presenter.ResetAll();
			return;
		}
		for (int i = 1; i <= 3; i++)
		{
			if (needRefreshPosition == null || Array.IndexOf(needRefreshPosition, i) != -1)
			{
				RefreshRoleView(formationId, i);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CRefreshAllRoleViewAsync_003Ed__33))]
	protected virtual UniTask<long?> RefreshAllRoleViewAsync(int formationId, int[]? needRefreshPosition = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshAllRoleViewAsync_003Ed__33 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<long?>.Create();
		obj._003C_003E4__this = this;
		obj.formationId = formationId;
		obj.needRefreshPosition = needRefreshPosition;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshAllRoleViewAsync_003Ed__33>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void RefreshRoleView(int formationId, int position)
	{
		IRoleSlotDisplayData roleSlotDisplayData = Provider.BuildSlotDisplayData(formationId, position);
		if (roleSlotDisplayData.ConfigId <= 0)
		{
			Presenter.Reset(position);
		}
		else
		{
			Presenter.Refresh(position, roleSlotDisplayData);
		}
	}

	protected override void RefreshConfirmButton()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			return;
		}
		FormationModel instance = FormationModel.Instance;
		bool flag = EditFormationId != instance.CurrentFormationId;
		bool flag2 = flag;
		if (flag2 && !CanUseSpecialTrailRole)
		{
			int[] editingRoleIdList = instance.GetEditingRoleIdList(EditFormationId);
			bool flag3 = false;
			for (int i = 0; i < editingRoleIdList.Length; i++)
			{
				if (RoleUtils.IsSpecialTrialRole(editingRoleIdList[i]))
				{
					flag3 = true;
					break;
				}
			}
			flag2 = !flag3;
		}
		((UUISelectableComponent)GetButton(Keys.Confirm)).SetSelfInteractive(flag2);
		string textTableId = (flag ? "EditBattleTeamFight" : "EditBattleTeamFighting");
		LguiUtil.Instance.SetLocalText(GetText(Keys.ConfirmText), textTableId);
	}

	protected override void OnClickConfirm()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!WaitingClose && IsAllowClose())
		{
			RequestOnConfirm();
			ShowLoading();
		}
	}

	protected override void OnClickClose()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (!WaitingClose && (EditFormationId != FormationModel.Instance.CurrentFormationId || IsAllowClose()))
		{
			RequestOnClose();
			ShowLoading();
		}
	}

	protected override void OnClickQuickSelect()
	{
		FormationModel instance = FormationModel.Instance;
		if (WaitingClose || instance.IsViewSwitching() || UiManager.Instance.IsViewOpen(EUiViewName.QuickRoleSelectView))
		{
			return;
		}
		List<int> list = new List<int>();
		int[] editingRoleIdList = instance.GetEditingRoleIdList(EditFormationId);
		foreach (int item in editingRoleIdList)
		{
			list.Add(item);
		}
		List<RoleDataBase> roleDataList = RoleModel.Instance.GetRoleDataList(CanShowSpecialTrialRole);
		QuickRoleSelectViewData quickRoleSelectViewData = new QuickRoleSelectViewData(EFilterSortGroupId.EditFormation, list.ToArray(), roleDataList);
		quickRoleSelectViewData.CanConfirm = OnQuickSelectCanConfirm;
		quickRoleSelectViewData.OnConfirm = OnQuickSelectConfirm;
		quickRoleSelectViewData.OnBack = OnSelectBack;
		quickRoleSelectViewData.OnHideFinish = OnQuickSelectHideFinished;
		quickRoleSelectViewData.CanSelectRole = OnQuickSelectCanSelect;
		quickRoleSelectViewData.CanUseSpecialTrialRole = CanUseSpecialTrailRole;
		UiManager.Instance.OpenView(EUiViewName.QuickRoleSelectView, quickRoleSelectViewData, (bool isSuccess, int viewId) =>
		{
			if (isSuccess)
			{
				AddChildViewById(viewId);
			}
		});
		SetCloseButtonVisible(bVisible: false);
	}

	private void OnQuickSelectHideFinished()
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.RoleRootView);
		if (viewByName != null && !viewByName.WaitToDestroy && !viewByName.IsDestroyOrDestroying)
		{
			SetCloseButtonVisible(bVisible: true);
			return;
		}
		OnQuickSelectHideFinishCallBack();
		if (UiViewSequence != null)
		{
			PlayOrReplaySequence(UiViewSequence.StartSequenceName);
		}
	}

	protected void OnClickPresetForm()
	{
		if (WaitingClose || UiManager.Instance.IsViewOpen(EUiViewName.FormationEditView))
		{
			return;
		}
		SetFormationEditViewOpen(isOpen: true);
		IFormationEditViewData param = new IFormationEditViewData
		{
			InitialFormationId = EditFormationId,
			SwitchFormationCallback = OnEditViewSwitchFormation,
			RenameFormationCallback = OnEditViewRenameFormation,
			CloseCallback = OnFormationEditViewClosed,
			ConfirmCallback = OnFormationEditViewConfirm,
			QuickSelectConfirmCallback = PrepareQuickSelectLog
		};
		UiManager.Instance.OpenView(EUiViewName.FormationEditView, param, (bool isSuccess, int viewId) =>
		{
			if (!IsDestroyOrDestroying)
			{
				if (isSuccess)
				{
					AddChildViewById(viewId);
				}
				else
				{
					SetFormationEditViewOpen(isOpen: false);
				}
			}
		});
	}

	private void SetFormationEditViewOpen(bool isOpen)
	{
		IsFormationEditViewOpen = isOpen;
		RefreshFormationEditViewVisibility();
	}

	private void RefreshFormationEditViewVisibility()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		bool flag = !IsFormationEditViewOpen;
		SetTabVisible(flag);
		bool uIActive = flag && !GameModeModel.Instance.IsMulti;
		((ULGUIBehaviour)GetButton(Keys.Confirm)).RootUIComp.Get().SetUIActive(uIActive);
		((ULGUIBehaviour)GetButton(Keys.QuickSelect)).RootUIComp.Get().SetUIActive(uIActive);
		OnFormationEditViewOpenChanged(IsFormationEditViewOpen);
	}

	protected void SetTabVisible(bool visible)
	{
		if (IsTabVisible != visible)
		{
			IsTabVisible = visible;
			if (!visible)
			{
				TabStartSequencePlayer?.StopSequenceByKey("Start", needEvent: false, toLastFrame: true);
				TabCloseSequencePlayer?.PlayLevelSequenceByName("Close");
			}
			else
			{
				PlayTabStartSequence();
			}
		}
	}

	protected void PlayTabStartSequence()
	{
		UUIItem? item = GetItem(Keys.Tab);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		TabCloseSequencePlayer?.StopSequenceByKey("Close");
		LevelSequencePlayer? tabStartSequencePlayer = TabStartSequencePlayer;
		if (tabStartSequencePlayer != null && tabStartSequencePlayer.IsPlayingSequence("Start"))
		{
			TabStartSequencePlayer.ReplaySequenceByKey("Start");
		}
		else
		{
			TabStartSequencePlayer?.PlayLevelSequenceByName("Start");
		}
	}

	protected virtual void OnFormationEditViewOpenChanged(bool isOpen)
	{
	}

	private void OnFormationEditViewClosed()
	{
		if (!IsDestroyOrDestroying)
		{
			SetFormationEditViewOpen(isOpen: false);
		}
	}

	private void OnFormationEditViewConfirm()
	{
		if (!IsDestroyOrDestroying)
		{
			OnClickConfirm();
		}
	}

	private void OnEditViewRenameFormation(int formationId)
	{
		if (EditFormationId == formationId)
		{
			TabComponent?.RefreshTitleByIndex(formationId - 1);
		}
	}

	protected void OnClickEditFormName()
	{
		if (WaitingClose)
		{
			return;
		}
		int formationId = EditFormationId;
		FormationController.Instance.OpenRenameFormationInputView(formationId, () =>
		{
			if (EditFormationId == formationId)
			{
				TabComponent?.RefreshTitleByIndex(formationId - 1);
			}
		});
	}

	private bool OnEditViewSwitchFormation(int formationId)
	{
		if (WaitingClose)
		{
			QuickSelectLogData = null;
			return false;
		}
		RefreshTeamBattleTips();
		int num = formationId - 1;
		if (TabComponent.GetSelectedIndex() == num)
		{
			RefreshAllRoleView(formationId);
			RefreshConfirmButton();
			RefreshFormationEditViewVisibility();
			return true;
		}
		TabComponent.SelectToggleByIndex(num);
		if (TabComponent.GetSelectedIndex() != num)
		{
			QuickSelectLogData = null;
			return false;
		}
		TabComponent.ScrollToToggleByIndex(num);
		RefreshFormationEditViewVisibility();
		return true;
	}

	[AsyncStateMachine(typeof(_003CRequestOnConfirm_003Ed__51))]
	protected UniTask RequestOnConfirm()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestOnConfirm_003Ed__51 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestOnConfirm_003Ed__51>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CRequestOnClose_003Ed__52))]
	protected UniTask RequestOnClose()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestOnClose_003Ed__52 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestOnClose_003Ed__52>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void ShowLoading()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		if (DelayLoadingTimer == null)
		{
			UiLayer.Instance.SetShowMaskLayer("FormationViewClosing", show: true);
			DelayLoadingTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				SetCloseButtonVisible(bVisible: false);
				GetItem(Keys.Loading).SetUIActive(true);
			}), 500f, (Stat)null, (string)null, true, 1f);
		}
		if (AutoCloseTimer == null)
		{
			AutoCloseTimer = TimerSystem.Instance.Delay((TTimerAction)((float _) =>
			{
				UiLayer.Instance.SetShowMaskLayer("FormationViewClosing", show: false);
				CloseFormationView();
			}), 30000f, (Stat)null, (string)null, true, 1f);
		}
	}

	[AsyncStateMachine(typeof(_003CWaitEntityAddBeforeClose_003Ed__54))]
	protected UniTask WaitEntityAddBeforeClose()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitEntityAddBeforeClose_003Ed__54 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitEntityAddBeforeClose_003Ed__54>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected void CloseFormationView()
	{
		if (IsResetToBattle)
		{
			UiManager.Instance.ResetToBattleView();
		}
		else
		{
			CloseMe();
		}
	}

	protected override bool IsAllowClose()
	{
		FormationModel instance = FormationModel.Instance;
		int[] editingRoleIdList = instance.GetEditingRoleIdList(EditFormationId);
		if (editingRoleIdList.Length == 0)
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamNoRole");
			return false;
		}
		bool flag = true;
		int[] array = editingRoleIdList;
		foreach (int roleConfigId in array)
		{
			if (!instance.IsRoleDead(roleConfigId))
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			ScrollingTipsController.Instance.ShowTipsById("EditFormationAllDead");
			return false;
		}
		if (!CanUseSpecialTrailRole)
		{
			for (int j = 0; j < editingRoleIdList.Length; j++)
			{
				if (RoleUtils.IsSpecialTrialRole(editingRoleIdList[j]))
				{
					return false;
				}
			}
		}
		return true;
	}

	protected override void OnAddRoleButtonClicked(int position)
	{
		if (WaitingClose)
		{
			return;
		}
		if (!FormationModel.Instance.IsMyPosition(position))
		{
			ScrollingTipsController.Instance.ShowTipsById("IsNotMyRole");
			return;
		}
		int position2 = (EditPosition = NormalizeEmptySlotPosition(position));
		if (!UiManager.Instance.IsViewShow(RoleSelectViewName))
		{
			UiManager.Instance.OpenView(RoleSelectViewName, GetRoleSelectViewData());
			OnEnterRoleSelectScene(position2);
		}
		SetCloseButtonVisible(bVisible: false);
	}

	private int NormalizeEmptySlotPosition(int position)
	{
		FormationModel instance = FormationModel.Instance;
		if (GameModeModel.Instance.IsMulti || instance.GetEditingRoleId(EditFormationId, position) > 0)
		{
			return position;
		}
		for (int i = 1; i < position; i++)
		{
			if (instance.GetEditingRoleId(EditFormationId, i) == 0)
			{
				return i;
			}
		}
		return position;
	}

	protected override TeamRoleSelectViewData GetRoleSelectViewData()
	{
		FormationModel instance = FormationModel.Instance;
		List<RoleDataBase> roleDataList = RoleModel.Instance.GetRoleDataList(CanShowSpecialTrialRole);
		int editingRoleId = instance.GetEditingRoleId(EditFormationId, EditPosition);
		TeamRoleSelectViewData teamRoleSelectViewData = new TeamRoleSelectViewData(EFilterSortGroupId.EditFormation, editingRoleId, roleDataList, OnEnsureFormation, OnSelectBack, EditPosition);
		teamRoleSelectViewData.SetGetConfirmButtonEnableFunction((int roleId) => Validator.IsConfirmButtonEnable(roleId, EditFormationId, EditPosition));
		teamRoleSelectViewData.SetGetConfirmButtonTextFunction((int roleId) => Validator.GetConfirmButtonTextId(roleId, EditFormationId, EditPosition));
		teamRoleSelectViewData.SetHideFinishCallBack(() =>
		{
			OnRefreshRoleView();
		});
		teamRoleSelectViewData.SetConfirmCheckFunction((int roleId) => Validator.ConfirmCheck(roleId, EditFormationId, EditPosition));
		teamRoleSelectViewData.IsNeedRevive = (int roleId) => Validator.IsNeedRevive(roleId, EditFormationId);
		teamRoleSelectViewData.CanJoinTeam = (int roleId) => Validator.CanJoinTeam(roleId, EditFormationId);
		teamRoleSelectViewData.CanUseSpecialTrialRole = CanUseSpecialTrailRole;
		teamRoleSelectViewData.FormationRoleList = instance.GetEditingRoleIdList(EditFormationId);
		return teamRoleSelectViewData;
	}

	protected override void OnEnsureFormation(int roleId)
	{
		SetCloseButtonVisible(bVisible: true);
		OnExitRoleSelectScene();
		FormationModel instance = FormationModel.Instance;
		int editingRolePosition = instance.GetEditingRolePosition(EditFormationId, roleId);
		int editPosition = EditPosition;
		string text = "[" + GetType().Name + "]";
		if (!instance.IsInEditingFormation(EditFormationId, roleId))
		{
			Log instance2 = Log.Instance;
			string text2 = text + " 编队角色加入";
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("position", editPosition);
			buffer[1] = ("roleId", roleId);
			instance2.Info((ELogModule)45, (ELogAuthor)108, text2, (ReadOnlySpan<(string, object)>)buffer);
			instance.SetEditingRoleId(EditFormationId, EditPosition, roleId);
			PlayJoinTeamAudio(roleId);
		}
		else if (instance.GetEditingRoleId(EditFormationId, editPosition) == 0)
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, text + " 编队角色换下", new ReadOnlySpan<(string, object)>(("position", (object)editingRolePosition)));
			instance.SetEditingRoleId(EditFormationId, editingRolePosition);
		}
		else if (editingRolePosition == editPosition)
		{
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, text + " 编队角色位置相同,换下", new ReadOnlySpan<(string, object)>(("position", (object)editPosition)));
			instance.SetEditingRoleId(EditFormationId, editPosition);
		}
		else
		{
			int editingRoleId = instance.GetEditingRoleId(EditFormationId, editPosition);
			Log.Instance.Info((ELogModule)45, (ELogAuthor)108, text + " 编队角色更换", default(ReadOnlySpan<(string, object)>));
			instance.SetEditingRoleId(EditFormationId, editPosition, roleId);
			instance.SetEditingRoleId(EditFormationId, editingRolePosition, editingRoleId);
		}
	}

	protected override void OnQuickSelectConfirm(int[] roleIdList)
	{
		SetCloseButtonVisible(bVisible: true);
		FormationModel instance = FormationModel.Instance;
		for (int i = 0; i < 3; i++)
		{
			int roleId = ((i < roleIdList.Length) ? roleIdList[i] : 0);
			int editPosition = i + 1;
			instance.SetEditingRoleId(EditFormationId, editPosition, roleId, fillEmpty: false);
		}
		PrepareQuickSelectLog(EditFormationId);
	}

	protected override bool IsCurrentTab(int formationId)
	{
		return formationId == FormationModel.Instance.CurrentFormationId;
	}

	private void RefreshTeamBattleTips()
	{
		int maxFormationId = FormationConfig.Instance.GetMaxFormationId();
		for (int i = 1; i <= maxFormationId; i++)
		{
			TabComponent?.GetTabItemByIndex(i - 1)?.ShowTeamBattleTips(IsCurrentTab(i));
		}
	}

	private void CreateFormationSwitchToggle()
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		int? descToggleItem = Keys.DescToggleItem;
		if (!descToggleItem.HasValue)
		{
			return;
		}
		UUIExtendToggle extendToggle = GetExtendToggle(descToggleItem.Value);
		if (extendToggle == null)
		{
			return;
		}
		if (Info.Instance.IsLowMemoryDevice)
		{
			UUIItem val = ((ULGUIBehaviour)extendToggle).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		else
		{
			FormationSwitchToggle = extendToggle;
			FormationSwitchToggle.OnStateChange.Add((Action<EToggleState>)OnFormationSwitchToggleStateChange);
			RefreshFormationSwitchToggleState();
		}
	}

	private void RefreshFormationSwitchToggleState()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(!IsFormation3DView());
		UUIExtendToggle? formationSwitchToggle = FormationSwitchToggle;
		if (formationSwitchToggle != null)
		{
			formationSwitchToggle.SetToggleState(val, false, false, false);
		}
	}

	private bool IsFormation3DView()
	{
		return ViewInfo.Name == EUiViewName.Formation3DView;
	}

	private void OnFormationSwitchToggleStateChange(EToggleState state)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		if (WaitingClose || FormationModel.Instance.IsViewSwitching() || (int)state == 2)
		{
			RefreshFormationSwitchToggleState();
			return;
		}
		bool flag = (int)state == 0;
		if (flag != IsFormation3DView())
		{
			SwitchFormationView(flag);
		}
	}

	private void SwitchFormationView(bool use3DView)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		SwitchFormationViewAsync(use3DView);
	}

	[AsyncStateMachine(typeof(_003CSwitchFormationViewAsync_003Ed__72))]
	private UniTask SwitchFormationViewAsync(bool use3DView)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchFormationViewAsync_003Ed__72 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.use3DView = use3DView;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchFormationViewAsync_003Ed__72>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void ReportSwitchLog()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Team3DSwitchLogData openLogData = OpenLogData;
		if (openLogData != null)
		{
			OpenLogData = null;
			openLogData.i_cost_time = (int)(DateTimeOffset.Now.ToUnixTimeMilliseconds() - ViewOpenStartTimeMs);
			ReportFormationLogAsync(openLogData, InitialRoleLoadPromise);
		}
	}

	private void PrepareQuickSelectLog(int formationId)
	{
		QuickSelectLogData = CreateFormationLogData(3, formationId);
	}

	private Team3DSwitchLogData CreateFormationLogData(int type, int formationId)
	{
		Team3DSwitchLogData team3DSwitchLogData = new Team3DSwitchLogData();
		team3DSwitchLogData.i_type = type;
		team3DSwitchLogData.i_formation_id = formationId;
		List<int> list = new List<int>();
		for (int i = 1; i <= 3; i++)
		{
			int configId = Provider.BuildSlotDisplayData(formationId, i).ConfigId;
			if (configId > 0)
			{
				list.Add(configId);
			}
		}
		team3DSwitchLogData.s_roles = string.Join(",", list);
		return team3DSwitchLogData;
	}

	[AsyncStateMachine(typeof(_003CWaitRoleLoadAsync_003Ed__76))]
	private UniTask<long?> WaitRoleLoadAsync(UniTask<long?> roleLoadPromise)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CWaitRoleLoadAsync_003Ed__76 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<long?>.Create();
		obj.roleLoadPromise = roleLoadPromise;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CWaitRoleLoadAsync_003Ed__76>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CReportFormationLogAsync_003Ed__77))]
	private UniTask ReportFormationLogAsync(Team3DSwitchLogData logData, UniTask<long?> roleLoadPromise)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CReportFormationLogAsync_003Ed__77 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.logData = logData;
		obj.roleLoadPromise = roleLoadPromise;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CReportFormationLogAsync_003Ed__77>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
