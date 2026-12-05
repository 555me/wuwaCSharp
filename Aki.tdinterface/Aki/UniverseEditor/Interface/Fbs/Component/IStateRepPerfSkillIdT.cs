namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStateRepPerfSkillIdT
{
	public EStateRepPerfType Type { get; set; }

	public long SkillId { get; set; }

	public IStateRepPerfSkillIdT()
	{
		Type = EStateRepPerfType.SkillId;
		SkillId = 0L;
	}
}
