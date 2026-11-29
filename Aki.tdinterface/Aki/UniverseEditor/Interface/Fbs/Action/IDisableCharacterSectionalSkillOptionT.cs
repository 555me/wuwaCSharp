namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDisableCharacterSectionalSkillOptionT
{
	public bool DisableJump { get; set; }

	public bool DisableShowClimb { get; set; }

	public bool DisableAttack { get; set; }

	public bool DisableDodge { get; set; }

	public bool DisableSkill1 { get; set; }

	public bool DisableUltimateSkill { get; set; }

	public bool DisableExploreInput { get; set; }

	public bool DisableSwitchRole1 { get; set; }

	public bool DisableSwitchRole2 { get; set; }

	public bool DisableSwitchRole3 { get; set; }

	public bool DisableLock { get; set; }

	public bool DisableAim { get; set; }

	public ushort NullMask { get; set; }

	public IDisableCharacterSectionalSkillOptionT()
	{
		DisableJump = false;
		DisableShowClimb = false;
		DisableAttack = false;
		DisableDodge = false;
		DisableSkill1 = false;
		DisableUltimateSkill = false;
		DisableExploreInput = false;
		DisableSwitchRole1 = false;
		DisableSwitchRole2 = false;
		DisableSwitchRole3 = false;
		DisableLock = false;
		DisableAim = false;
		NullMask = 0;
	}
}
