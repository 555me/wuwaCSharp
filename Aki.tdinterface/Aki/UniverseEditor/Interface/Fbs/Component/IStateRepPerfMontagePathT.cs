namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStateRepPerfMontagePathT
{
	public EStateRepPerfType Type { get; set; }

	public string MontagePath { get; set; }

	public string MontageName { get; set; }

	public IStateRepPerfMontagePathT()
	{
		Type = EStateRepPerfType.SkillId;
		MontagePath = null;
		MontageName = null;
	}
}
