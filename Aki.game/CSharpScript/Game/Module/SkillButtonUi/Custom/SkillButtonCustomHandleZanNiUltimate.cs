namespace CSharpScript.Game.Module.SkillButtonUi.Custom;

public class SkillButtonCustomHandleZanNiUltimate : SkillButtonCustomHandleBase
{
	protected override void OnInit()
	{
		if (SkillButtonData != null)
		{
			SkillButtonData.HideCoolDownTextCustom = true;
		}
	}

	public override void Refresh()
	{
		if (SkillButtonData == null || TagIds.Count < 1 || BuffIds.Count < 1)
		{
			return;
		}
		BaseTagComponent gameplayTagComponent = SkillButtonData.GameplayTagComponent;
		BaseBuffComponent buffComponent = SkillButtonData.BuffComponent;
		if (gameplayTagComponent == null || buffComponent == null)
		{
			return;
		}
		if (gameplayTagComponent.HasTag(TagIds[0]))
		{
			bool flag = true;
			for (int i = 1; i < TagIds.Count; i++)
			{
				if (gameplayTagComponent.HasTag(TagIds[i]))
				{
					flag = false;
					break;
				}
			}
			if (ForceEnable != flag)
			{
				ForceEnable = flag;
				EnableModifyMark = true;
			}
			ActiveBuffInternal buffById = buffComponent.GetBuffById(BuffIds[0]);
			SkillButtonData.TotalCoolDownCustom = (int)(buffById?.Duration ?? 0f);
		}
		else
		{
			SkillButtonData.TotalCoolDownCustom = 0;
			if (ForceEnable)
			{
				ForceEnable = false;
				EnableModifyMark = true;
			}
		}
	}

	public override void RefreshByTagChanged()
	{
		Refresh();
		SkillCdModifyMark = true;
	}
}
