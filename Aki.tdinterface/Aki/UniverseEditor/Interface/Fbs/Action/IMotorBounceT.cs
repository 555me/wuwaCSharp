namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorBounceT
{
	public ELeisureInteract Type { get; set; }

	public int Height { get; set; }

	public float Time { get; set; }

	public string MotionCurve { get; set; }

	public EMotorBounceSkillType SkillType { get; set; }

	public byte NullMask { get; set; }

	public IMotorBounceT()
	{
		Type = ELeisureInteract.CustomSkill;
		Height = 0;
		Time = 0f;
		MotionCurve = null;
		SkillType = EMotorBounceSkillType.None;
		NullMask = 0;
	}
}
