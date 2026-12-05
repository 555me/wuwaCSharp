namespace CSharpScript.Game.Module.SkillButtonUi.Custom;

public class SkillButtonCustomHandleKeLaiTaUltimate : SkillButtonCustomHandleBase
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
		SkillButtonData.IsLimitCountCustom = false;
		SkillButtonData.RemainingCountCustom = 0;
		if (gameplayTagComponent.HasTag(TagIds[0]))
		{
			if (!ForceEnable)
			{
				ForceEnable = true;
				EnableModifyMark = true;
			}
			if (TagIds.Count > 1)
			{
				SkillButtonData.RemainingCountCustom = gameplayTagComponent.GetTagCount(TagIds[1]);
				if (SkillButtonData.RemainingCountCustom > 0)
				{
					SkillButtonData.IsLimitCountCustom = true;
				}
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

	public override float GetCustomRemainingCoolDown()
	{
		if (SkillButtonData == null)
		{
			return 0f;
		}
		if (SkillButtonData.TotalCoolDownCustom <= 0)
		{
			return 0f;
		}
		BaseBuffComponent buffComponent = SkillButtonData.BuffComponent;
		if (buffComponent == null)
		{
			return 0f;
		}
		return buffComponent.GetBuffById(BuffIds[0])?.GetRemainDuration() ?? 0f;
	}

	public override void RefreshByTagChanged()
	{
		Refresh();
		SkillCdModifyMark = true;
	}
}
