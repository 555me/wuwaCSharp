using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class SkillBranchExtension : ISlotExtension
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnAttach_003Ed__3 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public ISlotMountPoint mount;

		public SkillBranchExtension _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0055: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Unknown result type (might be due to invalid IL or missing references)
			//IL_0077: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			SkillBranchExtension skillBranchExtension = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00ac;
				}
				AActor skillBranchToggleItemOwner = mount.GetSkillBranchToggleItemOwner();
				if (skillBranchToggleItemOwner != null)
				{
					skillBranchExtension.ToggleItem = new FormationRoleSlotSkillBranchToggleItem();
					skillBranchExtension.ToggleItem.SwitchBranchHandler = skillBranchExtension.ToggleHandler.SwitchBranchHandler;
					UniTask val2 = skillBranchExtension.ToggleItem.CreateThenShowByActorAsync(skillBranchToggleItemOwner);
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnAttach_003Ed__3>(ref val, ref this);
						return;
					}
					goto IL_00ac;
				}
				goto end_IL_000e;
				IL_00ac:
				val.GetResult();
				skillBranchExtension.ToggleItem.SetUiActive(visibility: false);
				EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchChanged, skillBranchExtension.ToggleHandler.OnRoleSkillBranchChanged);
				EventSystem.Instance.Add<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, skillBranchExtension.ToggleHandler.OnRoleSkillBranchChanged);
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

	private FormationRoleSlotSkillBranchToggleItem? ToggleItem;

	private readonly FormationSkillBranchToggleHandler ToggleHandler;

	public SkillBranchExtension()
	{
		ToggleHandler = new FormationSkillBranchToggleHandler(() => ToggleItem);
	}

	[AsyncStateMachine(typeof(_003COnAttach_003Ed__3))]
	public UniTask OnAttach(ISlotMountPoint mount, int position)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003COnAttach_003Ed__3 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.mount = mount;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnAttach_003Ed__3>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void OnDetach()
	{
		if (ToggleItem != null)
		{
			EventSystem.Instance.Remove<int>(EEventName.OnRoleSkillBranchChanged, ToggleHandler.OnRoleSkillBranchChanged);
			EventSystem.Instance.Remove<int>(EEventName.OnRoleSkillBranchInGamePlayChanged, ToggleHandler.OnRoleSkillBranchChanged);
			ToggleHandler.Clear();
			ToggleItem = null;
		}
	}

	public void OnRefresh(IRoleSlotDisplayData data)
	{
		if (ToggleItem != null)
		{
			ToggleHandler.Refresh(data.ConfigId, data.SkillBranch);
		}
	}

	public void OnSlotStartMove()
	{
		ToggleItem?.SetUiActive(visibility: false);
	}

	public void OnSlotStopMove()
	{
		ToggleHandler.ApplyLastDto();
	}
}
