using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.SkillButtonUi.Custom;

public class SkillButtonCustomHandleAimisiMobileUpDown : SkillButtonCustomHandleBase
{
	private bool IsSelfChangeData;

	private bool IsRefreshing;

	public override void Refresh()
	{
		if (SkillButtonData == null || TagIds.Count < 1 || IsRefreshing)
		{
			return;
		}
		IsRefreshing = true;
		bool isEnableSlideControl = SkillButtonData.IsEnableSlideControl;
		string customSkillTexturePath = SkillButtonData.CustomSkillTexturePath;
		string customSkillIconName = SkillButtonData.CustomSkillIconName;
		if (!Info.Instance.IsInTouch())
		{
			TryCloseSlideControl();
		}
		else
		{
			BaseTagComponent gameplayTagComponent = SkillButtonData.GameplayTagComponent;
			if (gameplayTagComponent != null && !gameplayTagComponent.HasTag(TagIds[0]) && gameplayTagComponent.HasTag(TagIds[1]))
			{
				TryOpenSlideControl();
			}
			else
			{
				TryCloseSlideControl();
			}
		}
		EnableSlideControlModifyMark = isEnableSlideControl != SkillButtonData.IsEnableSlideControl;
		CustomSkillTexturePathModifyMark = customSkillTexturePath != SkillButtonData.CustomSkillTexturePath;
		CustomSkillIconNameModifyMark = customSkillIconName != SkillButtonData.CustomSkillIconName;
		IsRefreshing = false;
	}

	public override void RefreshByTagChanged()
	{
		Refresh();
	}

	public override bool RefreshOnInputControllerChange()
	{
		Refresh();
		return true;
	}

	private void TryOpenSlideControl()
	{
		if (!IsSelfChangeData && SkillButtonData != null && !SkillButtonData.IsEnableSlideControl)
		{
			IsSelfChangeData = true;
			SkillButtonData.IsEnableSlideControl = true;
			SkillButtonData.CustomSkillTexturePath = ((Params.Count > 0) ? Params[0] : null);
			SkillButtonData.CustomSkillIconName = ((Params.Count > 1) ? Params[1] : null);
		}
	}

	private void TryCloseSlideControl()
	{
		if (IsSelfChangeData && SkillButtonData != null && SkillButtonData.IsEnableSlideControl)
		{
			IsSelfChangeData = false;
			SkillButtonData.IsEnableSlideControl = false;
			SkillButtonData.CustomSkillTexturePath = null;
			SkillButtonData.CustomSkillIconName = null;
			SkillButtonData.RefreshCustomHandleByType(HandleType);
		}
	}
}
