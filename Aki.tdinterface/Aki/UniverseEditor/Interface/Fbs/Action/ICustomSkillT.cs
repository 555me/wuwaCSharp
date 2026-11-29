using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICustomSkillT
{
	public ELeisureInteract Type { get; set; }

	public TCommonTargetUnion Target { get; set; }

	public int SkillId { get; set; }

	public ICustomSkillT()
	{
		Type = ELeisureInteract.CustomSkill;
		Target = null;
		SkillId = 0;
	}
}
