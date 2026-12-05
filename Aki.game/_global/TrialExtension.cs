using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleUi;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class TrialExtension : ISlotExtension
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnAttach_003Ed__1 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ISlotMountPoint mount;

		public TrialExtension _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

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
			TrialExtension trialExtension = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_008d;
				}
				AActor trialRoleItemOwner = mount.GetTrialRoleItemOwner();
				if (trialRoleItemOwner != null)
				{
					trialExtension.TrialLabelItem = new RoleTrialLabelItem();
					UniTask val2 = trialExtension.TrialLabelItem.CreateThenShowByActorAsync(trialRoleItemOwner);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnAttach_003Ed__1>(ref val, ref this);
						return;
					}
					goto IL_008d;
				}
				goto end_IL_000e;
				IL_008d:
				val.GetResult();
				trialExtension.TrialLabelItem.SetActive(visibility: false);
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

	private RoleTrialLabelItem? TrialLabelItem;

	[AsyncStateMachine(typeof(_003COnAttach_003Ed__1))]
	public UniTask OnAttach(ISlotMountPoint mount, int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnAttach_003Ed__1 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mount = mount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnAttach_003Ed__1>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnDetach()
	{
		TrialLabelItem = null;
	}

	public void OnRefresh(IRoleSlotDisplayData data)
	{
		if (TrialLabelItem != null)
		{
			int configId = data.ConfigId;
			if (!RoleUtils.IsTrialRole(configId))
			{
				TrialLabelItem.SetUiActive(visibility: false);
				return;
			}
			if (RoleUtils.GetTrialRoleType(configId) == ETrialRoleType.None)
			{
				TrialLabelItem.SetUiActive(visibility: false);
				return;
			}
			TrialLabelItem.SetUiActive(visibility: true);
			TrialLabelItem.Refresh(configId);
		}
	}
}
