namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportTransitionWithFadeInScreenT
{
	public ETeleportTransitionType Type { get; set; }

	public EFadeInScreenShowType ScreenType { get; set; }

	public byte NullMask { get; set; }

	public ITeleportTransitionWithFadeInScreenT()
	{
		Type = ETeleportTransitionType.PlayMp4;
		ScreenType = EFadeInScreenShowType.White;
		NullMask = 0;
	}
}
