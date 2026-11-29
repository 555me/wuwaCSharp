namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMotorEnterSlideT
{
	public ELeisureInteract Type { get; set; }

	public int EntityId { get; set; }

	public EMotorEnterSlideMode EnterMode { get; set; }

	public byte NullMask { get; set; }

	public IMotorEnterSlideT()
	{
		Type = ELeisureInteract.CustomSkill;
		EntityId = 0;
		EnterMode = EMotorEnterSlideMode.Jump;
		NullMask = 0;
	}
}
