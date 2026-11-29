namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IStopGuestUiAnimationT
{
	public EGuestOperateUiAnimation Type { get; set; }

	public IStopGuestCartethyiaT StopGuestUiAnimation { get; set; }

	public IStopGuestUiAnimationT()
	{
		Type = EGuestOperateUiAnimation.Play;
		StopGuestUiAnimation = null;
	}
}
