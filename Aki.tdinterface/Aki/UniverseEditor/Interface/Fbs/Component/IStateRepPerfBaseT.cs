namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStateRepPerfBaseT
{
	public EStateRepPerfType Type { get; set; }

	public IStateRepPerfBaseT()
	{
		Type = EStateRepPerfType.SkillId;
	}
}
