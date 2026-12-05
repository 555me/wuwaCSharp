using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.SkillButtonUi.Custom;

public class SkillButtonCustomHandleAimisiMobileUpDown : SkillButtonCustomHandleBase
{
	public override void Refresh()
	{
		if (SkillButtonData == null || TagIds.Count < 1)
		{
			return;
		}
		bool isEnableSlideControl = SkillButtonData.IsEnableSlideControl;
		string customSkillTexturePath = SkillButtonData.CustomSkillTexturePath;
		string customSkillIconName = SkillButtonData.CustomSkillIconName;
		if (!Info.Instance.IsInTouch())
		{
			SkillButtonData.CustomSkillIconName = null;
			SkillButtonData.CustomSkillTexturePath = null;
			SkillButtonData.IsEnableSlideControl = false;
		}
		else
		{
			BaseTagComponent gameplayTagComponent = SkillButtonData.GameplayTagComponent;
			if (gameplayTagComponent != null && !gameplayTagComponent.HasTag(TagIds[0]) && gameplayTagComponent.HasTag(TagIds[1]))
			{
				SkillButtonData.CustomSkillTexturePath = ((Params.Count > 0) ? Params[0] : null);
				SkillButtonData.CustomSkillIconName = ((Params.Count > 1) ? Params[1] : null);
				SkillButtonData.IsEnableSlideControl = true;
			}
			else
			{
				SkillButtonData.CustomSkillIconName = null;
				SkillButtonData.CustomSkillTexturePath = null;
				SkillButtonData.IsEnableSlideControl = false;
			}
		}
		EnableSlideControlModifyMark = isEnableSlideControl != SkillButtonData.IsEnableSlideControl;
		CustomSkillTexturePathModifyMark = customSkillTexturePath != SkillButtonData.CustomSkillTexturePath;
		CustomSkillIconNameModifyMark = customSkillIconName != SkillButtonData.CustomSkillIconName;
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
}
