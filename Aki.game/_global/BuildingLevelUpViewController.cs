using CSharpScript.Game.Ui;

public class BuildingLevelUpViewController
{
	private const int ADD_STEP = 800;

	private const int REDUCE_STEP = 800;

	private BuildingLevelUpView View;

	private BuildingLevelUpViewModel Model;

	private bool IsUnlockPress;

	private float FillAmount;

	public void RegisterView(BuildingLevelUpView view)
	{
		View = view;
		Model = (BuildingLevelUpViewModel)view.OpenParam;
	}

	public void Start()
	{
		if (!Model.IsLevelUp)
		{
			View.InitUnlock(Model.BuildingId);
			View.UiViewSequence.StartSequenceName = "Build";
			return;
		}
		View.InitLevelUp(Model.BuildingId);
		View.ShowLevelUp();
		View.FinishLevelUp(Model.BuildingId);
		View.UiViewSequence.StartSequenceName = "LevelUp";
	}

	public void UnlockPress()
	{
		UiBehaviorLevelSequence uiViewSequence = View.UiViewSequence;
		if (uiViewSequence.HasSequenceNameInPlaying("Press"))
		{
			uiViewSequence.ChangePlaybackDirection("Press");
		}
		else
		{
			View.UiViewSequence.PlaySequence("Press");
			View.PlayBuildingLoopSequence(isPlay: true);
		}
		IsUnlockPress = true;
	}

	public void UnlockRelease()
	{
		UiBehaviorLevelSequence uiViewSequence = View.UiViewSequence;
		if (uiViewSequence.HasSequenceNameInPlaying("Press"))
		{
			uiViewSequence.ChangePlaybackDirection("Press");
		}
		IsUnlockPress = false;
	}

	public void CloseSelf()
	{
		if (!Model.IsLevelUp)
		{
			MoonChasingController.Instance.BuildingBuildFlowRequest(Model.BuildingId, (bool success) =>
			{
				if (success)
				{
					View.UiViewSequence.CloseSequenceName = "Close02";
					UiManager.Instance.ResetToBattleView();
				}
				else
				{
					View.CloseMe();
				}
			});
			return;
		}
		MoonChasingPopularityUpData popularityUpData = MoonChasingBuildingModel.Instance.GetPopularityUpData();
		if (popularityUpData == null)
		{
			View.CloseMe();
			return;
		}
		UiManager.Instance.OpenView(EUiViewName.BusinessTipsPopularityUpView, popularityUpData, (bool _, int _) =>
		{
			View.CloseMe();
		});
		MoonChasingBuildingModel.Instance.SetPopularityUpData(null);
	}

	public void Tick(float delta)
	{
		if (!Model.IsLevelUp && !(FillAmount >= 1f))
		{
			if (IsUnlockPress)
			{
				FillAmount = MathUtils.Instance.Clamp(FillAmount + delta / 800f, 0f, 1f);
			}
			else
			{
				FillAmount = MathUtils.Instance.Clamp(FillAmount - delta / 800f, 0f, 1f);
			}
			View.SetFillAmount(FillAmount);
			if (FillAmount >= 1f)
			{
				View.ShowUnlock();
				View.FinishUnlock(Model.BuildingId);
				View.UiViewSequence.StopPrevSequence(needEvent: false, toLastFrame: true);
				View.UiViewSequence.PlaySequence("Select");
				View.PlayBuildingLoopSequence(isPlay: false);
			}
			if (FillAmount <= 0f)
			{
				View.PlayBuildingLoopSequence(isPlay: false);
			}
		}
	}
}
