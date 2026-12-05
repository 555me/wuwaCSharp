namespace CSharpScript.Game.Module.SkillButtonUi.Custom;

public class SkillButtonCustomHandleDotIndicator : SkillButtonCustomHandleBase
{
	private int ActionType;

	private string? IconPath;

	protected override void OnInit()
	{
		if (Params.Count < 1 || Params[0] == "")
		{
			ActionType = 0;
		}
		else
		{
			int.TryParse(Params[0], out ActionType);
		}
		if (Params.Count >= 2)
		{
			IconPath = Params[1];
		}
	}

	public override void Refresh()
	{
		if (SkillButtonData != null)
		{
			if (TagIds.Count < 2)
			{
				ResetSkillButtonData();
			}
			else if (ActionType == 0 || (byte)SkillButtonData.GetActionType() == ActionType)
			{
				BaseTagComponent gameplayTagComponent = SkillButtonData.GameplayTagComponent;
				SkillButtonData.IsEnableDotIndicator = gameplayTagComponent?.HasTag(TagIds[0]) ?? false;
				SkillButtonData.DotIndicatorCount = gameplayTagComponent?.GetTagCount(TagIds[1]) ?? 0;
				SkillButtonData.DotIndicatorIconPath = IconPath;
				CustomHdModifyMark = true;
				CustomHdMarkFrom = 5;
			}
			else
			{
				ResetSkillButtonData();
			}
		}
	}

	private void ResetSkillButtonData()
	{
		if (SkillButtonData != null)
		{
			SkillButtonData.IsEnableDotIndicator = false;
			SkillButtonData.DotIndicatorCount = 0;
			SkillButtonData.DotIndicatorIconPath = null;
		}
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
