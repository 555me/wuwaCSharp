public class MoonChasingViewController
{
	private MoonChasingMainView View;

	private MoonChasingMainViewModel Model;

	public void RegisterView(MoonChasingMainView view)
	{
		View = view;
		Model = (MoonChasingMainViewModel)view.OpenParam;
	}

	private void Skip()
	{
		if (Model.SkipTarget == EMoonChasingSkipDefine.Build)
		{
			SkipToBuild();
		}
		else if (Model.SkipTarget == EMoonChasingSkipDefine.Business)
		{
			SkipToBusiness();
		}
		else if (Model.SkipTarget == EMoonChasingSkipDefine.Task)
		{
			SkipToTask(Model.TaskType, Model.IsLastTask);
		}
		Model.SkipTarget = EMoonChasingSkipDefine.None;
	}

	private void RefreshMapModule()
	{
		if (Model.RefreshBuildingId > 0)
		{
			View.RefreshMainModule(Model.RefreshBuildingId);
			Model.RefreshBuildingId = 0;
		}
	}

	public void Show()
	{
		Skip();
		RefreshMapModule();
		RefreshShowAnimation();
		View.RefreshBuildingModule();
		View.RefreshRedDot();
	}

	public void SkipToBusinessByParam(int _)
	{
		SkipToBusiness();
	}

	public void SkipToBusiness()
	{
		MoonChasingModel.Instance.RemoveDelegationRedDot();
		MoonChasingController.Instance.OpenBusinessMainView();
	}

	public void SkipToReward(int _)
	{
		MoonChasingController.Instance.OpenRewardView();
	}

	public void SkipToBuildByParam(int _)
	{
		SkipToBuild();
	}

	public void SkipToBuild()
	{
		Model.IsInBuildingModule = true;
		View.SkipToBuild();
	}

	public void SkipToTask(EMoonChasingTaskType taskType = EMoonChasingTaskType.MainLine, bool isLastTask = false)
	{
		MoonChasingController.Instance.OpenTaskView(taskType, 0, isLastTask);
	}

	public void SkipToHandbook(int _)
	{
		MoonChasingController.Instance.OpenHandbookView();
	}

	public void CloseSelf()
	{
		if (Model.IsInBuildingModule)
		{
			BuildingBackToMainView();
		}
		else
		{
			View.CloseMe();
		}
	}

	public void OpenHelpView()
	{
		if (Model.IsInBuildingModule)
		{
			HelpController.Instance.OpenHelpById(102);
		}
		else
		{
			HelpController.Instance.OpenHelpById(107);
		}
	}

	public void BuildingBackToMainView()
	{
		View.RefreshRedDot();
		Model.IsInBuildingModule = false;
		View.BuildingBackToMainView();
		if (Model.BuildingBackToBusiness)
		{
			Model.BuildingBackToBusiness = false;
			SkipToBusiness();
		}
	}

	private void RefreshShowAnimation()
	{
		if (MoonChasingModel.Instance.HasEnteredMainViewFlag)
		{
			View.UiViewSequence.StartSequenceName = "Start";
			return;
		}
		View.UiViewSequence.StartSequenceName = "Start01";
		MoonChasingModel.Instance.HasEnteredMainViewFlag = true;
	}
}
