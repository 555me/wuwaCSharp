using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class BusinessHelperPanel : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int RoleListRootItem = 0;

		public const int ConfirmBtn = 1;

		public const int JumpBtn = 2;
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeShowAsyncImplement_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessHelperPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0071: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0039: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_005a: Unknown result type (might be due to invalid IL or missing references)
			//IL_005b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessHelperPanel businessHelperPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					businessHelperPanel.RoleList = MoonChasingBusinessModel.Instance.GetHelpEditTeamDataList();
					businessHelperPanel.EditTeamModule.SetEditTeamDataList(businessHelperPanel.RoleList);
					UniTask val = businessHelperPanel.EditTeamModule.RefreshEditTeamModule();
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeShowAsyncImplement_003Ed__7>(ref val2, ref this);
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
				businessHelperPanel.EditTeamModule.SelectEditTeamItem(businessHelperPanel.EditTeamModule.GetSelectGridIndex(), fireEvent: true);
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
	private struct _003COnBeforeStartAsync_003Ed__6 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessHelperPanel _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_007d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0080: Unknown result type (might be due to invalid IL or missing references)
			//IL_0085: Unknown result type (might be due to invalid IL or missing references)
			//IL_0099: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessHelperPanel businessHelperPanel = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					businessHelperPanel.EditTeamModule = new EditTeamModule();
					businessHelperPanel.EditTeamModule.SetClickEvent(businessHelperPanel.RefreshRoleDetail);
					businessHelperPanel.EditTeamModule.SetCanExecuteChange(businessHelperPanel.CanExecuteChange);
					businessHelperPanel.EditTeamModule.SetIsItemSelected(businessHelperPanel.IsItemSelected);
					UniTask val = businessHelperPanel.EditTeamModule.CreateThenShowByActorAsync(((UActorComponent)businessHelperPanel.GetItem(0)).GetOwner());
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__6>(ref val2, ref this);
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
				businessHelperPanel.EditTeamModule.SetTitleItemActive(value: false);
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

	protected EditTeamModule EditTeamModule;

	protected int SelectedRoleId;

	protected List<EditTeamData> RoleList = new List<EditTeamData>();

	private BusinessHelperViewController? Vc;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnConfirm)),
			(2, new Action(OnClickJumpBtn))
		};
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__6))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__6 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__6>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003COnBeforeShowAsyncImplement_003Ed__7))]
	protected override UniTask OnBeforeShowAsyncImplement()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeShowAsyncImplement_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeShowAsyncImplement_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnConfirm()
	{
		Vc?.SkipToInteractivePanel();
	}

	private void OnClickJumpBtn()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		EntrustRole entrustRoleById = BusinessConfig.Instance.GetEntrustRoleById(SelectedRoleId);
		if (entrustRoleById.JumpType == 1)
		{
			Vc?.SkipToTaskView(EMoonChasingTaskType.MainLine, entrustRoleById.Id);
		}
		else
		{
			if (entrustRoleById.JumpType != 2)
			{
				return;
			}
			if ((int)MoonChasingTaskModel.Instance.GetBranchLineState(entrustRoleById.JumpParam) == 0)
			{
				int buildingIdByRoleId = MoonChasingBuildingModel.Instance.GetBuildingIdByRoleId(entrustRoleById.Id);
				if (buildingIdByRoleId <= 0)
				{
					Vc?.SkipToBuildingPreview();
				}
				else
				{
					Vc?.SkipToBuildingView(buildingIdByRoleId);
				}
			}
			else
			{
				Vc?.SkipToTaskView(EMoonChasingTaskType.BranchLine, entrustRoleById.JumpParam);
			}
		}
	}

	private void RefreshRoleDetail(int roleId, bool isSelected, int gridIndex)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		int selectedRoleId = SelectedRoleId;
		SelectedRoleId = roleId;
		EditTeamData editTeamDataById = MoonChasingBusinessModel.Instance.GetEditTeamDataById(roleId);
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(editTeamDataById.IsOwn);
		}
		UUIButtonComponent? button2 = GetButton(2);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(!editTeamDataById.IsOwn);
		}
		if (selectedRoleId != 0)
		{
			EditTeamModule.SelectEditTeamItem(gridIndex);
		}
		BusinessHelperViewController? vc = Vc;
		if (vc != null)
		{
			UniTaskExtensions.Forget(vc.RefreshSpine(roleId));
		}
	}

	private bool CanExecuteChange(int roleId, EToggleState toggleState)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Invalid comparison between Unknown and I4
		if (SelectedRoleId == roleId && (int)toggleState == 1)
		{
			return false;
		}
		return true;
	}

	private bool IsItemSelected(int roleId)
	{
		return SelectedRoleId == roleId;
	}

	public void RegisterViewController(BusinessHelperViewController vc)
	{
		Vc = vc;
	}

	public override UUIItem[]? GetGuideUiItemAndUiItemForShowEx(string[] configParams)
	{
		return EditTeamModule.GetGuideUiItemAndUiItemForShowEx(configParams);
	}
}
