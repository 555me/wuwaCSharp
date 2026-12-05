namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetPlayerPosT
{
	public TTeleportConfigUnion TelePortConfig { get; set; }

	public ITelePortAfterTimeOutT TeammateTeleportConfig { get; set; }

	public TTeleportTransitionOptionUnion TransitionOption { get; set; }

	public bool DisableAutoFadeInScreen { get; set; }

	public bool OnlinePreciseTransport { get; set; }

	public bool IsBanMapSound { get; set; }

	public byte NullMask { get; set; }

	public ISetPlayerPosT()
	{
		TelePortConfig = null;
		TeammateTeleportConfig = null;
		TransitionOption = null;
		DisableAutoFadeInScreen = false;
		OnlinePreciseTransport = false;
		IsBanMapSound = false;
		NullMask = 0;
	}
}
