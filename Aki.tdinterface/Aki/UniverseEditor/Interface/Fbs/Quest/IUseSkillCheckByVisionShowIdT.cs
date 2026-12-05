namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseSkillCheckByVisionShowIdT
{
	public EUseSkillCheckType Type { get; set; }

	public int VisionId { get; set; }

	public IUseSkillCheckByVisionShowIdT()
	{
		Type = EUseSkillCheckType.CheckSkillGenre;
		VisionId = 0;
	}
}
