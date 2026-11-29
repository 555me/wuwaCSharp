using CSharpScript.Game.NewWorld.Character.Monster.Component;

namespace CSharpScript.Game.Module.SkillButtonUi.Custom;

public class SkillButtonCustomHandleHackFollowAttach : SkillButtonCustomHandleBase
{
	private HackManagementComponent? HackComp;

	protected override void OnInit()
	{
		if (SkillButtonData != null)
		{
			EntityHandle? entityHandle = SkillButtonData.GetEntityHandle();
			object hackComp;
			if (entityHandle == null)
			{
				hackComp = null;
			}
			else
			{
				WorldEntity? entity = entityHandle.Entity;
				hackComp = ((entity != null) ? ((Entity)entity).GetComponent<HackManagementComponent>() : null);
			}
			HackComp = (HackManagementComponent?)hackComp;
		}
	}

	public override void Refresh()
	{
		if (SkillButtonData != null && HackComp != null && TagIds.Count >= 1)
		{
			BaseTagComponent gameplayTagComponent = SkillButtonData.GameplayTagComponent;
			SkillButtonData.IsLimitCountCustom = true;
			SkillButtonData.RemainingCountCustom = gameplayTagComponent?.GetTagCount(TagIds[0]) ?? 0;
		}
	}

	public override void RefreshByTagChanged()
	{
		Refresh();
		SkillCdModifyMark = true;
	}
}
