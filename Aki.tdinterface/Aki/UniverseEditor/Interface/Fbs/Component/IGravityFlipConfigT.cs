namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGravityFlipConfigT
{
	public EGravityFlipType Type { get; set; }

	public int LocationEntityId { get; set; }

	public IGravityFlipConfigT()
	{
		Type = EGravityFlipType.None;
		LocationEntityId = 0;
	}
}
