namespace CSharpScript.Game.Module.SkillButtonUi.Custom;

public class SkillButtonCustomHandleButtonDisappear : SkillButtonCustomHandleBase
{
	protected override void OnInit()
	{
		if (SkillButtonData != null)
		{
			SkillButtonData.ButtonDisappearIconPath = ((Params.Count > 0 && Params[0] != string.Empty) ? Params[0] : null);
		}
	}

	public override void Refresh()
	{
		RefreshByTagChanged();
	}

	public override void RefreshByTagChanged()
	{
		if (SkillButtonData != null && TagIds.Count >= 1)
		{
			bool flag = SkillButtonData.GameplayTagComponent?.HasTag(TagIds[0]) ?? false;
			if (SkillButtonData.IsButtonDisappear != flag)
			{
				SkillButtonData.IsButtonDisappear = flag;
				CustomHdModifyMark = true;
				CustomHdMarkFrom = 10;
			}
		}
	}
}
