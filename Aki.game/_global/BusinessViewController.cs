using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;

public class BusinessViewController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CBeforeShowAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public BusinessViewController _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0060: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			//IL_004a: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			BusinessViewController businessViewController = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					bool inMainView = businessViewController.ViewStateManager.CurrentState == EBusinessSkipDefine.MainView;
					UniTask val = businessViewController.View.BeforeShowAsync(inMainView);
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CBeforeShowAsync_003Ed__7>(ref val2, ref this);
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

	private const int MAINVIEW_HELPID = 103;

	private const int DELEGATE_HELPID = 104;

	private BusinessMainView View;

	private MoonChasingBusinessViewModel Model;

	private readonly ViewStateManager ViewStateManager = new ViewStateManager();

	private void InitViewStateManager()
	{
		ViewStateManager.RegisterViewState(EBusinessSkipDefine.MainView, null, new Action(View.SkipToMainView));
		ViewStateManager.RegisterViewState(EBusinessSkipDefine.DelegationDetails, null, new Action<object[]>(View.SkipToDelegationDetails));
	}

	public void RegisterView(BusinessMainView view)
	{
		View = view;
		Model = (MoonChasingBusinessViewModel)view.OpenParam;
		InitViewStateManager();
	}

	[AsyncStateMachine(typeof(_003CBeforeShowAsync_003Ed__7))]
	public UniTask BeforeShowAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CBeforeShowAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CBeforeShowAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void Show()
	{
		if (Model.SkipTarget != EBusinessSkipDefine.MainView)
		{
			ViewStateManager.SwitchToState(Model.SkipTarget);
		}
		else
		{
			View.Refresh();
		}
		bool inMainView = ViewStateManager.CurrentState == EBusinessSkipDefine.MainView;
		View.SwitchShowViewSequence(inMainView);
	}

	public void SwitchToState(EBusinessSkipDefine state, params object[] params_)
	{
		ViewStateManager.SwitchToState(state, params_);
	}

	public void BackToState(EBusinessSkipDefine state)
	{
		ViewStateManager.BackToState(state);
	}

	public void SkipToBuild()
	{
		if (UiManager.Instance.GetViewByName(EUiViewName.MoonChasingMainView)?.OpenParam is MoonChasingMainViewModel moonChasingMainViewModel)
		{
			moonChasingMainViewModel.SkipTarget = EMoonChasingSkipDefine.Build;
			moonChasingMainViewModel.BuildingBackToBusiness = true;
		}
		UiManager.Instance.NormalResetToView(EUiViewName.MoonChasingMainView);
	}

	public void SkipToHelper()
	{
		MoonChasingController.Instance.OpenHelperView();
	}

	public void JumpByConfigCondition(int id)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		TrackMoonEntrust delegationConfig = BusinessConfig.Instance.GetDelegationConfig(id);
		if (delegationConfig.JumpType == 1)
		{
			JumpToMainTask(delegationConfig.JumpParam);
		}
		else if (delegationConfig.JumpType == 2)
		{
			JumpToBranchTask(delegationConfig.JumpParam);
		}
		else if (delegationConfig.JumpType == 3)
		{
			JumpToBuilding(delegationConfig.JumpParam);
		}
		else
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Moonfiesta_EntrustLock");
		}
	}

	private void JumpToMainTask(int mainTaskId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MoonChasingBusinessJumpToTask);
		Nullable mainLineTaskById = TaskConfig.Instance.GetMainLineTaskById(mainTaskId);
		QuestNewModel instance = QuestNewModel.Instance;
		MainLine value = mainLineTaskById.Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(instance.GetQuestConfig(value.TaskId).TidName, (string)null);
		confirmBoxDataNew.SetTextArgs(localTextNew);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			MoonChasingController.Instance.OpenTaskView(EMoonChasingTaskType.MainLine, mainTaskId);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void JumpToBranchTask(int branchTaskId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MoonChasingBusinessJumpToTask);
		Nullable branchLineTaskById = TaskConfig.Instance.GetBranchLineTaskById(branchTaskId);
		QuestNewModel instance = QuestNewModel.Instance;
		BranchLine value = branchLineTaskById.Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(instance.GetQuestConfig(value.TaskId).TidName, (string)null);
		confirmBoxDataNew.SetTextArgs(localTextNew);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			MoonChasingController.Instance.OpenTaskView(EMoonChasingTaskType.BranchLine, branchTaskId);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	private void JumpToBuilding(int buildingId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MoonChasingBusinessJumpToBuilding);
		Building buildingById = BuildingConfig.Instance.GetBuildingById(buildingId);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(buildingById.Name, (string)null);
		confirmBoxDataNew.SetTextArgs(localTextNew);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			MoonChasingController.Instance.OpenBuildingTipsInfoView(buildingId);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void JumpEnergyNotEnough()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MoonChasingBusinessEnergyNotEnough);
		confirmBoxDataNew.FunctionMap[2] = () =>
		{
			MoonChasingController.Instance.OpenTaskView(EMoonChasingTaskType.BranchLine);
		};
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void JumpMoneyNotEnough()
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.MoonChasingBusinessMoneyNotEnough);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public void BackToLastState()
	{
		if (ViewStateManager.CurrentState == EBusinessSkipDefine.MainView)
		{
			View.CloseMe();
		}
		else
		{
			ViewStateManager.BackToLastState();
		}
	}

	public void OpenHelpView()
	{
		if (ViewStateManager.CurrentState == EBusinessSkipDefine.DelegationDetails)
		{
			HelpController.Instance.OpenHelpById(104);
		}
		else
		{
			HelpController.Instance.OpenHelpById(103);
		}
	}
}
