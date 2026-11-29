using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.SolarSchool;

public abstract class SolarSchoolHideHudViewBase : UiViewBase
{
	private bool HudHidden;

	protected SolarSchoolHideHudViewBase(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnBeforeShowImplementImplement()
	{
		if (!HudHidden)
		{
			HudHidden = true;
			SolarSchoolGamePlayModel.Instance.PushRootHudHide();
		}
	}

	protected override void OnBeforePlayCloseSequence()
	{
		RestoreHud();
	}

	protected override void OnBeforeDestroyImplement()
	{
		RestoreHud();
	}

	private void RestoreHud()
	{
		if (HudHidden)
		{
			HudHidden = false;
			SolarSchoolGamePlayModel.Instance.PopRootHudHide();
		}
	}
}
