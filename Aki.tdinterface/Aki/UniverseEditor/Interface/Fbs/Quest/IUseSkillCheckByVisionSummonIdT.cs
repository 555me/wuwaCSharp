namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseSkillCheckByVisionSummonIdT
{
	public EUseSkillCheckType Type { get; set; }

	public int VisionId { get; set; }

	public IUseSkillCheckByVisionSummonIdT()
	{
		Type = EUseSkillCheckType.CheckSkillGenre;
		VisionId = 0;
	}
}
