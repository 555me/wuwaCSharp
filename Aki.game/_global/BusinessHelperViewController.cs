using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class BusinessHelperViewController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRefreshSpine_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessHelperViewController _003C_003E4__this;

		public int roleId;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0066: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessHelperViewController businessHelperViewController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					businessHelperViewController.SelectedRoleId = roleId;
					UniTask val = businessHelperViewController.View.RefreshSpine(roleId);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CRefreshSpine_003Ed__7>(ref val2, ref this);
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

	private const int INTERACTIVE_HELPID = 106;

	private const int HELP_HELPID = 105;

	private BusinessHelperView View;

	private bool InInteractive;

	public int SelectedRoleId;

	public void RegisterView(BusinessHelperView view)
	{
		View = view;
	}

	public void Show()
	{
		View.ShowView(InInteractive);
	}

	[AsyncStateMachine(typeof(_003CRefreshSpine_003Ed__7))]
	public UniTask RefreshSpine(int roleId)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CRefreshSpine_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.roleId = roleId;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRefreshSpine_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SkipToHelpPanel()
	{
		InInteractive = false;
		View.SkipToHelpPanel();
	}

	public void SkipToInteractivePanel()
	{
		InInteractive = true;
		View.SkipToInteractivePanel();
	}

	public void SkipToTaskView(EMoonChasingTaskType taskType, int taskId)
	{
		MoonChasingController.Instance.OpenTaskView(taskType, taskId);
	}

	public void SkipToBuildingView(int buildingId)
	{
		MoonChasingController.Instance.OpenBuildingTipsInfoView(buildingId);
	}

	public void SkipToBuildingPreview()
	{
		UiViewBase viewByName = UiManager.Instance.GetViewByName(EUiViewName.MoonChasingMainView);
		if (viewByName != null)
		{
			if (viewByName.OpenParam is MoonChasingMainViewModel moonChasingMainViewModel)
			{
				moonChasingMainViewModel.SkipTarget = EMoonChasingSkipDefine.Build;
			}
			UiManager.Instance.NormalResetToView(EUiViewName.MoonChasingMainView);
		}
	}

	public void RefreshInteractivePanel()
	{
		if (InInteractive)
		{
			View.RefreshInteractivePanel();
		}
	}

	public void BackToLastState()
	{
		if (InInteractive)
		{
			SkipToHelpPanel();
		}
		else
		{
			View.CloseMe();
		}
	}

	public void OpenHelpView()
	{
		if (InInteractive)
		{
			HelpController.Instance.OpenHelpById(106);
		}
		else
		{
			HelpController.Instance.OpenHelpById(105);
		}
	}
}
