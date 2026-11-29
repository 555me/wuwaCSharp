namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportTransitionWithCharacterDisplayT
{
	public ETeleportTransitionType Type { get; set; }

	public int StyleId { get; set; }

	public ITeleportTransitionWithCharacterDisplayT()
	{
		Type = ETeleportTransitionType.PlayMp4;
		StyleId = 0;
	}
}
