namespace CSharpScript.Utils;

public class ContextParam
{
	public long SkillId;

	public required Entity Owner;

	public required CharacterBuffComponent BuffComp;

	public required CharacterPassiveSkillComponent PassiveSkillComp;
}
