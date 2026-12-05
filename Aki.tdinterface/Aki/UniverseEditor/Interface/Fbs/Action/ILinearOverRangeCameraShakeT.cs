namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILinearOverRangeCameraShakeT
{
	public ECameraShakeType Type { get; set; }

	public int CenterEntityId { get; set; }

	public int MinRange { get; set; }

	public int MaxRange { get; set; }

	public ILinearOverRangeCameraShakeT()
	{
		Type = ECameraShakeType.Constant;
		CenterEntityId = 0;
		MinRange = 0;
		MaxRange = 0;
	}
}
