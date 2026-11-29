namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAttenuatedGamepadShakeT
{
	public EGamepadShakeType Type { get; set; }

	public int CenterEntity { get; set; }

	public bool IsFollowEntityMovement { get; set; }

	public string ForceFeedbackAttenuation { get; set; }

	public float Duration { get; set; }

	public bool IsLoop { get; set; }

	public IAttenuatedGamepadShakeT()
	{
		Type = EGamepadShakeType.Onetime;
		CenterEntity = 0;
		IsFollowEntityMovement = false;
		ForceFeedbackAttenuation = null;
		Duration = 0f;
		IsLoop = false;
	}
}
