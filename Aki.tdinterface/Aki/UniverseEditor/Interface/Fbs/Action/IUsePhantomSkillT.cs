namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IUsePhantomSkillT
{
	public EPhantomSkillType SkillType { get; set; }

	public ISkillBlackboardVectorT BlackboardPos { get; set; }

	public ISkillBlackboardVectorT BlackboardRot { get; set; }

	public IUsePhantomSkillT()
	{
		SkillType = EPhantomSkillType.ChallengeSuccess;
		BlackboardPos = null;
		BlackboardRot = null;
	}
}
