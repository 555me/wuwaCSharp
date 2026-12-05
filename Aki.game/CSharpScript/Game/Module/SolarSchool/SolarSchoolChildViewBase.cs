using CSharpScript.Game.Module.ActivityCommonRootView;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolChildViewBase : CommonChildViewBase
{
	private bool PresentFinished;

	protected SolarSchoolRootViewModel SolarSchoolViewModel => (SolarSchoolRootViewModel)ViewModel;

	public virtual bool BackgroundVisible => true;

	public virtual bool SeasonFxVisible => true;

	public override bool ShouldKeepInStack => !PresentFinished;

	protected virtual SolarSchoolRootUiParams CreateRootUiParams()
	{
		return new SolarSchoolRootUiParams();
	}

	protected override void OnBeforeShowImplement()
	{
		base.OnBeforeShowImplement();
		SolarSchoolViewModel.RequestRootUi(CreateRootUiParams());
	}

	public void MarkPresentFinished()
	{
		PresentFinished = true;
	}

	public void ClearPresentFinished()
	{
		PresentFinished = false;
	}
}
