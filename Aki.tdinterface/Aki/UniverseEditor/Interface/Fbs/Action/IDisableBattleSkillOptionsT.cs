namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableBattleSkillOptionsT
{
	public bool IsDisablePhantomSkill { get; set; }

	public bool IsDisableCharacterSkill { get; set; }

	public IDisableCharacterSectionalSkillOptionT IsDisableCharacterSectionalSkill { get; set; }

	public byte NullMask { get; set; }

	public IDisableBattleSkillOptionsT()
	{
		IsDisablePhantomSkill = false;
		IsDisableCharacterSkill = false;
		IsDisableCharacterSectionalSkill = null;
		NullMask = 0;
	}
}
