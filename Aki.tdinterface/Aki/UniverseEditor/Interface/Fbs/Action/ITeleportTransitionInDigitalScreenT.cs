namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportTransitionInDigitalScreenT
{
	public ETeleportTransitionType Type { get; set; }

	public int ConfigId { get; set; }

	public ITeleportTransitionInDigitalScreenT()
	{
		Type = ETeleportTransitionType.PlayMp4;
		ConfigId = 0;
	}
}
