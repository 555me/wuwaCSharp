namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorCatapultT
{
	public ELeisureInteract Type { get; set; }

	public IMotorCatapultParamT Param { get; set; }

	public EMotorCatapultSkillType SkillType { get; set; }

	public byte NullMask { get; set; }

	public IMotorCatapultT()
	{
		Type = ELeisureInteract.CustomSkill;
		Param = null;
		SkillType = EMotorCatapultSkillType.None;
		NullMask = 0;
	}
}
