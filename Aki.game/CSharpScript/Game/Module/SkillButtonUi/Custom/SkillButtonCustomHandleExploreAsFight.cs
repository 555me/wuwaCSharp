namespace CSharpScript.Game.Module.SkillButtonUi.Custom;

public class SkillButtonCustomHandleExploreAsFight : SkillButtonCustomHandleBase
{
	protected override void OnInit()
	{
		if (SkillButtonData == null)
		{
			return;
		}
		foreach (int tagId in TagIds)
		{
			SkillButtonData.ExploreAsFightTagIds.Add(tagId);
		}
	}
}
