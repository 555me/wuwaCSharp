namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITeleportTransitionWithMp4T
{
	public ETeleportTransitionType Type { get; set; }

	public string Mp4Path { get; set; }

	public bool IsFadeInScreenAfterTeleport { get; set; }

	public bool ReplayWhenReLogin { get; set; }

	public IMp4BackgroundColorT BackgroundColor { get; set; }

	public EAfterTeleportScreenColor AfterTeleportScreenColor { get; set; }

	public byte NullMask { get; set; }

	public ITeleportTransitionWithMp4T()
	{
		Type = ETeleportTransitionType.PlayMp4;
		Mp4Path = null;
		IsFadeInScreenAfterTeleport = false;
		ReplayWhenReLogin = false;
		BackgroundColor = new IMp4BackgroundColorT();
		AfterTeleportScreenColor = EAfterTeleportScreenColor.Black;
		NullMask = 0;
	}
}
